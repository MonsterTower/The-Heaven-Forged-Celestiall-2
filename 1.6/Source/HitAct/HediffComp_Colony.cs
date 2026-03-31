using System;
using System.Collections.Generic;
using Verse;
using RimWorld;
using System.Linq;

namespace HitAct
{
	public class HediffComp_Colony : HediffComp
	{
		public HediffCompProperties_Colony Props
		{
			get
			{
				return (HediffCompProperties_Colony)this.props;
			}
		}

		public override void CompPostTick(ref float severityAdjustment)
		{
			Pawn pawn = this.parent.pawn;
			Hediff hediff = this.parent;
			CompColony comp = pawn.TryGetComp<CompColony>();
			bool flag = pawn != null && pawn.Spawned && hediff != null && comp != null;
			if (flag)
			{
				int c = comp.PawnCount;
				if (c > 5)
                {
					c = 5;
                }
				bool flag2 = c > 0;
				if (flag2)
				{
					hediff.Severity = c * 0.2f;
				}
			}
		}
	}
}