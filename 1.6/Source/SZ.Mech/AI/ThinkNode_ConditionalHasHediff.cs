using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;

namespace SZ.Mech
{
	public class ThinkNode_ConditionalHasHediff : ThinkNode_Conditional
	{
		protected override bool Satisfied(Pawn pawn)
		{
			return pawn.IsTurtle() && pawn.health.hediffSet.GetFirstHediffOfDef(SZDefOf.SZ_TurtleHuddle) != null;
		}
	}
}
