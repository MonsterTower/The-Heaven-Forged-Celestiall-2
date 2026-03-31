using System;
using HarmonyLib;
using Verse;

namespace HitAct
{
	[StaticConstructorOnStartup]
	internal static class HarmonyInit
	{
		static HarmonyInit()
		{
			new Harmony("fxz.tianbing").PatchAll();
			if (!ModLister.HasActiveModWithName("Biotech"))
            {
				Log.Message("版权声明：本版本模组所有代码（xml、dll）与贴图是著作权人独立完成的原创作品，未曾以其它任何形式在国内外公开发表过。 任何未经著作权人书面许可发布、修改、散播、窃取代码或贴图及以任何形式使用该mod之行为均系侵犯我著作权人之合法权利，我著作权人保留追究其法律责任的权利。著作权人：Frolg, FengXinZi（无辜的刌民）, Issac Zhuang, 快乐柠檬茶 作品名：The Heaven Forged Celestial 2023年12月26日");
			}
		}
	}
}
