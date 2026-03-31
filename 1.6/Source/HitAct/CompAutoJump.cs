using System;
using RimWorld;
using Verse;
using Verse.AI;
using SZ.Mech;
using Verse.Sound;

namespace HitAct
{
	public class AutoJumpComp : CompAbilityEffect
	{
		private int timer;

		public override void CompTick()
		{
			if (parent.pawn != null && parent.pawn.Spawned && !parent.pawn.Downed && parent.CanCast && !parent.Casting)
			{
				Pawn pawn = parent.pawn;
				if (!pawn.IsColonyMechPlayerControlled)
				{
					Pawn meleeThreat = pawn.mindState.meleeThreat;
					if (meleeThreat != null)
					{
						float num = pawn.Position.DistanceTo(meleeThreat.Position);
						if (num < 3f)
						{
							return;
						}
					}
					TargetScanFlags flags = TargetScanFlags.NeedLOSToPawns | TargetScanFlags.NeedReachableIfCantHitFromMyPos | TargetScanFlags.NeedThreat | TargetScanFlags.NeedAutoTargetable;
					IAttackTarget attackTarget = AttackTargetFinder.BestAttackTarget(pawn, flags, null, 3f, 30f);
					if (attackTarget != null)
					{
						Verb_CastAbilityJump_SZ verb_CastAbilityJump = parent.verb as Verb_CastAbilityJump_SZ;
						AutoJumpComp.DoJump(this.parent.pawn, attackTarget.Thing, null, verb_CastAbilityJump.verbProps);
						verb_CastAbilityJump.ability.Activate(attackTarget.Thing, attackTarget.Thing);
					}
				}
			}
		}

        public override void PostExposeData()
		{
			base.PostExposeData();
			Scribe_Values.Look(ref timer, "timer", 0);
		}

		private static bool DoJump(Pawn pawn, LocalTargetInfo currentTarget, CompApparelReloadable comp, VerbProperties verbProps)
		{
			if (!ModLister.CheckRoyaltyOrBiotech("Jumping"))
			{
				return false;
			}

			if (comp != null && !comp.CanBeUsed(out string reason))
			{
				return false;
			}

			comp?.UsedOnce();
			IntVec3 position = pawn.Position;
			IntVec3 cell = currentTarget.Cell;
			Map map = pawn.Map;
			bool flag = Find.Selector.IsSelected(pawn);
			ThingDef thing = null;
			if (pawn.Faction == null || pawn.Faction.HostileTo(Faction.OfPlayer))
			{
				thing = SZDefOf.PawnJumperMech;
			}
			else
			{
				thing = HitActDefOf.PawnJumperMechImitation;
			}
			PawnFlyer pawnFlyer = PawnFlyer.MakeFlyer(thing, pawn, cell, verbProps.flightEffecterDef, verbProps.soundLanding, verbProps.flyWithCarriedThing);
			if (pawnFlyer != null)
			{
				HitActDefOf.Longjump_Jump.PlayOneShot(new TargetInfo(position, map, false));
				FleckMaker.Static(position, map, FleckDefOf.TornadoDustPuff, 5.9f);
				FleckMaker.ThrowDustPuff(position.ToVector3Shifted() + Gen.RandomHorizontalVector(0.5f), map, 2f);
				GenSpawn.Spawn(pawnFlyer, cell, map);
				if (flag)
				{
					Find.Selector.Select(pawn, playSound: false, forceDesignatorDeselect: false);
				}

				return true;
			}

			return false;
		}
	}
}
