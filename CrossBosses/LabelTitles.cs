using System;
using HarmonyLib;
using TeamCherry.Localization;

namespace CrossBosses;

[HarmonyPatch(typeof(LocalisedString), "ToString", new Type[] { typeof(bool) })]
internal static class LabelTitles
{
	private static void Postfix(LocalisedString __instance, ref string __result)
	{
		if (__result != null && __result.StartsWith("!!"))
		{
			BossTitles.Say(__instance.Key, ref __result);
		}
	}
}
