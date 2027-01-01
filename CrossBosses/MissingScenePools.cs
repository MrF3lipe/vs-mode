using System;
using HarmonyLib;

namespace CrossBosses;

[HarmonyPatch(typeof(CustomSceneManager), "Awake")]
internal static class MissingScenePools
{
	private static void Prefix(CustomSceneManager __instance)
	{
		if (__instance.scenePools == null)
		{
			__instance.scenePools = Array.Empty<SceneObjectPool>();
		}
	}
}
