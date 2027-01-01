using HarmonyLib;

namespace CrossBosses;

[HarmonyPatch(typeof(GameManager), "GetRespawnInfo")]
internal static class SessionStart
{
	private static bool Prefix(ref string scene, ref string marker)
	{
		return Versus.Respawn(ref scene, ref marker);
	}
}
