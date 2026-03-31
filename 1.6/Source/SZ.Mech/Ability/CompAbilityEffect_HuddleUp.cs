using System;
using System.Linq;
using System.Text;
using RimWorld;
using RimWorld.Planet;
using Verse;
using Verse.Sound;
using System.Collections.Generic;

namespace SZ.Mech
{
	public class CompAbilityEffect_HuddleUp : CompAbilityEffect
	{
		public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
		{
			this.RepairSelf(this.parent.pawn);
		}
		public override void Apply(GlobalTargetInfo target)
		{
			this.Apply(null, null);
		}
		public override bool CanApplyOn(LocalTargetInfo target, LocalTargetInfo dest)
		{
			return true;
		}
		public override bool CanApplyOn(GlobalTargetInfo target)
		{
			return this.CanApplyOn(null, null);
		}
		private void RepairSelf(Pawn pawn)
		{
			Hediff h = pawn.health.hediffSet.GetFirstHediffOfDef(SZDefOf.SZ_TurtleHuddle);
			if (h == null)
            {
				pawn.health.AddHediff(SZDefOf.SZ_TurtleHuddle);
				pawn.equipment.Remove(pawn.equipment.Primary);
			}
            else
            {
				pawn.health.RemoveHediff(h);
				MechRepairUtility.GenerateWeapon(pawn);
			}
			pawn.Drawer.renderer.SetAllGraphicsDirty();
			SZDefOf.SZ_TurtleHuddleSound.PlayOneShot(new TargetInfo(pawn.PositionHeld, pawn.MapHeld, false));
		}
		public override bool AICanTargetNow(LocalTargetInfo target)
		{
			Pawn pawn = this.parent.pawn;
			List<Pawn> enemies = pawn.MapHeld.mapPawns.AllPawnsSpawned.ToList().FindAll(p => p.PositionHeld.DistanceTo(pawn.PositionHeld) <= 4.9f && p.HostileTo(pawn) && !p.DeadOrDowned);
			bool flag = pawn.health.hediffSet.GetFirstHediffOfDef(SZDefOf.SZ_TurtleHuddle) != null;
			if (enemies.Any() && !flag)
			{
				return true;
			}
			else if (!enemies.Any() && flag)
			{
				return true;
			}
			return false;
		}
		public override bool Valid(LocalTargetInfo target, bool throwMessages = false)
		{
			return true;
		}
		public override bool GizmoDisabled(out string reason)
		{
			reason = null;
			return false;
		}

		private static List<Hediff> tmpHediffs = new List<Hediff>();
	}
}