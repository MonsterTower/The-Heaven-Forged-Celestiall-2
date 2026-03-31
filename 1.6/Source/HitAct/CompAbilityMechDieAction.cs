using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using SZ.Mech;

namespace HitAct
{
    public class CompAbilityMechDieAction : CompAbilityEffect
    {
		private new CompProperties_MechDieAction Props => (CompProperties_MechDieAction)props;

		private Verse.Pawn Pawn => parent.pawn;

		public CompAbilityEffect_MechDie actionComp => this.parent.CompOfType<CompAbilityEffect_MechDie>();

		public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
		{
			base.Apply(target, dest);
			actionComp.Apply(target, dest);
		}

		public override bool AICanTargetNow(LocalTargetInfo target)
		{
			if (Pawn.Faction == Faction.OfPlayer)
			{
				return false;
			}
			if (target.HasThing && target.Thing is Pawn pawn)
			{
				return pawn.TargetCurrentlyAimingAt == Pawn;
			}
			return false;
		}
	}
}
