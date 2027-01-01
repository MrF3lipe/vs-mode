using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace CrossBosses;

internal static class PauseMenu
{
	private class Line
	{
		public GameObject Row;

		public PauseMenuButton Button;

		public object Entry;

		public Text[] Words = Array.Empty<Text>();

		public Action Do = () =>
		{
		};

		public Func<bool> Wanted = () => true;

		public Func<string> Says = () => "";
	}

	private static MenuButtonList? list;

	private static Array? own;

	private static readonly List<Line> lines = new List<Line>();

	private static Text? last;

	private static string lastWas = "";

	private static PauseMenuButton? leave;

	private static readonly FieldInfo Entries = AccessTools.Field(typeof(MenuButtonList), "entries");

	private static bool going;

	public static bool Going => going;

	public static void Dress(UIManager ui)
	{
		if (!Versus.On)
		{
			Undress();
			return;
		}
		try
		{
			if (!PauseMenu.list)
			{
				Make(ui);
			}
			if (!PauseMenu.list)
			{
				return;
			}
			foreach (Line line in lines)
			{
				bool active = line.Wanted();
				line.Row.SetActive(active);
				Text[] words = line.Words;
				for (int i = 0; i < words.Length; i++)
				{
					words[i].text = line.Says();
				}
			}
			Game.Instance.StartCoroutine(Keep());
			List<object> collection = (from l in lines
				where l.Wanted()
				select l.Entry).ToList();
			List<object> list = own.Cast<object>().ToList();
			list.InsertRange(1, collection);
			Array array = Array.CreateInstance(own.GetType().GetElementType(), list.Count);
			for (int num = 0; num < list.Count; num++)
			{
				array.SetValue(list[num], num);
			}
			Entries.SetValue(PauseMenu.list, array);
		}
		catch (Exception arg)
		{
			Game.Log.LogError($"The pause menu couldn't be changed: {arg}");
			Undress();
		}
	}

	private static IEnumerator Keep()
	{
		string ours = "Leave VS Mode";
		float t = 0f;
		while (Versus.On && (bool)last && (t < 1f || ((bool)GameManager.instance && GameManager.instance.isPaused)))
		{
			if (last.text.Trim() != ours)
			{
				last.text = ours + "\n";
			}
			yield return null;
			t += Time.unscaledDeltaTime;
		}
	}

	private static void Undress()
	{
		if ((bool)list && own != null)
		{
			Entries.SetValue(list, own);
		}
		if ((bool)last)
		{
			last.text = lastWas;
		}
		foreach (Line line in lines)
		{
			if ((bool)line.Row)
			{
				line.Row.SetActive(value: false);
			}
		}
	}

	public static void Close()
	{
		Undress();
		foreach (Line line in lines)
		{
			if ((bool)line.Row)
			{
				UnityEngine.Object.Destroy(line.Row);
			}
		}
		lines.Clear();
		list = null;
		own = null;
		last = null;
		leave = null;
	}

