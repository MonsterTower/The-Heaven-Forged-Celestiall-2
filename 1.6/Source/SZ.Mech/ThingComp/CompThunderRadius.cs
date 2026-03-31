using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace SZ.Mech
{
    public class CompThunderRadius : ThingComp
    {
        private float radius = 6.9f;

        public override void CompTick()
        {
            base.CompTick();

            Pawn dragon = (Pawn)parent;
            if (dragon.IsHashIntervalTick(61))
            {
                if (dragon.Spawned && !dragon.DeadOrDowned && dragon.Map != null && dragon.Faction != null)
                {
                    List<Pawn> list = dragon.Map.mapPawns.AllPawnsSpawned.ToList().FindAll(p => (p.Faction == null || p.Faction.HostileTo(dragon.Faction)) && p.Position.DistanceTo(dragon.Position) <= radius);
                    foreach (Pawn pawn in list)
                    {
                        if (pawn.DeadOrDowned)
                        {
                            continue;
                        }
                        pawn.Map.weatherManager.eventHandler.AddEvent(new WeatherEvent_LightningStrike(pawn.Map, pawn.PositionHeld));
                        int repayDamage = 550;
                        GenExplosion.DoExplosion(pawn.PositionHeld, pawn.Map, 1.9f, SZDefOf.SZ_Thunder, dragon, repayDamage, 1.8f, SZDefOf.Explosion_Vaporize, null, null, dragon, null, 0.2f, 1, null, null, 255, false, null, 0f, 1, 0.4f, false, null, null, null, true, 1f, 0f, true, null, 1f);
                    }
                }
            }
        }
    }
}
