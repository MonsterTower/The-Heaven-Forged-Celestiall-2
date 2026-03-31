using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;
namespace SZ.Mech
{
    public class HediffCompProperties_Qing : HediffCompProperties
    {
        public int tickMultiflier = 1800;
        public float healPoint = 1;
        public float bossMultiplier = 5;

        public HediffCompProperties_Qing()
        {
            this.compClass = typeof(HediffComp_Qing);
        }
    }


    public class HediffComp_Qing : HediffComp//大武器JecsTools前置
    {
        private int ticksToHeal;

        public override string CompTipStringExtra => "TB.AutoRecovery".Translate(Props.tickMultiflier / 60, Props.healPoint * Props.bossMultiplier);
        public HediffCompProperties_AutoRecovery Props
        {
            get
            {
                return (HediffCompProperties_AutoRecovery)props;
            }
        }

        public override void CompPostMake()
        {
            base.CompPostMake();
            ResetTicksToHeal();
        }
        public override void CompPostTick(ref float severityAdjustment)
        {
            if (!parent.pawn.Spawned || parent.pawn.Dead)
            {
                return;
            }
            ticksToHeal--;
            if (ticksToHeal <= 0)
            {
                TryHealRandomPermanentWound();
                TryHealRandomHediffTendable();
                if (ticksToHeal <= 0)
                {
                    List<Hediff> hediffs = Pawn.health.hediffSet.hediffs;
                    if (hediffs.Any(h => h is Hediff_MissingPart))
                    {
                        Hediff hediff = hediffs.Find(h => h is Hediff_MissingPart);
                        BodyPartRecord part = hediff.Part;
                        Pawn.health.RemoveHediff(hediff);
                        Hediff_Injury injury = (Hediff_Injury)HediffMaker.MakeHediff(HediffDefOf.Cut, Pawn, part);
                        injury.Severity = part.def.GetMaxHealth(Pawn) - 1;
                        Pawn.health.AddHediff(injury);
                        ResetTicksToHeal(5);
                        return;
                    }
                    if (hediffs.Any(h => h is Hediff_Injury))
                    {
                        float num = Props.healPoint;
                        if (parent.pawn.kindDef.isBoss)
                        {
                            num *= Props.bossMultiplier;
                        }
                        hediffs.Find(h => h is Hediff_Injury).Heal(num);
                    }
                    ResetTicksToHeal();
                }
                ResetTicksToHeal();
            }
        }

        private void ResetTicksToHeal(int tickMultiplier = 1)
        {
            ticksToHeal = Props.tickMultiflier * tickMultiplier;
        }
        /// <summary>
        /// 尝试治疗随机永久性伤口
        /// </summary>
        private void TryHealRandomPermanentWound()
        {
            IEnumerable<Hediff> hediffs = Pawn.health.hediffSet.hediffs;
            bool recold = false;
            foreach (Hediff hediff in hediffs)
            {
                if (hediff.def.isBad && hediff.IsPermanent())
                {
                    recold = true;
                    hediff.Severity -= Props.healPoint;
                }
            }
            if (!recold)
            {
                var t = Pawn.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.BloodLoss);
                if (t != null)
                {
                    t.Severity -= Props.healPoint * 0.01f;
                }
            }
        }
        /// <summary>
        /// 治疗流感
        /// </summary>
        private void TryHealRandomHediffTendable()
        {
            IEnumerable<Hediff> hediffs = Pawn.health.hediffSet.hediffs;
            foreach (Hediff hediff in hediffs)
            {
                if (hediff.def.defName != "Scaria" && hediff.def.isBad && (hediff.IsPermanent() || hediff.def.chronic || hediff.def.tendable || hediff.def.makesSickThought))
                {
                    hediff.Heal(Props.healPoint);
                    if (hediff.Severity <= 0.003)
                    {
                        HealthUtility.Cure(hediff);
                        return;
                    }

                }

            }
        }
    }
}
