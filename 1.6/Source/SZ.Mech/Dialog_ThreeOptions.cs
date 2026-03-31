using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace SZ.Mech
{
    public class Dialog_ThreeOptions : Window
    {
        private readonly string title;
        private readonly string option1Label;
        private readonly Action option1Action;
        private readonly string option2Label;
        private readonly Action option2Action;
        private readonly string option3Label;
        private readonly Action option3Action;

        private Texture2D logo;
        private float imageSize = 200f;

        public override Vector2 InitialSize => new Vector2(420, 310);

        public Dialog_ThreeOptions(string title, string option1Label, Action option1Action,
            string option2Label, Action option2Action, string option3Label, Action option3Action)
        {
            this.title = title;
            this.option1Label = option1Label;
            this.option1Action = option1Action;
            this.option2Label = option2Label;
            this.option2Action = option2Action;
            this.option3Label = option3Label;
            this.option3Action = option3Action;
            this.doCloseButton = false;
            this.forcePause = true;
            this.absorbInputAroundWindow = true;
            logo = ContentFinder<Texture2D>.Get("UI/CelestialLOGO", reportFailure: false);
        }

        public override void DoWindowContents(Rect inRect)
        {
            Rect imageRect = new Rect(inRect.x + (inRect.width - imageSize) / 2f, inRect.y + (inRect.height - imageSize) / 2f, imageSize, imageSize);
            Widgets.DrawTextureFitted(imageRect, logo, 1.5f, MaterialPool.MatFrom("UI/CelestialLOGO", ShaderDatabase.Transparent, new Color(1, 1, 1, 0.5f)));

            Text.Font = GameFont.Small;
            Text.Anchor = TextAnchor.UpperCenter;
            Widgets.Label(new Rect(inRect.x, inRect.y, inRect.width, Text.CalcHeight(title, inRect.width)), title);
            Text.Anchor = TextAnchor.UpperLeft;

            float buttonWidth = inRect.width;
            float buttonHeight = 30f;

            if (Widgets.ButtonText(new Rect(inRect.x, inRect.height - 150, buttonWidth, buttonHeight), option1Label))
            {
                option1Action();
                this.Close(true);
            }

            if (Widgets.ButtonText(new Rect(inRect.x, inRect.height - 100, buttonWidth, buttonHeight), option2Label))
            {
                option2Action();
                this.Close(true);
            }

            if (Widgets.ButtonText(new Rect(inRect.x, inRect.height - 50, buttonWidth, buttonHeight), option3Label))
            {
                option3Action();
                this.Close(true);
            }
        }
    }
}
