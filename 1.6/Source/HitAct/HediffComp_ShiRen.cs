using System;
using System.Collections.Generic;
using Verse;
using RimWorld;
using System.Linq;

namespace HitAct
{
	public class HediffComp_ShiRen : HediffComp
	{
		public HediffCompProperties_ShiRen Props
		{
			get
			{
				return (HediffCompProperties_ShiRen)this.props;
			}
		}

		public override void CompPostTick(ref float severityAdjustment)
		{
			Pawn pawn = this.parent.pawn;
			bool flag = pawn.def.race.Humanlike && pawn.story != null;
			if (flag && !pawn.story.traits.HasTrait(HitActDefOf.Cannibal))
			{
				Trait trait = new Trait(HitActDefOf.Cannibal);
				pawn.story.traits.GainTrait(trait);
			}
			if (flag && !pawn.story.traits.HasTrait(TraitDefOf.Bloodlust))
			{
				Trait trait = new Trait(TraitDefOf.Bloodlust);
				pawn.story.traits.GainTrait(trait);
			}
		}

		public int ticks = 0;
	}
}