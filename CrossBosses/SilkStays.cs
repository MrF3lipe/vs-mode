using HarmonyLib;

namespace CrossBosses;

[HarmonyPatch(typeof(PlayerData), "TakeSilk")]
internal static class SilkStays
{
	private static bool Prefix()
	{
		return !Rules.Endless;
	}
}
