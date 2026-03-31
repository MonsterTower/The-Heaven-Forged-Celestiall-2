using System;
using Verse;
using RimWorld;
using System.Reflection;

namespace HitAct
{
    public class CompIgnoreStun : ThingComp
    {
		public override void PostPostApplyDamage(DamageInfo dinfo, float totalDamageDealt)
		{
			base.PostPostApplyDamage(dinfo, totalDamageDealt);
			Pawn p = this.parent as Pawn;
			if (p == null || p.Dead)
            {
				return;
            }
			Pawn_StanceTracker stances = p.stances;
			if (stances.stunner.Stunned)
			{
				FieldInfo field = typeof(StunHandler).GetField("stunTicksLeft", BindingFlags.Instance | BindingFlags.NonPublic);
				field.SetValue(stances.stunner, 0);
				/*FieldInfo field2 = typeof(StunHandler).GetField("EMPAdaptedTicksLeft", BindingFlags.Instance | BindingFlags.NonPublic);
				field2.SetValue(stances.stunner, 0);*/
			}
		}
	}
}
