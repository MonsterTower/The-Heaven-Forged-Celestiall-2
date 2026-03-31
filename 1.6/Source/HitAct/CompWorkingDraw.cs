using System;
using System.Collections.Generic;
using Verse;
using RimWorld;
using UnityEngine;
using System.Linq;

namespace HitAct
{
	[StaticConstructorOnStartup]
	public class CompWorkingDraw : ThingComp
	{
		public CompProperties_WorkingDraw Props
		{
			get
			{
				return (CompProperties_WorkingDraw)this.props;
			}
		}

		public Building_WorkTable_HeatPush furnace => this.parent as Building_WorkTable_HeatPush;

        public override void CompTick()
        {
            base.CompTick();
			if (this.canDraw > 0)
            {
				this.canDraw -= 1;
			}
        }

        public override void PostDraw()
        {
            base.PostDraw();
			if (furnace != null && this.canDraw > 0)
            {
				DrawHealthBar();
			}
        }

		public void DrawHealthBar()
		{
			Vector3 pos = this.furnace.DrawPos;
			//float altitudeLayerNum = 32.0f;
			pos.y = AltitudeLayer.MetaOverlays.AltitudeFor(0f);
			string graphic = this.Props.graphicData.texPath;
			if (Debug.isDebugBuild)
			{
				Graphic g = GraphicDatabase.Get<Graphic_Multi>(graphic, ShaderDatabase.CutoutComplex, new Vector2(1, 1), new Color(1, 1, 1, 1));
				if (g == null)
				{
					Log.Error("Health bar texture not found.");
				}
			}
			Matrix4x4 matrix = default(Matrix4x4);
			matrix.SetTRS(pos + furnace.def.graphicData.drawOffset, Quaternion.AngleAxis(0f, Vector3.up), new Vector3(this.Props.graphicData.drawSize.x, 1f, this.Props.graphicData.drawSize.y));
			Material material = MaterialPool.MatFrom(graphic, ShaderDatabase.CutoutComplex, new Color(1, 1, 1, 1));
			Graphics.DrawMesh(MeshPool.plane10, matrix, material, 0);
		}

		public int canDraw = 0;
	}
}