using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Verse;
using Verse.AI.Group;
using Verse.Noise;

namespace SZ.Mech
{
    public class IncidentWorker_StatueLanding : IncidentWorker
    {
		protected override bool CanFireNowSub(IncidentParms parms)
		{
			return SZDefOf.SZ_HeavenForgedCelestiall != null;
		}

		protected override bool TryExecuteWorker(IncidentParms parms)
		{
			Map map = (Map)parms.target;
			float num = Mathf.Max(parms.points, 600f);
			if (num > 50000f)
			{
				num = 50000f;
			}
			int createRandomSize = (int)(num / 5000f);
			Faction faction = Find.FactionManager.FirstFactionOfDef(SZDefOf.SZ_HeavenForgedCelestiall);
			Lord lord = LordMaker.MakeNewLord(faction, new LordJob_AssaultColony(), map);
			ThingDef shipPartDef = def.mechClusterBuilding;
			Building building = null;
			IntVec3 intVec;
			if (shipPartDef != null)
			{
				intVec = FindDropPodLocation(map, (IntVec3 spot) => CanPlaceAt(spot));
				if (intVec == IntVec3.Invalid)
				{
					return false;
				}
				building = (Building)ThingMaker.MakeThing(shipPartDef);
				SubMechCluster comp = building.GetComp<SubMechCluster>();
				if (comp != null)
				{
					comp.IncidentParms = parms;
				}
				building.SetFaction(faction);
				lord.AddBuilding(building);
			}
			else
			{
				intVec = RCellFinder.FindSiegePositionFrom(DropCellFinder.FindRaidDropCenterDistant(map, allowRoofed: true), map, allowRoofed: true);
			}
			List<ThingDef> list = new List<ThingDef>();
			list.Add(SZDefOf.SZ_StatueSoldierA);
			list.Add(SZDefOf.SZ_StatueSoldierB);
			list.Add(SZDefOf.SZ_StatueOfficerA);
			list.Add(SZDefOf.SZ_StatueOfficerB);
			list.Add(SZDefOf.SZ_StatueSoldierA_S);
			list.Add(SZDefOf.SZ_StatueSoldierB_S);
			list.Add(SZDefOf.SZ_StatueOfficerA_S);
			list.Add(SZDefOf.SZ_StatueOfficerB_S);
			float num2 = num;
			List<Building> list2 = new List<Building>();
			while (num2 > 0f)
			{
				ThingDef thingDef = list[UnityEngine.Random.Range(0, list.Count)];
				Building building2 = (Building)ThingMaker.MakeThing(thingDef);
				building2.SetFaction(faction);
				list2.Add(building2);
				CompSZPawnSpawn compPawnSpawnOnWakeup = building2.TryGetComp<CompSZPawnSpawn>();
				num2 -= compPawnSpawnOnWakeup.points;
				CompCanBeDormant compCanBeDormant = building2.TryGetComp<CompCanBeDormant>();
				compCanBeDormant.ToSleep();
				lord.AddBuilding(building2);
			}
			MechClusterProps modExtension = def.GetModExtension<MechClusterProps>();
			List<Thing> list3 = new List<Thing>();
			if (modExtension != null)
			{
				foreach (Thing item in GenerateBuildings(modExtension.additionalBuildings, num))
				{
					item.SetFaction(faction);
					list3.Add(item);
				}
			}
			//如果是破军战则补上玄龟雕像
			if (def.defName == "BossIncidentWorker_SZ")
			{
				Building building3 = (Building)ThingMaker.MakeThing(SZDefOf.SZ_Flashstorm);
				building3.SetFaction(faction);
				CompSZPawnSpawn compPawnSpawnOnWakeup2 = building3.TryGetComp<CompSZPawnSpawn>();
				CompCanBeDormant compCanBeDormant2 = building3.TryGetComp<CompCanBeDormant>();
				compCanBeDormant2.ToSleep();
				GenSpawn.Spawn(SkyfallerMaker.MakeSkyfaller(ThingDefOf.MeteoriteIncoming, building3), intVec + new IntVec3(10, 0, 0), map);
				for (int i = 0; i < 2; i++)
                {
					ThingDef thingDef = SZDefOf.SZ_StatueTurtle;
					Building building2 = (Building)ThingMaker.MakeThing(thingDef);
					building2.SetFaction(faction);
					list2.Add(building2);
					CompSZPawnSpawn compPawnSpawnOnWakeup = building2.TryGetComp<CompSZPawnSpawn>();
					num2 -= compPawnSpawnOnWakeup.points;
					CompCanBeDormant compCanBeDormant = building2.TryGetComp<CompCanBeDormant>();
					compCanBeDormant.ToSleep();
					lord.AddBuilding(building2);
				}
			}
			CelestialUtility.DropThingsNearPro(intVec, createRandomSize, map, list2, 110, false, false, true, true, true, faction);
			CelestialUtility.DropThingsNearPro(intVec, 2, map, list3, 110, false, false, true, true, true, faction);
			//DropPodUtility.DropThingsNear(intVec, map, list3);
			if (building != null)
			{
				GenSpawn.Spawn(SkyfallerMaker.MakeSkyfaller(ThingDefOf.MeteoriteIncoming, building), intVec, map);
				SendStandardLetter(parms, building);
			}
			else
			{
				SendStandardLetter(parms, list2[0]);
			}
			return true;
			bool CanPlaceAt(IntVec3 loc)
			{
				CellRect cellRect = GenAdj.OccupiedRect(loc, Rot4.North, shipPartDef.Size);
				if (loc.Fogged(map) || !cellRect.InBounds(map))
				{
					return false;
				}
				if (!DropCellFinder.SkyfallerCanLandAt(loc, map, shipPartDef.Size))
				{
					return false;
				}
				foreach (IntVec3 item2 in cellRect)
				{
					RoofDef roof = item2.GetRoof(map);
					if (roof != null && roof.isNatural)
					{
						return false;
					}
				}
				return GenConstruct.CanBuildOnTerrain(shipPartDef, loc, map, Rot4.North);
			}
		}

		private static IEnumerable<Thing> GenerateBuildings(List<ThingDef> buildings, float point)
		{
			int count = (int)point / 2000 + 1;
			int length = buildings.Count;
			for (int i = 0; i < count; i++)
			{
				ThingDef def = buildings[Rand.Range(0, length - 1)];
				yield return ThingMaker.MakeThing(def);
			}
		}

		private static IntVec3 FindDropPodLocation(Map map, Predicate<IntVec3> validator)
		{
			for (int i = 0; i < 200; i++)
			{
				IntVec3 intVec = RCellFinder.FindSiegePositionFrom(DropCellFinder.FindRaidDropCenterDistant(map, allowRoofed: true), map, allowRoofed: true);
				if (validator(intVec))
				{
					return intVec;
				}
			}
			return IntVec3.Invalid;
		}
	}
}
