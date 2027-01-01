using HarmonyLib;

namespace CrossBosses;

[HarmonyPatch(typeof(HealthManager), "Hit")]
internal static class SparedBodies
{
	private static bool Prefix(HealthManager __instance, HitInstance hitInstance, ref IHitResponder.HitResponse __result)
	{
		if (!Armour.Spared(__instance, hitInstance.Source))
		{
			return true;
		}
		__result = IHitResponder.Response.None;
		return false;
	}
}
