using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace SZ.Mech
{
    public class CompAlwaysBreachAI : ThingComp
    {
        public override void PostSpawnSetup(bool respawningAfterLoad)
        {
            if (!respawningAfterLoad)
            {
				Pawn pawn = parent as Pawn;
				if (pawn.IsCelestial(out bool imitation) && imitation)
				{
					return;
				}
				if (pawn.IsHashIntervalTick(60) && pawn != null && !pawn.DeadOrDowned)
				{
					if (pawn.TryGetLord(out Lord lord) && lord != FindLordToJoin(pawn, typeof(LordJob_AssaultColony)))
					{
						lord.RemovePawn(pawn);
						lord = CreateNewLord(pawn);
						lord.AddPawn(pawn);
					}
				}
			}
        }

        public override void CompTick()
        {
            Pawn pawn = parent as Pawn;
			if (pawn.IsCelestial(out bool imitation) && imitation)
            {
				return;
            }
            if (pawn.IsHashIntervalTick(60) && pawn != null && !pawn.DeadOrDowned)
            {
				if (pawn.TryGetLord(out Lord lord) && lord != FindLordToJoin(pawn, typeof(LordJob_AssaultColony)))
                {
					lord.RemovePawn(pawn);
					lord = CreateNewLord(pawn);
					lord.AddPawn(pawn);
				}
			}
        }

		public Lord FindLordToJoin(Pawn pawn, Type lordJobType)
		{
			if (pawn.Spawned && pawn.Map != null)
			{
				Predicate<Pawn> hasJob = delegate (Pawn x)
				{
					Lord lord2 = x.GetLord();
					return lord2 != null && lord2.LordJob.GetType() == lordJobType;
				};
				List<Pawn> list = pawn.Map.mapPawns.AllPawnsSpawned.ToList();
				Pawn foundPawn = list.Find(hasJob);
				if (foundPawn != null)
				{
					return foundPawn.GetLord();
				}
			}
			return null;
		}

		public static Lord CreateNewLord(Pawn byPawn)
		{
			IntVec3 result;
			if (byPawn.Position.Standable(byPawn.Map))
			{
				result = byPawn.Position;
			}
			else if (!CellFinder.TryFindRandomCellNear(byPawn.Position, byPawn.Map, 5, (IntVec3 c) => c.Standable(byPawn.Map) && byPawn.Map.reachability.CanReach(c, byPawn, PathEndMode.Touch, TraverseParms.For(TraverseMode.PassDoors)), out result))
			{
				Log.Error("Found no place for pawns to defend " + byPawn);
				result = IntVec3.Invalid;
			}
			return LordMaker.MakeNewLord(byPawn.Faction, new LordJob_AssaultColony(byPawn.Faction, true, true, false, false, true, true, false), byPawn.Map);
		}

		public override IEnumerable<Gizmo> CompGetGizmosExtra()
		{
			foreach (Gizmo gizmo in base.CompGetGizmosExtra())
			{
				yield return gizmo;
			}
			if (DebugSettings.ShowDevGizmos)
			{
				Command_Action command_Action = new Command_Action();
				command_Action.defaultLabel = "DEV: Show Lord";
				command_Action.action = delegate
				{
					Pawn dragon = (Pawn)parent;
					if (dragon.TryGetLord(out Lord lord))
					{
						Log.Warning(lord.LordJob.GetType().ToString());
					}
				};
				yield return command_Action;
			}
			yield break;
		}
	}
}
