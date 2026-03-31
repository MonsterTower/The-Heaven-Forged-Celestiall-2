using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI.Group;

namespace SZ.Mech
{
	public class IncidentWorker_PatrolTroop : IncidentWorker
	{
		protected override bool CanFireNowSub(IncidentParms parms)
		{
			if (!base.CanFireNowSub(parms))
			{
				return false;
			}
			if (!PawnsArrivalModeDefOf.EdgeWalkIn.Worker.TryResolveRaidSpawnCenter(parms))
			{
				return false;
			}
			if (Find.FactionManager.FirstFactionOfDef(SZDefOf.SZ_HeavenForgedCelestiall) != null)
			{
				return true;
			}
			return false;
		}

		protected override bool TryExecuteWorker(IncidentParms parms)
		{
			Map map = (Map)parms.target;
			Faction faction = Find.FactionManager.FirstFactionOfDef(SZDefOf.SZ_HeavenForgedCelestiall);
			parms.faction = faction;
			parms.raidArrivalMode = PawnsArrivalModeDefOf.EdgeWalkIn;
			PawnGroupMakerParms defaultPawnGroupMakerParms = IncidentParmsUtility.GetDefaultPawnGroupMakerParms(SZDefOf.SZ_BaseSoldiers, parms);
			float num = faction.def.MinPointsToGeneratePawnGroup(SZDefOf.SZ_BaseSoldiers);
			if (parms.points < num)
			{
				parms.points = (defaultPawnGroupMakerParms.points = num * 2f);
			}
			List<Pawn> list = PawnGroupMakerUtility.GeneratePawns(defaultPawnGroupMakerParms).ToList();
			if (!parms.raidArrivalMode.Worker.TryResolveRaidSpawnCenter(parms))
			{
				return false;
			}
			parms.raidArrivalMode.Worker.Arrive(list, parms);
			LordMaker.MakeNewLord(faction, new LordJob_AssaultColony(), map, list);
			SendStandardLetter(def.letterLabel, def.letterText, def.letterDef, parms, list);
			return true;
		}
	}
}
