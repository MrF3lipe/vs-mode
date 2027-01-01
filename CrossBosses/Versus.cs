using System;
using System.Collections;
using System.IO;
using System.Reflection;
using BepInEx;
using GlobalEnums;
using HarmonyLib;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CrossBosses;

internal static class Versus
{
	public static bool Arriving;

	private const int Slot = 5;

	private const string Marker = "crossbosses respawn";

	private static bool freely;

	private static bool entering;

	public static bool On { get; private set; }

	private static string Profile
	{
		get
		{
			string path = Path.Combine(Paths.BepInExRootPath, "vsmode", "CrossBosses.profile.json");
			if (File.Exists(path))
			{
				return File.ReadAllText(path);
			}
			using Stream stream = typeof(Versus).Assembly.GetManifestResourceStream("CrossBosses.profile.json");
			if (stream == null)
			{
				throw new FileNotFoundException("neither inside the mod nor as a file");
			}
			using StreamReader streamReader = new StreamReader(stream);
			return streamReader.ReadToEnd();
		}
	}

	public static bool AtTitle
	{
		get
		{
			if (On)
			{
				return false;
			}
			GameManager silentInstance = GameManager.SilentInstance;
			if (!silentInstance || SceneManager.GetActiveScene().name != "Menu_Title" || silentInstance.IsInSceneTransition)
			{
				return false;
			}
			UIManager ui = silentInstance.ui;
			if ((bool)ui && ui.uiState == UIState.MAIN_MENU_HOME)
			{
				return ui.menuState == MainMenuState.MAIN_MENU;
			}
			return false;
		}
	}

	public static bool Leaving { get; private set; }

	public static bool Free
	{
		get
		{
			if (On)
			{
				return Game.Instance.AtBench;
			}
			return false;
		}
	}

	public static void Enter()
	{
		if (AtTitle && !entering)
		{
			entering = true;
			Game.Instance.StartCoroutine(Go());
		}
	}

	private static IEnumerator Go()
	{
		try
		{
			yield return TitleEntry.Fade();
			Arriving = true;
			Loading.Open();
			while (Loading.On && !Loading.Shut)
			{
				yield return null;
			}
			yield return null;
			if (AtTitle || !On)
			{
				Begin();
			}
		}
		finally
		{
			entering = false;
		}
	}

	public static void Begin()
	{
		SaveGameData saveGameData;
		try
		{
			saveGameData = SaveDataUtility.DeserializeSaveData<SaveGameData>(Profile);
		}
		catch (Exception ex)
		{
			Game.Log.LogWarning("no profile, starting from an empty world: " + ex.Message);
			saveGameData = new SaveGameData();
		}
		PlayerData playerData = saveGameData.playerData;
		playerData.respawnScene = Native.Exact(Native.Bench.Room);
		playerData.respawnMarkerName = "crossbosses respawn";
		playerData.respawnType = 0;
		playerData.atBench = false;
		playerData.permadeathMode = PermadeathModes.Off;
		On = (Arriving = true);
		Game.Instance.BeginSession();
		Game.Log.LogInfo("starting a session from the title screen");
		GameManager.instance.LoadGameFromUI(5, saveGameData);
	}

	public static void Leave()
	{
		Leaving = true;
		if ((bool)HeroController.SilentInstance)
		{
			HeroController.instance.IgnoreInput();
		}
		GameManager.instance.ReturnToMainMenuNoSave();
	}

	public static void Ended()
	{
		if (On)
		{
			Game.Log.LogInfo("session over");
		}
		On = (Arriving = (Leaving = false));
		Loading.Close();
	}

	public static void PlaceMarker(Scene scene, Vector2 at)
	{
		GameObject gameObject = new GameObject("crossbosses respawn");
		gameObject.SetActive(value: false);
		SceneManager.MoveGameObjectToScene(gameObject, scene);
		gameObject.transform.position = at;
		RespawnMarker respawnMarker = gameObject.AddComponent<RespawnMarker>();
		respawnMarker.respawnFacingRight = true;
		string[] array = new string[2] { "customFadeDuration", "overrideMapZone" };
		foreach (string name in array)
		{
			FieldInfo fieldInfo = AccessTools.Field(typeof(RespawnMarker), name);
			if (fieldInfo.GetValue(respawnMarker) == null)
			{
				fieldInfo.SetValue(respawnMarker, Activator.CreateInstance(fieldInfo.FieldType));
			}
		}
		gameObject.SetActive(value: true);
	}

	public static void Update()
	{
		if (Free != freely)
		{
			CheatManager.CanChangeEquipsAnywhere = (freely = !freely);
			if (freely)
			{
				PlayerData.instance.disablePause = (PlayerData.instance.disableSaveQuit = (PlayerData.instance.disableInventory = false));
			}
		}
	}

	internal static void CloseInventory()
	{
		InventoryPaneList inventoryPaneList = UnityEngine.Object.FindAnyObjectByType<InventoryPaneList>(FindObjectsInactive.Include);
		if ((bool)inventoryPaneList)
		{
			PlayMakerFSM.FindFsmOnGameObject(inventoryPaneList.gameObject, "Inventory Control")?.SendEvent("CLOSE");
		}
	}

	public static IEnumerator OpenInventory()
	{
		yield return new WaitForSecondsRealtime(0.2f);
		InventoryPaneList inventoryPaneList = UnityEngine.Object.FindAnyObjectByType<InventoryPaneList>(FindObjectsInactive.Include);
		PlayMakerFSM script = (inventoryPaneList ? PlayMakerFSM.FindFsmOnGameObject(inventoryPaneList.gameObject, "Inventory Control") : null);
		if (!script)
		{
			Game.Log.LogWarning("no inventory found");
			yield break;
		}
		script.FsmVariables.FindFsmEnum("Button Shortcut").Value = InventoryShortcutButtons.Tools;
		script.SendEvent("BUTTON PRESSED");
		yield return new WaitForSecondsRealtime(0.5f);
		Game.Log.LogInfo($"inventory asked for: open {PlayerData.instance.isInventoryOpen}, step {script.ActiveStateName}");
		if (!PlayerData.instance.isInventoryOpen)
		{
			Note.Say("Open your inventory with its usual key to choose.", 4f);
		}
	}

	internal static bool Respawn(ref string scene, ref string marker)
	{
		if (!On)
		{
			return true;
		}
		scene = Native.Exact(Native.Bench.Room);
		marker = "crossbosses respawn";
		return false;
	}
}
