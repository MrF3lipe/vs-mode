using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HutongGames.PlayMaker;
using UnityEngine;

namespace CrossBosses;

internal static class ColosseumFight
{
	public const string Room = "Room_Colosseum_Bronze";

	public static readonly Vector2 Start = new Vector2(92f, 9f);

	private static PlayMakerFSM? Script(IEnumerable<GameObject> all, string owner, string name)
	{
		return all.Where((GameObject g) => (bool)g && g.name == owner).SelectMany((GameObject g) => g.GetComponents<PlayMakerFSM>()).FirstOrDefault((PlayMakerFSM f) => f.FsmName == name);
	}

	public static void Prepare(List<GameObject> all)
	{
		PlayMakerFSM host = Script(all, "Colosseum Manager", "Manager");
		if ((object)host == null)
		{
			Game.Log.LogError("Room_Colosseum_Bronze: nobody runs this place");
			return;
		}
		host.Fsm.InitData();
		string[] array = new string[3] { "Tiso Event", "Set Respawn", "Waves Start" };
		foreach (string stateName in array)
		{
			FsmState state = host.Fsm.GetState(stateName);
			if (state != null)
			{
				FsmStateAction[] actions = state.Actions;
				for (int j = 0; j < actions.Length; j++)
				{
					actions[j].Enabled = false;
				}
			}
		}
		foreach (PlayMakerFSM item in (from f in all.Where((GameObject g) => g.name == "Colosseum Manager").SelectMany((GameObject g) => g.GetComponents<PlayMakerFSM>())
			where f != host
			select f).ToList())
		{
			Object.DestroyImmediate(item);
		}
	}

	public static IEnumerator Run(List<PlayMakerFSM> scripts, List<HealthManager> bosses, float health)
	{
		List<GameObject> all = (from f in scripts
			where f
			select f.gameObject).Distinct().ToList();
		PlayMakerFSM host = Script(all, "Colosseum Manager", "Manager");
		PlayMakerFSM cage = Script(all, "Colosseum Cage Zote", "Control");
		if (!host || !cage)
		{
			Game.Log.LogError("Room_Colosseum_Bronze: his cage wasn't found");
			yield break;
		}
		while (Game.Instance.Arrived != "Room_Colosseum_Bronze")
		{
			if (!cage)
			{
				yield break;
			}
			yield return null;
		}
		Game.Instance.Music.Open();
		string[] array = new string[2] { "HERO ENTER", "HERO CENTRE" };
		foreach (string word in array)
		{
			yield return new WaitForSeconds(0.5f);
			if ((bool)host)
			{
				host.SendEvent(word);
			}
		}
		yield return new WaitForSeconds(1.2f);
		if (!cage)
		{
			yield break;
		}
		cage.gameObject.SetActive(value: true);
		yield return null;
		if (!cage.FsmVariables.FindFsmGameObject("Zote").Value)
		{
			Game.Log.LogInfo("the cage is empty (" + cage.ActiveStateName + "), filling it again");
			cage.SetState("Init");
			yield return null;
			yield return null;
		}
		cage.SendEvent("SPAWN");
		HealthManager he = null;
		for (float t = 0f; t < 25f; t += Time.deltaTime)
		{
			if ((bool)he)
			{
				break;
			}
			he = Object.FindObjectsByType<HealthManager>(FindObjectsSortMode.None).FirstOrDefault((HealthManager h) => h.name.StartsWith("Zote Boss"));
			yield return null;
		}
		if (!he)
		{
			Game.Log.LogError("Room_Colosseum_Bronze: he never came out of his cage (" + (cage ? string.Format("{0}, holding {1}", cage.ActiveStateName, cage.FsmVariables.FindFsmGameObject("Zote")?.Value) : "gone") + ")");
			Game.Instance.ReturnHome("he never came");
			yield break;
		}
		HealthManager body = Game.Instance.Ready(he.gameObject, theirs: true);
		body.hp = Mathf.Max(1, Mathf.RoundToInt((float)body.hp * health));
		bosses.Add(body);
		Game.Log.LogInfo($"{body.name} is out of his cage, {body.hp}");
		while ((bool)body && body.hp > 0)
		{
			yield return null;
		}
		Game.Log.LogInfo("Zote took the final blow");
		yield return new WaitForSeconds(4.5f);
		Game.Instance.ReturnHome("Zote is defeated", Stage.Verdict.Won);
	}
}
