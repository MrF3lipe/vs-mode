using HarmonyLib;
using HutongGames.PlayMaker.Actions;

namespace CrossBosses;

[HarmonyPatch(typeof(Tk2dPlayAnimationWithEvents), "OnUpdate")]
internal static class MissedMarksOfItsOwn
{
	private static void Postfix(Tk2dPlayAnimationWithEvents __instance, tk2dSpriteAnimator ____sprite, tk2dSpriteAnimationClip ___expectedClip)
	{
		if (!__instance.Finished && (bool)____sprite && ___expectedClip != null && ____sprite.CurrentClip == ___expectedClip)
		{
			MissedMarks.Over(__instance, ____sprite, __instance.animationTriggerEvent, __instance.animationCompleteEvent);
		}
	}
}
