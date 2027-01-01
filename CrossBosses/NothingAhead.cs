using HarmonyLib;

namespace CrossBosses;

[HarmonyPatch(typeof(ScenePreloader), "SpawnPreloader")]
internal static class NothingAhead
{
	private static bool Prefix(string sceneName)
	{
		if (!Game.InArena)
		{
			return true;
		}
		Game.Log.LogInfo(sceneName + " isn't fetched ahead");
		return false;
	}
}
