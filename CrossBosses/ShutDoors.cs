using HarmonyLib;

namespace CrossBosses;

[HarmonyPatch(typeof(InteractableBase), "ShowInteraction")]
internal static class ShutDoors
{
	private static bool Prefix(InteractableBase __instance)
	{
		if ((bool)Game.Instance && Game.InArena && !Game.Instance.AtBench)
		{
			if (__instance.InteractLabel == InteractableBase.PromptLabels.Challenge)
			{
				return !__instance.GetComponent<TransitionPoint>();
			}
			return false;
		}
		return true;
	}
}
