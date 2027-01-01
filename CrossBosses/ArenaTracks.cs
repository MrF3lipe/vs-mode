using HarmonyLib;
using HutongGames.PlayMaker.Actions;

namespace CrossBosses;

[HarmonyPatch(typeof(ApplyMusicCue), "OnEnter")]
internal static class ArenaTracks
{
	private static bool Prefix(ApplyMusicCue __instance)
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
		if (!Game.Instance.Leaving && __instance.musicCue.Value is MusicCue cue)
		{
			Game.Instance.Music.Play(cue, __instance.delayTime.Value, __instance.transitionTime.Value);
		}
		__instance.Finish();
		return false;
	}
}
