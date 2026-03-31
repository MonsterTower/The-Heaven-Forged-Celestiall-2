using System;
using System.Collections.Generic;
using System.Linq;
using Verse;
using RimWorld;

namespace SZ.Mech
{
	public class CompProperties_SelfRepair : CompProperties
	{
		public CompProperties_SelfRepair()
		{
			this.compClass = typeof(CompSelfRepair);
		}

		public int healAmount = 500;
	}

	public class CompSelfRepair : ThingComp
	{
		public CompProperties_SelfRepair Props => (CompProperties_SelfRepair)props;

		public override void CompTickLong()
		{
			if (parent.HitPoints < parent.MaxHitPoints)
			{
				parent.HitPoints = Math.Min(parent.HitPoints += Props.healAmount, parent.MaxHitPoints);
			}
		}
	}
}
