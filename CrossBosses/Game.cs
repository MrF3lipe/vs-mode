using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BepInEx.Configuration;
using BepInEx.Logging;
using GlobalEnums;
using HarmonyLib;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.SceneManagement;
using UnitySceneRepacker;

namespace CrossBosses;

public class Game : LiveMod
{
	internal static Game Instance = null;

	private readonly Harmony harmony = new Harmony("local.crossbosses.live");

	private ConfigEntry<string> fight;

	private ConfigEntry<bool> showHealth;

	private bool wasKnight;

	private static readonly ArenaSpace MantisPlatform = new ArenaSpace(21f, 39f, 6f, 18f);

	private readonly AllyCalls allies = new AllyCalls();

	private SelectScreen menu;

	private Stage stage;

	private SelectScreen.Step? reopen;

	private GameObject? shelf;

	private bool preparing;

	private ConfigEntry<float> healthScale;

	private RepackedAssets? helpers;

	private readonly Dictionary<string, (RepackedAssets package, RepackedScene scene)> rooms = new Dictionary<string, (RepackedAssets, RepackedScene)>();

	private const string ReturnDoor = "door_crossbosses";

	private string homeScene = "";

	private Vector3 homePosition;

	private bool homeFacingRight;

	private readonly ArenaMusic music = new ArenaMusic();

	private Remote remote;

	private BossSceneController? judge;

	private CustomSceneManager? homeManager;

	private AudioMixerSnapshot? actorSnap;

	private AudioMixerSnapshot? enviroSnap;

	private AudioMixerSnapshot? atmosSnap;

	private AudioMixerSnapshot? shadeSnap;

	private GameObject? borderPrefab;

	private bool leaving;

	private bool again;

	private bool viaBench;

	private bool toBench;

	private bool fromHk;

	internal bool HealOnReturn;

	private string? lost;

	internal const string StartDoor = "door_crossbosses_start";

	private const string NativeDoor = "door_crossbosses_start";

	private float unfinished;

	private bool finishing;

	private int watches;

	private Vector3 stood;

	private float astray;

	private readonly List<GameObject> owners = new List<GameObject>();

	internal static ManualLogSource Log => Loader.Log;

	private static ManualLogSource Logger => Loader.Log;

	internal ArenaMusic Music => music;

	internal Tour Tour { get; private set; }

	internal string Arrived { get; private set; } = "";

	internal List<HealthManager> Bosses { get; private set; } = new List<HealthManager>();

	internal ArenaSpace Ground { get; private set; }

	internal bool AtBench
	{
		get
		{
			if (Native.Current == Native.Bench && Arrived == Native.Bench.Key)
			{
				return !leaving;
			}
			return false;
		}
	}

	internal bool Leaving => leaving;

	internal Stage Match => stage;

	internal static bool InArena
	{
		get
		{
			if (!Versus.On && !Native.Underway)
			{
				return InHk;
			}
			return true;
		}
	}

	internal static bool InHk
	{
		get
		{
			for (int i = 0; i < SceneManager.sceneCount; i++)
			{
				if (Fights.Has(SceneManager.GetSceneAt(i).name))
				{
					return true;
				}
			}
			return false;
		}
	}

	internal bool Fighting
	{
		get
		{
			if (!leaving && Arrived != "")
			{
				return Arrived != Native.Bench.Key;
			}
			return false;
		}
	}

	internal bool Preparing => preparing;

	internal bool Covered
	{
		get
		{
			if (menu.Open)
			{
				return !menu.Settled;
			}
			return false;
		}
	}

	internal bool Between
	{
		get
		{
			if (Versus.On && !preparing && !menu.Open)
			{
				if ((!leaving || !GameManager.SilentInstance || !GameManager.instance.IsInSceneTransition) && (!toBench || !leaving) && !again)
				{
					return Versus.Leaving;
				}
				return true;
			}
			return false;
		}
	}

	internal bool Choosing => menu.Open;

	internal bool Turning => menu.Fading;

	internal AllyCalls Allies => allies;

	internal bool ShowsHealth
	{
		get
		{
			return showHealth.Value;
		}
		set
		{
			showHealth.Value = value;
		}
	}

	internal string Opponent
	{
		get
		{
			return fight.Value;
		}
		set
		{
			fight.Value = value;
		}
	}

	internal float BossHealth
	{
		get
		{
			return healthScale.Value;
		}
		set
		{
			healthScale.Value = value;
		}
	}

	public override bool Busy
	{
		get
		{
			if (!InArena && !leaving && !preparing && !menu.Open && !Tour.Running)
			{
				Remote remote = this.remote;
				if (remote == null || !remote.Running)
				{
					if ((bool)GameManager.SilentInstance)
					{
						return GameManager.SilentInstance.IsInSceneTransition;
					}
					return false;
				}
			}
			return true;
		}
	}

	internal bool Equipping { get; private set; }

	internal static bool IsMantis(string? scene)
	{
		if (scene == "GG_Mantis_Lords" || scene == "GG_Mantis_Lords_V")
		{
			return true;
		}
		return false;
	}

	public override void Setup()
	{
		Instance = this;
		Tour = new Tour(this);
		remote = new Remote(this);
		menu = new SelectScreen(this);
		stage = new Stage(this);
		ConfigFile settings = Loader.Settings;
		OldGame.Bind(settings);
		Dictionary<ConfigDefinition, string> value = Traverse.Create(settings).Property("OrphanedEntries").GetValue<Dictionary<ConfigDefinition, string>>();
		if (value != null)
		{
			foreach (ConfigDefinition item in value.Keys.Where((ConfigDefinition k) =>
			{
				switch (k.Key)
				{
				case "MenuKey":
				case "RepeatKey":
				case "AlsoInSaves":
					return true;
				default:
					return false;
				}
			}).ToList())
			{
				value.Remove(item);
			}
		}
		fight = settings.Bind("Fight", "Fight", "GG_Mantis_Lords_V", "The arena chosen in the menu.");
		if (!Exists(fight.Value))
		{
			fight.Value = (OldGame.Here ? "GG_Mantis_Lords_V" : "SS_Lace");
		}
		Fighters.Bind(settings);
		Rules.Bind(settings);
		Guest.Bind(settings);
		Sizes.Bind(settings);
		Arenas.Bind(settings);
		PvpConfig.Bind(settings);
		PvpBindings.Bind(settings);
		PvpManager.Init(this);
		showHealth = settings.Bind("Fight", "ShowBossHealth", defaultValue: false, "Shows the opponent's name and health, and the time, at the top right. Also under Rules.");
		Loadout.Everything = settings.Bind("Fight", "EverythingUnlocked", defaultValue: true, "True: every ability, tool, crest and charm, fully upgraded, in fights and at the mod's bench. False: what your save has. Your save stays as it is either way.");
		healthScale = settings.Bind("Balance", "HealthMultiplier", 1f, "Multiplies every boss's health.");
		helpers = (OldGame.Here ? UnitySceneRepackerPlugin.RepackedAssets(OldGame.Folder, "cb_allies") : null);
		List<Ally> team = Fighters.Helpers.Select((Func<Fighter, Ally>)((Fighter f) => new Friend(f))).ToList();
		After("Hornet", new Ally[2]
		{
			new Shakra(),
			new Garmond()
		});
		if (helpers != null)
		{
			After("Quirrel", new Ally[1]
			{
				new Cloth(helpers)
			});
		}
		allies.Bind(settings, team);
		shelf = new GameObject("CrossBosses shelf");
		shelf.SetActive(value: false);
		UnityEngine.Object.DontDestroyOnLoad(shelf);
		harmony.PatchAll(typeof(Game).Assembly);
		RoomLoaded.Told += OnSceneLoaded;
		GameManager.SceneTransitionBegan += Native.Changing;
		try
		{
			RestoreHerScripts();
		}
		catch (Exception arg)
		{
			Logger.LogError($"Hornet's scripts couldn't be checked: {arg}");
		}
		Application.logMessageReceived += Tour.Heard;
		void After(string who, Ally[] more)
		{
			team.InsertRange(team.FindIndex((Ally a) => a.Setting == who) + 1, more);
		}
	}

	private void RestoreHerScripts()
	{
		HeroController silentInstance = HeroController.SilentInstance;
		if (!silentInstance)
		{
			return;
		}
		PlayMakerFSM[] componentsInChildren = silentInstance.GetComponentsInChildren<PlayMakerFSM>(includeInactive: true);
		foreach (PlayMakerFSM playMakerFSM in componentsInChildren)
		{
			FsmState[] fsmStates = playMakerFSM.FsmStates;
			foreach (FsmState fsmState in fsmStates)
			{
				if (!fsmState.Actions.Any((FsmStateAction a) => a is MissingAction))
				{
					continue;
				}
				List<bool> value = Traverse.Create(fsmState.ActionData).Field("actionEnabled").GetValue<List<bool>>();
				for (int num = 0; num < fsmState.Actions.Length && num < value.Count; num++)
				{
					if (fsmState.Actions[num] is MissingAction)
					{
						fsmState.Actions[num].Enabled = value[num];
					}
				}
			}
			bool flag = playMakerFSM.FsmName != "ProxyFSM";
			if (!flag)
			{
				string activeStateName = playMakerFSM.ActiveStateName;
				bool flag2 = ((activeStateName == "Healed Max" || activeStateName == "Respawn") ? true : false);
				flag = !flag2;
			}
			if (!flag)
			{
				Logger.LogInfo("Hornet's announcer was stuck at " + playMakerFSM.ActiveStateName + "; freed");
				playMakerFSM.SetState("Idle");
				EventRegister.SendEvent(EventRegisterEvents.HealthUpdate);
			}
		}
	}

