using System.Collections.Generic;
using Verse;
using RimWorld;

namespace SZ.Mech
{
	public class PlaceWorker_Beacon : PlaceWorker
	{
		public override AcceptanceReport AllowsPlacing(BuildableDef def, IntVec3 center, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
		{
			List<Building> buildings = map.listerBuildings.allBuildingsColonist;
			if (buildings.Any(b => b.def == def) || buildings.Any(b => b.def.entityDefToBuild == def))
			{
				return "SZ.MustNotBePlacedCloseToAnother".Translate(def.label);
			}
			return true;
		}
	}

}