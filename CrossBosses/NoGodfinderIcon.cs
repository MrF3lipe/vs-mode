using HarmonyLib;
using HutongGames.PlayMaker;

namespace CrossBosses;

[HarmonyPatch(typeof(ShowGodfinderIcon), "OnEnter")]
internal static class NoGodfinderIcon
{
	private static bool Prefix(ShowGodfinderIcon __instance)
	{
		if (!Game.InHk)
		{
			return true;
		}
		((FsmStateAction)__instance).Finish();
		return false;
	}
}
