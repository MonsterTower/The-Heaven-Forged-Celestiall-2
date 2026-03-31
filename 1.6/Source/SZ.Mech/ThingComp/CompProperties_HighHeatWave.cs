using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using RimWorld;
using Verse;

namespace SZ.Mech
{
    public class CompProperties_HighHeatWave : CompProperties
    {
        public float radius = 4.9f;

        public CompProperties_HighHeatWave()
        {
            compClass = typeof(CompHighHeatWave);
        }
    }

    public class CompHighHeatWave : ThingComp
    {
        public CompProperties_HighHeatWave Props => (CompProperties_HighHeatWave)props;

        public int effectTicker = 1;

        public static int maxTicker = 119;

        public static int multiplier = 2;

        private static readonly MaterialPropertyBlock MatPropertyBlock = new MaterialPropertyBlock();

        private Material ForceFieldMat
        {
            get
            {
                int id = effectTicker / multiplier;
                return MaterialPool.MatFrom("Things/Mote/HighHeatWave/Fire_001_" + id.ToString().PadLeft(4, '0'), ShaderDatabase.MoteGlow);
            }
        }

        public override void CompTick()
        {
            base.CompTick();

            effectTicker++;
            if (effectTicker >= maxTicker * multiplier)
            {
                effectTicker = 1;
            }
        }

        public override void PostDraw()
        {
            base.PostDraw();
            Vector3 drawPos = parent.DrawPos;
            drawPos.y = AltitudeLayer.MoteLow.AltitudeFor();
            Color value = Color.white;
            value.a = 0.75f;
            MatPropertyBlock.SetColor(ShaderPropertyIDs.Color, value);
            Matrix4x4 matrix = default(Matrix4x4);
            matrix.SetTRS(drawPos, Quaternion.identity, new Vector3(Props.radius * 2f * 1.16015625f, 1f, Props.radius * 2f * 1.16015625f));
            Graphics.DrawMesh(MeshPool.plane10, matrix, ForceFieldMat, 0, null, 0, MatPropertyBlock);
        }

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref effectTicker, "effectTicker");
        }
    }
}
