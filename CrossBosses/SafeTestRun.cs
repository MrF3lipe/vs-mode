using HarmonyLib;

namespace CrossBosses;

[HarmonyPatch(typeof(HeroController), "TakeDamage")]
internal static class SafeTestRun
{
	private static bool Prefix()
	{
		if (!Game.Instance.Tour.Running && !KnightMod.Safe)
		{
			return !Game.Instance.HealOnReturn;
		}
		return false;
	}
}
