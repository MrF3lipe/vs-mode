using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using UnityEngine;

namespace CrossBosses;

[HarmonyPatch]
internal static class TouchLater
{
	private static IEnumerable<MethodBase> TargetMethods()
	{
		yield return typeof(CheckCollisionSide).GetMethod("OnEnter");
		yield return typeof(CheckCollisionSideEnter).GetMethod("OnEnter");
	}

	private static FsmBool[] Answers(FsmStateAction a)
	{
		if (!(a is CheckCollisionSide checkCollisionSide))
		{
			if (!(a is CheckCollisionSideEnter checkCollisionSideEnter))
			{
				return new FsmBool[0];
			}
			return new FsmBool[4] { checkCollisionSideEnter.topHit, checkCollisionSideEnter.rightHit, checkCollisionSideEnter.bottomHit, checkCollisionSideEnter.leftHit };
		}
		return new FsmBool[4] { checkCollisionSide.topHit, checkCollisionSide.rightHit, checkCollisionSide.bottomHit, checkCollisionSide.leftHit };
	}

	private static void Prefix(FsmStateAction __instance, ref bool[]? __state)
	{
		GameObject gameObject = __instance.Fsm?.GameObject;
		if ((object)gameObject == null || !gameObject || !Fights.Has(gameObject.scene.name))
		{
			return;
		}
		FsmBool[] array = Answers(__instance);
		__state = array.Select((FsmBool a) => a?.Value ?? false).ToArray();
		FsmBool[] array2 = array;
		foreach (FsmBool fsmBool in array2)
		{
			if (fsmBool != null)
			{
				fsmBool.Value = false;
			}
		}
	}

	private static void Postfix(FsmStateAction __instance, bool[]? __state)
	{
		if (__state == null)
		{
			return;
		}
		FsmBool[] array = Answers(__instance);
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != null)
			{
				array[i].Value = __state[i];
			}
		}
	}
}
