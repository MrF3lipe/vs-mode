using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using HarmonyLib;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using UnityEngine;

namespace CrossBosses;

internal static class KnightMod
{
	private const string Id = "io.github.shownyoung.knightinsilksong";

	private static BaseUnityPlugin? plugin;

	private static FieldInfo? isKnight;

	private static FieldInfo? instance;

	private static MethodInfo? toggle;

	private static MethodInfo? turnPage;

	private static PropertyInfo? notes;

	private static FieldInfo? page;

	private static FieldInfo? listens;

	private static FieldInfo? model;

	private static ConfigEntry<KeyCode>? key;

	private static readonly Dictionary<PlayMakerFSM, bool> hers = new Dictionary<PlayMakerFSM, bool>();

	private static FieldInfo? masks;

	private static FieldInfo? screen;

	private static PlayMakerFSM? slide;

	private const string Tried = "0.7.1";

	private static readonly (string Of, string[] Fields, string[] Ways)[] Used = new (string, string[], string[])[3]
	{
		("HeroController", new string[7] { "rb2d", "cState", "playerData", "acceptingInput", "DAMAGE_FREEZE_DOWN", "DAMAGE_FREEZE_WAIT", "DAMAGE_FREEZE_UP" }, new string[16]
		{
			"FaceRight", "FaceLeft", "CancelAttack", "ResetMotion", "ResetAttacks", "ResetLook", "RelinquishControl", "RegainControl", "StartAnimationControl", "StopAnimationControl",
			"AffectedByGravity", "SetDamageMode", "MaxHealth", "AcceptInput", "IgnoreInput", "AddMPCharge"
		}),
		("PlayerData", new string[13]
		{
			"health", "maxHealth", "maxHealthBase", "nailDamage", "MPCharge", "maxMP", "MPReserve", "MPReserveMax", "equippedCharms", "equippedCharm_1",
			"charmSlots", "charmSlotsFilled", "overcharmed"
		}, new string[2] { "AddGGPlayerDataOverrides", "CalculateNotchesUsed" }),
		("HeroControllerStates", new string[2] { "onGround", "facingRight" }, new string[0])
	};

	private static float asked = -1f;

	private static float safeUntil;

	private static bool ready;

	private static PlayMakerFSM? spells;

	private static FsmGameObject? hitBox;

	private static ConfigEntry<float>? wide;

	private static ConfigEntry<float>? tall;

	private static float ownWide = 1f;

	private static float ownTall = 1f;

	private static GameObject? woken;

	private static int around;

	private const float Feet = -1.39f;

	private const float Low = -1.28f;

	private const float High = -0.11f;

	private static Transform? target;

	private static GameObject? tuned;

	private static float nextReminder;

	public static PlayMakerFSM? Masks
	{
		get
		{
			if (!(masks?.GetValue(plugin) is GameObject gameObject) || !gameObject)
			{
				return null;
			}
			if (!slide || slide.gameObject != gameObject)
			{
				slide = gameObject.GetComponents<PlayMakerFSM>().FirstOrDefault((PlayMakerFSM f) => f.FsmName == "Slide Out");
			}
			return slide;
		}
	}

	public static bool Installed => plugin;

	public static GameObject? Model
	{
		get
		{
			if (!plugin || !(model?.GetValue(plugin) is GameObject gameObject) || !gameObject)
			{
				return null;
			}
			return gameObject;
		}
	}

	public static GameObject? Screen
	{
		get
		{
			if (!plugin || !(screen?.GetValue(plugin) is GameObject gameObject) || !gameObject)
			{
				return null;
			}
			return gameObject;
		}
	}

	public static bool Active { get; private set; }

	public static MonoBehaviour? Body => instance?.GetValue(null) as MonoBehaviour;

	public static tk2dSpriteAnimator? Animator
	{
		get
		{
			if (!Body)
			{
				if (!(model?.GetValue(plugin) is GameObject gameObject) || !gameObject)
				{
					return null;
				}
				return gameObject.GetComponent<tk2dSpriteAnimator>();
			}
			return Body.GetComponent<tk2dSpriteAnimator>();
		}
	}

	public static GameObject? Hero
	{
		get
		{
			if (!Active || !Body)
			{
				if (!HeroController.SilentInstance)
				{
					return null;
				}
				return HeroController.SilentInstance.gameObject;
			}
			return Body.gameObject;
		}
	}

	public static string Why { get; private set; } = "";

	public static bool Safe => Time.time < safeUntil;

	private static bool Whole
	{
		get
		{
			if (!Body)
			{
				return true;
			}
			if (!spells || spells.gameObject != Body.gameObject)
			{
				spells = Body.GetComponents<PlayMakerFSM>().FirstOrDefault((PlayMakerFSM f) => f.FsmName == "Spell Control");
				hitBox = (spells ? spells.FsmVariables.FindFsmGameObject("Hero Box") : null);
			}
			if (hitBox != null)
			{
				return hitBox.Value;
			}
			return true;
		}
	}

