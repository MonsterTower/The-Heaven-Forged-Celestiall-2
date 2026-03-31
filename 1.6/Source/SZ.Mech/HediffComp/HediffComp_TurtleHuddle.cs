using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using UnityEngine;

namespace SZ.Mech
{
    public class HediffComp_TurtleHuddle : HediffComp
    {
        public override void CompPostTick(ref float severityAdjustment)
        {
            ticks++;
            if (ticks == 240)
            {
                ticks = 0;
                Pawn pawn = parent.pawn;
                SZDefOf.TurtleElecArea.Spawn().Trigger(pawn, pawn);

            }
        }

        public override void CompExposeData()
        {
            base.CompExposeData();
            Scribe_Values.Look(ref ticks, "ticks", 0);
        }

        public int ticks;
    }
}
