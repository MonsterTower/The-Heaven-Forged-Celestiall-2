using System;
using System.Collections.Generic;
using Verse;
using RimWorld;
using System.Linq;

namespace HitAct
{
	public class HediffComp_Stun : HediffComp
	{
		public HediffCompProperties_Stun Props
		{
			get
			{
				return (HediffCompProperties_Stun)this.props;
			}
		}

		public override void CompPostTick(ref float severityAdjustment)
		{
			Pawn pawn = this.parent.pawn;
			bool flag = pawn != null && !pawn.Dead;
			if (flag)
			{
				pawn.stances.stunner.StunFor(1, null);
			}
		}
	}
}