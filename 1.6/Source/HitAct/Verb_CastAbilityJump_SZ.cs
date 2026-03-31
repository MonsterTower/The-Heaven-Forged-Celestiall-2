using UnityEngine;
using Verse;
using RimWorld;
using SZ.Mech;
using Verse.Sound;
using RimWorld.Utility;

namespace HitAct
{
    public class Verb_CastAbilityJump_SZ : Verb_CastAbility
    {
        private float cachedEffectiveRange = -1f;

        public override bool MultiSelect => true;

        public override float EffectiveRange
        {
            get
            {
                if (cachedEffectiveRange < 0f)
                {
                    if (base.EquipmentSource != null)
                    {
                        cachedEffectiveRange = base.EquipmentSource.GetStatValue(StatDefOf.JumpRange);
                    }
                    else
                    {
                        cachedEffectiveRange = verbProps.range;
                    }
                }

                return cachedEffectiveRange;
            }
        }

        protected override bool TryCastShot()
        {
            if (base.TryCastShot())
            {
                return Verb_CastAbilityJump_SZ.DoJump(CasterPawn, currentTarget, base.ReloadableCompSource, verbProps);
            }

            return false;
        }

        public override void OnGUI(LocalTargetInfo target)
        {
            if (CanHitTarget(target) && JumpUtility.ValidJumpTarget(caster.Map, target.Cell))
            {
                base.OnGUI(target);
            }
            else
            {
                GenUI.DrawMouseAttachment(TexCommand.CannotShoot);
            }
        }

        public override void OrderForceTarget(LocalTargetInfo target)
        {
            JumpUtility.OrderJump(CasterPawn, target, this, EffectiveRange);
        }

        public override bool ValidateTarget(LocalTargetInfo target, bool showMessages = true)
        {
            if (caster == null)
            {
                return false;
            }

            if (!CanHitTarget(target) || !JumpUtility.ValidJumpTarget(caster.Map, target.Cell))
            {
                return false;
            }

            if (!ReloadableUtility.CanUseConsideringQueuedJobs(CasterPawn, base.EquipmentSource))
            {
                return false;
            }

            return true;
        }

        public override bool CanHitTargetFrom(IntVec3 root, LocalTargetInfo targ)
        {
            return JumpUtility.CanHitTargetFrom(CasterPawn, root, targ, EffectiveRange);
        }

        public override void DrawHighlight(LocalTargetInfo target)
        {
            if (target.IsValid && JumpUtility.ValidJumpTarget(caster.Map, target.Cell))
            {
                GenDraw.DrawTargetHighlightWithLayer(target.CenterVector3, AltitudeLayer.MetaOverlays);
            }

            GenDraw.DrawRadiusRing(caster.Position, EffectiveRange, Color.white, (IntVec3 c) => GenSight.LineOfSight(caster.Position, c, caster.Map) && JumpUtility.ValidJumpTarget(caster.Map, c));
        }

        private static bool DoJump(Pawn pawn, LocalTargetInfo currentTarget, CompApparelReloadable comp, VerbProperties verbProps)
        {
            if (!ModLister.CheckRoyaltyOrBiotech("Jumping"))
            {
                return false;
            }

            if (comp != null && !comp.CanBeUsed(out string reason))
            {
                return false;
            }

            comp?.UsedOnce();
            IntVec3 position = pawn.Position;
            IntVec3 cell = currentTarget.Cell;
            Map map = pawn.Map;
            bool flag = Find.Selector.IsSelected(pawn);
            ThingDef thing = null;
            if (pawn.Faction == null || pawn.Faction.HostileTo(Faction.OfPlayer))
            {
                thing = SZDefOf.PawnJumperMech;
            }
            else
            {
                thing = HitActDefOf.PawnJumperMechImitation;
            }
            PawnFlyer pawnFlyer = PawnFlyer.MakeFlyer(thing, pawn, cell, verbProps.flightEffecterDef, verbProps.soundLanding, verbProps.flyWithCarriedThing);
            if (pawnFlyer != null)
            {
                HitActDefOf.Longjump_Jump.PlayOneShot(new TargetInfo(position, map, false));
                FleckMaker.Static(position, map, FleckDefOf.TornadoDustPuff, 5.9f);
                FleckMaker.ThrowDustPuff(position.ToVector3Shifted() + Gen.RandomHorizontalVector(0.5f), map, 2f);
                GenSpawn.Spawn(pawnFlyer, cell, map);
                if (flag)
                {
                    Find.Selector.Select(pawn, playSound: false, forceDesignatorDeselect: false);
                }

                return true;
            }

            return false;
        }
    }
}