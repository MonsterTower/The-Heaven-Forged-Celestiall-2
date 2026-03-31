using System;
using HarmonyLib;
using Verse;
using RimWorld;
using UnityEngine;

namespace HitAct
{
	[HarmonyPatch(typeof(Building_WorkTable_HeatPush), "UsedThisTick")]
	public static class DrawFurnace_Patch
	{
		public static void Postfix(Building_WorkTable_HeatPush __instance)
		{
			CompWorkingDraw comp = __instance.TryGetComp<CompWorkingDraw>();
			if (comp != null)
			{
				comp.canDraw = 2;
			}
		}
	}

	[HarmonyPatch(typeof(ThingWithComps), "DrawAt")]
	public static class DrawFurnaceDraw_Patch
	{
		public static void Postfix(ThingWithComps __instance)
		{
			CompWorkingDraw comp = __instance.TryGetComp<CompWorkingDraw>();
			if (comp != null)
			{
				comp.PostDraw();
			}
		}
	}
}
