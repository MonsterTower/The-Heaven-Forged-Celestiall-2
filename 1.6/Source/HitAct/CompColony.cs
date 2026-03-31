using System;
using System.Collections.Generic;
using Verse;
using RimWorld;
using System.Linq;

namespace HitAct
{
	public class CompColony : ThingComp
	{
		public CompProperties_Colony Props
		{
			get
			{
				return (CompProperties_Colony)this.props;
			}
		}

		public int PawnCount
		{
			get
			{
				Pawn pawn = this.parent as Pawn;
				List<Pawn> list = pawn.Map.mapPawns.AllPawnsSpawned.ToList();
				int c = 0;
				for (int i = 0; i < list.Count; i++)
				{
					Pawn pawn2 = list[i];
					if (pawn2 != pawn && pawn2.Faction == pawn.Faction && (pawn2.def.defName == "SZ_HeavenForgedThunder" || pawn2.def.defName == "SZ_HeavenForgedThunderImitation") && pawn2.Position.DistanceTo(pawn.Position) <= 9.9f)
					{
						c++;
					}
				}
				return c;
			}
		}

		public override void CompTick()
		{
			base.CompTick();
			Pawn pawn = this.parent as Pawn;
			if (pawn.IsHashIntervalTick(20))
            {
				bool flag = pawn != null && pawn.Spawned && this.PawnCount > 0;
				if (flag)
				{
					Hediff hediff = pawn.health.hediffSet.GetFirstHediffOfDef(Props.hediffToAdd, false);
					bool flag2 = hediff == null;
					if (flag2)
					{
						hediff = pawn.health.AddHediff(Props.hediffToAdd, pawn.health.hediffSet.GetBrain(), null, null);
						hediff.Severity = 0.0001f;
					}
				}
				else
				{
					Hediff hediff = pawn.health.hediffSet.GetFirstHediffOfDef(Props.hediffToAdd, false);
					bool flag2 = hediff != null;
					if (flag2)
					{
						pawn.health.RemoveHediff(hediff);
					}
				}
			}
		}
	}
}