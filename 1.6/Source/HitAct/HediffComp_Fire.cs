using System;
using System.Collections.Generic;
using Verse;
using RimWorld;
using System.Linq;

namespace HitAct
{
	public class HediffComp_Fire : HediffComp
	{
		public HediffCompProperties_Fire Props
		{
			get
			{
				return (HediffCompProperties_Fire)this.props;
			}
		}

		public override void CompPostTick(ref float severityAdjustment)
		{
			Pawn pawn = this.parent.pawn;
			bool flag = pawn.def.race.Humanlike && pawn.story != null;
			if (flag && !pawn.story.traits.HasTrait(TraitDefOf.Pyromaniac))
            {
				Trait trait = new Trait(TraitDefOf.Pyromaniac);
				pawn.story.traits.GainTrait(trait);
            }
		}
	}
}