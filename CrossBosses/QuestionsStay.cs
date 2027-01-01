using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using UnityEngine;

namespace CrossBosses;

[HarmonyPatch]
internal static class QuestionsStay
{
	private static IEnumerable<MethodBase> TargetMethods()
	{
		yield return typeof(Tk2dPlayAnimationWithEvents).GetMethod("OnExit");
		yield return typeof(Tk2dWatchAnimationEvents).GetMethod("OnExit");
	}

	private static bool Prefix(FsmStateAction __instance)
	{
		GameObject gameObject = __instance.Fsm?.GameObject;
		if ((object)gameObject != null && (bool)gameObject)
		{
			return !Fights.Has(gameObject.scene.name);
		}
		return true;
	}
}
