using HarmonyLib;

namespace CrossBosses;

[HarmonyPatch(typeof(UIManager), "GoToPauseMenu")]
internal static class PauseMenuOpens
{
	private static void Prefix(UIManager __instance)
	{
		PauseMenu.Dress(__instance);
	}
}