	private void Start()
	{
		KnightMod.Connect(harmony);
		StartCoroutine(Paint.Fetch(SelectScreen.Everyone));
		StartCoroutine(Arenas.Fetch());
		StartCoroutine(Armour.Deal());
		helpers?.Prepare();
		if (Fights.Has(fight.Value))
		{
			Room(fight.Value).package.Prepare();
		}
	}

	internal static bool Offers(string key)
	{
		if (!Fights.Has(key))
		{
			return Native.Find(key) != null;
		}
		return OldGame.Here;
	}

	private static bool Exists(string key)
	{
		return Offers(key);
	}

	internal static string Title(string key)
	{
		Native.Fight fight = Native.Find(key);
		if (fight == null)
		{
			return Fights.Name(key);
		}
		return fight.Name;
	}

	private void Update()
	{
		Guest.Steady();
		KnightMod.Look();
		KnightMod.Update();
		Sizes.Update();
		Display.Update();
		Orb.Update();
		remote.Update();
		Paint.Update();
		Loading.Update();
		MenuMusic.Keep();
		menu.Update();
		stage.Update();
		Versus.Update();
		TitleEntry.Update();
		PvpManager.Update();
		SelectScreen.Step? step = reopen;
		if (step.HasValue)
		{
			SelectScreen.Step valueOrDefault = step.GetValueOrDefault();
			if (!Equipping && !PlayerData.instance.isInventoryOpen)
			{
				if (!AtBench)
				{
					reopen = null;
				}
				else if (CanTravel())
				{
					reopen = null;
					menu.Show(valueOrDefault);
				}
			}
		}
		CatchUnfinishedReturn();
		if (allies.Active)
		{
			if (leaving || !InArena)
			{
				allies.End();
			}
			else
			{
				allies.Update();
			}
		}
	}

	private void Pressed(bool open)
	{
		if (menu.Open)
		{
			menu.Hide();
		}
		else if (AtBench && PlayerData.instance.isInventoryOpen)
		{
			if (!Equipping)
			{
				SelectScreen.Step valueOrDefault = reopen.GetValueOrDefault();
				if (!reopen.HasValue)
				{
					valueOrDefault = SelectScreen.Step.Fighter;
					reopen = valueOrDefault;
				}
				Versus.CloseInventory();
			}
		}
		else if (InArena && !AtBench)
		{
			ReturnHome("key pressed");
		}
		else if (!CanTravel())
		{
			Note.Say(AtBench ? "Get up first, then choose your fight." : "Stand still in a normal room first, not on a bench.");
		}
		else if (open)
		{
			menu.Show();
		}
		else
		{
			StartCoroutine(Begin());
		}
	}

	internal void LeaveFight(bool same)
	{
		if (Tour.Running)
		{
			Tour.Stop();
		}
		else
		{
			if (menu.Open || preparing || Defeat.Now)
			{
				return;
			}
			if (AtBench)
			{
				if (CanTravel())
				{
					menu.Show();
				}
				else
				{
					Note.Say("Get up first, then choose your fight.");
				}
				return;
			}
			HealOnReturn = true;
			ReturnHome(same ? "the same fight again" : "another fight");
			if (leaving)
			{
				again = true;
				Defeat.Rematch = same;
			}
		}
	}

	private void OnGUI()
	{
		GUI.depth = 5;
		allies.Draw();
		stage.Shade();
		stage.Announced();
		menu.Draw();
		stage.Draw();
		Note.Draw();
		Loading.Draw();
		remote.Draw();
	}

	internal void OpenMenu()
	{
		menu.Show();
	}

	internal void Choose(Fighter who)
	{
		Fighters.Chosen = who;
		Logger.LogInfo("chosen: " + who.Name);
		if (AtBench)
		{
			Costume wear = who.Wear;
			if (wear != null && !wear.Ready)
			{
				Fighters.Become(who);
			}
			else
			{
				StartCoroutine(ChangeInto(who));
			}
		}
	}

	internal void Practise()
	{
		Note.Say("Pause to choose a fight", 5f);
		Costume wear = Fighters.Chosen.Wear;
		StartCoroutine((wear != null && !wear.Ready) ? Loading.While(ChangeInto(Fighters.Chosen)) : ChangeInto(Fighters.Chosen));
	}

	private IEnumerator ChangeInto(Fighter who)
	{
		yield return LoadFighter(who);
		if (AtBench && Fighters.Chosen == who && !Versus.Arriving)
		{
			KnightMod.Swap(who);
		}
	}

	internal IEnumerator LoadFighter(Fighter who)
	{
		Costume body = who.Wear;
		if (body == null || body.Ready)
		{
			yield break;
		}
		if (body.Fetching)
		{
			float since = Time.unscaledTime;
			while (body.Fetching && Time.unscaledTime - since < 40f)
			{
				yield return null;
			}
			if (!body.Ready)
			{
				lost = who.Name + " can't come this time. Please choose somebody else.";
			}
			yield break;
		}
		Note.Working++;
		yield return null;
		yield return null;
		float began = Time.realtimeSinceStartup;
		Exception problem = null;
		yield return Safely(body.Load(shelf.transform), (Exception e) =>
		{
			problem = e;
		});
		Note.Working--;
		if (problem == null)
		{
			Logger.LogInfo($"{who.Name} ready in {Time.realtimeSinceStartup - began:F1}s");
			Channels.Join(who.Name);
			yield break;
		}
		Logger.LogError($"{who.Name} can't come: {problem}");
		body.Drop();
		lost = who.Name + " can't come this time. Please choose somebody else.";
		Note.Say(lost, 5f);
	}

	internal void Swapped()
	{
		if (AtBench)
		{
			Fighters.Chosen = Fighters.Now;
		}
	}

	internal void Equip(SelectScreen.Step back)
	{
		menu.Hide();
		StartCoroutine(EquipThen(back));
	}

	private IEnumerator EquipThen(SelectScreen.Step back)
	{
		Equipping = true;
		yield return new WaitForSecondsRealtime(0.3f);
		yield return Versus.OpenInventory();
		Equipping = false;
		if (PlayerData.instance.isInventoryOpen)
		{
			reopen = back;
		}
	}

	internal void CallAlly(int number)
	{
		allies.CallNumber(number);
	}

	internal void Setting(string key, string value)
	{
		bool saveOnConfigSet = Loader.Settings.SaveOnConfigSet;
		Loader.Settings.SaveOnConfigSet = false;
		try
		{
			ConfigEntryBase configEntryBase = (from k in Loader.Settings.Keys
				where k.Key == key
				select Loader.Settings[k]).FirstOrDefault();
			if (configEntryBase == null)
			{
				Remote.Note("no setting " + key);
			}
			else
			{
				configEntryBase.SetSerializedValue(value);
			}
		}
		finally
		{
			Loader.Settings.SaveOnConfigSet = saveOnConfigSet;
		}
	}

	internal bool Command(string[] words)
	{
		if (words[0] == "bench")
		{
			GoToBench();
			return true;
		}
		if (words[0] == "title")
		{
			Versus.Leave();
			return true;
		}
		if (words[0] == "equip")
		{
			Equip(SelectScreen.Step.Ready);
			return true;
		}
		if (words[0] == "fight")
		{
			StartCoroutine(Begin());
			return true;
		}
		if (words[0] == "swap")
		{
			KnightMod.Swap(KnightMod.Active ? Fighters.Other : Fighters.Knight);
			return true;
		}
		Fighter who;
		if (words[0] == "wear")
		{
			who = Fighters.All.First((Fighter f) => f.Key == words[1]);
			StartCoroutine(Put());
			return true;
		}
		if (words[0] == "choose")
		{
			Choose(Fighters.All.First((Fighter f) => f.Key == words[1]));
			return true;
		}
		if (words[0] != "menu")
		{
			return false;
		}
		if (words.Length > 1 && words[1] == "off")
		{
			menu.Hide();
		}
		else
		{
			menu.Show((words.Length > 1) ? ((SelectScreen.Step)int.Parse(words[1])) : SelectScreen.Step.Fighter);
		}
		return true;
		IEnumerator Put()
		{
			yield return LoadFighter(who);
			Fighters.Become(who);
		}
	}

