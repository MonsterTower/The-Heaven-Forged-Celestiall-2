using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;
using SZ.Mech;

namespace HitAct
{
	public class JobGiver_DragonDie : ThinkNode_JobGiver
	{
		protected Job MechDie(Pawn user)
		{
			Ability ability = user.abilities.GetAbility(HitActDefOf.MechDie, false);
			CompAbilityEffect_MechDie comp = ability.CompOfType<CompAbilityEffect_MechDie>();
			if (ability == null || !ability.CanCast || ability.Casting)
			{
				return null;
			}
			Job job = JobMaker.MakeJob(JobDefOf.CastAbilityOnThing);
			job.ability = ability;
			job.targetA = user;
			job.verbToUse = ability.verb;
			job.count = 1;
			return job;
		}
		protected override Job TryGiveJob(Pawn user)
		{
			if (user.abilities?.abilities != null && user.abilities.abilities.Find((Ability a) => a.def == HitActDefOf.MechDie) != null)
			{
				return this.MechDie(user);
			}
			return null;
		}
	}
}
