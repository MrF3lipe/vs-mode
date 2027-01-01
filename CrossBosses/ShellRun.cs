using HarmonyLib;

namespace CrossBosses;

[HarmonyPatch(typeof(HeroController), "GetRunSpeed")]
internal static class ShellRun
{
	private static void Postfix(ref float __result)
	{
		if ((bool)Shell.Worn)
		{
			__result = Shell.Worn.Faster(__result);
		}
	}
}
