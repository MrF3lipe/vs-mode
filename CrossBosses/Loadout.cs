using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using GlobalSettings;
using HarmonyLib;
using Newtonsoft.Json;
using UnityEngine;

namespace CrossBosses;

internal static class Loadout
{
	internal class Outfit
	{
		public string Crest = "";

		public Dictionary<string, string[]> Slots = new Dictionary<string, string[]>();

		public Dictionary<string, string> Extra = new Dictionary<string, string>();

		public List<int>? Charms;
	}

	public static ConfigEntry<bool> Everything = null;

	private static Outfit? worn;

	private static readonly string[] Abilities = new string[32]
	{
		"hasDash", "hasBrolly", "hasWalljump", "hasDoubleJump", "hasChargeSlash", "hasSuperJump", "hasHarpoonDash", "hasNeedolin", "hasNeedolinMemoryPowerup", "hasSilkSpecial",
		"hasNeedleThrow", "hasThreadSphere", "hasParry", "hasSilkCharge", "hasSilkBomb", "hasSilkBossNeedle", "UnlockedExtraBlueSlot", "UnlockedExtraYellowSlot", "HasSeenDash", "HasSeenWalljump",
		"HasSeenSuperJump", "HasSeenNeedolin", "HasSeenNeedolinUp", "HasSeenNeedolinDown", "HasSeenHarpoon", "HasSeenEvaHeal", "HasSeenSilkHearts", "SeenBindPrompt", "SeenToolGetPrompt", "SeenToolWeaponGetPrompt",
		"SeenToolEquipPrompt", "SeenToolUsePrompt"
	};

	public static bool Given { get; private set; }

	public static bool Limited { get; private set; }

	private static string Notes => Path.Combine(Paths.ConfigPath, "VSMode.equipment.json");