	internal IEnumerator Introduce()
	{
		foreach (Ally ally in allies.Slots.Select((AllyCalls.Slot s) => s.Who).Where((Ally a) =>
		{
			if (!a.Picture.StartsWith("Ally_"))
			{
				if (a is Friend friend3)
				{
					Fighter who2 = friend3.Who;
					if (who2 != null && who2.Double != null)
					{
						goto IL_002e;
					}
				}
				return false;
			}
			goto IL_002e;
			IL_002e:
			return !Paint.Portrait(a.Picture);
		}).ToList())
		{
			if (ally is Friend friend)
			{
				Fighter who = friend.Who;
				if (who != null && who.Double != null && (bool)Fighters.Face(who))
				{
					continue;
				}
			}
			Exception problem = null;
			if (!ally.Ready)
			{
				yield return Safely(ally.Load(shelf.transform), (Exception e) =>
				{
					problem = e;
				});
			}
			if (problem != null)
			{
				Logger.LogWarning("no picture of " + ally.Name + ": " + problem.Message);
				continue;
			}
			if (ally is Friend friend2)
			{
				Fighters.Face(friend2.Who);
			}
			else
			{
				Paint.Meet(ally.Picture, ally.Body);
			}
			yield return null;
		}
	}

	internal IEnumerator LoadAllies()
	{
		foreach (Ally ally in (from s in allies.Team
			where !s.Who.Ready
			select s.Who).ToList())
		{
			yield return null;
			yield return null;
			float began = Time.realtimeSinceStartup;
			Exception problem = null;
			yield return Safely(ally.Load(shelf.transform), (Exception e) =>
			{
				problem = e;
			});
			if (problem == null)
			{
				Logger.LogInfo($"{ally.Name} ready in {Time.realtimeSinceStartup - began:F1}s");
				Channels.Join(ally.Name);
				continue;
			}
			Logger.LogError($"{ally.Name} can't come: {problem}");
			ally.Release();
			if (ally is Friend friend)
			{
				friend.Who.Self?.Drop();
			}
			Note.Say(ally.Name + " can't come this time. See the log.", 4f);
		}
	}

	internal IEnumerator Begin()
	{
		if (preparing)
		{
			yield break;
		}
		preparing = true;
		float since = Time.unscaledTime;
		while (Versus.Arriving && Time.unscaledTime - since < 60f)
		{
			if (!stage.Card)
			{
				stage.Announce(Guest.Arrange(fight.Value, Guest.Second.Value, Arenas.Choice));
			}
			yield return null;
		}
		Guest.Plan plan = Guest.Arrange(fight.Value, Guest.Second.Value, Arenas.Choice);
		if (!stage.Card)
		{
			stage.Announce(plan);
		}
		Defeat.Rematch = false;
		yield return new WaitForSecondsRealtime(0.4f);
		lost = null;
		yield return LoadFighter(Fighters.Chosen);
		if (PvpManager.Enabled)
		{
			foreach (Fighter p2f in PvpManager.P2LoadOrder())
			{
				if (p2f.Self != null && !p2f.Self.Ready)
				{
					yield return Safely(p2f.Self.Load(shelf.transform), delegate(Exception e) { Logger.LogError($"[LocalPvP] P2 {p2f.Name} load failed: {e}"); });
				}
				if (PvpManager.ReadyP2() != null && p2f.Self != null && p2f.Self.Ready)
				{
					break;
				}
			}
			plan.Guests = Array.Empty<Guest.Who>();
		}
		if (lost != null)
		{
			preparing = false;
			Refuse(lost);
			yield break;
		}
		if (!PvpManager.Enabled)
		{
			yield return LoadAllies();
		}
		yield return PrepareRoom(plan.Host);
		Guest.Who[] guests = plan.Guests;
		foreach (Guest.Who who in guests)
		{
			yield return PrepareRoom(who.Key);
		}
		if (lost != null)
		{
			preparing = false;
			Refuse(lost);
			yield break;
		}
		since = Time.unscaledTime;
		while ((!CanTravel() || !KnightMod.Settled) && Time.unscaledTime - since < 2f)
		{
			yield return null;
		}
		preparing = false;
		if (CanTravel())
		{
			Travel(plan);
		}
		else
		{
			stage.Drop();
		}
		if (!GameManager.instance.IsInSceneTransition)
		{
			Refuse("");
		}
	}

	private void Refuse(string why)
	{
		stage.Drop();
		if (why != "")
		{
			Note.Say(why, 6f);
		}
		if (Versus.On && AtBench)
		{
			menu.Show();
		}
	}

	private (RepackedAssets package, RepackedScene scene) Room(string room)
	{
		if (rooms.TryGetValue(room, out (RepackedAssets, RepackedScene) value))
		{
			return value;
		}
		RepackedAssets repackedAssets = UnitySceneRepackerPlugin.RepackedAssets(OldGame.Folder, "cb_" + room.ToLowerInvariant());
		return rooms[room] = (repackedAssets, repackedAssets.RequestScene(room));
	}

	internal IResourceLocation Where(string room)
	{
		return Room(room).scene.Locate();
	}

	internal IEnumerator PrepareRoom(string room)
	{
		if (Native.Find(room) != null)
		{
			yield break;
		}
		RepackedAssets package = Room(room).package;
		package.Prepare();
		Traverse state = Traverse.Create(package).Field("processing");
		float began = Time.realtimeSinceStartup;
		while (Time.realtimeSinceStartup - began < 60f && !Traverse.Create(state.GetValue()).Property("IsDone").GetValue<bool>())
		{
			yield return null;
		}
		if (Traverse.Create(state.GetValue()).Property("Status").GetValue<AsyncOperationStatus>() != AsyncOperationStatus.Succeeded)
		{
			lost = Title(room) + " can't be read from your copy of Hollow Knight. Please choose another fight.";
			rooms.Remove(room);
			Logger.LogError(room + " can't be converted: " + Traverse.Create(state.GetValue()).Property("OperationException").GetValue<Exception>()?.Message);
			try
			{
				package.Dispose();
				yield break;
			}
			catch
			{
				yield break;
			}
		}
		Logger.LogInfo($"{room} prepared in {Time.realtimeSinceStartup - began:F1}s");
	}

	internal static IEnumerator Safely(IEnumerator steps, Action<Exception> onError)
	{
		Stack<IEnumerator> inside = new Stack<IEnumerator>();
		inside.Push(steps);
		while (inside.Count > 0)
		{
			bool flag;
			object obj;
			try
			{
				flag = inside.Peek().MoveNext();
				obj = (flag ? inside.Peek().Current : null);
			}
			catch (Exception obj2)
			{
				onError(obj2);
				foreach (IEnumerator item2 in inside)
				{
					try
					{
						(item2 as IDisposable)?.Dispose();
					}
					catch
					{
					}
				}
				break;
			}
			if (!flag)
			{
				inside.Pop();
			}
			else if (obj is IEnumerator item)
			{
				inside.Push(item);
			}
			else
			{
				yield return obj;
			}
		}
	}

	internal static bool CanTravel()
	{
		GameManager silentInstance = GameManager.SilentInstance;
		HeroController silentInstance2 = HeroController.SilentInstance;
		if ((bool)silentInstance && (bool)silentInstance2 && silentInstance.IsGameplayScene() && !silentInstance.IsInSceneTransition && !silentInstance.isPaused && !silentInstance2.cState.dead && (KnightMod.Active ? KnightMod.AcceptsInput : silentInstance2.acceptingInput) && !PlayerData.instance.atBench)
		{
			return !PlayerData.instance.isInventoryOpen;
		}
		return false;
	}

	internal void Travel(string key)
	{
		Travel(Guest.Arrange(key, ""));
	}

	internal void Travel(Guest.Plan plan)
	{
		Guest.Set(plan);
		string text;
		Native.Fight fight = Native.Find(text = plan.Host);
		if (!CanTravel())
		{
			Note.Say("Stand still in a normal room first, not on a bench.");
			return;
		}
		GameManager instance = GameManager.instance;
		HeroController instance2 = HeroController.instance;
		bool flag = AtBench || Versus.On;
		try
		{
			IResourceLocation sceneResourceLocation = ((fight == null) ? Room(text).scene.Locate() : null);
			if (fight != null)
			{
				text = Native.Exact(fight.Room);
			}
			if (AtBench)
			{
				Loadout.Learn();
			}
			if (!flag)
			{
				homeScene = instance.GetSceneNameString();
				homePosition = instance2.transform.position;
				homeFacingRight = instance2.cState.facingRight;
				wasKnight = KnightMod.Active;
			}
			viaBench = flag;
			toBench = false;
			fromHk = fight == null;
			Native.Current = (Native.Next = fight);
			Native.Leaving = (Native.Quitting = false);
			Native.Underway = true;
			if (fight == null)
			{
				music.Remember();
			}
			Arrived = "";
			Tour.Seen.Clear();
			homeManager = UnityEngine.Object.FindAnyObjectByType<CustomSceneManager>();
			if ((bool)homeManager)
			{
				actorSnap = homeManager.actorSnapshot;
				enviroSnap = homeManager.enviroSnapshot;
				atmosSnap = homeManager.atmosSnapshot;
				shadeSnap = homeManager.shadeSnapshot;
				borderPrefab = homeManager.borderPrefab;
			}
			leaving = (HealOnReturn = false);
			BossSceneController.SetupEvent = ((Fights.Story(text) || fight != null) ? null : new BossSceneController.SetupEventDelegate(SetupBossScene));
			Logger.LogInfo($"travelling to {text}; way back: {homeScene} at {(Vector2)homePosition}");
			instance.BeginSceneTransition(new GameManager.SceneLoadInfo
			{
				SceneName = text,
				SceneResourceLocation = sceneResourceLocation,
				EntryGateName = ((fight == null) ? Fights.Door(text) : ((!fight.At.HasValue) ? fight.Door : "door_crossbosses_start")),
				WaitForSceneTransitionCameraFade = true,
				AlwaysUnloadUnusedAssets = true
			});
			if (fight == null)
			{
				music.Silence();
			}
		}
		catch (Exception arg)
		{
			BossSceneController.SetupEvent = null;
			Logger.LogError($"Travel failed: {arg}");
			if (flag)
			{
				viaBench = (fromHk = false);
				Native.Current = Native.Bench;
			}
			else
			{
				Native.Current = null;
				Native.Underway = false;
			}
		}
	}

