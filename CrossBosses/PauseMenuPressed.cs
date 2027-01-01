using HarmonyLib;
using UnityEngine.UI;

namespace CrossBosses;

[HarmonyPatch(typeof(PauseMenuButton), "OnSubmit")]
internal static class PauseMenuPressed
{
	private static bool Prefix(PauseMenuButton __instance)
	{
		return PauseMenu.Pressed(__instance);
	}
}