	private static bool Awake
	{
		get
		{
			if ((bool)Body)
			{
				return woken == Body.gameObject;
			}
			return false;
		}
	}

	public static float Size { get; private set; } = 1f;

	public static bool Settled
	{
		get
		{
			if (Active)
			{
				return Awake;
			}
			return true;
		}
	}

	public static bool OnGround => State("onGround", otherwise: true);

	public static bool FacingRight => State("facingRight", otherwise: true);

	public static bool AcceptsInput
	{
		get
		{
			if ((bool)Body)
			{
				return Traverse.Create(Body).Field("acceptingInput").GetValue<bool>();
			}
			return false;
		}
	}

	private static Traverse? Notes
	{
		get
		{
			if (!Body)
			{
				return null;
			}
			return Traverse.Create(Body).Field("playerData");
		}
	}

	public static int Health => Notes?.Field("health").GetValue<int>() ?? 0;

	public static int MaxHealth => Notes?.Field("maxHealth").GetValue<int>() ?? 0;

	private static object? Own
	{
		get
		{
			if (!plugin)
			{
				return null;
			}
			return notes?.GetValue(null);
		}
	}

	public static List<int>? Charms
	{
		get
		{
			object own = Own;
			if (own == null)
			{
				return null;
			}
			return Traverse.Create(own).Field("equippedCharms").GetValue<List<int>>()?.Distinct().ToList();
		}
	}

	private static Type? Type_(string name)
	{
		return (from a in AppDomain.CurrentDomain.GetAssemblies()
			select a.GetType(name, throwOnError: false)).FirstOrDefault((Type t) => t != null);
	}

