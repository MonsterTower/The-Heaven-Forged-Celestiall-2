using System;
using System.Collections.Generic;
using Verse;
using RimWorld;
using System.Linq;
using SZ.Mech;

namespace HitAct
{
	public class CompProperties_PoJunColony : CompProperties
	{
		public CompProperties_PoJunColony()
		{
			this.compClass = typeof(CompPoJunColony);
		}

		public float radius = 9.9f;
	}

	public class CompPoJunColony : ThingComp
	{
		public CompProperties_PoJunColony Props
		{
			get
			{
				return (CompProperties_PoJunColony)this.props;
			}
		}

		public Hediff PoJunHediff
        {
            get
            {
				Pawn pawn = this.parent as Pawn;
				return pawn.health.hediffSet.GetFirstHediffOfDef(HitActDefOf.SZ_PoJunHitAct);
            }
        }

        public override void PostSpawnSetup(bool respawningAfterLoad)
        {
            base.PostSpawnSetup(respawningAfterLoad);

			Pawn pawn = this.parent as Pawn;
			if (!pawn.health.hediffSet.HasHediff(HitActDefOf.SZ_PoJunHitAct))
            {
				pawn.health.AddHediff(HitActDefOf.SZ_PoJunHitAct);
			}
        }

        public List<Pawn> Pawns
		{
			get
			{
				Pawn pawn = this.parent as Pawn;
				List<Pawn> list = pawn.Map.mapPawns.AllPawnsSpawned.ToList();
				return list.FindAll(pawn2 => pawn2 != pawn && pawn2.IsCelestial(out bool isImitation) && pawn2.Faction == pawn.Faction && pawn2.Position.DistanceTo(pawn.Position) <= Props.radius);
			}
		}

		public override void CompTick()
		{
			base.CompTick();
			Pawn pawn = this.parent as Pawn;
			if (!pawn.Spawned || pawn.Map == null)
            {
				return;
            }
			if (pawn.IsHashIntervalTick(170))
			{
				PoJunHediff.Severity = Math.Min(Pawns.Count, 5) * 0.2f + 0.1f;
				bool flag = Pawns.Count > 0 && PoJunHediff != null;
				if (flag)
				{
					foreach (Pawn ally in Pawns)
                    {
						if (ally == pawn)
                        {
							continue;
                        }
						HediffWithComps hediff = (HediffWithComps)ally.health.hediffSet.GetFirstHediffOfDef(HitActDefOf.SZ_PoJunReinforce);
						if (hediff == null)
						{
							ally.health.AddHediff(HitActDefOf.SZ_PoJunReinforce);
						}
                        else
                        {
							HediffComp_Disappears comp = hediff.TryGetComp<HediffComp_Disappears>();
							comp.ticksToDisappear = comp.Props.disappearsAfterTicks.max;
						}
					}
				}
			}
		}
	}
}