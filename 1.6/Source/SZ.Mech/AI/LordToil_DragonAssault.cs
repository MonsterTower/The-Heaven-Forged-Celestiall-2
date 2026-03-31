using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.AI.Group;
using RimWorld;

namespace SZ.Mech
{
    public class LordToil_DragonAssault : LordToil
    {
        private const int UpdateIntervalTicks = 300;

        private const float PreferMeleeChance = 0.5f;

        private const float UseSoloAttackOnTargetChance = 0.2f;

        public const float MaxRangeForShooters = 12f;

        private static readonly SimpleCurve BreachRadiusFromNumRaiders = new SimpleCurve
        {
            new CurvePoint(0f, 1f),
            new CurvePoint(120f, 2f)
        };

        private static readonly SimpleCurve WalkMarginFromNumRaiders = new SimpleCurve
        {
            new CurvePoint(0f, 2f),
            new CurvePoint(60f, 4f)
        };

        private List<Pawn> pawnsRangedDestructive = new List<Pawn>();

        private List<Pawn> pawnsLost = new List<Pawn>();

        public LordToilData_AssaultColonyBreaching Data
        {
            get
            {
                if (data == null)
                {
                    data = new LordToilData_AssaultColonyBreaching(lord);
                }

                return (LordToilData_AssaultColonyBreaching)data;
            }
        }

        public override bool ForceHighStoryDanger => true;

        public override bool AllowSatisfyLongNeeds => false;

        public override void Init()
        {
            base.Init();
            LessonAutoActivator.TeachOpportunity(ConceptDefOf.Drafting, OpportunityType.Critical);
        }

        public override void Notify_ReachedDutyLocation(Pawn pawn)
        {
            Data.Reset();
            UpdateAllDuties();
        }

        public override void Notify_BuildingSpawnedOnMap(Building b)
        {
            Data.breachingGrid.Notify_BuildingStateChanged(b);
        }

        public override void Notify_BuildingDespawnedOnMap(Building b)
        {
            Data.breachingGrid.Notify_BuildingStateChanged(b);
        }

        public override void LordToilTick()
        {
            if (lord.ticksInToil % 300 == 0)
            {
                UpdateAllDuties();
            }
        }

        public override void UpdateAllDuties()
        {
            if (!lord.ownedPawns.Any())
            {
                return;
            }

            if (!Data.breachDest.IsValid)
            {
                Data.Reset();
                Data.preferMelee = false;
                Data.breachStart = lord.ownedPawns[0].PositionHeld;
                Data.breachDest = GenAI.RandomRaidDest(Data.breachStart, base.Map);
                int breachRadius = Mathf.RoundToInt(BreachRadiusFromNumRaiders.Evaluate(lord.ownedPawns.Count));
                int walkMargin = Mathf.RoundToInt(WalkMarginFromNumRaiders.Evaluate(lord.ownedPawns.Count));
                Data.breachingGrid.CreateBreachPath(Data.breachStart, Data.breachDest, breachRadius, walkMargin, useAvoidGrid);
            }

            pawnsRangedDestructive.Clear();
            Data.maxRange = 300f;
            for (int i = 0; i < lord.ownedPawns.Count; i++)
            {
                Pawn pawn = lord.ownedPawns[i];
                if (!pawn.CanReach(Data.breachStart, PathEndMode.OnCell, Danger.Deadly))
                {
                    pawnsLost.Add(pawn);
                    continue;
                }
                Verse.Verb verb = BreachingUtility.FindVerbToUseForBreaching(pawn);

                pawnsRangedDestructive.Add(pawn);
                Data.maxRange = Math.Min(Data.maxRange, verb.verbProps.range);
            }

            bool flag = pawnsRangedDestructive.Any();
            if (flag)
            {
                BalanceAndSetDuties(Data.breachDest, pawnsRangedDestructive);
                SetBackupDuty(pawnsLost);
                return;
            }
            SetBackupDuty(pawnsLost);
        }

        private static void BalanceAndSetDuties(IntVec3 breachDest, List<Pawn> breachers)
        {
            if (breachers.Count > 1)
            {
                Pawn item = breachers.First();
                breachers.Remove(item);
            }

            SetBreachDuty(breachers, breachDest);
        }

        private static void SetBackupDuty(List<Pawn> pawns)
        {
            for (int i = 0; i < pawns.Count; i++)
            {
                pawns[i].mindState.duty = new PawnDuty(DutyDefOf.AssaultColony);
            }
        }

        private static void SetBreachDuty(List<Pawn> breachers, IntVec3 breachDest)
        {
            for (int i = 0; i < breachers.Count; i++)
            {
                breachers[i].mindState.duty = new PawnDuty(SZDefOf.SZ_DragonBreaching, breachDest);
            }
        }

        public void UpdateCurrentBreachTarget()
        {
            if (Data.currentTarget != null && Data.currentTarget.Destroyed)
            {
                Data.currentTarget = null;
            }

            if (Data.soloAttacker != null && BreachingUtility.FindVerbToUseForBreaching(Data.soloAttacker) == null)
            {
                Data.currentTarget = null;
            }

            if (Data.currentTarget != null)
            {
                return;
            }

            Data.currentTarget = Data.breachingGrid.FindBuildingToBreach();
            Data.soloAttacker = null;
        }
    }
}