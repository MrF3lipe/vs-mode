using HarmonyLib;

namespace CrossBosses;

[HarmonyPatch(typeof(HeroController), "CanNailCharge")]
internal static class ShellDraws
{
	private static bool Prefix(ref bool __result)
	{
		if (!Shell.Worn)
		{
			return true;
		}
		__result = Shell.Worn.Draws;
		return false;
	}
}
