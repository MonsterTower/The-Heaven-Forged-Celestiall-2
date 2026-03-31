using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;

namespace SZ.Mech
{
	public class JobGiver_HuddleUp : JobGiver_AICastAbility
	{
		protected override LocalTargetInfo GetTarget(Pawn caster, Ability ability)
		{
			LocalTargetInfo localTargetInfo = new LocalTargetInfo(caster);
			if (!ability.def.targetRequired || ability.AICanTargetNow(localTargetInfo))
			{
				return localTargetInfo;
			}
			return LocalTargetInfo.Invalid;
		}
	}
}
