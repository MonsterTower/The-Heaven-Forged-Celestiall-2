using HarmonyLib;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace SZ.Mech
{
    [HarmonyPatch(typeof(Verb_MeleeAttack), "GetDodgeChance")]
    public static class Dodge_Patch
    {
        public static void Postfix(Verb_MeleeAttack __instance, ref float __result)
        {
            Pawn caster = __instance.CasterPawn;
            if (caster != null && caster.IsCelestialBoss())
            {
                __result = 0f;
            }
        }
    }

    [HarmonyPatch(typeof(Verb_MeleeAttack), "GetNonMissChance")]
    public static class NonMiss_Patch
    {
        public static void Postfix(Verb_MeleeAttack __instance, ref float __result)
        {
            Pawn caster = __instance.CasterPawn;
            if (caster != null && caster.IsCelestialBoss())
            {
                __result = 1f;
            }
        }
    }
}
