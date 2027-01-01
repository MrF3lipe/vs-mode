using System.Linq;
using System.Runtime.CompilerServices;
using HarmonyLib;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using UnityEngine;

namespace CrossBosses;

[HarmonyPatch(typeof(Tk2dWatchAnimationEvents), "OnUpdate")]
internal static class MissedMarks
{
	private class Wait
	{
		public int Frame;

		public float Since;
	}

	private static readonly ConditionalWeakTable<FsmStateAction, Wait> waits = new ConditionalWeakTable<FsmStateAction, Wait>();

	private static bool Prefix(Tk2dWatchAnimationEvents __instance, tk2dSpriteAnimator ____sprite)
	{
		return !Over(__instance, ____sprite, __instance.animationTriggerEvent, __instance.animationCompleteEvent);
	}

	internal static bool Over(FsmStateAction step, tk2dSpriteAnimator look, FsmEvent? mark, FsmEvent? end)
	{
		if ((bool)look && !look.Playing && !string.IsNullOrEmpty(mark?.Name) && string.IsNullOrEmpty(end?.Name) && Game.InHk)
		{
			tk2dSpriteAnimationClip currentClip = look.CurrentClip;
			if (currentClip != null && currentClip.frames.Any((tk2dSpriteAnimationFrame f) => f.triggerEvent))
			{
				Wait orCreateValue = waits.GetOrCreateValue(step);
				if (Time.frameCount - orCreateValue.Frame > 1)
				{
					orCreateValue.Since = Time.time;
				}
				orCreateValue.Frame = Time.frameCount;
				if (Time.time - orCreateValue.Since < 0.12f || step.State.Actions.Any((FsmStateAction a) => a.Enabled && !a.Finished && a.GetType().Name.StartsWith("Wait")))
				{
					return true;
				}
				Game.Log.LogInfo(step.Fsm.GameObjectName + " had missed the mark in '" + step.State.Name + "' and goes on");
				step.Fsm.Event(mark);
				step.Finish();
				return true;
			}
		}
		return false;
	}
}
