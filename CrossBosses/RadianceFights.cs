using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using UnityEngine;

namespace CrossBosses;

internal static class RadianceFights
{
	public const string Original = "Dream_Final_Boss";

	public const string Absolute = "GG_Radiance";

	public static bool Has(string room)
	{
		if (room == "Dream_Final_Boss" || room == "GG_Radiance")
		{
			return true;
		}
		return false;
	}

	public static void Prepare(List<GameObject> all)
	{
		foreach (PlayMakerFSM item in all.Where((GameObject g) => g.name == "Challenge Prompt Radiant").SelectMany((GameObject g) => g.GetComponents<PlayMakerFSM>()).ToList())
		{
			UnityEngine.Object.DestroyImmediate(item);
		}
	}

	public static IEnumerator Run(string room, List<PlayMakerFSM> scripts, float health)
	{
		PlayMakerFSM stage = scripts.FirstOrDefault((PlayMakerFSM f) => (bool)f && f.FsmName == "Control" && f.name == "Boss Control");
		PlayMakerFSM her = scripts.FirstOrDefault((PlayMakerFSM f) => (bool)f && f.FsmName == "Control" && (bool)f.GetComponent<HealthManager>());
		if (!stage || !her)
		{
			Game.Log.LogError(room + ": the Radiance's scripts weren't found");
			yield break;
		}
		yield return null;
		if (room == "Dream_Final_Boss")
		{
			Off(stage, "Knight Ready", (FsmStateAction a) => a is Tk2dPlayAnimationWithEvents);
			Off(stage, "Battle Start", (FsmStateAction a) => a is SendMessage);
			while (true)
			{
				bool flag = stage;
				if (flag)
				{
					string activeStateName = stage.ActiveStateName;
					bool flag2 = ((activeStateName == "Setup" || activeStateName == "Challenge Pause") ? true : false);
					flag = !flag2;
				}
				if (!flag || ((bool)her && her.gameObject.activeInHierarchy))
				{
					break;
				}
				yield return null;
			}
			yield return new WaitForSeconds(1f);
			if ((bool)stage && stage.ActiveStateName == "Setup")
			{
				stage.SendEvent("CHALLENGE");
			}
			Game.Log.LogInfo(room + " begins at '" + (stage ? stage.ActiveStateName : "?") + "'");
		}
		while ((bool)her && !her.gameObject.activeInHierarchy)
		{
			yield return null;
		}
		yield return null;
		if (!her)
		{
			yield break;
		}
		PlayMakerFSM playMakerFSM = her.GetComponents<PlayMakerFSM>().FirstOrDefault((PlayMakerFSM f) => f.FsmName == "Phase Control");
		if ((object)playMakerFSM != null)
		{
			foreach (IntCompare item in playMakerFSM.FsmStates.SelectMany((FsmState s) => s.Actions).OfType<IntCompare>())
			{
				item.integer2.Value = Mathf.RoundToInt((float)item.integer2.Value * health);
			}
		}
		string cutscene = ((room == "Dream_Final_Boss") ? "Knight Pull" : "Knight Break Antic");
		Off(her, "Final Impact", (FsmStateAction a) => a is SetFsmBool || (a is SendEventByName { sendEvent: { } sendEvent } && sendEvent.Value == "OUT"));
		Off(her, cutscene, (FsmStateAction _) => true);
		her.Fsm.GetState(cutscene).Transitions = Array.Empty<FsmTransition>();
		Game.Log.LogInfo(her.name + " appeared, her ending is replaced");
		while ((bool)her && her.ActiveStateName != cutscene)
		{
			yield return null;
		}
		if ((bool)her)
		{
			Game.Log.LogInfo(her.name + " took the final blow");
			yield return new WaitForSeconds(5f);
			Game.Instance.ReturnHome("the Radiance is defeated", Stage.Verdict.Won);
		}
	}

	public static void LastBlow(PlayMakerFSM? brain)
	{
		bool flag = brain;
		if (flag)
		{
			string activeStateName = brain.ActiveStateName;
			bool flag2 = ((activeStateName == "Ascend Cast" || activeStateName == "Death Ready") ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			brain.SendEvent("FINAL HIT");
		}
	}

	private static void Off(PlayMakerFSM script, string state, Func<FsmStateAction, bool> which)
	{
		FsmState state2 = script.Fsm.GetState(state);
		if (state2 == null)
		{
			Game.Log.LogWarning(script.name + " has no part called " + state);
			return;
		}
		foreach (FsmStateAction item in state2.Actions.Where(which))
		{
			item.Enabled = false;
		}
	}
}
