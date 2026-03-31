using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace SZ.Mech
{
    public class CompProperties_SZPawnSpawn : CompProperties
    {
        public List<PawnKindDef> spawnablePawnKinds;

        public SoundDef spawnSound;

        public EffecterDef spawnEffecter;

        public Type lordJob;

        public bool shouldJoinParentLord;

        public string activatedMessageKey;

        public FloatRange points;

        public IntRange pawnSpawnRadius = new IntRange(2, 2);

        public bool aggressive = true;

        public bool dropInPods;

        public float defendRadius = 21f;

        public MentalStateDef mentalState;

        public bool destroyAfterSpawn;

        public ThingDef spawnAfterDestory;

        public CompProperties_SZPawnSpawn()
        {
            compClass = typeof(CompSZPawnSpawn);
        }
    }

	public class CompSZPawnSpawn : ThingComp
	{
		public float points;

		public List<Pawn> spawnedPawns = new List<Pawn>();

		private CompProperties_SZPawnSpawn Props => (CompProperties_SZPawnSpawn)props;

		public bool CanSpawn => points > 0f;

		public override void Initialize(CompProperties props)
		{
			base.Initialize(props);
			points = Props.points.RandomInRange;
		}

		public override void CompTick()
		{
			for (int num = spawnedPawns.Count - 1; num >= 0; num--)
			{
				if (!spawnedPawns[num].Spawned)
				{
					spawnedPawns.RemoveAt(num);
				}
			}
			if (points != 0f)
			{
				bool flag = parent.GetComp<CompCanBeDormant>()?.Awake ?? true;
				if (points > 0f && flag && parent.Spawned)
				{
					Spawn();
				}
			}
		}

		private IntVec3 GetSpawnPosition()
		{
			if (!Props.dropInPods)
			{
				return parent.Position;
			}
			Predicate<IntVec3> validator = delegate (Verse.IntVec3 c)
			{
				if (!DropCellFinder.IsGoodDropSpot(c, parent.MapHeld, allowFogged: false, canRoofPunch: true))
				{
					return false;
				}
				float num = IntVec3Utility.DistanceTo(c, parent.Position);
				return num >= (float)Props.pawnSpawnRadius.min && num <= (float)Props.pawnSpawnRadius.max;
			};
			if (CellFinder.TryFindRandomCellNear(parent.Position, parent.MapHeld, Props.pawnSpawnRadius.max, validator, out var result))
			{
				return result;
			}
			return IntVec3.Invalid;
		}

		private List<Verse.Thing> GeneratePawns()
		{
			List<Verse.Thing> list = new List<Verse.Thing>();
			float pointsLeft;
			Verse.PawnKindDef result;
			for (pointsLeft = points; pointsLeft > 0f && Verse.GenCollection.TryRandomElement(System.Linq.Enumerable.Where(Props.spawnablePawnKinds, (Verse.PawnKindDef p) => p.combatPower <= pointsLeft), out result); pointsLeft -= result.combatPower)
			{
				int index = result.lifeStages.Count - 1;
				list.Add(Verse.PawnGenerator.GeneratePawn(new Verse.PawnGenerationRequest(result, parent.Faction, RimWorld.PawnGenerationContext.NonPlayer, -1, forceGenerateNewPawn: false, allowDead: false, allowDowned: false, canGeneratePawnRelations: true, mustBeCapableOfViolence: false, 1f, forceAddFreeWarmLayerIfNeeded: false, allowGay: true, allowPregnant: false, allowFood: true, allowAddictions: true, inhabitant: false, certainlyBeenInCryptosleep: false, forceRedressWorldPawnIfFormerColonist: false, worldPawnFactionDoesntMatter: false, 0f, 0f, null, 1f, null, null, null, null, null, result.race.race.lifeStageAges[index].minAge)));
			}
			points = 0f;
			return list;
		}

		private void Spawn()
		{
			Verse.AI.Group.Lord lord = RimWorld.CompSpawnerPawn.FindLordToJoin(parent, Props.lordJob, Props.shouldJoinParentLord, (Verse.Thing spawner) => Verse.ThingCompUtility.TryGetComp<RimWorld.CompPawnSpawnOnWakeup>(spawner)?.spawnedPawns);
			if (lord == null)
			{
				lord = RimWorld.CompSpawnerPawn.CreateNewLord(parent, Props.aggressive, Props.defendRadius, Props.lordJob);
			}
			Verse.IntVec3 spawnPosition = GetSpawnPosition();
			if (!spawnPosition.IsValid)
			{
				return;
			}
			System.Collections.Generic.List<Verse.Thing> list = GeneratePawns();
			if (Props.dropInPods)
			{
				RimWorld.DropPodUtility.DropThingsNear(spawnPosition, parent.MapHeld, list, 110, canInstaDropDuringInit: false, leaveSlag: false, canRoofPunch: true, forbid: true, allowFogged: true, parent.Faction);
			}
			List<Verse.IntVec3> occupiedCells = new List<Verse.IntVec3>();
			foreach (Verse.Thing item in list)
			{
				if (!Props.dropInPods)
				{
					Verse.IntVec3 intVec = Verse.CellFinder.RandomClosewalkCellNear(spawnPosition, parent.Map, Props.pawnSpawnRadius.RandomInRange, (Verse.IntVec3 c) => !occupiedCells.Contains(c));
					if (!intVec.IsValid)
					{
						intVec = Verse.CellFinder.RandomClosewalkCellNear(spawnPosition, parent.Map, Props.pawnSpawnRadius.RandomInRange);
					}
					Verse.GenSpawn.Spawn(item, intVec, parent.Map);
					occupiedCells.Add(intVec);
				}
				lord.AddPawn((Verse.Pawn)item);
				spawnedPawns.Add((Verse.Pawn)item);
				Verse.ThingCompUtility.TryGetComp<RimWorld.CompCanBeDormant>(item)?.WakeUp();
				if (Props.mentalState != null)
				{
					((Verse.Pawn)item).mindState.mentalStateHandler.TryStartMentalState(RimWorld.MentalStateDefOf.CocoonDisturbed);
				}
			}
			if (Props.spawnEffecter != null)
			{
				Verse.Effecter effecter = new Verse.Effecter(Props.spawnEffecter);
				effecter.Trigger(parent, Verse.TargetInfo.Invalid);
				effecter.Cleanup();
			}
			if (Props.spawnSound != null)
			{
				Verse.Sound.SoundStarter.PlayOneShot(Props.spawnSound, parent);
			}
			if (Props.activatedMessageKey != null)
			{
				Verse.Messages.Message(Verse.Translator.Translate(Props.activatedMessageKey), spawnedPawns, RimWorld.MessageTypeDefOf.ThreatBig);
			}
			if (Props.destroyAfterSpawn && !parent.Destroyed)
			{
				IntVec3 pos = this.parent.Position;
				Map map = this.parent.Map;
				Building b = ThingMaker.MakeThing(this.Props.spawnAfterDestory) as Building;
				b.SetFaction(this.parent.Faction);
				parent.Destroy();
				GenSpawn.Spawn(b, pos, map);
			}
		}

		public override IEnumerable<Verse.Gizmo> CompGetGizmosExtra()
		{
			if (Verse.Prefs.DevMode && Verse.DebugSettings.godMode)
			{
				Verse.Command_Action command_Action = new Verse.Command_Action();
				command_Action.defaultLabel = "DEV: Spawn";
				command_Action.action = Spawn;
				yield return command_Action;
			}
		}

		public override void PostExposeData()
		{
			base.PostExposeData();
			Verse.Scribe_Values.Look(ref points, "points", 0f);
			Verse.Scribe_Collections.Look(ref spawnedPawns, "spawnedPawns", Verse.LookMode.Reference);
			if (Verse.Scribe.mode == Verse.LoadSaveMode.PostLoadInit)
			{
				spawnedPawns.RemoveAll((Verse.Pawn x) => x == null);
			}
		}
	}
}
