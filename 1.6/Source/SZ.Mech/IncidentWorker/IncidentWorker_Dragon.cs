using RimWorld;
using RimWorld.Planet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Verse;
using Verse.AI.Group;

namespace SZ.Mech
{
    public class IncidentWorker_Dragon : IncidentWorker
    {
        protected override bool CanFireNowSub(IncidentParms parms)
        {
            return SZDefOf.SZ_HeavenForgedCelestiall != null;
        }


        protected override bool TryExecuteWorker(IncidentParms parms)
        {
            Map map = (Map)parms.target;
            float points = Mathf.Max(parms.points, 600f);
            Faction FactionHeavenForged = Find.FactionManager.FirstFactionOfDef(SZDefOf.SZ_HeavenForgedCelestiall);

            Lord lord = LordMaker.MakeNewLord(FactionHeavenForged, new LordJob_AssaultColony(), map);
            Lord lordDragon = LordMaker.MakeNewLord(FactionHeavenForged, new LordJob_DragonAssault(), map);

            IntVec3 intVec = DropCellFinder.RandomDropSpot(map);
            Pawn coreThing = PawnGenerator.GeneratePawn(def.pawnKind, FactionHeavenForged);
            lordDragon.AddPawn(coreThing);

            List<PawnKindDef> statueThingDefs = new List<PawnKindDef>();
            statueThingDefs.Add(SZDefOf.SZ_HeavenForgedRanger);
            statueThingDefs.Add(SZDefOf.SZ_HeavenForgedMarksman);
            statueThingDefs.Add(SZDefOf.SZ_HeavenForgedPositionDestroyer);
            statueThingDefs.Add(SZDefOf.SZ_HeavenForgedThunder);
            float usePoint = points;

            List<Thing> mechThings = new List<Thing>();
            while (usePoint > 0)
            {
                var useDef = statueThingDefs[UnityEngine.Random.Range(0, statueThingDefs.Count)];
                Pawn mech = PawnGenerator.GeneratePawn(useDef, FactionHeavenForged);
                mechThings.Add(mech);
                usePoint -= mech.kindDef.combatPower;
                lord.AddPawn(mech);
            }

            ActiveTransporterInfo info = new ActiveTransporterInfo();
            info.innerContainer.TryAdd(coreThing);
            CelestialUtility.MakeDropPodAt(intVec, map, info, SZ_DragonTaihao_DefOf.SZ_DragonFlyA, SZ_DragonTaihao_DefOf.DropPodIncomingDragonFlyA, FactionHeavenForged, true);
            DropPodUtility.DropThingsNear(intVec, map, mechThings, 110, false, false, true, true, true, FactionHeavenForged);

            SendStandardLetter(parms, mechThings);
            return true;
        }
    }
}