	private static IEnumerable<string> Lacks()
	{
		(string Of, string[] Fields, string[] Ways)[] used = Used;
		for (int i = 0; i < used.Length; i++)
		{
			(string, string[], string[]) tuple = used[i];
			string of = tuple.Item1;
			string[] item = tuple.Item2;
			string[] ways = tuple.Item3;
			Type type = Type_("Knight." + of);
			if ((object)type == null)
			{
				yield return of;
				continue;
			}
			string[] array = item;
			foreach (string text in array)
			{
				if (type.GetField(text, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy) == null)
				{
					yield return of + "." + text;
				}
			}
			HashSet<string> has = new HashSet<string>(from m in type.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy)
				select m.Name);
			array = ways;
			foreach (string text2 in array)
			{
				if (!has.Contains(text2))
				{
					yield return of + "." + text2 + "()";
				}
			}
		}
	}

	public static void Connect(Harmony harmony)
	{
		plugin = null;
		Active = false;
		Why = "To play as the Knight, install the mod Knight in Silksong";
		if (!Chainloader.PluginInfos.TryGetValue("io.github.shownyoung.knightinsilksong", out var value) || !value.Instance)
		{
			if (Chainloader.DependencyErrors.Any((string e) => e.IndexOf("KnightInSil", StringComparison.OrdinalIgnoreCase) >= 0))
			{
				Why = "Knight in Silksong is installed, but something it needs is missing";
			}
			Game.Log.LogInfo("the Knight can't be played: " + Why);
			return;
		}
		List<(MethodBase, MethodInfo)> list = new List<(MethodBase, MethodInfo)>();
		try
		{
			Type type = value.Instance.GetType();
			Type type2 = Type_("Knight.HeroController");
			List<string> list2 = Lacks().ToList();
			if (list2.Count > 0)
			{
				throw new MissingMemberException(string.Join(", ", list2));
			}
			List<(MethodBase Of, string By, bool After, bool First)> changes = new List<(MethodBase, string, bool, bool)>();
			isKnight = Need(AccessTools.Field(type, "iskight"), "iskight");
			toggle = Need(AccessTools.Method(type, "ToggleKnight"), "ToggleKnight");
			instance = Need(AccessTools.Field(type2, "_instance"), "_instance");
			model = Need(AccessTools.Field(type, "knight"), "knight");
			Change(AccessTools.Method(type2, "Die"), "Die", "NoDeath", after: false, first: true);
			MethodInfo of = AccessTools.Method(type2, "TakeDamage");
			Change(of, "TakeDamage", "Unharmed", after: false, first: true);
			Change(of, "TakeDamage", "HitsOnHim");
			Change(AccessTools.Method(type2, "CharmUpdate"), "CharmUpdate", "NoMoreMasks", after: true);
			Change(AccessTools.Method(type2, "CanFocus"), "CanFocus", "NoFocus", after: true);
			Change(AccessTools.Method(Type_("Knight.PlayerData"), "AddMPCharge"), "AddMPCharge", "LittleSoul", after: true);
			(string, string)[] array = new (string, string)[4]
			{
				("PlayerData", "TakeMP"),
				("PlayerData", "TakeReserveMP"),
				("HeroController", "TakeMP"),
				("HeroController", "TakeMPQuick")
			};
			for (int num = 0; num < array.Length; num++)
			{
				(string, string) tuple = array[num];
				string item = tuple.Item1;
				string item2 = tuple.Item2;
				MethodInfo methodInfo = AccessTools.Method(Type_("Knight." + item), item2);
				if ((object)methodInfo != null)
				{
					Change(methodInfo, item2, "SoulStays");
				}
				else
				{
					Game.Log.LogWarning("the Knight's " + item + " has no " + item2);
				}
			}
			wide = AccessTools.Field(type, "knight_scaleX")?.GetValue(null) as ConfigEntry<float>;
			tall = AccessTools.Field(type, "knight_scaleY")?.GetValue(null) as ConfigEntry<float>;
			if (wide != null && tall != null)
			{
				Change(AccessTools.Method(type2, "FindGroundPoint"), "FindGroundPoint", "GroundForHisSize", after: true);
				Change(AccessTools.Method(type2, "FindGroundPointY"), "FindGroundPointY", "HeightForHisSize", after: true);
			}
			else
			{
				Game.Log.LogWarning("the Knight's size can't be changed");
			}
			masks = AccessTools.Field(type, "hud_instance");
			screen = AccessTools.Field(type, "hud_canvas");
			notes = AccessTools.Property(Type_("Knight.PlayerData"), "instance");
			page = AccessTools.Field(type, "charm_instance");
			Type type3 = type.Assembly.GetType("Patch_InventoryItemSelectableDirectional_Awake");
			turnPage = (((object)type3 != null) ? AccessTools.Method(type3, "ToggleCharm") : null);
			if (notes == null || page == null || turnPage == null)
			{
				Game.Log.LogWarning($"the Knight's equipment can't be reached: notes {notes != null}, page {page != null}, button {turnPage != null}");
			}
			foreach (var item7 in changes)
			{
				MethodBase item3 = item7.Of;
				string item4 = item7.By;
				bool item5 = item7.After;
				bool item6 = item7.First;
				MethodInfo methodInfo2 = AccessTools.Method(typeof(KnightMod), item4);
				HarmonyMethod harmonyMethod = new HarmonyMethod(methodInfo2);
				if (item6)
				{
					harmonyMethod.priority = 800;
				}
				harmony.Patch(item3, item5 ? null : harmonyMethod, item5 ? harmonyMethod : null);
				list.Add((item3, methodInfo2));
			}
			MethodInfo methodInfo3 = AccessTools.Method(typeof(Fsm), "GetOwnerDefaultTarget");
			MethodInfo methodInfo4 = AccessTools.Method(typeof(KnightMod), "SpeakToTheKnight");
			harmony.Patch(methodInfo3, null, new HarmonyMethod(methodInfo4));
			list.Add((methodInfo3, methodInfo4));
			if (wide != null && tall != null)
			{
				ownWide = wide.Value;
				ownTall = tall.Value;
			}
			key = AccessTools.Field(type, "toggleButton")?.GetValue(null) as ConfigEntry<KeyCode>;
			listens = AccessTools.Field(type, "KeybindEnabled");
			if (key != null)
			{
				object obj = listens?.GetValue(null);
				if (obj is bool && (bool)obj)
				{
					listens.SetValue(null, false);
					goto IL_0603;
				}
			}
			listens = null;
			goto IL_0603;
			IL_0603:
			plugin = value.Instance;
			Look();
			Why = "";
			Game.Log.LogInfo($"the Knight can come: {value.Metadata.Version}, already here {Active}");
			void Change(MethodBase? part, string name, string by, bool after = false, bool first = false)
			{
				changes.Add((Need(part, name), by, after, first));
			}
		}
		catch (Exception ex)
		{
			foreach (var (original, methodInfo5) in list)
			{
				try
				{
					harmony.Unpatch(original, methodInfo5);
				}
				catch (Exception ex2)
				{
					Game.Log.LogWarning("taking back " + methodInfo5.Name + ": " + ex2.Message);
				}
			}
			isKnight = (instance = (page = (listens = (model = (masks = (screen = null))))));
			toggle = (turnPage = null);
			notes = null;
			key = null;
			wide = (tall = null);
			plugin = null;
			Active = false;
			Why = ((value.Metadata.Version.ToString() == "0.7.1") ? "Knight in Silksong 0.7.1 isn't as VS Mode expects it" : string.Format("Needs version {0} of Knight in Silksong. You have {1}", "0.7.1", value.Metadata.Version));
			Game.Log.LogWarning(Why + ". Only the Knight can't be played, everything else works. Missing or different: " + ex.Message);
		}
	}

	private static void GiveUp(Exception e)
	{
		string text = (Chainloader.PluginInfos.TryGetValue("io.github.shownyoung.knightinsilksong", out var value) ? value.Metadata.Version.ToString() : "?");
		Why = "Something went wrong with Knight in Silksong " + text + ", so he can't be played right now";
		plugin = null;
		Active = false;
		Game.Log.LogError($"{Why}: {e.InnerException ?? e}");
	}

	private static T Need<T>(T? part, string name) where T : class
	{
		return part ?? throw new MissingMemberException(name);
	}

	public static void Look()
	{
		Active = (bool)plugin && (bool)Body && (bool)isKnight.GetValue(plugin);
	}

	public static void Become(bool knight)
	{
		if (!plugin || !HeroController.SilentInstance)
		{
			return;
		}
		Look();
		if (Active == knight)
		{
			return;
		}
		bool flag = (Active ? FacingRight : HeroController.instance.cState.facingRight);
		bool flag2 = !Awake;
		if (Active)
		{
			Still();
		}
		else
		{
			EventRegister.SendEvent(EventRegisterEvents.FsmCancel);
		}
		PlayMakerFSM[] components = HeroController.instance.GetComponents<PlayMakerFSM>();
		if (knight)
		{
			hers.Clear();
			PlayMakerFSM[] array = components;
			foreach (PlayMakerFSM playMakerFSM in array)
			{
				hers[playMakerFSM] = playMakerFSM.enabled;
			}
		}
		try
		{
			toggle.Invoke(plugin, null);
		}
		catch (Exception e)
		{
			GiveUp(e);
			PlayMakerFSM[] array = components;
			foreach (PlayMakerFSM playMakerFSM2 in array)
			{
				if ((bool)playMakerFSM2 && hers.TryGetValue(playMakerFSM2, out var value))
				{
					playMakerFSM2.enabled = value;
				}
			}
			return;
		}
		Look();
		if (!knight)
		{
			PlayMakerFSM[] array = components;
			foreach (PlayMakerFSM playMakerFSM3 in array)
			{
				if (hers.TryGetValue(playMakerFSM3, out var value2))
				{
					playMakerFSM3.enabled = value2;
				}
			}
		}
		if (Active && !flag2)
		{
			Still();
		}
		if (Active)
		{
			Traverse.Create(Body).Method(flag ? "FaceRight" : "FaceLeft").GetValue();
		}
		else if (flag)
		{
			HeroController.instance.FaceRight();
		}
		else
		{
			HeroController.instance.FaceLeft();
		}
		Game.Log.LogInfo("the player is now " + (Active ? "the Knight" : "Hornet"));
	}

	public static void NewRoom()
	{
		ready = false;
		Display.Again();
	}

	private static void Still()
	{
		if (!Body)
		{
			return;
		}
		PlayMakerFSM[] components = Body.GetComponents<PlayMakerFSM>();
		foreach (PlayMakerFSM playMakerFSM in components)
		{
			if (playMakerFSM.enabled)
			{
				Fsm fsm = playMakerFSM.Fsm;
				if (fsm != null && fsm.Started && !Starting(playMakerFSM))
				{
					playMakerFSM.SendEvent("FSM CANCEL");
				}
			}
		}
		Traverse traverse = Traverse.Create(Body).Field("cState");
		string[] array = new string[5] { "invulnerable", "recoiling", "recoilFrozen", "focusing", "nailCharging" };
		foreach (string name in array)
		{
			if (traverse.Field(name).FieldExists())
			{
				traverse.Field(name).SetValue(false);
			}
		}
		MeshRenderer component = Body.GetComponent<MeshRenderer>();
		if ((object)component != null && (bool)component)
		{
			component.enabled = true;
		}
	}

	private static bool Starting(PlayMakerFSM f)
	{
		string activeStateName = f.ActiveStateName;
		if (activeStateName == null || (activeStateName != null && activeStateName.Length == 0) || activeStateName == "Pause" || activeStateName == "Init")
		{
			return true;
		}
		return false;
	}

	private static void Mend(string when)
	{
		if (!Body)
		{
			return;
		}
		PlayMakerFSM[] components = Body.GetComponents<PlayMakerFSM>();
		foreach (PlayMakerFSM f in components)
		{
			try
			{
				if (!f.enabled)
				{
					continue;
				}
				Fsm fsm = f.Fsm;
				if (fsm == null || !fsm.Started || Starting(f))
				{
					continue;
				}
				FsmState state = f.Fsm.GetState("Init");
				if (state == null)
				{
					continue;
				}
				List<string> list = (from a in state.Actions.OfType<FindChild>().Where((FindChild a) =>
					{
						FsmGameObject storeResult = a.storeResult;
						if (storeResult != null && !storeResult.Value)
						{
							GameObject gameObject = ((a.gameObject.OwnerOption == OwnerDefaultOption.UseOwner) ? f.gameObject : a.gameObject.GameObject.Value);
							if ((object)gameObject != null && (bool)gameObject)
							{
								return gameObject.transform.Find(a.childName.Value);
							}
						}
						return false;
					})
					select a.childName.Value).ToList();
				if (list.Count != 0)
				{
					Game.Log.LogWarning("the Knight's script " + f.FsmName + " had missed its start (" + when + ", it was at '" + f.ActiveStateName + "'): without " + string.Join(", ", list.Take(6)) + ((list.Count > 6) ? "..." : "") + ". It starts again");
					f.SetState("Init");
				}
			}
			catch (Exception ex)
			{
				Game.Log.LogWarning("looking after the Knight's script " + f.FsmName + ": " + ex.Message);
			}
		}
	}

	private static bool Calm()
	{
		GameManager silentInstance = GameManager.SilentInstance;
		HeroController silentInstance2 = HeroController.SilentInstance;
		PlayerData playerData = PlayerData.instance;
		if (!silentInstance || !silentInstance2 || !silentInstance.IsGameplayScene() || silentInstance.IsInSceneTransition || silentInstance.isPaused || Time.timeScale < 0.9f || playerData.atBench || playerData.isInventoryOpen || silentInstance2.cState.dead || silentInstance2.cState.hazardDeath || silentInstance2.cState.hazardRespawning)
		{
			return false;
		}
		if (!Active)
		{
			if (silentInstance2.acceptingInput && !silentInstance2.cState.recoiling && !silentInstance2.cState.recoilFrozen)
			{
				return !silentInstance2.cState.transitioning;
			}
			return false;
		}
		if (AcceptsInput && !State("recoiling", otherwise: false) && !State("recoilFrozen", otherwise: false) && !State("dead", otherwise: false) && !State("hazardDeath", otherwise: false) && !State("hazardRespawning", otherwise: false))
		{
			return !State("focusing", otherwise: false);
		}
		return false;
	}

	private static void Key()
	{
		if (listens == null)
		{
			return;
		}
		if (Versus.On)
		{
			asked = -1f;
			return;
		}
		if (Input.GetKeyDown(key.Value) && !Game.Instance.Choosing)
		{
			asked = Time.unscaledTime;
		}
		if (!(asked < 0f))
		{
			if (Time.unscaledTime - asked > 3f || Game.Instance.Choosing)
			{
				asked = -1f;
			}
			else if (Calm())
			{
				asked = -1f;
				Swap(Active ? Fighters.Other : Fighters.Knight);
			}
		}
	}

	public static void Swap(Fighter to)
	{
		if (to != Fighters.Now && to.Here)
		{
			bool num = to == Fighters.Knight && !Awake;
			Display.Again();
			safeUntil = Time.time + 0.6f;
			Quieten();
			Fighters.Become(to);
			if (!num)
			{
				Quieten();
			}
			if ((bool)Shell.Worn)
			{
				Shell.Worn.Flash();
			}
			else
			{
				(Active ? Body.gameObject : HeroController.instance.gameObject).SendMessage("flashWhiteQuick", SendMessageOptions.DontRequireReceiver);
			}
			if (Active && !ready)
			{
				Game.Instance.StartCoroutine(ReadySoon());
			}
			Game.Instance.Swapped();
		}
	}

	private static IEnumerator ReadySoon()
	{
		yield return new WaitForSeconds(0.3f);
		if (Active && !ready && Loadout.Given)
		{
			Ready();
		}
	}

	private static void Quieten()
	{
		try
		{
			if (Active && (bool)Body)
			{
				Traverse traverse = Traverse.Create(Body);
				if (traverse.Field("rb2d").GetValue() != null)
				{
					string[] array = new string[6] { "CancelAttack", "ResetMotion", "ResetAttacks", "ResetLook", "RegainControl", "StartAnimationControl" };
					foreach (string name in array)
					{
						traverse.Method(name).GetValue();
					}
					traverse.Method("AffectedByGravity", new Type[1] { typeof(bool) }, new object[1] { true }).GetValue();
					traverse.Method("SetDamageMode", new Type[1] { typeof(int) }, new object[1] { 0 }).GetValue();
				}
			}
			else if (!Active)
			{
				HeroController heroController = HeroController.instance;
				EventRegister.SendEvent(EventRegisterEvents.FsmCancel);
				heroController.CancelAttack();
				heroController.CancelDamageRecoil();
				heroController.RelinquishControl();
				heroController.RegainControl();
				heroController.StartAnimationControlToIdle();
				heroController.AffectedByGravity(gravityApplies: true);
			}
		}
		catch (Exception ex)
		{
			Game.Log.LogWarning($"tidying up before a change: {ex.InnerException ?? ex}");
		}
	}

	public static void Close()
	{
		Grow(1f);
		listens?.SetValue(null, true);
	}

	public static void Fit(float size)
	{
		if (!Active || !Body)
		{
			around = 0;
			Grow(1f);
			return;
		}
		if (tuned != Body.gameObject)
		{
			tuned = Body.gameObject;
			Tune();
		}
		if (++around >= 5)
		{
			if (around > 40)
			{
				woken = Body.gameObject;
			}
			Grow(size);
			if (!target)
			{
				Reach();
			}
		}
	}

	private static void Tune()
	{
		Traverse traverse = Traverse.Create(Body);
		HeroController heroController = HeroController.instance;
		string arg = string.Format("{0:F2}", traverse.Field("DAMAGE_FREEZE_WAIT").GetValue<float>());
		traverse.Field("DAMAGE_FREEZE_DOWN").SetValue(heroController.DAMAGE_FREEZE_DOWN);
		traverse.Field("DAMAGE_FREEZE_WAIT").SetValue(heroController.DAMAGE_FREEZE_WAIT);
		traverse.Field("DAMAGE_FREEZE_UP").SetValue(heroController.DAMAGE_FREEZE_UP);
		Game.Log.LogInfo($"a hit on the Knight now stops the game for {heroController.DAMAGE_FREEZE_WAIT:F2}s, before {arg}s");
	}

	public static bool His(Fsm script)
	{
		if ((bool)plugin)
		{
			FsmBool[] boolVariables = script.Variables.BoolVariables;
			if (boolVariables != null)
			{
				return Array.Exists(boolVariables, (FsmBool m) => m.Name == "FromKnight");
			}
		}
		return false;
	}

	private static void Grow(float size)
	{
		if (wide == null || tall == null || Mathf.Approximately(size, Size))
		{
			return;
		}
		float num = -1.39f * ownTall * (Size - size);
		bool saveOnConfigSet = wide.ConfigFile.SaveOnConfigSet;
		wide.ConfigFile.SaveOnConfigSet = false;
		try
		{
			wide.Value = ownWide * size;
			tall.Value = ownTall * size;
		}
		finally
		{
			wide.ConfigFile.SaveOnConfigSet = saveOnConfigSet;
		}
		Size = size;
		if ((bool)Body)
		{
			if (Active)
			{
				Traverse.Create(Body).Method(FacingRight ? "FaceRight" : "FaceLeft").GetValue();
				Body.transform.position += Vector3.up * num;
				Game.Log.LogInfo($"the Knight's size is now {size:F2}");
			}
			Reach();
		}
	}

	private static void Reach()
	{
		if (!target)
		{
			target = (Body ? Body.transform.Find("HeroBox") : null);
		}
		if ((bool)target)
		{
			float num = ((Size > 1.01f) ? ((2.12f / Size + -1.39f - -1.28f) / 1.17f) : 1f);
			target.localScale = new Vector3(1f, num, 1f);
			target.localPosition = new Vector3(0f, -1.28f - -1.28f * num, target.localPosition.z);
		}
	}

	private static void GroundForHisSize(ref Vector3 __result, Collider2D ___col2d)
	{
		if ((bool)___col2d)
		{
			__result.y -= ___col2d.offset.y * (Size - 1f);
		}
	}

	private static void HeightForHisSize(ref float __result, Collider2D ___col2d)
	{
		if ((bool)___col2d)
		{
			__result -= ___col2d.offset.y * (Size - 1f);
		}
	}

	private static T State<T>(string name, T otherwise)
	{
		if (!Body)
		{
			return otherwise;
		}
		return Traverse.Create(Body).Field("cState").Field(name)
			.GetValue<T>();
	}

	public static void Face(bool right)
	{
		if ((bool)Body)
		{
			Traverse.Create(Body).Method(right ? "FaceRight" : "FaceLeft").GetValue();
		}
	}

	public static void Heal()
	{
		if (Active && (bool)Body)
		{
			Traverse.Create(Body).Method("MaxHealth").GetValue();
		}
	}

	public static void Listen(bool on)
	{
		if (Active && (bool)Body)
		{
			Traverse.Create(Body).Method(on ? "AcceptInput" : "IgnoreInput").GetValue();
		}
	}

	public static string? Copy()
	{
		object own = Own;
		if (own == null)
		{
			return null;
		}
		return JsonUtility.ToJson(own);
	}

	public static void PutBack(string? copy)
	{
		if (copy != null)
		{
			object own = Own;
			if (own != null)
			{
				JsonUtility.FromJsonOverwrite(copy, own);
			}
		}
	}

	public static void GiveEverything(List<int>? charms)
	{
		object own = Own;
		if (own == null)
		{
			return;
		}
		Traverse t = Traverse.Create(own);
		if (charms == null)
		{
			charms = Charms ?? new List<int>();
		}
		List<(Traverse f, object)> list = (from p in new string[7] { "respawnScene", "respawnMarkerName", "respawnType", "mapZone", "respawnFacingRight", "hazardRespawnFacingRight", "bossRushMode" }
			select t.Field(p) into f
			where f.FieldExists()
			select (f: f, f.GetValue())).ToList();
		t.Method("AddGGPlayerDataOverrides").GetValue();
		foreach (var (traverse, value) in list)
		{
			traverse.SetValue(value);
		}
		t.Field("royalCharmState").SetValue(4);
		t.Field("canOvercharm").SetValue(true);
		List<int> list2 = charms.Where((int c) => c >= 1 && c <= 40).Append(36).Distinct()
			.ToList();
		for (int num = 1; num <= 40; num++)
		{
			t.Field("equippedCharm_" + num).SetValue(list2.Contains(num));
		}
		t.Field("equippedCharms").SetValue(list2);
		t.Method("CalculateNotchesUsed").GetValue();
		t.Field("overcharmed").SetValue(t.Field("charmSlotsFilled").GetValue<int>() > t.Field("charmSlots").GetValue<int>());
		t.Field("maxHealth").SetValue(t.Field("maxHealthBase").GetValue<int>());
		t.Field("health").SetValue(t.Field("maxHealthBase").GetValue<int>());
	}

	public static void Limit()
	{
		object own = Own;
		if (own == null)
		{
			return;
		}
		Traverse t = Traverse.Create(own);
		Most("maxHealthBase", Rules.Masks.Value);
		Most("maxHealth", Rules.Masks.Value);
		Most("health", Rules.Masks.Value);
		Most("nailDamage", 5 + 4 * Rules.Blade.Value);
		if (Rules.Soul.Value < 2)
		{
			Most("MPReserveMax", 0);
			Most("MPReserve", 0);
		}
		if (Rules.Soul.Value < 1)
		{
			Most("MPCharge", 33);
		}
		if (Rules.Gear.Value)
		{
			return;
		}
		for (int i = 1; i <= 40; i++)
		{
			if (i != 36)
			{
				t.Field("equippedCharm_" + i).SetValue(false);
			}
		}
		t.Field("equippedCharms").SetValue(new List<int> { 36 });
		t.Method("CalculateNotchesUsed").GetValue();
		t.Field("overcharmed").SetValue(false);
		void Most(string name, int most)
		{
			Traverse traverse = t.Field(name);
			traverse.SetValue(Mathf.Min(traverse.GetValue<int>(), most));
		}
	}

	public static void Ready()
	{
		if (Active && (bool)Body)
		{
			Traverse traverse = Traverse.Create(Body);
			ready = true;
			Mend("before the fight");
			try
			{
				PlayMakerFSM.BroadcastEvent("UPDATE NAIL DAMAGE");
				traverse.Method("CharmUpdate").GetValue();
				traverse.Method("AddMPCharge", new Type[1] { typeof(int) }, new object[1] { 198 }).GetValue();
			}
			catch (Exception ex)
			{
				Game.Log.LogWarning("his charms didn't take effect: " + (ex.InnerException ?? ex).Message);
				Heal();
			}
			PlayMakerFSM.BroadcastEvent("CHARM INDICATOR CHECK");
			Game.Log.LogInfo(string.Format("the Knight is ready: health {0} of {1}, charms {2}", Health, MaxHealth, string.Join(" ", Charms ?? new List<int>())));
		}
	}

	public static void Settle()
	{
		if (Active && (bool)Body)
		{
			Traverse.Create(Body).Method("CharmUpdate").GetValue();
		}
	}

	public static bool OnCharmScreen(GameObject? thing)
	{
		if (Active && (bool)thing && page?.GetValue(plugin) is GameObject gameObject && (bool)gameObject)
		{
			return thing.transform.IsChildOf(gameObject.transform);
		}
		return false;
	}

	internal static void Tell()
	{
		if (!(page?.GetValue(plugin) is GameObject gameObject) || !gameObject)
		{
			Remote.Note("  no charm screen");
			return;
		}
		Remote.Note(string.Format("  charm screen on {0}/{1} at {2} scale {3} layer {4} under {5}; scripts {6}", gameObject.activeSelf, gameObject.activeInHierarchy, gameObject.transform.position, gameObject.transform.lossyScale, gameObject.layer, gameObject.transform.parent?.name, string.Join(", ", from f in (from f in gameObject.GetComponentsInChildren<PlayMakerFSM>(includeInactive: true)
				where f.gameObject.activeInHierarchy
				select f).Take(12)
			select f.name + "/" + f.FsmName + ":" + f.ActiveStateName)));
		Remote.Note("  drawn: " + string.Join(", ", from r in (from r in gameObject.GetComponentsInChildren<Renderer>(includeInactive: true)
				where r.gameObject.activeInHierarchy
				select r).Take(30)
			select string.Format("{0} {1} {2} {3} layer {4} {5}", r.name, r.enabled ? "on" : "off", r.isVisible ? "seen" : "unseen", (Vector2)r.bounds.center, r.gameObject.layer, (r is SpriteRenderer { color: var color } spriteRenderer) ? (color.a.ToString("F2") + (spriteRenderer.sprite ? "" : " no sprite")) : (r.sharedMaterial ? r.sharedMaterial.shader.name : "no material"))));
	}

	public static void ShowCharms()
	{
		if (!Active || turnPage == null || !(page?.GetValue(plugin) is GameObject gameObject) || !gameObject || gameObject.activeSelf)
		{
			return;
		}
		try
		{
			turnPage.Invoke(null, new object[1]);
			Game.Log.LogInfo("charm screen opened");
		}
		catch (Exception ex)
		{
			Game.Log.LogError($"The charm screen didn't open: {ex.InnerException ?? ex}");
		}
	}

	public static void Update()
	{
		Key();
		if (!Active || turnPage == null || Time.unscaledTime < nextReminder || PlayerData.instance.isInventoryOpen)
		{
			return;
		}
		nextReminder = Time.unscaledTime + 1f;
		InventoryPaneList.SetNextOpen("Tools");
		if (ready && (bool)Body)
		{
			if (Rules.Endless)
			{
				Fill();
			}
			Vessels();
		}
	}

	private static bool NoDeath(ref IEnumerator __result)
	{
		if (!Game.InArena)
		{
			return true;
		}
		__result = NoArenaDeath.Lost("The Knight");
		return false;
	}

	public static void Fall(bool down)
	{
		if ((bool)Body)
		{
			Traverse traverse = Traverse.Create(Body);
			if (down)
			{
				Still();
				traverse.Method("RelinquishControl").GetValue();
				traverse.Method("StopAnimationControl").GetValue();
				traverse.Method("AffectedByGravity", new Type[1] { typeof(bool) }, new object[1] { true }).GetValue();
			}
			else
			{
				traverse.Method("RegainControl").GetValue();
				traverse.Method("StartAnimationControl").GetValue();
			}
		}
	}

	private static void NoMoreMasks()
	{
		if (!Loadout.Limited || Rules.Masks.Value >= 10)
		{
			return;
		}
		object own = Own;
		if (own == null)
		{
			return;
		}
		Traverse traverse = Traverse.Create(own);
		string[] array = new string[2] { "maxHealth", "health" };
		foreach (string name in array)
		{
			if (traverse.Field(name).GetValue<int>() > Rules.Masks.Value)
			{
				traverse.Field(name).SetValue(Rules.Masks.Value);
			}
		}
	}

	private static bool Unharmed()
	{
		if (!Whole)
		{
			Mend("hit");
		}
		if (!Game.Instance.Tour.Running && !Safe)
		{
			return !Game.Instance.HealOnReturn;
		}
		return false;
	}

	private static void HitsOnHim(ref int damageAmount)
	{
		if (damageAmount > 0 && Game.Instance.Fighting)
		{
			damageAmount = Rules.Hit(damageAmount);
		}
	}

	private static void NoFocus(ref bool __result)
	{
		__result &= Rules.Healing.Value || !Game.Instance.Fighting;
	}

	private static bool SoulStays()
	{
		return !Rules.Endless;
	}

	private static void Vessels()
	{
		if (Traverse.Create(Own).Field("MPReserve").GetValue<int>() <= 0)
		{
			return;
		}
		PlayMakerFSM soulVesselFSM = GameCameras.instance.soulVesselFSM;
		if ((object)soulVesselFSM == null || !soulVesselFSM)
		{
			return;
		}
		PlayMakerFSM[] componentsInChildren = soulVesselFSM.GetComponentsInChildren<PlayMakerFSM>();
		foreach (PlayMakerFSM playMakerFSM in componentsInChildren)
		{
			if (playMakerFSM.FsmName == "vessel_orb" && playMakerFSM.ActiveStateName == "Empty")
			{
				playMakerFSM.SendEvent("MP RESERVE UP");
			}
		}
	}

	internal static void TellSoul()
	{
		if (!Active)
		{
			Remote.Note($"  silk {PlayerData.instance.silk} of {PlayerData.instance.CurrentSilkMax}, endless {Rules.Endless}");
			return;
		}
		Traverse t = Traverse.Create(Own);
		Remote.Note(string.Format("  his soul {0} of {1}, vessels {2} of {3}, endless {4}, ready {5}; on screen: ", Of("MPCharge"), Of("maxMP"), Of("MPReserve"), Of("MPReserveMax"), Rules.Endless, ready) + string.Join("; ", from f in UnityEngine.Object.FindObjectsByType<PlayMakerFSM>(FindObjectsSortMode.None).Where((PlayMakerFSM f) =>
			{
				switch (f.FsmName)
				{
				case "Soul Orb Control":
				case "vessel_orb":
				case "Vessel Drain":
					return true;
				default:
					return false;
				}
			})
			select f.name + " " + f.ActiveStateName));
		string Of(string name)
		{
			return t.Field(name).GetValue<int>().ToString();
		}
	}

	private static void Fill()
	{
		Traverse t = Traverse.Create(Own);
		int num = ((Rules.Soul.Value < 1) ? 33 : Of("maxMP"));
		if (Of("MPCharge") < num || Of("MPReserve") < Of("MPReserveMax"))
		{
			Traverse.Create(Body).Method("AddMPCharge", new Type[1] { typeof(int) }, new object[1] { num + Of("MPReserveMax") }).GetValue();
		}
		int Of(string name)
		{
			return t.Field(name).GetValue<int>();
		}
	}

	private static void LittleSoul(object __instance)
	{
		if (Rules.Soul.Value <= 0 && Game.Instance.Fighting)
		{
			Traverse traverse = Traverse.Create(__instance).Field("MPCharge");
			if (traverse.GetValue<int>() > 33)
			{
				traverse.SetValue(33);
			}
		}
	}

	private static void SpeakToTheKnight(Fsm __instance, ref GameObject __result)
	{
		if (Active && (bool)__result && (bool)HeroController.SilentInstance && !(__result != HeroController.SilentInstance.gameObject))
		{
			GameObject gameObject = __instance.GameObject;
			if ((bool)gameObject && Fights.Has(gameObject.scene.name) && (bool)Body)
			{
				__result = Body.gameObject;
			}
		}
	}
}
