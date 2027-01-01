using HarmonyLib;
using HutongGames.PlayMaker.Actions;
using TeamCherry.SharedUtils;

namespace CrossBosses;

[HarmonyPatch(typeof(PlayerDataBoolTest), "OnEnter")]
internal static class UnknownSaveEntries
{
	private static bool Prefix(PlayerDataBoolTest __instance)
	{
		if (!Game.InHk || VariableExtensions.VariableExists<bool, PlayerData>(__instance.boolName.Value) || __instance.Fsm.Variables.FindFsmBool("FromKnight") != null)
		{
			return true;
		}
		__instance.Fsm.Event(__instance.isFalse);
		__instance.Finish();
		return false;
	}
}
