using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace SZ.Mech
{

    public class Verb_SZPoJun : Verb_MeleeAttack
    {
        protected override DamageWorker.DamageResult ApplyMeleeDamageToTarget(LocalTargetInfo target)
        {
            DamageWorker.DamageResult result = new DamageWorker.DamageResult();
            return result;
        }
        protected override bool TryCastShot()
        {
            BattlefieldDestroyer casterPawn = (BattlefieldDestroyer)CasterPawn;
            if (!casterPawn.Spawned)
            {
                return false;
            }

            if (casterPawn.stances.FullBodyBusy)
            {
                return false;
            }

            Thing thing = currentTarget.Thing;
            if (!CanHitTarget(thing))
            {
                Log.Warning(string.Concat(casterPawn, " meleed ", thing, " from out of melee position."));
            }

            casterPawn.rotationTracker.Face(thing.DrawPos);

            Pawn pawn = thing as Pawn;
            if (pawn != null && !pawn.Dead && (casterPawn.MentalStateDef != MentalStateDefOf.SocialFighting || pawn.MentalStateDef != MentalStateDefOf.SocialFighting) && (casterPawn.story == null || !casterPawn.story.traits.DisableHostilityFrom(pawn)))
            {
                pawn.mindState.meleeThreat = casterPawn;
                pawn.mindState.lastMeleeThreatHarmTick = Find.TickManager.TicksGame;
            }

            casterPawn.restCount = 3;
            casterPawn.target = thing;

            /*if (casterPawn.Spawned)
            {
                casterPawn.Drawer.Notify_MeleeAttackOn(thing);
            }

            if (pawn != null && !pawn.Dead && pawn.Spawned)
            {
                pawn.stances.stagger.StaggerFor(95);
            }

            if (casterPawn.Spawned)
            {
                casterPawn.rotationTracker.FaceCell(thing.Position);
            }

            if (casterPawn.caller != null)
            {
                casterPawn.caller.Notify_DidMeleeAttack();
            }*/

            return true;
        }
    }
}
