using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using UnityEngine;

namespace CrossBosses;

internal static class EggFight
{
	public const string Room = "Room_Final_Boss_Core";

	public static readonly Vector2 Start = new Vector2(36f, 8.9f);

	public static readonly ArenaSpace Space = new ArenaSpace(29.5f, 63.5f, 5f, 17f);

	public static float Spare { get; private set; }

	public static float Whole { get; private set; }

	public static void Prepare(List<GameObject> all)
	{
		Spare = (Whole = 0f);
		foreach (PlayMakerFSM item in all.Where((GameObject g) => g.name == "_SceneManager").SelectMany((GameObject g) => g.GetComponents<PlayMakerFSM>()).ToList())
		{
			UnityEngine.Object.DestroyImmediate(item);
		}
		PlayMakerFSM playMakerFSM = Script(all, "Boss Control", "Battle Start");
		if ((object)playMakerFSM != null)
		{
			playMakerFSM.Fsm.InitData();
			Lead(playMakerFSM, "Init", "FINISHED", "Revisit");
		}
	}

	private static PlayMakerFSM? Script(IEnumerable<GameObject> all, string owner, string name)
	{
		return all.Where((GameObject g) => (bool)g && g.name == owner).SelectMany((GameObject g) => g.GetComponents<PlayMakerFSM>()).FirstOrDefault((PlayMakerFSM f) => f.FsmName == name);
	}

	private static void Lead(PlayMakerFSM script, string from, string on, string to)
	{
		FsmTransition fsmTransition = script.Fsm.GetState(from)?.Transitions.FirstOrDefault((FsmTransition t) => t.EventName == on);
		if (fsmTransition != null)
		{
			FsmState state = script.Fsm.GetState(to);
			if (state != null)
			{
				fsmTransition.ToState = to;
				fsmTransition.ToFsmState = state;
				return;
			}
		}
		Game.Log.LogWarning(script.name + ": no way from " + from + " to " + to);
	}

	public static IEnumerator Run(List<PlayMakerFSM> scripts, float health)
	{
		List<GameObject> all = (from f in scripts
			where f
			select f.gameObject).Distinct().ToList();
		PlayMakerFSM stage = Script(all, "Boss Control", "Battle Start");
		PlayMakerFSM phases = Script(all, "Hollow Knight Boss", "Phase Control");
		PlayMakerFSM gate = Script(all, "Gate", "Control");
		PlayMakerFSM corpse = Script(all, "Boss Corpse", "Corpse");
		if (!stage || !phases || !corpse)
		{
			Game.Log.LogError("Room_Final_Boss_Core: his scripts weren't found");
			yield break;
		}
		phases.Fsm.InitData();
		foreach (FsmInt item in new HashSet<FsmInt>(from a in phases.FsmStates.SelectMany((FsmState s) => s.Actions).OfType<IntCompare>()
			select a.integer2))
		{
			item.Value = Mathf.RoundToInt((float)item.Value * health);
		}
		foreach (FsmInt item2 in (from a in phases.FsmStates.SelectMany((FsmState s) => s.Actions).OfType<SetHP>()
			select a.hp).Distinct())
		{
			item2.Value = Mathf.RoundToInt((float)item2.Value * health);
			Spare = (Whole = item2.Value);
		}
		corpse.Fsm.InitData();
		FsmState state = corpse.Fsm.GetState("Set Knight Focus");
		if (state != null)
		{
			FsmStateAction[] actions = state.Actions;
			for (int num2 = 0; num2 < actions.Length; num2++)
			{
				actions[num2].Enabled = false;
			}
			state.Transitions = Array.Empty<FsmTransition>();
		}
		while (Game.Instance.Arrived != "Room_Final_Boss_Core")
		{
			if (!stage)
			{
				yield break;
			}
			yield return null;
		}
		if ((bool)gate)
		{
			gate.SendEvent("ENTER");
		}
		yield return new WaitForSeconds(0.6f);
		for (float t = 0f; t < 5f; t += Time.deltaTime)
		{
			if (!stage)
			{
				break;
			}
			if (!(stage.ActiveStateName != "Revisit"))
			{
				break;
			}
			yield return null;
		}
		if ((bool)stage)
		{
			if (stage.ActiveStateName == "Revisit")
			{
				stage.SendEvent("ENTER");
			}
			else
			{
				Game.Log.LogWarning("he waits in " + stage.ActiveStateName);
			}
		}
		HealthManager body = phases.GetComponent<HealthManager>();
		string phase = "";
		while ((bool)phases && (!corpse || !corpse.gameObject.activeInHierarchy || !(corpse.ActiveStateName == "Set Knight Focus")))
		{
			string activeStateName = phases.ActiveStateName;
			if (activeStateName != null && activeStateName != phase)
			{
				phase = activeStateName;
				bool flag = activeStateName.StartsWith("Set Phase");
				if (!flag)
				{
					bool flag2 = ((activeStateName == "Idle 4" || activeStateName == "Die") ? true : false);
					flag = flag2;
				}
				if (flag)
				{
					Game.Log.LogInfo("the Hollow Knight: " + activeStateName);
				}
				if ((activeStateName == "Set Phase 4" || activeStateName == "Idle 4") ? true : false)
				{
					Spare = 0f;
				}
			}
			if ((bool)body && body.hp <= 0)
			{
				string activeStateName2 = phases.ActiveStateName;
				if (activeStateName2 != null && (activeStateName2.StartsWith("Idle") || activeStateName2.StartsWith("Music Idle")))
				{
					phases.SendEvent("TOOK DAMAGE");
				}
			}
			yield return null;
		}
		if ((bool)corpse)
		{
			Game.Log.LogInfo("the Hollow Knight took the final blow");
			yield return new WaitForSeconds(3f);
			Game.Instance.ReturnHome("the Hollow Knight is defeated", Stage.Verdict.Won);
		}
	}
}
