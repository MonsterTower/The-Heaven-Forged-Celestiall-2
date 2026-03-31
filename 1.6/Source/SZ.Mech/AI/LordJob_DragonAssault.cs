using System.Collections.Generic;
using Verse;
using Verse.AI;
using Verse.AI.Group;
using RimWorld;

namespace SZ.Mech
{
	public class LordJob_DragonAssault : LordJob
	{
		public Faction assaulterFaction;

		public override bool GuiltyOnDowned => true;

		public LordJob_DragonAssault()
		{
		}

		public LordJob_DragonAssault(SpawnedPawnParams parms)
		{
			assaulterFaction = parms.spawnerThing.Faction;
		}

		public LordJob_DragonAssault(Faction assaulterFaction)
		{
			this.assaulterFaction = assaulterFaction;
		}

		public override StateGraph CreateGraph()
		{
			StateGraph stateGraph = new StateGraph();
			LordToil lordToil = new LordToil_DragonAssault();
			stateGraph.AddToil(lordToil);
			return stateGraph;
		}
	}
}
