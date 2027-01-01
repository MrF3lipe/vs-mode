using HarmonyLib;

namespace CrossBosses;

[HarmonyPatch(typeof(GameManager), "PreparePlayerDataForSave")]
internal static class NoArenaInSave
{
	private static void Prefix()
	{
		if (Native.Quitting)
		{
			Native.Restore();
		}
	}
}
