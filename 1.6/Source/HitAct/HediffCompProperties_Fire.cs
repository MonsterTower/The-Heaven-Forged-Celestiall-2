using System;
using Verse;
using RimWorld;

namespace HitAct
{
	public class HediffCompProperties_Fire : HediffCompProperties
	{
		public HediffCompProperties_Fire()
		{
			this.compClass = typeof(HediffComp_Fire);
		}

		public Trait trait;
	}
}
