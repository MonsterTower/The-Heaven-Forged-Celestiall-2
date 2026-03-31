using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;
namespace SZ.Mech
{
    public class HediffCompProperties_AutoRecovery : HediffCompProperties
    {
        public int tickMultiflier = 1800;
        public float healPoint = 1;
        public float bossMultiplier = 5;

        public HediffCompProperties_AutoRecovery()
        {
            this.compClass = typeof(HediffComp_AutoRecovery);
        }
    }


    public class HediffComp_AutoRecovery : HediffComp//大武器JecsTools前置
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
            if (!parent.pawn.Spawned || parent.pawn.DeadOrDowned)
            {
                return;
            }
            ticksToHeal--;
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
        }

        private void ResetTicksToHeal(int tickMultiplier = 1)
        {
            ticksToHeal = Props.tickMultiflier * tickMultiplier;
        }
    }
}
