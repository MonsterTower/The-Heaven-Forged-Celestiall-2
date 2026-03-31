using System;
using Verse;
using UnityEngine;

namespace HitAct
{
	public class CompProperties_WorkingDraw : CompProperties
	{
		public CompProperties_WorkingDraw()
		{
			this.compClass = typeof(CompWorkingDraw);
		}

		public GraphicData graphicData;
	}
}
