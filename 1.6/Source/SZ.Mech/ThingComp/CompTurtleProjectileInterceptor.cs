using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Verse;

namespace SZ.Mech
{
    [StaticConstructorOnStartup]
    public class CompTurtleProjectileInterceptor : CompProjectileInterceptor
    {
        private static readonly Material ForceFieldMat = MaterialPool.MatFrom("Things/Shield/TurtlePlate", ShaderDatabase.MoteGlow);

        private static readonly MaterialPropertyBlock MatPropertyBlock = new MaterialPropertyBlock();

        private static readonly Color InactiveColor = new Color(0.2f, 0.2f, 0.2f);

        public override void CompTick()
        {
            base.CompTick();
            if (drawingTicks >= 180)
            {
                drawingTicks = 0;
            }
            drawingTicks += 0.5f;
        }

        public override void PostDraw()
        {
            base.PostDraw();
            Vector3 drawPos = parent.DrawPos;
            drawPos.y = AltitudeLayer.MoteOverhead.AltitudeFor();
            float currentAlpha = (float)Math.Abs(Math.Cos(drawingTicks * (Math.PI / 180) * 2));

            Color value = (!Active && Find.Selector.IsSelected(parent)) ? InactiveColor : Props.color;
            value.a *= currentAlpha;
            MatPropertyBlock.SetColor(ShaderPropertyIDs.Color, value);
            Matrix4x4 matrix = default(Matrix4x4);
            matrix.SetTRS(drawPos, Quaternion.Euler(new Vector3(0, drawingTicks, 0)), new Vector3(Props.radius * 1.8f * 1.16015625f, 1f, Props.radius * 1.8f * 1.16015625f));
            Graphics.DrawMesh(MeshPool.plane10, matrix, ForceFieldMat, 0, null, 0, MatPropertyBlock);
        }

        private float drawingTicks = 0;
    }
}
