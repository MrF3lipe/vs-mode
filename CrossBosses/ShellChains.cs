using GlobalEnums;
using HarmonyLib;
using HutongGames.PlayMaker;
using UnityEngine;

namespace CrossBosses;

[HarmonyPatch(typeof(HeroController), "CanTakeDamage")]
internal static class ShellChains
{
	private static void Postfix(ref bool __result)
	{
		if (!__result)
		{
			return;
		}
		Shell worn = Shell.Worn;
		if ((object)worn == null || !worn)
		{
			return;
		}
		Fsm executingFsm = FsmExecutionStack.ExecutingFsm;
		if (executingFsm != null && (!(executingFsm.Name != "Multihitter") || !(executingFsm.ActiveStateName != "Collide To Multihit") || executingFsm.ActiveStateName.StartsWith("Damage Check")))
		{
			GameObject gameObject = executingFsm.GameObject;
			if (worn.Catch(((bool)gameObject && gameObject != HeroController.instance.gameObject) ? gameObject : null, HazardType.ENEMY))
			{
				__result = false;
			}
		}
	}
}