	public static void Give()
	{
		if (worn == null)
		{
			worn = Read() ?? Look();
		}
		Limited = false;
		PlayerData instance = PlayerData.instance;
		string[] abilities = Abilities;
		foreach (string text in abilities)
		{
			FieldInfo field = typeof(PlayerData).GetField(text);
			if ((object)field != null)
			{
				field.SetValue(instance, true);
			}
			else
			{
				Game.Log.LogWarning("no save entry " + text);
			}
		}
		instance.maxHealthBase = (instance.maxHealth = (instance.health = 10));
		instance.IsSilkSpoolBroken = false;
		instance.silkMax = (instance.silk = 18);
		instance.silkRegenMax = 3;
		instance.nailUpgrades = 4;
		instance.ToolPouchUpgrades = (instance.ToolKitUpgrades = 4);
		instance.ShellShards = Gameplay.GetCurrencyCap(CurrencyType.Shard);
		List<ToolItem> list = (from t in ToolItemManager.GetAllTools()
			where t
			select t).ToList();
		Dictionary<string, ToolItem> known = list.ToDictionary((ToolItem t) => t.name);
		Dictionary<string, string> better = new Dictionary<string, string>();
		foreach (ToolItem item in list)
		{
			ToolItem value = Traverse.Create(item).Field("getReplaces").GetValue<ToolItem>();
			if ((object)value != null && (bool)value)
			{
				better[value.name] = item.name;
			}
			if (known.ContainsKey(item.name + " Upgraded"))
			{
				better[item.name] = item.name + " Upgraded";
			}
		}
		foreach (ToolItem item2 in list)
		{
			try
			{
				instance.SetToolData(item2.name, new ToolItemsData.Data
				{
					IsUnlocked = true,
					IsHidden = better.ContainsKey(item2.name),
					HasBeenSeen = true,
					HasBeenSelected = true,
					AmountLeft = ToolItemManager.GetToolStorageAmount(item2)
				});
				if (item2 is ToolItemStatesLiquid)
				{
					Traverse.Create(item2).Method("RefillRefills", new Type[1] { typeof(bool) }, new object[1] { false }).GetValue();
				}
			}
			catch (Exception ex)
			{
				Game.Log.LogWarning("tool " + item2.name + ": " + ex.GetType().Name + " " + ex.Message);
			}
		}
		List<ToolCrest> list2 = (from c in ToolItemManager.GetAllCrests()
			where !c.IsHidden
			select c).ToList();
		Dictionary<string, string> dictionary = list2.ToDictionary((ToolCrest c) => c.name, (ToolCrest c) =>
		{
			ToolCrest value3 = Traverse.Create(c).Field("previousVersion").GetValue<ToolCrest>();
			return ((object)value3 == null || !value3) ? "" : value3.name;
		});
		foreach (ToolCrest item3 in list2)
		{
			string text2 = item3.name;
			while (text2 != "" && !worn.Slots.ContainsKey(text2))
			{
				text2 = (dictionary.TryGetValue(text2, out var value2) ? value2 : "");
			}
			string[] kept = ((text2 == "") ? Array.Empty<string>() : worn.Slots[text2]);
			instance.ToolEquips.SetData(item3.name, new ToolCrestsData.Data
			{
				IsUnlocked = true,
				Slots = item3.Slots.Select((ToolCrest.SlotInfo _, int index) => new ToolCrestsData.SlotData
				{
					IsUnlocked = true,
					EquippedTool = Fit(kept.ElementAtOrDefault(index))
				}).ToList()
			});
		}
		foreach (KeyValuePair<string, string> item4 in worn.Extra)
		{
			instance.ExtraToolEquips.SetData(item4.Key, new ToolCrestsData.SlotData
			{
				IsUnlocked = true,
				EquippedTool = Fit(item4.Value)
			});
		}
		string crest = (dictionary.ContainsKey(worn.Crest) ? worn.Crest : "Hunter");
		while (true)
		{
			string key = dictionary.FirstOrDefault((KeyValuePair<string, string> e) => e.Value == crest).Key;
			if (key == null)
			{
				break;
			}
			crest = key;
		}
		instance.CurrentCrestID = crest;
		instance.IsCurrentCrestTemp = false;
		try
		{
			KnightMod.GiveEverything(worn.Charms);
		}
		catch (Exception arg)
		{
			Game.Log.LogError($"The Knight's gear failed: {arg}");
		}
		Given = true;
		Game.Log.LogInfo(string.Format("everything given: {0} tools, {1} crests, wearing {2} with {3}; charms {4}", list.Count, list2.Count, crest, string.Join(", ", instance.ToolEquips.GetData(crest).Slots.Select((ToolCrestsData.SlotData s) => (!(s.EquippedTool == "")) ? s.EquippedTool : "-")), string.Join(" ", KnightMod.Charms ?? new List<int>())));
		string Fit(string? tool)
		{
			if (!string.IsNullOrEmpty(tool))
			{
				if (!better.TryGetValue(tool, out string value3))
				{
					if (!known.ContainsKey(tool))
					{
						return "";
					}
					return tool;
				}
				return value3;
			}
			return "";
		}
	}

