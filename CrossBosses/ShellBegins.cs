using HarmonyLib;

namespace CrossBosses;

[HarmonyPatch(typeof(HeroController), "CurrentNailChargeBeginTime", MethodType.Getter)]
internal static class ShellBegins
{
	private static void Postfix(ref float __result)
	{
		if ((bool)Shell.Worn)
		{
			__result = 0.17f;
		}
	}
}
