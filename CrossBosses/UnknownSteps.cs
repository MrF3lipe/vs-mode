using System.Linq;
using HarmonyLib;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;

namespace CrossBosses;

[HarmonyPatch(typeof(FsmState), "OnEnter")]
internal static class UnknownSteps
{
	private static readonly string[] Theirs = new string[3] { "CheckIsChineseBuild", "LerpTk2dSpriteColor", "MakeEnemyDreamnailReactionReady" };

	private static bool IsTheirs(FsmStateAction step)
	{
		if (step is MissingAction { actionName: not null } missingAction)
		{
			return Theirs.Any(missingAction.actionName.EndsWith);
		}
		return false;
	}

	private static void Prefix(FsmState __instance, ref bool __state)
	{
		if (!Game.InHk)
		{
			return;
		}
		FsmStateAction[] actions = __instance.Actions;
		foreach (FsmStateAction fsmStateAction in actions)
		{
			if (IsTheirs(fsmStateAction))
			{
				fsmStateAction.Enabled = false;
				__state = true;
				Game.Log.LogInfo("skipped an unknown step in " + __instance.Fsm?.GameObjectName + ": " + __instance.Name + ", " + ((MissingAction)fsmStateAction).actionName);
			}
		}
	}

	private static void Postfix(FsmState __instance, bool __state)
	{
		if (__state && __instance.Fsm.ActiveState == __instance && __instance.Transitions.Any((FsmTransition t) => t.EventName == "FALSE"))
		{
			__instance.Fsm.Event("FALSE");
		}
	}
}
