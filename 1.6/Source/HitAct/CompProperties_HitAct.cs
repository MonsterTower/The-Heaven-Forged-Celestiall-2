using System;
using Verse;

namespace HitAct
{
	public class CompProperties_HitAct : CompProperties
	{
		public CompProperties_HitAct()
		{
			this.compClass = typeof(CompHitAct);
		}

		public HediffDef hediffToAdd;

		public float severity;

		public float severityToAdd;
	}
}
