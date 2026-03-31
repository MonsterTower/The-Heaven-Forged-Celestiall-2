using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace SZ.Mech
{
    public class CompProperties_UseEffectIncident : CompProperties_UseEffect
    {
        public CompProperties_UseEffectIncident()
        {
            compClass = typeof(CompUseEffect_Incident);
        }

    }
    public class CompUseEffect_Incident : CompUseEffect
    {
        public CompProperties_UseEffectIncident Props => (CompProperties_UseEffectIncident)props;

        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);

            Find.WindowStack.Add(new Dialog_ThreeOptions(
                "Choose an action:",
                "Action 1",
                () => PoJun(usedBy),
                "Action 2",
                () => TaiHao(usedBy),
                "Action 3",
                () => TaiHao(usedBy)
            ));
        }

        private void PreAction()
        {
            SZDefOf.MechbandDishUsed.Spawn().Trigger(parent, parent);
        }

        private void PoJun(Pawn usedBy)
        {
            PreAction();

            IncidentParms incidentParms = new IncidentParms();
            incidentParms.target = usedBy.Map;
            incidentParms.points = StorytellerUtility.DefaultThreatPointsNow(incidentParms.target) * 2.5f;
            incidentParms.faction = Find.FactionManager.FirstFactionOfDef(SZDefOf.SZ_HeavenForgedCelestiall);

            SZDefOf.BossIncidentWorker_SZ.Worker.TryExecute(incidentParms);
        }

        private void TaiHao(Pawn usedBy)
        {
            PreAction();

            IncidentParms incidentParms = new IncidentParms();
            incidentParms.target = usedBy.Map;
            incidentParms.points = StorytellerUtility.DefaultThreatPointsNow(incidentParms.target) * 2.5f;
            incidentParms.faction = Find.FactionManager.FirstFactionOfDef(SZDefOf.SZ_HeavenForgedCelestiall);

            SZDefOf.BossIncidentWorker_Taihao.Worker.TryExecute(incidentParms);
        }
    }

}
