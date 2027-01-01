using HarmonyLib;
using UnityEngine;

namespace CrossBosses;

[HarmonyPatch(typeof(RandomAudioClipTable), "SelectClip")]
internal static class ShellVoice
{
	private static bool Prefix(RandomAudioClipTable __instance, ref AudioClip? __result)
	{
		if (!Shell.Worn || !Shell.Mute(__instance))
		{
			return true;
		}
		__result = null;
		return false;
	}
}
