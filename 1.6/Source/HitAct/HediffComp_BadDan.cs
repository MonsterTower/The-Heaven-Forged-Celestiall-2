using System;
using System.Collections.Generic;
using Verse;
using RimWorld;
using System.Linq;

namespace HitAct
{
	public class HediffComp_BadDan : HediffComp
	{
		public HediffCompProperties_BadDan Props
		{
			get
			{
				return (HediffCompProperties_BadDan)this.props;
			}
		}

        public override void CompPostTick(ref float severityAdjustment)
        {
            base.CompPostTick(ref severityAdjustment);
			ticks++;
			if (ticks > 513)
            {
				Pawn pawn = this.Pawn;
				ticks = 0;
				List<Hediff> hediffs = pawn.health.hediffSet.hediffs;
				for (int i = 0; i < hediffs.Count; i++)
                {
					HediffWithComps h = hediffs[i] as HediffWithComps;
					if (h != null && h.TryGetComp<HediffComp_GoodDan>() != null)
                    {
						pawn.health.RemoveHediff(h);
                    }
                }
            }
        }

		public int ticks = 513;
    }
}