using System.Collections.Generic;
using HarmonyLib;

namespace CrossBosses;

[HarmonyPatch(typeof(GameManager), "BeginSceneTransition")]
internal static class NoBrokenArenaLoad
{
	private static readonly AccessTools.FieldRef<List<SceneAdditiveLoadConditional>> ExtraRooms = AccessTools.StaticFieldRefAccess<List<SceneAdditiveLoadConditional>>(AccessTools.Field(typeof(SceneAdditiveLoadConditional), "_additiveSceneLoads"));

	private static bool Prefix(GameManager.SceneLoadInfo info)
	{
		if (!Game.Instance.RedirectBrokenLoad(info))
		{
			return false;
		}
		int num = ExtraRooms().RemoveAll((SceneAdditiveLoadConditional r) => !r);
		if (num > 0)
		{
			Game.Log.LogWarning($"removed {num} dead entries before changing room");
		}
		return true;
	}
}