	private static void Make(UIManager ui)
	{
		lines.Clear();
		MenuScreen pauseMenuScreen = ui.pauseMenuScreen;
		MenuButtonList menuButtonList = (pauseMenuScreen ? pauseMenuScreen.GetComponent<MenuButtonList>() : null);
		if (!menuButtonList)
		{
			Game.Log.LogWarning("the pause menu has no list");
			return;
		}
		PauseMenuButton[] componentsInChildren = pauseMenuScreen.GetComponentsInChildren<PauseMenuButton>(includeInactive: true);
		PauseMenuButton pauseMenuButton = componentsInChildren.First((PauseMenuButton b) => b.pauseButtonType == PauseMenuButton.PauseButtonType.Continue);
		leave = componentsInChildren.First((PauseMenuButton b) => b.pauseButtonType == PauseMenuButton.PauseButtonType.Quit);
		own = (Array)Entries.GetValue(menuButtonList);
		Type kind = own.GetType().GetElementType();
		Game game = Game.Instance;
		Transform row = Row(pauseMenuButton.transform, componentsInChildren.Length);
		int at = row.GetSiblingIndex();
		Add("CrossBosses again", () => "Fight Again", () => !game.AtBench, () =>
		{
			game.LeaveFight(same: true);
		});
		Add("CrossBosses other", () => (!game.AtBench) ? "Choose Another Fight" : "Choose a Fight", () => true, () =>
		{
			game.LeaveFight(same: false);
		});
		last = leave.GetComponentInChildren<Text>(includeInactive: true);
		if ((bool)last)
		{
			lastWas = last.text;
			last.horizontalOverflow = HorizontalWrapMode.Overflow;
		}
		list = menuButtonList;
		if (!row.parent.GetComponent<LayoutGroup>())
		{
			Game.Log.LogInfo("nobody arranges the pause menu");
		}
		Game.Log.LogInfo(string.Format("pause menu: {0} in {1} ({2}), {3} entries", string.Join(", ", from i in Enumerable.Range(0, row.parent.childCount)
			select row.parent.GetChild(i).name + "@" + row.parent.GetChild(i).localPosition.y.ToString("F0")), row.parent.name, string.Join("+", from c in row.parent.GetComponents<Component>()
			select c.GetType().Name), own.Length));
		Line Add(string name, Func<string> says, Func<bool> wanted, Action act)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(row.gameObject, row.parent);
			gameObject.name = name;
			gameObject.transform.SetSiblingIndex(++at);
			PauseMenuButton componentInChildren = gameObject.GetComponentInChildren<PauseMenuButton>(includeInactive: true);
			foreach (MonoBehaviour item in (from c in gameObject.GetComponentsInChildren<MonoBehaviour>(includeInactive: true)
				where (bool)c && (c.GetType().Name.Contains("Localize") || c.GetType().Name.Contains("Condition"))
				select c).ToList())
			{
				UnityEngine.Object.DestroyImmediate(item);
			}
			object obj = Activator.CreateInstance(kind, nonPublic: true);
			AccessTools.Field(kind, "selectable").SetValue(obj, componentInChildren);
			Navigation navigation = componentInChildren.navigation;
			navigation.mode = Navigation.Mode.Explicit;
			componentInChildren.navigation = navigation;
			Line line = new Line
			{
				Row = gameObject,
				Button = componentInChildren,
				Entry = obj,
				Words = gameObject.GetComponentsInChildren<Text>(includeInactive: true),
				Do = act,
				Wanted = wanted,
				Says = says
			};
			Text[] words = line.Words;
			for (int num = 0; num < words.Length; num++)
			{
				words[num].horizontalOverflow = HorizontalWrapMode.Overflow;
			}
			lines.Add(line);
			return line;
		}
	}

	private static Transform Row(Transform t, int many)
	{
		while ((bool)t.parent && t.parent.GetComponentsInChildren<PauseMenuButton>(includeInactive: true).Length < Mathf.Min(many, 3))
		{
			t = t.parent;
		}
		return t;
	}

	public static bool Pressed(PauseMenuButton b)
	{
		if (!Versus.On || !b.interactable)
		{
			return true;
		}
		Action action = ((b == leave) ? new Action(Versus.Leave) : lines.FirstOrDefault((Line l) => l.Button == b)?.Do);
		if (action == null)
		{
			return true;
		}
		if ((bool)b.flashEffect)
		{
			b.flashEffect.ResetTrigger("Flash");
			b.flashEffect.SetTrigger("Flash");
		}
		b.ForceDeselect();
		Traverse.Create(b).Method("PlaySubmitSound").GetValue();
		Game.Instance.StartCoroutine(Then(action));
		return false;
	}

	public static IEnumerator Then(Action act)
	{
		if (!going)
		{
			going = true;
			GameManager gm = GameManager.instance;
			gm.StartCoroutine(gm.PauseGameToggle(playSound: false));
			float t = Time.unscaledTime;
			while ((gm.isPaused || Time.timeScale < 0.9f || (Game.Instance.AtBench && !Game.CanTravel())) && Time.unscaledTime - t < 1.5f)
			{
				yield return null;
			}
			yield return null;
			going = false;
			if (gm.isPaused)
			{
				Game.Log.LogWarning("the pause menu didn't close");
			}
			else
			{
				act();
			}
		}
	}
}
