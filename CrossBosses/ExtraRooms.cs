using System;
using System.Linq;
using HarmonyLib;

namespace CrossBosses;

[HarmonyPatch(typeof(SceneAdditiveLoadConditional), "TryTestLoad")]
internal static class ExtraRooms
{
	private static bool Prefix(SceneAdditiveLoadConditional __instance, string ___sceneNameToLoad, ref bool __result)
	{
		if (Native.Current == null || Native.Leaving || !__instance.gameObject.scene.name.Equals(Native.Exact(Native.Current.Room)))
		{
			return true;
		}
		if (!Native.Current.Save.Any((string e) => e[0] == '#' && e.Substring(1).Equals(___sceneNameToLoad, StringComparison.OrdinalIgnoreCase)))
		{
			return true;
		}
		Game.Log.LogInfo("brought in " + ___sceneNameToLoad);
		__result = true;
		return false;
	}
}
