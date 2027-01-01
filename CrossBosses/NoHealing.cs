using HarmonyLib;

namespace CrossBosses;

[HarmonyPatch(typeof(HeroController), "CanBind")]
internal static class NoHealing
{
	private static void Postfix(ref bool __result)
	{
		__result &= Rules.Healing.Value || !Game.Instance.Fighting;
	}
}
