using HarmonyLib;
using HutongGames.PlayMaker.Actions;

namespace CrossBosses;

[HarmonyPatch(typeof(PlayerDataBoolTest), "OnEnter")]
internal static class CharmsWhileStanding
{
	[HarmonyPriority(800)]
	private static bool Prefix(PlayerDataBoolTest __instance)
	{
		if (!Versus.Free || __instance.boolName?.Value != "atBench" || !KnightMod.OnCharmScreen(__instance.Owner))
		{
			return true;
		}
		__instance.Fsm.Event(__instance.isTrue);
		__instance.Finish();
		return false;
	}
}