	internal void GoToBench()
	{
		Loadout.Everything.Value = true;
		Travel(Native.Bench.Key);
	}

	internal void ReturnHome(string why, Stage.Verdict verdict = Stage.Verdict.None)
	{
		GameManager instance = GameManager.instance;
		if (!leaving && !Defeat.Now && (bool)instance && !instance.IsInSceneTransition && !(homeScene == ""))
		{
			if (Fighting)
			{
				stage.Over(verdict);
				again = Versus.On || verdict != Stage.Verdict.None;
			}
			if (AtBench)
			{
				Loadout.Learn();
			}
			toBench = Versus.On || (viaBench && Native.Current != Native.Bench);
			leaving = true;
			Native.Leaving = !toBench;
			Native.Next = (toBench ? Native.Bench : null);
			string text = (toBench ? Native.Exact(Native.Bench.Room) : homeScene);
			PvpManager.OnArenaLeft();
			Logger.LogInfo("returning to " + text + ": " + why);
			instance.BeginSceneTransition(new GameManager.SceneLoadInfo
			{
				SceneName = text,
				EntryGateName = (toBench ? "door_crossbosses_start" : "door_crossbosses"),
				WaitForSceneTransitionCameraFade = true,
				AlwaysUnloadUnusedAssets = true
			});
		}
	}

	private void SetupBossScene(BossSceneController self)
	{
		self.BossLevel = 0;
		self.doTransitionIn = (self.doTransitionOut = false);
		self.transitionPrefab = new GameObject("CrossBosses no overlay");
		Traverse.Create(self).Field("restoreBindingsOnDestroy").SetValue(false);
		judge = self;
		self.OnBossSceneComplete += () =>
		{
			ReturnHome("bosses defeated", Stage.Verdict.Won);
		};
	}