	public static void Limit()
	{
		Limited = true;
		PlayerData instance = PlayerData.instance;
		int b = (new int[3] { 9, 13, 18 })[Rules.Soul.Value];
		instance.maxHealthBase = (instance.maxHealth = (instance.health = Mathf.Min(instance.maxHealthBase, Rules.Masks.Value)));
		instance.nailUpgrades = Mathf.Min(instance.nailUpgrades, Rules.Blade.Value);
		instance.silkMax = Mathf.Min(instance.silkMax, b);
		instance.silk = Mathf.Min(instance.silk, instance.silkMax);
		instance.silkRegenMax = Mathf.Min(instance.silkRegenMax, (new int[3] { 0, 1, 3 })[Rules.Soul.Value]);
		if (!Rules.Gear.Value)
		{
			foreach (ToolCrest allCrest in ToolItemManager.GetAllCrests())
			{
				ToolCrestsData.Data data = instance.ToolEquips.GetData(allCrest.name);
				if (data.Slots != null)
				{
					data.Slots = data.Slots.Select((ToolCrestsData.SlotData s) =>
					{
						s.EquippedTool = "";
						return s;
					}).ToList();
					instance.ToolEquips.SetData(allCrest.name, data);
				}
			}
			foreach (string item in instance.ExtraToolEquips.GetValidNames().ToList())
			{
				ToolCrestsData.SlotData data2 = instance.ExtraToolEquips.GetData(item);
				data2.EquippedTool = "";
				instance.ExtraToolEquips.SetData(item, data2);
			}
		}
		KnightMod.Limit();
		Game.Log.LogInfo($"rules: {Rules.Modes[Rules.Mode.Value]}, {Rules.Power}, {instance.maxHealth} masks, needle {instance.nailUpgrades}, silk {instance.silkMax}, gear {Rules.Gear.Value}, healing {Rules.Healing.Value}");
	}

	public static void Returned()
	{
		Given = (Limited = false);
	}

	public static void Learn()
	{
		if (!Given)
		{
			return;
		}
		try
		{
			worn = Look();
			File.WriteAllText(Notes, JsonConvert.SerializeObject(worn, Formatting.Indented));
			Game.Log.LogInfo("equipment remembered: " + worn.Crest + ", charms " + string.Join(" ", worn.Charms ?? new List<int>()));
		}
		catch (Exception arg)
		{
			Game.Log.LogError($"Equipment couldn't be written down: {arg}");
		}
	}

	private static Outfit Look()
	{
		PlayerData instance = PlayerData.instance;
		Outfit outfit = new Outfit
		{
			Crest = ((instance.IsCurrentCrestTemp && !string.IsNullOrEmpty(instance.PreviousCrestID)) ? instance.PreviousCrestID : (instance.CurrentCrestID ?? "")),
			Charms = (KnightMod.Charms ?? (worn ?? Read())?.Charms)
		};
		foreach (ToolCrest allCrest in ToolItemManager.GetAllCrests())
		{
			ToolCrestsData.Data data = instance.ToolEquips.GetData(allCrest.name);
			if (data.IsUnlocked && data.Slots != null)
			{
				outfit.Slots[allCrest.name] = data.Slots.Select((ToolCrestsData.SlotData s) => s.EquippedTool ?? "").ToArray();
			}
		}
		foreach (string item in instance.ExtraToolEquips.GetValidNames().ToList())
		{
			outfit.Extra[item] = instance.ExtraToolEquips.GetData(item).EquippedTool ?? "";
		}
		return outfit;
	}

	private static Outfit? Read()
	{
		try
		{
			return File.Exists(Notes) ? JsonConvert.DeserializeObject<Outfit>(File.ReadAllText(Notes)) : null;
		}
		catch (Exception ex)
		{
			Game.Log.LogWarning("the equipment file can't be read, starting from the save's: " + ex.Message);
			return null;
		}
	}

	public static void Refresh()
	{
		ToolItemManager toolItemManager = UnityEngine.Object.FindAnyObjectByType<ToolItemManager>();
		if ((bool)toolItemManager)
		{
			Traverse.Create(toolItemManager).Field("queueAttackToolsChanged").SetValue(true);
		}
		ToolItemManager.RefreshEquippedState();
		ToolItemManager.SendEquippedChangedEvent(force: true);
		ToolItemManager.ReportAllBoundAttackToolsUpdated();
		if ((bool)GameCameras.instance && (bool)GameCameras.instance.silkSpool)
		{
			GameCameras.instance.silkSpool.DrawSpool();
		}
		EventRegister.SendEvent(EventRegisterEvents.HealthUpdate);
		PlayMakerFSM.BroadcastEvent("CHARM INDICATOR CHECK");
	}
}
