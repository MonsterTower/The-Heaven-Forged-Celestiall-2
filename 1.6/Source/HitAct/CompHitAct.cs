using System;
using System.Collections.Generic;
using Verse;
using RimWorld;
using System.Linq;

namespace HitAct
{
	public class CompHitAct : ThingComp
	{
		public CompProperties_HitAct Props
		{
			get
			{
				return (CompProperties_HitAct)this.props;
			}
		}

		public bool HealthScaleChanged
        {
            get
            {
				Pawn pawn = this.parent as Pawn;
				return pawn.health.summaryHealth.SummaryHealthPercent < this.pastHealtSummaryPercent;
			}
        }

		public override void CompTick()
		{
			base.CompTick();
			Pawn pawn = this.parent as Pawn;
			bool flag = pawn != null && pawn.Spawned;
			if (flag)
			{
				bool flag2 = this.HealthScaleChanged;
				if (flag2)
				{
					Hediff hediff = pawn.health.hediffSet.GetFirstHediffOfDef(Props.hediffToAdd, false);
					if (hediff == null)
					{
						hediff = pawn.health.AddHediff(Props.hediffToAdd, pawn.health.hediffSet.GetBrain(), null, null);
						hediff.Severity = this.Props.severity;
					}
                    else
                    {
						hediff.Severity += this.Props.severityToAdd;
                    }
					HediffComp_Disappears hediffComp_Disappears = hediff.TryGetComp<HediffComp_Disappears>();
					if (hediffComp_Disappears == null)
					{
						return;
					}
					else
					{
						hediffComp_Disappears.ticksToDisappear = 180;
					}
				}
				this.pastHealtSummaryPercent = pawn.health.summaryHealth.SummaryHealthPercent;
			}
		}
		public override void PostExposeData()
		{
			base.PostExposeData();
			Scribe_Values.Look<float>(ref this.pastHealtSummaryPercent, "pastHealtSummaryPercent", 1f, false);
		}

		private float pastHealtSummaryPercent = 1f;
	}
}