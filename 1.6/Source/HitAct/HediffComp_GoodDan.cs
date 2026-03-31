using System;
using System.Collections.Generic;
using Verse;
using RimWorld;
using System.Linq;

namespace HitAct
{
	public class HediffComp_GoodDan : HediffComp
	{
		public HediffCompProperties_GoodDan Props
		{
			get
			{
				return (HediffCompProperties_GoodDan)this.props;
			}
		}
	}
}