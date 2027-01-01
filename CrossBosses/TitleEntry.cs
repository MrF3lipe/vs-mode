using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CrossBosses;

internal static class TitleEntry
{
	public const string Name = "VS Mode";

	private static MenuButton? button;

	private static float next;

	public static void Update()
	{
		if (Time.unscaledTime < next)
		{
			return;
		}
		next = Time.unscaledTime + 0.25f;
		if (SceneManager.GetActiveScene().name != "Menu_Title")
		{
			return;
		}
		UIManager instance = UIManager.instance;
		if ((object)instance == null || !instance)
		{
			return;
		}
		MainMenuOptions mainMenuButtons = instance.mainMenuButtons;
		if ((object)mainMenuButtons == null || !mainMenuButtons || !mainMenuButtons.startButton)
		{
			return;
		}
		try
		{
			if (!button)
			{
				Make(instance, mainMenuButtons);
			}
			else
			{
				Tie(mainMenuButtons);
			}
		}
		catch (Exception arg)
		{
			next = Time.unscaledTime + 20f;
			Game.Log.LogError($"No entry on the title screen: {arg}");
		}
	}

	private static void Make(UIManager ui, MainMenuOptions list)
	{
		Transform transform = Row(list.startButton.transform);
		Transform parent = transform.parent;
		Transform transform2 = parent.Find("VS Mode entry");
		if ((object)transform2 != null)
		{
			UnityEngine.Object.DestroyImmediate(transform2.gameObject);
		}
		GameObject copy = UnityEngine.Object.Instantiate(transform.gameObject, parent);
		copy.name = "VS Mode entry";
		copy.transform.SetSiblingIndex(transform.GetSiblingIndex() + 1);
		button = copy.GetComponentInChildren<MenuButton>(includeInactive: true);
		EventTrigger[] componentsInChildren = copy.GetComponentsInChildren<EventTrigger>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].triggers.RemoveAll((EventTrigger.Entry e) =>
			{
				EventTriggerType eventID = e.eventID;
				return (eventID == EventTriggerType.PointerClick || (uint)(eventID - 15) <= 1u) ? true : false;
			});
		}
		foreach (MonoBehaviour item in (from c in copy.GetComponentsInChildren<MonoBehaviour>(includeInactive: true)
			where (bool)c && (c.GetType().Name.Contains("Localize") || c.GetType().Name.Contains("Condition"))
			select c).ToList())
		{
			UnityEngine.Object.DestroyImmediate(item);
		}
		Text[] componentsInChildren2 = copy.GetComponentsInChildren<Text>(includeInactive: true);
		foreach (Text text in componentsInChildren2)
		{
			text.text = "VS Mode";
			text.color = new Color(1f, 0.52f, 0.46f, text.color.a);
			text.horizontalOverflow = HorizontalWrapMode.Overflow;
		}
		button.OnSubmitPressed = new UnityEvent();
		button.OnSubmitPressed.AddListener(Versus.Enter);
		button.interactable = true;
		copy.SetActive(value: true);
		if (!parent.GetComponent<LayoutGroup>())
		{
			List<Transform> list2 = (from index in Enumerable.Range(0, parent.childCount)
				select parent.GetChild(index) into t
				where t != copy.transform && (bool)t.GetComponentInChildren<MenuButton>(includeInactive: true)
				orderby t.localPosition.y descending
				select t).ToList();
			int num = list2.IndexOf(transform);
			float num2 = ((num + 1 < list2.Count) ? (list2[num].localPosition.y - list2[num + 1].localPosition.y) : 60f);
			copy.transform.localPosition = transform.localPosition + Vector3.down * num2;
			foreach (Transform item2 in list2.Skip(num + 1))
			{
				item2.localPosition += Vector3.down * num2;
			}
		}
		Tie(list);
		Game.Log.LogInfo("VS Mode is on the title screen, under " + transform.name + " in " + parent.name + " (" + string.Join("+", from c in parent.GetComponents<Component>()
			select c.GetType().Name) + "): " + string.Join(", ", from index in Enumerable.Range(0, parent.childCount)
			select parent.GetChild(index).name));
	}

	private static Transform Row(Transform t)
	{
		while ((bool)t.parent && t.parent.GetComponentsInChildren<MenuButton>(includeInactive: true).Length < 3)
		{
			t = t.parent;
		}
		return t;
	}

	private static void Tie(MainMenuOptions list)
	{
		MenuButton startButton = list.startButton;
		Navigation navigation = startButton.navigation;
		if (!(navigation.selectOnDown == button) && !(navigation.selectOnDown == null))
		{
			Selectable selectOnDown = navigation.selectOnDown;
			navigation.mode = Navigation.Mode.Explicit;
			navigation.selectOnDown = button;
			startButton.navigation = navigation;
			Navigation navigation2 = button.navigation;
			navigation2.mode = Navigation.Mode.Explicit;
			navigation2.selectOnUp = startButton;
			navigation2.selectOnDown = selectOnDown;
			button.navigation = navigation2;
			Navigation navigation3 = selectOnDown.navigation;
			navigation3.mode = Navigation.Mode.Explicit;
			navigation3.selectOnUp = button;
			selectOnDown.navigation = navigation3;
		}
	}

	public static IEnumerator Fade()
	{
		UIManager instance = UIManager.instance;
		GameManager.instance.inputHandler.StopUIInput();
		instance.StartCoroutine(Traverse.Create(instance).Method("FadeOutSprite", instance.gameTitle).GetValue<IEnumerator>());
		if ((bool)instance.subtitleFSM)
		{
			instance.subtitleFSM.SendEvent("FADE OUT");
		}
		yield return instance.StartCoroutine(instance.FadeOutCanvasGroup(instance.mainMenuScreen));
	}

	public static void Close()
	{
		if ((bool)button)
		{
			UnityEngine.Object.Destroy((Row(button.transform).name == "VS Mode entry") ? Row(button.transform).gameObject : button.gameObject);
		}
		button = null;
	}
}
