using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;
using HarmonyLib;

namespace SZ.Mech
{
    public class SZMech : Mod
    {
        public SZMech(ModContentPack content) : base(content)
        {
            var harmony = new HarmonyLib.Harmony("SZ.Mech");
            //var method = typeof(CompSZProjectileInterceptor).GetMethod(nameof(CompSZProjectileInterceptor.Active));
            //harmony.Patch(method, new HarmonyMethod(typeof(CompSZProjectileInterceptor_Patch),nameof(CompSZProjectileInterceptor_Patch.Prefix)));
            harmony.PatchAll();
            //harmony.Patch
        }
    }
}