	private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		Guest.Moved(scene.name);
		string text = scene.name;
		if ((text == "Quit_To_Menu" || text == "Menu_Title") ? true : false)
		{
			if (Native.Underway)
			{
				EndTrip();
			}
			return;
		}
		if (leaving && toBench && scene.name == Native.Exact(Native.Bench.Room))
		{
			leaving = (toBench = (viaBench = false));
			Native.Current = Native.Bench;
			Recover();
			if (fromHk)
			{
				StartCoroutine(MusicBack());
			}
		}
		if (leaving && !toBench && scene.name == homeScene)
		{
			Recover();
			try
			{
				Native.Restore();
			}
			catch (Exception arg)
			{
				Logger.LogError($"Progress check failed: {arg}");
			}
			try
			{
				Fighters.Become(wasKnight ? Fighters.Knight : Fighters.Hornet);
			}
			catch (Exception arg2)
			{
				Logger.LogError($"Couldn't change back: {arg2}");
			}
			ShowNotes();
			try
			{
				PlaceReturnDoor(scene);
			}
			catch (Exception arg3)
			{
				Logger.LogError($"Return point failed: {arg3}");
			}
			StartCoroutine(FinishReturn());
		}
		if (scene.name == Guest.Opening && mode == LoadSceneMode.Additive)
		{
			return;
		}
		Native.Fight current = Native.Current;
		Native.Fight fight = ((current != null && !leaving && scene.name == Native.Exact(current.Room)) ? current : null);
		if (fight == null && !Fights.Has(scene.name))
		{
			return;
		}
		ShowNotes();
		if (!Versus.Arriving)
		{
			BecomeChosen();
		}
		if (fight != null)
		{
			try
			{
				Native.EndStory(scene);
			}
			catch (Exception arg4)
			{
				Logger.LogError($"The story couldn't be stopped: {arg4}");
			}
			try
			{
				Vector2? at = fight.At;
				if (at.HasValue)
				{
					Vector2 valueOrDefault = at.GetValueOrDefault();
					PlaceDoor(scene, "door_crossbosses_start", valueOrDefault, facingRight: true);
				}
			}
			catch (Exception arg5)
			{
				Logger.LogError($"Starting place failed: {arg5}");
			}
			if (fight == Native.Bench)
			{
				if (Versus.On)
				{
					Versus.PlaceMarker(scene, fight.At.Value);
				}
				StartCoroutine(WatchBench());
			}
			else
			{
				StandIn.Prepare(scene);
				Guest.Invite(fight.Key, scene.name);
				StartCoroutine(WatchNative(fight, scene.name));
			}
		}
		else
		{
			try
			{
				PrepareArena(scene);
			}
			catch (Exception arg6)
			{
				Logger.LogError($"Arena preparation failed: {arg6}");
			}
			Channels.Join(scene.name);
			Guest.Invite(scene.name, scene.name);
		}
	}

	private void BecomeChosen()
	{
		try
		{
			KnightMod.NewRoom();
			Fighters.Become(Fighters.Chosen);
		}
		catch (Exception arg)
		{
			Logger.LogError($"{Fighters.Chosen.Name} couldn't come: {arg}");
		}
		if (AtBench)
		{
			Costume wear = Fighters.Chosen.Wear;
			if (wear != null && !wear.Ready)
			{
				StartCoroutine(ChangeInto(Fighters.Chosen));
			}
		}
	}

	private IEnumerator SwapAtBench()
	{
		BecomeChosen();
		yield return new WaitForSecondsRealtime(0.5f);
		if (AtBench)
		{
			KnightMod.Ready();
		}
	}

	private static void ShowNotes()
	{
		try
		{
			Loadout.Refresh();
		}
		catch (Exception arg)
		{
			Logger.LogError($"Health and equipment on screen may be wrong: {arg}");
		}
	}

	private void Recover()
	{
		if (HealOnReturn && (bool)HeroController.instance)
		{
			HealOnReturn = false;
			HeroController.instance.MaxHealth();
			KnightMod.Heal();
			Logger.LogInfo("healed after the defeat");
		}
	}

	private IEnumerator MusicBack()
	{
		fromHk = false;
		yield return new WaitForSeconds(0.5f);
		while (GameManager.instance.IsInSceneTransition)
		{
			yield return null;
		}
		music.Restore();
	}

	private IEnumerator WatchBench()
	{
		Arrived = "";
		while (Native.Current == Native.Bench && !leaving)
		{
			HeroController instance = HeroController.instance;
			bool active = KnightMod.Active;
			if (Arrived == "" && (bool)instance && (active ? KnightMod.AcceptsInput : instance.acceptingInput) && !GameManager.instance.IsInSceneTransition)
			{
				Arrived = Native.Bench.Key;
				KnightMod.Ready();
				if (Versus.Arriving)
				{
					Versus.Arriving = false;
					Versus.Update();
					ShowNotes();
					yield return Safely(Loading.Everything(this), (Exception e) =>
					{
						Logger.LogError($"not everything could be fetched: {e}");
					});
					yield return SwapAtBench();
					float t = Time.unscaledTime;
					while (AtBench && !CanTravel() && Time.unscaledTime - t < 20f)
					{
						yield return null;
					}
					if (menu.Open)
					{
						menu.Arrived();
					}
					else if (AtBench && !preparing)
					{
						menu.Show();
					}
					while (menu.Open && !menu.Settled)
					{
						yield return null;
					}
					Loading.Close();
					continue;
				}
				Logger.LogInfo($"{Fighters.Now.Name} is at the bench room, {(Vector2)instance.transform.position}");
				if (again)
				{
					yield return new WaitForSecondsRealtime(Defeat.Rematch ? 0.3f : 0.8f);
					bool same = Defeat.Rematch;
					float t = Time.unscaledTime;
					while (Versus.On && AtBench && (!CanTravel() || stage.Telling) && Time.unscaledTime - t < 15f)
					{
						yield return null;
					}
					if (Versus.On && AtBench && CanTravel() && !preparing)
					{
						if (same)
						{
							StartCoroutine(Begin());
						}
						else
						{
							menu.Show();
						}
						again = false;
						continue;
					}
					Game game = this;
					Defeat.Rematch = false;
					game.again = false;
				}
				if (Versus.On)
				{
					yield return null;
					continue;
				}
			}
			yield return null;
		}
		if (Native.Current != Native.Bench || leaving)
		{
			Arrived = "";
		}
	}

	internal void QuitToMenu()
	{
		if (Native.Underway)
		{
			Logger.LogInfo("quitting to the menu during a trip");
			if (AtBench)
			{
				Loadout.Learn();
			}
			Native.Quitting = true;
		}
	}

	internal void BeginSession()
	{
		homeScene = Native.Exact(Native.Bench.Room);
		homePosition = Native.Bench.At.Value;
		homeFacingRight = true;
		wasKnight = false;
		Native.Current = (Native.Next = Native.Bench);
		Native.Underway = true;
		Native.Leaving = (Native.Quitting = false);
		leaving = (toBench = (viaBench = (fromHk = (finishing = (HealOnReturn = false)))));
		Arrived = "";
	}

	private void EndTrip()
	{
		Versus.Ended();
		Shell.TakeOff();
		Defeat.Forget();
		Native.Forget();
		Native.Current = (Native.Next = null);
		Native.Underway = (Native.Leaving = (Native.Quitting = (again = false)));
		reopen = null;
		stage.Drop();
		leaving = (toBench = (viaBench = (fromHk = (finishing = (HealOnReturn = false)))));
		string text = (Arrived = "");
		homeScene = text;
		Logger.LogInfo("trip over, back at the menu");
	}

	private void PlaceReturnDoor(Scene scene)
	{
		PlaceDoor(scene, "door_crossbosses", homePosition, homeFacingRight);
	}

	private static void PlaceDoor(Scene scene, string name, Vector3 at, bool facingRight)
	{
		GameObject gameObject = new GameObject(name);
		gameObject.SetActive(value: false);
		SceneManager.MoveGameObjectToScene(gameObject, scene);
		gameObject.transform.position = at;
		BoxCollider2D boxCollider2D = gameObject.AddComponent<BoxCollider2D>();
		boxCollider2D.isTrigger = true;
		boxCollider2D.size = Vector2.one * 0.1f;
		TransitionPoint transitionPoint = gameObject.AddComponent<TransitionPoint>();
		transitionPoint.isADoor = true;
		transitionPoint.isInactive = true;
		transitionPoint.dontWalkOutOfDoor = true;
		transitionPoint.nonHazardGate = true;
		transitionPoint.alwaysEnterRight = facingRight;
		transitionPoint.alwaysEnterLeft = !facingRight;
		transitionPoint.targetScene = "";
		transitionPoint.entryPoint = "";
		transitionPoint.respawnMarker = gameObject.AddComponent<HazardRespawnMarker>();
		gameObject.SetActive(value: true);
	}

	private void CatchUnfinishedReturn()
	{
		HeroController silentInstance = HeroController.SilentInstance;
		GameManager silentInstance2 = GameManager.SilentInstance;
		bool flag = leaving && !finishing && (bool)silentInstance2 && !silentInstance2.IsInSceneTransition && (bool)silentInstance && (KnightMod.Active ? KnightMod.AcceptsInput : silentInstance.acceptingInput);
		unfinished = (flag ? (unfinished + Time.deltaTime) : 0f);
		if (unfinished < 2f)
		{
			return;
		}
		if (Versus.On)
		{
			unfinished = 0f;
			leaving = false;
			ReturnHome("the way back was cut short");
			return;
		}
		unfinished = 0f;
		Logger.LogWarning("the return never finished; doing it in " + silentInstance2.GetSceneNameString());
		try
		{
			Fighters.Become(wasKnight ? Fighters.Knight : Fighters.Hornet);
		}
		catch (Exception arg)
		{
			Logger.LogError($"Couldn't change back: {arg}");
		}
		StartCoroutine(FinishReturn());
	}

	private IEnumerator FinishReturn()
	{
		finishing = true;
		yield return new WaitForSeconds(0.5f);
		while (GameManager.instance.IsInSceneTransition)
		{
			yield return null;
		}
		if (fromHk)
		{
			music.Restore();
		}
		try
		{
			KnightMod.Settle();
			Native.Finish();
		}
		catch (Exception arg)
		{
			Logger.LogError($"Final save check failed: {arg}");
		}
		Native.Current = (Native.Next = null);
		Game game = this;
		Game game2 = this;
		Game game3 = this;
		Game game4 = this;
		Game game5 = this;
		bool flag = false;
		game5.fromHk = false;
		game.leaving = (Native.Leaving = (Native.Underway = (game2.finishing = (game3.toBench = (game4.viaBench = flag)))));
		Logger.LogInfo($"back home at {(Vector2)HeroController.instance.transform.position}, left from {(Vector2)homePosition}");
	}

	private void PrepareArena(Scene scene)
	{
		List<GameObject> list = (from t in scene.GetRootGameObjects().SelectMany((GameObject r) => r.GetComponentsInChildren<Transform>(includeInactive: true))
			select t.gameObject).ToList();
		if ((bool)HeroController.SilentInstance)
		{
			GameObject gameObject = list.FirstOrDefault((GameObject gameObject2) => gameObject2.name == Fights.Door(scene.name) && (bool)gameObject2.GetComponent<TransitionPoint>());
			if ((object)gameObject != null)
			{
				Transform transform = HeroController.instance.transform;
				transform.position = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, transform.position.z);
			}
		}
		try
		{
			Conversions.Apply(list);
			Blanks.Fill(scene);
		}
		catch (Exception arg)
		{
			Logger.LogError($"Converting settings failed: {arg}");
		}
		foreach (GameObject item in list.Where((GameObject gameObject2) => gameObject2.name == "Boss Scene Unlocker"))
		{
			item.SetActive(value: false);
		}
		foreach (PersistentBoolItem item2 in list.SelectMany((GameObject gameObject2) => gameObject2.GetComponents<PersistentBoolItem>()))
		{
			UnityEngine.Object.Destroy(item2);
		}
		if (RadianceFights.Has(scene.name))
		{
			RadianceFights.Prepare(list);
		}
		if (scene.name == "Room_Final_Boss_Core")
		{
			EggFight.Prepare(list);
			PlaceDoor(scene, "door_crossbosses_start", EggFight.Start, facingRight: true);
		}
		if (scene.name == "Room_Colosseum_Bronze")
		{
			ColosseumFight.Prepare(list);
			PlaceDoor(scene, "door_crossbosses_start", ColosseumFight.Start, facingRight: true);
		}
		foreach (GameObject item3 in list.Where((GameObject gameObject2) => gameObject2.layer == 1 && gameObject2.name.StartsWith("Vignette Cutout")))
		{
			item3.SetActive(value: false);
		}
		foreach (GameObject item4 in list.Where((GameObject gameObject2) => gameObject2.layer == 1 && !gameObject2.name.StartsWith("Vignette Cutout")))
		{
			item4.layer = 0;
			Logger.LogInfo("moved " + item4.name + " out of the darkness layer");
		}
		foreach (Renderer item5 in from gameObject2 in list
			select gameObject2.GetComponent<Renderer>() into r
			where (bool)r && (bool)r.sharedMaterial && (bool)r.sharedMaterial.shader
			select r)
		{
			Shader shader = item5.sharedMaterial.shader;
			if (shader.name.Contains("BlendModes") || !shader.isSupported)
			{
				item5.enabled = false;
				Logger.LogInfo($"hid {item5.name}: shader {shader.name}, supported {shader.isSupported}");
			}
		}
		foreach (GameObject item6 in list.Where((GameObject gameObject2) => gameObject2.name == "Dream Entry"))
		{
			item6.SetActive(value: false);
		}
		foreach (TransitionPoint item7 in from gameObject2 in list
			select gameObject2.GetComponent<TransitionPoint>() into t
			where t
			select t)
		{
			item7.customFade = false;
			item7.dontWalkOutOfDoor = true;
		}
		CustomSceneManager customSceneManager = list.Select((GameObject gameObject2) => gameObject2.GetComponent<CustomSceneManager>()).FirstOrDefault((CustomSceneManager m) => m);
		if ((bool)customSceneManager)
		{
			customSceneManager.mapZone = MapZone.NONE;
			Traverse.Create(customSceneManager).Field("overrideColorSettings").SetValue(true);
			customSceneManager.actorSnapshot = actorSnap;
			customSceneManager.enviroSnapshot = enviroSnap;
			customSceneManager.atmosSnapshot = atmosSnap;
			customSceneManager.shadeSnapshot = shadeSnap;
			Traverse.Create(customSceneManager).Field("atmosCue").SetValue(null);
			if ((bool)borderPrefab)
			{
				customSceneManager.borderPrefab = borderPrefab;
			}
			music.TakeFrom(customSceneManager);
		}
		else
		{
			Logger.LogError("Room manager did not load");
		}
		List<PlayMakerFSM> source = list.SelectMany((GameObject gameObject2) => gameObject2.GetComponents<PlayMakerFSM>()).ToList();
		PlayMakerFSM control = source.FirstOrDefault((PlayMakerFSM f) => f.FsmName == "Battle Control");
		PlayMakerFSM throne = source.FirstOrDefault((PlayMakerFSM f) => f.FsmName == "Mantis Throne Main");
		List<HealthManager> list2 = new List<HealthManager>();
		owners.Clear();
		if ((bool)throne)
		{
			music.Prepare(throne);
		}
		foreach (GameObject item8 in list)
		{
			NoPrize(item8);
		}
		foreach (GameObject foe in list.Where((GameObject gameObject2) => gameObject2.GetComponent<HealthManager>()))
		{
			HealthManager healthManager = Ready(foe, theirs: true);
			if (Guest.Now.Neutral)
			{
				music.Prepare(foe);
				foe.SetActive(value: false);
				owners.Add(foe);
			}
			else
			{
				if (healthManager.hp < 100 || scene.name == "Room_Colosseum_Bronze")
				{
					continue;
				}
				healthManager.hp = Mathf.Max(1, Mathf.RoundToInt((float)healthManager.hp * healthScale.Value * Guest.Share));
				list2.Add(healthManager);
				if (!IsMantis(scene.name))
				{
					healthManager.OnDeath += () =>
					{
						Logger.LogInfo(foe.name + " defeated");
					};
					continue;
				}
				bool phaseTwo = (bool)foe.transform.parent && foe.transform.parent.name == "Battle Sub";
				healthManager.OnDeath += () =>
				{
					Logger.LogInfo($"{foe.name} defeated (phase {((!phaseTwo) ? 1 : 2)})");
					if (phaseTwo && (bool)control)
					{
						control.FsmVariables.FindFsmInt("Battle Enemies").Value--;
					}
					StartCoroutine(AfterDeath(foe, phaseTwo ? null : throne));
				};
			}
		}
		List<tk2dSpriteAnimation> list3 = (from o in owners
			select o.GetComponent<tk2dSpriteAnimator>() into a
			where (bool)a && (bool)a.Library
			select a.Library).ToList();
		List<string> list4 = owners.Select((GameObject o) => o.name.Split(' ')[0] + " NPC").ToList();
		if (list3.Count > 0)
		{
			foreach (GameObject g in list)
			{
				if (owners.Contains(g))
				{
					continue;
				}
				if (!list4.Contains(g.name))
				{
					tk2dSpriteAnimator component = g.GetComponent<tk2dSpriteAnimator>();
					if ((object)component == null || !component || !list3.Contains(component.Library))
					{
						continue;
					}
				}
				if (!owners.Any((GameObject o) => g.transform.IsChildOf(o.transform)))
				{
					Logger.LogInfo(g.name + " looks like the owner and leaves as well");
					g.SetActive(value: false);
					owners.Add(g);
				}
			}
		}
		if (owners.Count > 0)
		{
			foreach (PlayMakerFSM item9 in source.Where((PlayMakerFSM f) => (bool)f && !owners.Contains(f.gameObject) && !owners.Any((GameObject o) => f.transform.IsChildOf(o.transform))))
			{
				try
				{
					item9.Fsm.InitData();
					if (item9.FsmStates.SelectMany((FsmState s) => s.Actions).OfType<ActivateGameObject>().Any((ActivateGameObject a) =>
					{
						GameObject gameObject2 = a.gameObject?.GameObject?.Value;
						return (object)gameObject2 != null && owners.Contains(gameObject2);
					}))
					{
						item9.enabled = false;
						Logger.LogInfo(item9.gameObject.name + "/" + item9.FsmName + " would call the owner in and rests");
					}
				}
				catch (Exception ex)
				{
					Logger.LogWarning(item9.gameObject.name + "/" + item9.FsmName + ": " + ex.Message);
				}
			}
		}
		Bosses = list2;
		Logger.LogInfo(string.Format("arena {0} ready: {1}, control {2}, throne {3}, manager {4}", scene.name, string.Join(", ", list2.Select((HealthManager b) => $"{b.name} {b.hp}")), (bool)control, (bool)throne, (bool)customSceneManager));
		StartCoroutine(Watch(scene.name, control, throne, list2));
		if (RadianceFights.Has(scene.name))
		{
			StartCoroutine(RadianceFights.Run(scene.name, source.Where((PlayMakerFSM f) => f).ToList(), healthScale.Value));
		}
		if (scene.name == "Room_Final_Boss_Core" && !Guest.Now.Neutral)
		{
			StartCoroutine(EggFight.Run(source.Where((PlayMakerFSM f) => f).ToList(), healthScale.Value));
		}
		if (scene.name == "Room_Colosseum_Bronze" && !Guest.Now.Neutral)
		{
			StartCoroutine(ColosseumFight.Run(source.Where((PlayMakerFSM f) => f).ToList(), list2, healthScale.Value));
		}
	}

	private static void NoPrize(GameObject g)
	{
		EnemyDeathEffects[] components = g.GetComponents<EnemyDeathEffects>();
		for (int i = 0; i < components.Length; i++)
		{
			Traverse traverse = Traverse.Create(components[i]);
			string[] array = new string[2] { "setPlayerDataBool", "awardAchievement" };
			foreach (string text in array)
			{
				if (traverse.Field(text).FieldExists())
				{
					traverse.Field(text).SetValue("");
				}
			}
		}
	}

	internal HealthManager Ready(GameObject foe, bool theirs)
	{
		HealthManager hm = (from h in foe.GetComponents<HealthManager>()
			orderby h.hp
			select h).First();
		if (!theirs)
		{
			NoPrize(foe);
			return hm;
		}
		foreach (HealthManager item in from h in foe.GetComponents<HealthManager>()
			where h != hm
			select h)
		{
			UnityEngine.Object.DestroyImmediate(item);
		}
		foreach (DamageHero item2 in foe.GetComponents<DamageHero>().Skip(1))
		{
			UnityEngine.Object.Destroy(item2);
		}
		foreach (ExtraDamageable item3 in foe.GetComponents<ExtraDamageable>().Skip(1))
		{
			UnityEngine.Object.Destroy(item3);
		}
		foreach (Recoil item4 in foe.GetComponents<Recoil>().Skip(1))
		{
			UnityEngine.Object.Destroy(item4);
		}
		foreach (EnemyDeathEffects item5 in foe.GetComponents<EnemyDeathEffects>().Skip(1))
		{
			UnityEngine.Object.Destroy(item5);
		}
		NoPrize(foe);
		hm.OnDeath += () =>
		{
			CountedDeaths.Count(hm);
		};
		foreach (FsmGameObject item6 in from f in foe.GetComponents<PlayMakerFSM>()
			select f.FsmVariables.FindFsmGameObject("Hero Object"))
		{
			if (item6 != null && (bool)HeroController.instance)
			{
				item6.Value = HeroController.instance.gameObject;
			}
		}
		if (!HitFeel.Give(hm) && (bool)foe.GetComponent<IgnoredScript>())
		{
			SpriteFlash flash = foe.GetComponent<SpriteFlash>();
			if ((object)flash != null)
			{
				hm.TookDamage += () =>
				{
					if ((bool)flash)
					{
						flash.flashWhiteQuick();
					}
				};
			}
		}
		return hm;
	}

	private IEnumerator AfterDeath(GameObject lord, PlayMakerFSM? throne)
	{
		yield return new WaitForSeconds(1.2f);
		if ((bool)lord && lord.activeSelf)
		{
			lord.SetActive(value: false);
		}
		if ((bool)throne && throne.ActiveStateName == "Wake")
		{
			throne.SendEvent("MANTIS DEFEATED");
		}
	}

	private void OnArrived(string room)
	{
		foreach (TransitionPoint item in TransitionPoint.TransitionPoints.Where((TransitionPoint t) => (bool)t && t.gameObject.scene.name == room).ToList())
		{
			item.SetIsInactive(value: true);
		}
		for (int num = SceneManager.sceneCount - 1; num >= 0; num--)
		{
			Scene sceneAt = SceneManager.GetSceneAt(num);
			Logger.LogInfo($"loaded room: {sceneAt.name}, {sceneAt.rootCount} root objects");
			if (sceneAt.name != room && homeScene != "" && sceneAt.name.StartsWith(homeScene, StringComparison.OrdinalIgnoreCase))
			{
				Logger.LogInfo("removing leftover room " + sceneAt.name);
				SceneManager.UnloadSceneAsync(sceneAt);
			}
		}
	}

	internal bool RedirectBrokenLoad(GameManager.SceneLoadInfo info)
	{
		if (Native.Current != null && Arrived == Native.Current.Key && !leaving)
		{
			Note.Say(AtBench ? "You left the bench room" : "You left the arena");
			ReturnHome("walked out towards " + info.SceneName);
			if (leaving)
			{
				return false;
			}
		}
		if (info.SceneResourceLocation != null || !Fights.Has(info.SceneName) || homeScene == "")
		{
			return true;
		}
		Logger.LogWarning("redirected a reload of " + info.SceneName + " to " + homeScene);
		info.SceneName = homeScene;
		leaving = true;
		viaBench = false;
		toBench = Versus.On;
		Native.Leaving = !toBench;
		info.EntryGateName = (toBench ? "door_crossbosses_start" : "door_crossbosses");
		Native.Next = (toBench ? Native.Bench : null);
		return true;
	}

	internal static ArenaSpace Measure(string room, Vector3 hero)
	{
		if (IsMantis(room))
		{
			return MantisPlatform;
		}
		if (room == "Room_Final_Boss_Core")
		{
			return EggFight.Space;
		}
		RaycastHit2D raycastHit2D = Physics2D.Raycast(hero, Vector2.down, 20f, 256);
		float floor = (raycastHit2D ? raycastHit2D.point.y : (hero.y - 1f));
		return new ArenaSpace(Reach(-1), Reach(1), floor, floor + 12f);
		float Reach(int dir)
		{
			float num = hero.x;
			for (int i = 0; i < 60; i++)
			{
				float num2 = num + (float)dir * 0.75f;
				if ((bool)Physics2D.Raycast(new Vector2(num, floor + 1.2f), Vector2.right * dir, 0.75f, 256) || Physics2D.OverlapBoxAll(new Vector2(num2, floor + 0.6f), new Vector2(0.7f, 1.4f), 0f).Any((Collider2D c) =>
				{
					DamageHero component = c.GetComponent<DamageHero>();
					bool flag = (object)component != null && (bool)component;
					if (flag)
					{
						HazardType hazardType = component.hazardType;
						bool flag2 = (uint)(hazardType - 2) <= 3u;
						flag = flag2;
					}
					return flag;
				}))
				{
					break;
				}
				RaycastHit2D raycastHit2D2 = Physics2D.Raycast(new Vector2(num2, floor + 1.2f), Vector2.down, 2f, 256);
				if (!raycastHit2D2 || Mathf.Abs(raycastHit2D2.point.y - floor) > 0.7f)
				{
					break;
				}
				num = num2;
			}
			return num;
		}
	}

	private IEnumerator WatchNative(Native.Fight f, string room)
	{
		Dictionary<HealthManager, int> known = new Dictionary<HealthManager, int>();
		HashSet<string> fallen = new HashSet<string>();
		Dictionary<HealthManager, float> empty = new Dictionary<HealthManager, float>();
		Dictionary<HealthManager, PlayMakerFSM[]> scripts = new Dictionary<HealthManager, PlayMakerFSM[]>();
		List<HealthManager> list = new List<HealthManager>();
		Bosses = list;
		bool away = Guest.Now.Neutral;
		bool playing = false;
		StuckWatch watch = new StuckWatch(list);
		float next = 0f;
		float over = 0f;
		float signal = 0f;
		int signals = 0;
		Vector3 ground = f.At ?? Vector2.zero;
		bool lifted = false;
		int mine = ++watches;
		while (Native.Current == f && !leaving && mine == watches)
		{
			HeroController instance = HeroController.instance;
			if (Arrived != f.Key && (bool)instance && (KnightMod.Active ? KnightMod.AcceptsInput : (instance.acceptingInput || instance.cState.swimming)) && !GameManager.instance.IsInSceneTransition)
			{
				if (!lifted)
				{
					Vector2? at = f.At;
					if (at.HasValue)
					{
						Vector2 valueOrDefault = at.GetValueOrDefault();
						RaycastHit2D raycastHit2D = Physics2D.Raycast(valueOrDefault, Vector2.down, 10f, 256);
						if ((object)raycastHit2D.collider != null && raycastHit2D.distance > 0.01f && raycastHit2D.point.y > instance.transform.position.y && !instance.cState.swimming)
						{
							lifted = true;
							Logger.LogInfo($"lifted from {(Vector2)instance.transform.position} onto the floor at {raycastHit2D.point.y:F1}");
							Vector3 position = new Vector3(valueOrDefault.x, raycastHit2D.point.y + 1.6f, instance.transform.position.z);
							instance.transform.position = position;
							if (KnightMod.Active)
							{
								KnightMod.Hero.transform.position = position;
							}
							yield return null;
							continue;
						}
					}
				}
				if (!away && !PvpManager.Enabled)
				{
					Native.SwitchOn(f);
				}
				foreach (HealthManager item in Native.Look(f))
				{
					Meet(item);
				}
				Ground = Measure(room, instance.transform.position);
				if (away)
				{
					Ground = Guest.Trim(f.Key, Ground, instance.transform.position);
					Arenas.Fence(SceneManager.GetSceneByName(room), Ground);
				}
				if (PvpManager.Duel)
				{
					foreach (HealthManager b in list)
					{
						if ((bool)b && b.gameObject.activeSelf) b.gameObject.SetActive(value: false);
					}
					PvpManager.OnArenaArrived(room, Ground);
					allies.Begin(room, Ground, PvpManager.AllyTargets(list));
				}
				else
				{
					if (PvpManager.Enabled)
					{
						PvpManager.OnArenaArrived(room, Ground);
					}
					allies.Begin(room, Ground, list);
				}
				Arrived = f.Key;
				signal = Time.time + 1f;
				StartCoroutine(Arenas.Snap(f.Key));
				Paint.Meet(f.Key, Bosses.FirstOrDefault((HealthManager b) => b)?.gameObject);
				if (f.At.HasValue)
				{
					PlayerData.instance.SetHazardRespawn(instance.transform.position, instance.cState.facingRight);
				}
				if (Loadout.Given)
				{
					KnightMod.Ready();
				}
				else
				{
					KnightMod.Heal();
				}
				Logger.LogInfo(string.Format("{0} has control at {1} in {2}; ground {3:F1} to {4:F1} at height {5:F1}; {6} bosses here: {7}", Fighters.Now.Name, (Vector2)instance.transform.position, room, Ground.Left, Ground.Right, Ground.Floor, list.Count, string.Join(", ", list.Select((HealthManager b) => string.Format("{0} {1}{2} at {3}", b.name, b.hp, b.gameObject.activeInHierarchy ? "" : " (waiting)", (Vector2)b.transform.position)))));
			}
			if (Arrived == f.Key)
			{
				if ((bool)instance && instance.cState.onGround && instance.transform.position.y > 0f)
				{
					ground = instance.transform.position;
				}
				else if ((bool)instance && f.At.HasValue && instance.transform.position.y < -12f && instance.transform.position.y < ground.y - 30f)
				{
					Logger.LogWarning($"fell out of {room} at {(Vector2)instance.transform.position}, back to {(Vector2)ground}");
					(KnightMod.Active ? KnightMod.Hero : instance.gameObject).transform.position = ground;
					Rigidbody2D component = instance.GetComponent<Rigidbody2D>();
					if ((object)component != null)
					{
						component.linearVelocity = Vector2.zero;
					}
				}
				if (Time.time > next)
				{
					next = Time.time + 1f;
					foreach (HealthManager item2 in Native.Look(f))
					{
						Meet(item2);
					}
					list.RemoveAll((HealthManager b) => !b);
				}
				foreach (Guest item3 in Guest.Here)
				{
					if (item3 != null && item3.Entered)
					{
						HealthManager body = item3.Body;
						if ((object)body != null && (bool)body && !known.ContainsKey(body))
						{
							Meet(body, guest: true);
						}
					}
				}
				foreach (HealthManager item4 in list)
				{
					if ((bool)item4 && known.ContainsKey(item4) && known[item4] != item4.hp)
					{
						Logger.LogInfo($"{item4.name} health {known[item4]} -> {item4.hp}");
						known[item4] = item4.hp;
					}
				}
				foreach (HealthManager item5 in list)
				{
					if ((bool)item5 && item5.GetIsDead() && fallen.Add(item5.name))
					{
						Logger.LogInfo(item5.name + " defeated");
					}
				}
				foreach (HealthManager item6 in list)
				{
					if ((bool)item6 && scripts.ContainsKey(item6) && !fallen.Contains(item6.name) && scripts[item6].Any((PlayMakerFSM s) => (bool)s && (s.ActiveStateName == "Death NPC" || (s.ActiveStateName.StartsWith("Defeat") && s.ActiveStateName != "Defeat Reset"))))
					{
						fallen.Add(item6.name);
						Logger.LogInfo(item6.name + " is beaten");
					}
				}
				foreach (HealthManager item7 in list)
				{
					if (!item7 || item7.hp > 0)
					{
						if ((bool)item7)
						{
							empty[item7] = 0f;
						}
						continue;
					}
					float num = (empty[item7] = (empty.TryGetValue(item7, out var value) ? value : 0f) + Time.deltaTime);
					if (num > 9f && fallen.Add(item7.name))
					{
						Logger.LogInfo(item7.name + " gave up");
					}
				}
				watch.Look();
				if (away && !playing)
				{
					playing = music.PlayTheme();
				}
				if (Time.time > signal && !away)
				{
					signal = (Native.SendSignal(f, signals++) ? (Time.time + 1f) : float.PositiveInfinity);
				}
				if (away)
				{
					over = (Guest.Beaten ? (over + Time.deltaTime) : 0f);
				}
				else
				{
					over = ((!Guest.Holds && (f.Bosses.All(fallen.Contains) || Native.Noted(f))) ? (over + Time.deltaTime) : 0f);
				}
				if (!PvpManager.Duel && over > (away ? 4f : f.Stay))
				{
					if (PvpManager.Coop && (!away || !Guest.Empty))
					{
						PvpManager.OnCoopBossDefeated();
					}
					else
					{
						ReturnHome((away && Guest.Empty) ? "nobody came" : "bosses defeated", (!away || !Guest.Empty) ? Stage.Verdict.Won : Stage.Verdict.None);
					}
				}
			}
			yield return null;
		}
		if (mine == watches)
		{
			Arrived = "";
		}
		void Meet(HealthManager hm, bool guest = false)
		{
			if (!known.ContainsKey(hm))
			{
				if (away && !guest)
				{
					if (hm.gameObject.activeSelf)
					{
						hm.gameObject.SetActive(value: false);
						Logger.LogInfo(hm.name + " stays out of this");
					}
				}
				else
				{
					if (!guest)
					{
						hm.hp = Mathf.Max(1, Mathf.RoundToInt((float)hm.hp * healthScale.Value * Guest.Share));
						list.Add(hm);
					}
					known[hm] = hm.hp;
					scripts[hm] = hm.GetComponents<PlayMakerFSM>();
					string name = hm.name;
					hm.OnDeath += () =>
					{
						if (fallen.Add(name))
						{
							Logger.LogInfo(name + " defeated");
						}
					};
				}
			}
		}
	}

	private void Fetch(HeroController? hero, List<HealthManager> bosses)
	{
		if (!hero || GameManager.instance.IsInSceneTransition || hero.cState.dead)
		{
			astray = 0f;
			return;
		}
		Vector2 at = hero.transform.position;
		if (at.y > Ground.Floor - 4f && at.x > Ground.Left - 6f && at.x < Ground.Right + 6f)
		{
			astray = 0f;
			if (hero.cState.onGround)
			{
				stood = hero.transform.position;
			}
			return;
		}
		bool flag = bosses.Concat(Bosses).Any((HealthManager b) => (bool)b && b.hp > 0 && b.gameObject.activeInHierarchy && Vector2.Distance(b.transform.position, at) < 22f);
		astray = ((flag || (at.y > Ground.Floor - 10f && at.x > Ground.Left - 25f && at.x < Ground.Right + 25f)) ? 0f : (astray + Time.deltaTime));
		if (!(astray < 0.8f))
		{
			astray = 0f;
			Logger.LogWarning($"{Fighters.Now.Name} was outside the arena at {at}, back to {(Vector2)stood}");
			(KnightMod.Active ? KnightMod.Hero : hero.gameObject).transform.position = stood;
			Rigidbody2D component = hero.GetComponent<Rigidbody2D>();
			if ((object)component != null)
			{
				component.linearVelocity = Vector2.zero;
			}
		}
	}

	private IEnumerator Watch(string room, PlayMakerFSM? control, PlayMakerFSM? throne, List<HealthManager> bosses)
	{
		string c = "";
		string t = "";
		StuckWatch watch = new StuckWatch(bosses);
		int[] hp = bosses.Select((HealthManager b) => b.hp).ToArray();
		bool arrived = false;
		float allDead = 0f;
		float over = 0f;
		while (SceneManager.GetSceneByName(room).isLoaded)
		{
			HeroController instance = HeroController.instance;
			if (!arrived && (bool)instance && (KnightMod.Active ? KnightMod.AcceptsInput : instance.acceptingInput) && !GameManager.instance.IsInSceneTransition)
			{
				arrived = true;
				OnArrived(room);
				Channels.Join("arrival");
				if (Guest.Now.Neutral)
				{
					music.PlayOwn();
				}
				else
				{
					music.PlayRoomTrack();
				}
				ArenaSpace arenaSpace = (Ground = Measure(room, instance.transform.position));
				ArenaSpace ground = arenaSpace;
				PlayerData.instance.SetHazardRespawn(instance.transform.position, instance.cState.facingRight);
				stood = instance.transform.position;
				if (PvpManager.Duel)
				{
					foreach (HealthManager b in bosses)
					{
						if ((bool)b && b.gameObject.activeSelf) b.gameObject.SetActive(value: false);
					}
					PvpManager.OnArenaArrived(room, ground);
					allies.Begin(room, ground, PvpManager.AllyTargets(bosses));
				}
				else
				{
					if (PvpManager.Enabled)
					{
						PvpManager.OnArenaArrived(room, ground);
					}
					allies.Begin(room, ground, bosses);
				}
				Arrived = room;
				StartCoroutine(Arenas.Snap(room));
				if (Loadout.Given)
				{
					KnightMod.Ready();
				}
				else
				{
					KnightMod.Heal();
				}
				Logger.LogInfo($"{Fighters.Now.Name} has control at {(Vector2)instance.transform.position}, ground {ground.Left:F1} to {ground.Right:F1} at height {ground.Floor:F1}");
			}
			if ((bool)control && control.ActiveStateName != c)
			{
				c = control.ActiveStateName;
				Logger.LogInfo("battle: " + c);
				bool flag = throne;
				if (flag)
				{
					string text = c;
					bool flag2 = ((text == "Return 2" || text == "Return 3") ? true : false);
					flag = flag2;
				}
				if (flag && bosses.All((HealthManager b) => !b || b.hp <= 0))
				{
					music.Silence();
				}
			}
			if ((bool)throne && throne.ActiveStateName != t)
			{
				t = throne.ActiveStateName;
				Logger.LogInfo("throne: " + t);
				switch (t)
				{
				case "Stand":
					music.Play("Music");
					break;
				case "I Stand":
					music.Silence();
					break;
				case "Roar 2":
					music.Play("Roar 2");
					break;
				}
			}
			foreach (GameObject owner in owners)
			{
				if ((bool)owner && owner.activeSelf)
				{
					owner.SetActive(value: false);
					Logger.LogInfo(owner.name + " was called in, but stays out of this");
				}
			}
			if (hp.Length < bosses.Count)
			{
				hp = hp.Concat(from b in bosses.Skip(hp.Length)
					select b ? b.hp : 0).ToArray();
			}
			if ((bool)judge)
			{
				judge.CanTransition = !Guest.Holds;
			}
			for (int num = 0; num < hp.Length; num++)
			{
				if ((bool)bosses[num] && bosses[num].hp != hp[num])
				{
					Logger.LogInfo($"{bosses[num].name} health {hp[num]} -> {bosses[num].hp}, hit from {PogoWatch.Side(bosses[num].GetAttackDirection())}");
					hp[num] = bosses[num].hp;
				}
			}
			if (arrived && !leaving)
			{
				watch.Look();
				if (!RadianceFights.Has(room))
				{
					Fetch(instance, bosses);
				}
			}
			if (!PvpManager.Enabled && (Guest.Now.Neutral & arrived) && !leaving)
			{
				over = (Guest.Beaten ? (over + Time.deltaTime) : 0f);
				if (over > 4f)
				{
					ReturnHome(Guest.Empty ? "nobody came" : "bosses defeated", (!Guest.Empty) ? Stage.Verdict.Won : Stage.Verdict.None);
				}
			}
			allDead = ((arrived && bosses.Count > 0 && bosses.All((HealthManager b) => !b || b.hp <= 0)) ? (allDead + Time.deltaTime) : 0f);
			if (!PvpManager.Enabled && allDead > (float)((Fights.Story(room) || RadianceFights.Has(room)) ? 90 : 25) && !leaving && room != "GG_Mighty_Zote")
			{
				Logger.LogWarning(room + " didn't end by itself");
				ReturnHome("all bosses are down", Stage.Verdict.Won);
			}
			yield return null;
		}
		Arrived = "";
	}

	private void OnDestroy()
	{
		PvpManager.OnArenaLeft();
		RoomLoaded.Told -= OnSceneLoaded;
		GameManager.SceneTransitionBegan -= Native.Changing;
		harmony.UnpatchSelf();
		remote.Close();
		menu.Close();
		TitleEntry.Close();
		PauseMenu.Close();
		Sizes.Close();
		KnightMod.Close();
		Paint.Close();
		Guest.Leave();
		Shell.TakeOff();
		Orb.Close();
		foreach (Fighter item in Fighters.All.Append(Fighters.Quirrel))
		{
			item.Wear?.Drop();
			item.Double?.Drop();
		}
		foreach (AllyCalls.Slot slot in allies.Slots)
		{
			slot.Who.Release();
		}
		Application.logMessageReceived -= Tour.Heard;
		if ((bool)shelf)
		{
			UnityEngine.Object.Destroy(shelf);
		}
		helpers?.Dispose();
		Arenas.Close();
		foreach (var value in rooms.Values)
		{
			value.package.Dispose();
		}
	}
}
