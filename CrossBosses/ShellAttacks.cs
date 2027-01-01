using GlobalEnums;
using HarmonyLib;

namespace CrossBosses;

[HarmonyPatch(typeof(HeroController), "Attack")]
internal static class ShellAttacks
{
	private static bool Prefix(AttackDirection attackDir)
	{
		if (!Shell.Worn)
		{
			return true;
		}
		Shell.Worn.Strike(attackDir);
		return false;
	}
}
