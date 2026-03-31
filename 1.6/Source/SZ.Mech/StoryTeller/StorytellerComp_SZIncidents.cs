using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace SZ.Mech
{
	public class StorytellerCompProperties_SZIncidents : StorytellerCompProperties
	{
		public StorytellerCompProperties_SZIncidents()
		{
			compClass = typeof(StorytellerComp_SZIncidents);
		}

		public List<IncidentDef> incidents;
	}

	public class StorytellerComp_SZIncidents : StorytellerComp
	{
		public StorytellerCompProperties_SZIncidents Props
		{
			get
			{
				return (StorytellerCompProperties_SZIncidents)this.props;
			}
		}

		private static readonly SimpleCurve IncidentMTBDaysCurve = new SimpleCurve
	{
		new CurvePoint(0f, 100f),
		new CurvePoint(1f, 75f),
		new CurvePoint(2f, 45f),
		new CurvePoint(2.75f, 30f)
	};

		private float ShipChunkDropMTBDays
		{
			get
			{
				float x = (float)Find.TickManager.TicksGame / 3600000f;
				return IncidentMTBDaysCurve.Evaluate(x);
			}
		}

		public override IEnumerable<FiringIncident> MakeIntervalIncidents(IIncidentTarget target)
		{
			if (Rand.MTBEventOccurs(ShipChunkDropMTBDays, 60000f, 1000f))
			{
				IncidentDef incident = Props.incidents.RandomElement();
				IncidentParms parms = GenerateParms(incident.category, target);
				if (incident.Worker.CanFireNow(parms))
				{
					yield return new FiringIncident(incident, this, parms);
				}
			}
		}
	}

}
