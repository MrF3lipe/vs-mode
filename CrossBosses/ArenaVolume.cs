using HarmonyLib;
using HutongGames.PlayMaker.Actions;
using UnityEngine.Audio;

namespace CrossBosses;

[HarmonyPatch(typeof(TransitionToAudioSnapshot), "OnEnter")]
internal static class ArenaVolume
{
	private static bool Prefix(TransitionToAudioSnapshot __instance)
	{
		if (Guest.Is(__instance.Owner))
		{
			__instance.Finish();
			return false;
		}
		if (!__instance.Owner || !Fights.Has(__instance.Owner.scene.name))
		{
			return true;
		}
		if (!Game.Instance.Leaving && !Game.IsMantis(__instance.Owner.scene.name) && __instance.snapshot.Value is AudioMixerSnapshot wanted)
		{
			Game.Instance.Music.Change(wanted, __instance.transitionTime.Value);
		}
		__instance.Finish();
		return false;
	}
}
