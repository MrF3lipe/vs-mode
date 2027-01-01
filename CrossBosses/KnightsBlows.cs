using HarmonyLib;
using HutongGames.PlayMaker.Actions;

namespace CrossBosses;

[HarmonyPatch(typeof(TakeDamage), "OnEnter")]
internal static class KnightsBlows
{
	[HarmonyPriority(800)]
	private static void Prefix(TakeDamage __instance)
	{
		Armour.Begin(__instance);
	}

	private static void Finalizer()
	{
		Armour.End();
	}
}
