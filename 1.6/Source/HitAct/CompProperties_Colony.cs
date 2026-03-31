using System;
using Verse;

namespace HitAct
{
	public class CompProperties_Colony : CompProperties
	{
		public CompProperties_Colony()
		{
			this.compClass = typeof(CompColony);
		}

		public HediffDef hediffToAdd;
	}
}
