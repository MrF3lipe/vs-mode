using HarmonyLib;

namespace CrossBosses;

[HarmonyPatch(typeof(HeroController), "CanFloat")]
internal static class ShellFloat
{
	private static bool Prefix(ref bool __result)
	{
		if (!Shell.Worn || Shell.Worn.Glide != "")
		{
			return true;
		}
		__result = false;
		return false;
	}
}
