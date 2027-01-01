using HarmonyLib;

namespace CrossBosses;

[HarmonyPatch(typeof(HeroController), "CurrentNailChargeTime", MethodType.Getter)]
internal static class ShellDrawing
{
	private static void Postfix(ref float __result)
	{
		if ((bool)Shell.Worn)
		{
			__result = Shell.Drawing;
		}
	}
}
