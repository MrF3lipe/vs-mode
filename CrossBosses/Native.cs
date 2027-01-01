using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using HutongGames.PlayMaker;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.SceneManagement;

namespace CrossBosses;

internal static class Native
{
	internal class Fight
	{
		public string Key = "";

		public string Name = "";

		public string Room = "";

		public string Door = "";

		public Vector2? At;

		public string[] Bosses = Array.Empty<string>();

		public string[] Save = Array.Empty<string>();

		public string[] Met = Array.Empty<string>();

		public float Stay = 5f;
	}

	public static readonly Fight[] All = new Fight[54]
	{
		F("Moss Mother", "Tut_03", "right1", 32f, 18f, "Mossbone Mother", "defeatedMossMother +encounteredMossMother +churchKeeperIntro @Moss_Vine_Cluster", "defeatedMossMother"),
		F("Moss Mothers", "Weave_03", "right1", 30f, 28f, "Mossbone Mother A|Mossbone Mother B", "", ""),
		F("Bell Beast", "Bone_05", "left1", 65f, 8f, "Bone Beast", "defeatedBellBeast +encounteredBellBeast BellCentipedeWaiting BellCentipedeLocked", "defeatedBellBeast"),
		F("Skull Tyrant", "Bone_15", "left1", 70f, 14f, "Skull King", "skullKingDefeated skullKingAwake skullKingInvaded skullKingWillInvade skullKingKilled skullKingDefeatedBlackThreaded", "skullKingDefeated skullKingAwake"),
		F("Lace", "Bone_East_12", "left1", 90f, 9f, "Lace Boss1", "defeatedLace1 +encounteredLace1 encounteredLace1Grotto laceLeftDocks visitedCitadel +hasDash", "defeatedLace1"),
		F("Fourth Chorus", "Bone_East_08", "left1", 76f, 7f, "SG_head", "!Boss_Scene:ENTER defeatedSongGolem +encounteredSongGolem destroyedSongGolemRock +hasBrolly", "defeatedSongGolem"),
		F("Savage Beastfly", "Ant_19", "left1", 43f, 36f, "Bone Flyer Giant", "defeatedBoneFlyerGiant", "defeatedBoneFlyerGiant"),
		F("Raging Beastfly", "Bone_East_08", "right1", 82f, 16f, "Bone Flyer Giant", "#Bone_East_08_boss_beastfly +defeatedSongGolem +encounteredSongGolem defeatedBoneFlyerGiantGolemScene", "defeatedBoneFlyerGiantGolemScene"),
		F("Gurr the Outcast", "Bone_East_18b", "left1", 165f, 9f, "Bone Hunter Trapper", "defeatedAntTrapper +encounteredAntTrapper", "encounteredAntTrapper defeatedAntTrapper"),
		F("Craggler", "Crawl_04", "right1", 73f, 4f, "Roof Crab", "roofCrabDefeated +roofCrabEncountered", "roofCrabDefeated"),
		F("Moorwing", "Greymoor_08", "right1", 60f, 10f, "Vampire Gnat", "defeatedVampireGnatBoss visitedBellhart allowVampireGnatInAltLoc +encounteredVampireGnatBoss CaravanTroupeLocation=0", "encounteredVampireGnatBoss defeatedVampireGnatBoss"),
		F("Shakra", "Greymoor_08", "right1", 45f, 8f, "Mapper Spar NPC", "!Mapper_Spar_NPC:MAPPER_CALL !Mapper_Call_Pole:MAPPER_SPAR_START !Mapper_Spar_NPC:BATTLE_HERO !Mapper_Spar_NPC:BATTLE_HERO !Mapper_Spar_NPC:BATTLE_HERO !Mapper_Spar_NPC:BATTLE_HERO blackThreadWorld visitedBellhart=1 +defeatedVampireGnatBoss CaravanTroupeLocation=0", ""),
		F("Sister Splinter", "Shellwood_18", "left1", 44f, 9f, "Splinter Queen", "*Battle_Start_Range defeatedSplinterQueen +encounteredSplinterQueen splinterQueenSproutCut splinterQueenSproutGrewLarge", "encounteredSplinterQueen defeatedSplinterQueen"),
		F("Widow", "Belltown_Shrine", "right1", 62f, 9f, "Spinner Boss", "spinnerDefeated +encounteredSpinner bellShrineBellhart hasNeedolin", "encounteredSpinner spinnerDefeated", 2.5f),
		F("Great Conchflies", "Coral_11", "left1", 62f, 18f, "Driller A|Driller B", "defeatedCoralDrillers +encounteredCoralDrillers coralDrillerSoloReady", "encounteredCoralDrillers defeatedCoralDrillers"),
		F("Raging Conchfly", "Coral_27", "left1", 14f, 36f, "Coral Conch Driller Giant Solo", "defeatedCoralDrillerSolo +encounteredCoralDrillerSolo +defeatedCoralDrillers +coralDrillerSoloReady", "encounteredCoralDrillerSolo defeatedCoralDrillerSolo"),
		F("Last Judge", "Coral_Judge_Arena", "left1", 42f, 25f, "Last Judge", "defeatedLastJudge +encounteredLastJudge SeenLastJudgeGateOpen visitedCitadel citadelWoken CaravanTroupeLocation=0 +bellShrineBellhart +bellShrineBoneForest +bellShrineGreymoor +bellShrineShellwood +bellShrineWilds", "encounteredLastJudge defeatedLastJudge", 7f),
		F("Phantom", "Organ_01", "left1", 92f, 105f, "Phantom", "defeatedPhantom +encounteredPhantom", "encounteredPhantom defeatedPhantom", 2.5f),
		F("Cogwork Dancers", "Cog_Dancers", "left1", 0f, 0f, "Dancer A|Dancer B", "defeatedCogworkDancers +encounteredCogworkDancers UnlockedMelodyLift", "encounteredCogworkDancers defeatedCogworkDancers"),
		F("Trobbio", "Library_13", "left1", 64f, 16f, "Trobbio", "defeatedTrobbio +encounteredTrobbio trobbioCleanedUp defeatedTormentedTrobbio blackThreadWorld", "encounteredTrobbio defeatedTrobbio"),
		F("Tormented Trobbio", "Library_13", "left1", 64f, 16f, "Tormented Trobbio", "!Grand_Stage_Scene=Trobbio_Ready_2 +defeatedTrobbio +encounteredTrobbio +trobbioCleanedUp defeatedTormentedTrobbio +encounteredTormentedTrobbio +tormentedTrobbioLurking +blackThreadWorld", "encounteredTormentedTrobbio defeatedTormentedTrobbio"),
		F("Garmond and Zaza", "Library_09", "left1", 71f, 17f, "Garmond Fighter", "!Garmond_Fighter:BATTLE_START garmondLibraryDefeatedHornet garmondInEnclave +garmondLibrarySeen blackThreadWorld +garmondInLibrary +garmondLibraryMet +garmondLibraryOffered +metGarmond", "garmondLibraryDefeatedHornet garmondLibraryMet"),
		F("Lost Garmond", "Coral_33", "right1", 0f, 0f, "Garmond Black Threaded Fighter", "*Garmond_Black_Threaded_Fighter garmondBlackThreadDefeated +blackThreadWorld +garmondFinalQuestReady", "garmondBlackThreadDefeated"),
		F("Forebrothers Signis and Gron", "Dock_09", "left1", 0f, 0f, "Dock Guard Slasher|Dock Guard Thrower", "defeatedDockForemen +encounteredDockForemen", "encounteredDockForemen defeatedDockForemen"),
		F("Father of the Flame", "Belltown_08", "right1", 62f, 14f, "Wisp Pyre Effigy", "!Wisp_Pyre_Effigy:ENTER !Wisp_Pyre_Effigy:ENTER defeatedWispPyreEffigy", "defeatedWispPyreEffigy"),
		F("Disgraced Chef Lugoli", "Dust_Chef", "left1", 34f, 36f, "Roachkeeper Chef (1)", "!Battle_Scene:START defeatedRoachkeeperChef roachkeeperChefCorpsePrepared", "defeatedRoachkeeperChef"),
		F("Groal the Great", "Shadow_18", "left1", 55f, 12f, "Swamp Shaman", "DefeatedSwampShaman", "DefeatedSwampShaman"),
		F("Broodmother", "Slab_16b", "left1", 51f, 8f, "Slab Fly Broodmother", "defeatedBroodMother tinyBroodMotherAppeared broodMotherEyeCollected", "defeatedBroodMother"),
		F("First Sinner", "Slab_10b", "left1", 0f, 0f, "First Weaver", "!Shrine_First_Weaver=Encountered hasSilkBomb +encounteredFirstWeaver defeatedFirstWeaver", "encounteredFirstWeaver defeatedFirstWeaver", 2.5f),
		F("Second Sentinel", "Hang_17b", "left1", 0f, 0f, "Song Knight", "defeatedSongChevalierBoss +encounteredSongChevalierBoss", "encounteredSongChevalierBoss defeatedSongChevalierBoss"),
		F("The Unravelled", "Ward_02", "right1", 59f, 7f, "Conductor Boss", "wardBossDefeated +wardBossEncountered +collectedWardBossKey +wardBossHatchOpened +wardWoken", "wardBossEncountered wardBossDefeated"),
		F("Huge Flea", "Arborium_08", "left1", 45f, 31.6f, "Giant Flea", "tamedGiantFlea +uncagedGiantFlea", "tamedGiantFlea"),
		F("Voltvyrm", "Coral_29", "left1", 140f, 26f, "Zap Core Enemy", "defeatedZapCoreEnemy", "defeatedZapCoreEnemy"),
		F("Watcher at the Edge", "Coral_39", "right1", 142f, 10f, "Coral Warrior Grey", "!Coral_Warrior_Grey:WAKE defeatedGreyWarrior wokeGreyWarrior", "wokeGreyWarrior defeatedGreyWarrior"),
		F("Lace in the Cradle", "Song_Tower_01", "right1", 63f, 101f, "Lace Boss2 New", "!Lace_Boss2_New:BATTLE_START_REFIGHT defeatedLaceTower +encounteredLaceTower soulSnareReady", "encounteredLaceTower defeatedLaceTower", 3f),
		F("Grand Mother Silk", "Cradle_03", "left2", 35f, 134f, "Silk Boss", "!Challenge_Region:SPECIAL_CHALLENGE +encounteredSilk soulSnareReady UnlockSilkFinalCutscene", "encounteredSilk", 2f),
		F("Abersham the Insatiable", "Bay_Island_Pillars", "door_fastTravelExit", 103f, 175f, "Bay Gull Huge", "defeatedBayGull +bayHugeGullChasedFromTavern", "defeatedBayGull"),
		F("Captain Blueblood", "Bay_Treasure_Island", "door_memoryEnd", 290f, 57f, "Bay Pirate Boss", "!Final_Intro_NPC=Catch_Hero upgradedSeafarerCrest +bayPirateBossFinalEncountered", "bayPirateBossFinalEncountered upgradedSeafarerCrest"),
		F("Captain Blueblood's Raid", "Bay_01", "left1", 116f, 10.5f, "Bay Pirate Boss", "#Bay_01_boss !Battle_Scene:START defeatedBayTownAssault +UnlockedBaySubmersible +completedMemory_seafarer", "defeatedBayTownAssault"),
		F("Dreadclaw", "Bay_Cave_11", "left1", 150f, 52f, "Bay Pirate Hulk Kelp Variant", "!Bay_Pirate_Hulk_Kelp_Variant:BATTLE_START defeatedKelpPirateCrew +encounteredKelpPirateCrew", "encounteredKelpPirateCrew defeatedKelpPirateCrew"),
		F("Plasmidia", "Bay_Cave_10", "left1", 20f, 10f, "Blue Angel", "defeatedBlueAngel +encounteredBlueAngel", "encounteredBlueAngel defeatedBlueAngel"),
		F("Plasmalax", "Bay_Island_Basement", "left2", 290f, 14f, "Head", "#Bay_Island_Basement_boss blueWhale_encountered +BaySubmersibleDidFirstTravel", "blueWhale_encountered"),
		F("Bell Eater", "Bellway_Centipede_Arena", "top1", 99f, 11f, "Giant Centipede Head", "", "UnlockedFastTravelTeleport"),
		F("Crawfather", "Room_CrowCourt_02", "top1", 45f, 28f, "Crawfather", "defeatedCrowCourt +encounteredCrowCourt", "encounteredCrowCourt defeatedCrowCourt"),
		F("Shrine Guardian Seth", "Shellwood_22", "door1", 92f, 9f, "Seth", "!Seth:WAKE defeatedSeth +encounteredSeth", "encounteredSeth defeatedSeth"),
		F("Nyleth", "Shellwood_11b_Memory", "door_wakeInMemory", 27f, 112f, "Flower Queen Boss", "defeatedFlowerQueen +encounteredFlowerQueen", "encounteredFlowerQueen defeatedFlowerQueen", 2.5f),
		F("Palestag", "Clover_19", "left1", 0f, 0f, "Cloverstag White Boss", "defeatedWhiteCloverstag +encounteredWhiteCloverstag +encounteredWhiteCloverstagMid", "encounteredWhiteCloverstag defeatedWhiteCloverstag"),
		F("Clover Dancers", "Clover_10", "left1", 80f, 42f, "Dancer A|Dancer B", "!Green_Prince_Boss_NPC=Encountered_Start defeatedCloverDancers +encounteredCloverDancers", "encounteredCloverDancers defeatedCloverDancers", 2.5f),
		F("Skarrsinger Karmelita", "Memory_Ant_Queen", "door_wakeInMemory", 136f, 20f, "Hunter Queen Boss", "!Challenge_Region:SPECIAL_CHALLENGE ~Battle_Scene defeatedAntQueen", "defeatedAntQueen", 2.5f),
		F("Crust King Khann", "Memory_Coral_Tower", "door_wakeInMemory", 45f, 552f, "Coral King", "defeatedCoralKing +encounteredCoralKing", "encounteredCoralKing defeatedCoralKing", 2.5f),
		F("Pinstress", "Peak_07", "bot1", 25f, 90f, "Pinstress Boss", "!Pinstress_Control=Pinstress !Pinstress_Boss:START_BATTLE +PinstressPeakQuestOffered +PinstressPeakBattleOffered +PinstressPeakBattleAccepted +visitedIceCore +blackThreadWorld +hasSuperJump", "PinstressPeakBattleOffered"),
		F("Plasmified Zango", "Crawl_10", "right1", 0f, 0f, "Blue Assistant", "BlueAssistantEnemyEncountered BlueAssistantCorpseFound BlueAssistantBloodCount=4 +blackThreadWorld", "BlueAssistantEnemyEncountered"),
		F("Summoned Saviour", "Bone_Steel_Servant", "right1", 37f, 11f, "Abyss Mass", "!Steel_Servant_Scene=Summon_Start EncounteredSummonedSaviour", "EncounteredSummonedSaviour"),
		F("Lost Lace", "Abyss_Cocoon", "door_entry", 0f, 0f, "Lost Lace Boss", "+EncounteredLostLace +blackThreadWorld", "EncounteredLostLace", 2f)
	};

	private static readonly Dictionary<string, Fight> ByKey = All.ToDictionary((Fight f) => f.Key);

	public static readonly Fight Bench = new Fight
	{
		Key = "SS_Bench",
		Name = "the bench",
		Room = "cog_bench",
		At = new Vector2(20f, 9f),
		Save = new string[3] { "@cog__lever", "@cog__lever_(2)", "@Hornet__pressure__plate__small__persistent" }
	};

	public static Fight? Current;

	public static Fight? Next;

	public static bool Underway;

	public static bool Leaving;

	public static bool Quitting;

	private static readonly FieldInfo[] Kept = (from f in typeof(PlayerData).GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		where !f.IsNotSerialized && !f.IsInitOnly && (f.IsPublic || f.IsDefined(typeof(SerializeField))) && !f.IsDefined(typeof(JsonIgnoreAttribute))
		select f).ToArray();

	private static readonly FieldInfo[] KeptRooms = (from f in typeof(SceneData).GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		where !f.IsStatic && !f.IsNotSerialized
		select f).ToArray();

	private static string? player;

	private static string? rooms;

	private static string? knight;

	public static bool LastCheck = true;

	private static Dictionary<string, string>? names;

	private static readonly (string Room, string Owner, string Script, string Step)[] ends = new (string, string, string, string)[1] { ("Coral_Judge_Arena", "Boss Scene", "Control", "Wait for enter 2") };

	private static Fight F(string name, string room, string door, float x, float y, string bosses, string save, string met, float stay = 5f)
	{
		Fight fight = new Fight();
		fight.Key = "SS_" + new string(name.Where(char.IsLetterOrDigit).ToArray());
		fight.Name = name;
		fight.Room = room;
		fight.Door = door;
		fight.At = ((x == 0f) ? ((Vector2?)null) : new Vector2?(new Vector2(x, y)));
		fight.Bosses = bosses.Split('|');
		fight.Save = save.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
		fight.Met = met.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
		fight.Stay = stay;
		return fight;
	}

	public static Fight? Find(string? key)
	{
		if (!(key == Bench.Key))
		{
			if (key == null || !ByKey.TryGetValue(key, out Fight value))
			{
				return null;
			}
			return value;
		}
		return Bench;
	}

	public static void Changing(SceneLoad load)
	{
		if (!Underway)
		{
			return;
		}
		load.WillActivate += () =>
		{
			try
			{
				if (Leaving)
				{
					Restore();
				}
				else
				{
					Prepare(Next);
				}
			}
			catch (Exception arg)
			{
				Game.Log.LogError($"Save copy failed: {arg}");
			}
		};
	}

	private static void Prepare(Fight? fight)
	{
		if (player != null)
		{
			Restore();
		}
		else
		{
			knight = KnightMod.Copy();
			rooms = SaveDataUtility.SerializeSaveData(SceneData.instance);
			player = SaveDataUtility.SerializeSaveData(PlayerData.instance);
		}
		if (Versus.On || Loadout.Everything.Value)
		{
			try
			{
				Loadout.Give();
			}
			catch (Exception arg)
			{
				Game.Log.LogError($"Not everything could be unlocked: {arg}");
			}
		}
		if (fight != Bench)
		{
			try
			{
				Loadout.Limit();
			}
			catch (Exception arg2)
			{
				Game.Log.LogError($"The rules couldn't be applied: {arg2}");
			}
		}
		if (fight != Bench)
		{
			foreach (Fight item in Guest.Now.Guests.Select((Guest.Who g) => Find(g.Key)).OfType<Fight>())
			{
				foreach (string item2 in item.Save.Where((string e) =>
				{
					if ((e[0] == '+' || char.IsLetter(e[0])) && !e.Contains("blackThread"))
					{
						Fight? fight2 = fight;
						if (fight2 == null)
						{
							return true;
						}
						return !fight2.Save.Any((string s) => s.TrimStart('+') == e.TrimStart('+'));
					}
					return false;
				}))
				{
					Set(item2);
				}
			}
		}
		if (fight == null)
		{
			ToolItemManager.RefreshEquippedState();
			Game.Log.LogInfo($"save copied ({player.Length + rooms.Length} characters)");
			return;
		}
		List<string> list = new List<string>();
		bool flag = Guest.Now.Neutral && fight != Bench && Guest.Now.Host == fight.Key;
		foreach (string item3 in fight.Save.Where((string e) =>
		{
			bool flag2;
			switch (e[0])
			{
			case '!':
			case '#':
			case '*':
			case '@':
			case '~':
				flag2 = true;
				break;
			default:
				flag2 = false;
				break;
			}
			return !flag2;
		}))
		{
			list.Add(Set((flag && char.IsLetter(item3[0]) && item3.IndexOf("defeated", StringComparison.OrdinalIgnoreCase) >= 0 && !item3.Contains('=')) ? ("+" + item3) : item3));
		}
		if (!Enumerable.Contains(fight.Save, "+blackThreadWorld"))
		{
			list.Add(Set("blackThreadWorld"));
		}
		int num = Forget(SceneData.instance.PersistentBools, fight.Room) + Forget(SceneData.instance.PersistentInts, fight.Room);
		foreach (string item4 in fight.Save.Where((string e) => e[0] == '@'))
		{
			SceneData.instance.PersistentBools.SetValue(new PersistentItemData<bool>
			{
				SceneName = Exact(fight.Room),
				ID = item4.Substring(1).Replace("__", "\n").Replace('_', ' ')
					.Replace('\n', '_'),
				Value = true
			});
		}
		ToolItemManager.RefreshEquippedState();
		Game.Log.LogInfo(string.Format("save copied ({0} characters), {1} memories of {2} cleared, changed: {3}", player.Length + rooms.Length, num, fight.Room, string.Join(", ", list.Where((string n) => n != ""))));
	}

	private static int Forget<T, C>(SceneData.PersistentItemDataCollection<T, C> notes, string room) where C : SceneData.SerializableItemData<T>, new()
	{
		List<string> mine = new List<string>();
		notes.Mutate((PersistentItemData<T> d) =>
		{
			if (d.SceneName.StartsWith(room, StringComparison.OrdinalIgnoreCase))
			{
				mine.Add(d.SceneName + "\n" + d.ID);
			}
		});
		foreach (string item in mine)
		{
			string[] array = item.Split('\n');
			notes.Remove(array[0], array[1]);
		}
		return mine.Count;
	}

	private static string Set(string entry)
	{
		string text = entry.TrimStart('+');
		string text2 = ((entry[0] == '+') ? "true" : "false");
		if (text.Contains('='))
		{
			text2 = text.Split('=')[1];
			text = text.Split('=')[0];
		}
		FieldInfo field = typeof(PlayerData).GetField(text);
		if (field == null)
		{
			Game.Log.LogWarning("no save entry " + text);
			return text + "?";
		}
		object value = field.GetValue(PlayerData.instance);
		object obj;
		if (field.FieldType == typeof(bool))
		{
			bool flag = ((text2 == "true" || text2 == "1") ? true : false);
			obj = flag;
		}
		else if (field.FieldType.IsEnum)
		{
			obj = Enum.ToObject(field.FieldType, int.Parse(text2));
		}
		else if (field.FieldType == typeof(int))
		{
			obj = ((!(text2 == "false")) ? int.Parse(text2) : 0);
		}
		else
		{
			obj = ((field.FieldType == typeof(float)) ? ((object)((text2 == "false") ? 0f : float.Parse(text2, CultureInfo.InvariantCulture))) : text2);
		}
		object obj2 = obj;
		if (object.Equals(value, obj2))
		{
			return "";
		}
		field.SetValue(PlayerData.instance, obj2);
		return $"{text}={obj2}";
	}

	public static void Restore()
	{
		if (player == null || rooms == null)
		{
			return;
		}
		PlayerData obj = SaveDataUtility.DeserializeSaveData<PlayerData>(player);
		int num = 0;
		FieldInfo[] kept = Kept;
		foreach (FieldInfo fieldInfo in kept)
		{
			object value = fieldInfo.GetValue(obj);
			object value2 = fieldInfo.GetValue(PlayerData.instance);
			if ((fieldInfo.FieldType.IsValueType || fieldInfo.FieldType == typeof(string)) && !object.Equals(value, value2))
			{
				num++;
			}
			fieldInfo.SetValue(PlayerData.instance, value);
		}
		SceneData obj2 = SaveDataUtility.DeserializeSaveData<SceneData>(rooms);
		kept = KeptRooms;
		foreach (FieldInfo fieldInfo2 in kept)
		{
			fieldInfo2.SetValue(SceneData.instance, fieldInfo2.GetValue(obj2));
		}
		KnightMod.PutBack(knight);
		Loadout.Returned();
		ToolItemManager.RefreshEquippedState();
		Game.Log.LogInfo($"save put back, {num} entries had changed");
	}

	public static void Finish()
	{
		if (player != null)
		{
			Restore();
			LastCheck = Same();
			Forget();
			Loadout.Refresh();
		}
	}

	private static bool Same()
	{
		bool flag = SaveDataUtility.SerializeSaveData(PlayerData.instance) == player;
		bool flag2 = SaveDataUtility.SerializeSaveData(SceneData.instance) == rooms;
		bool flag3 = KnightMod.Copy() == knight;
		if (flag & flag2 & flag3)
		{
			Game.Log.LogInfo("the save is exactly as before the fight");
		}
		else
		{
			Game.Log.LogWarning($"save check: player {flag}, rooms {flag2}, the Knight {flag3}");
		}
		return flag & flag2;
	}

	public static bool PutBackForSaving()
	{
		if (player == null)
		{
			return false;
		}
		Restore();
		return Same();
	}

	public static void Forget()
	{
		player = (rooms = (knight = null));
		Loadout.Returned();
	}

	public static string Exact(string room)
	{
		Dictionary<string, string> dictionary = names;
		if (dictionary == null || dictionary.Count <= 0)
		{
			names = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			foreach (IResourceLocator resourceLocator in Addressables.ResourceLocators)
			{
				foreach (object key in resourceLocator.Keys)
				{
					if (key is string text && text.StartsWith("Scenes/", StringComparison.OrdinalIgnoreCase))
					{
						names[text.Substring(7)] = text.Substring(7);
					}
				}
			}
		}
		if (!names.TryGetValue(room, out string value))
		{
			return room;
		}
		return value;
	}

	public static void EndStory(Scene scene)
	{
		foreach (var item2 in ends.Where(((string Room, string Owner, string Script, string Step) e) => e.Room.Equals(scene.name, StringComparison.OrdinalIgnoreCase)))
		{
			string owner = item2.Owner;
			string script = item2.Script;
			string item = item2.Step;
			PlayMakerFSM playMakerFSM = scene.GetRootGameObjects().SelectMany((GameObject r) => r.GetComponentsInChildren<PlayMakerFSM>(includeInactive: true)).FirstOrDefault((PlayMakerFSM f) => f.name == owner && f.FsmName == script);
			if ((bool)playMakerFSM)
			{
				playMakerFSM.Fsm.InitData();
			}
			if ((bool)playMakerFSM)
			{
				FsmState state = playMakerFSM.Fsm.GetState(item);
				if (state != null)
				{
					FsmStateAction[] actions = state.Actions;
					for (int num = 0; num < actions.Length; num++)
					{
						actions[num].Enabled = false;
					}
					state.Transitions = Array.Empty<FsmTransition>();
					Game.Log.LogInfo(scene.name + ": the story ends at " + item);
					continue;
				}
			}
			Game.Log.LogWarning(scene.name + ": no " + owner + "/" + script + "/" + item);
		}
	}

	public static void SwitchOn(Fight f)
	{
		foreach (string thing in from e in f.Save
			where e[0] == '*'
			select e.Substring(1).Replace('_', ' '))
		{
			List<Transform> list = (from t in Resources.FindObjectsOfTypeAll<Transform>()
				where t.name == thing && t.gameObject.scene.isLoaded && t.gameObject.scene.name != "DontDestroyOnLoad"
				select t).ToList();
			foreach (Transform item in list)
			{
				item.gameObject.SetActive(value: true);
			}
			Game.Log.LogInfo($"switched on {thing}: {list.Count}");
		}
		BattleScene[] array = UnityEngine.Object.FindObjectsByType<BattleScene>(FindObjectsInactive.Include, FindObjectsSortMode.None);
		foreach (BattleScene battleScene in array)
		{
			int num2 = battleScene.waves?.FindIndex((BattleWave w) => (bool)w && w.GetComponentsInChildren<HealthManager>(includeInactive: true).Any((HealthManager h) => Enumerable.Contains(f.Bosses, h.name))) ?? (-1);
			bool value = Traverse.Create(battleScene).Field("started").GetValue<bool>();
			Game.Log.LogInfo($"{battleScene.name}: {battleScene.waves?.Count} waves, the boss is in number {num2 + 1}, already begun {value}");
			if (num2 > 0 && !value)
			{
				foreach (BattleWave item2 in battleScene.waves.Take(num2))
				{
					if ((bool)item2)
					{
						item2.gameObject.SetActive(value: false);
					}
				}
				battleScene.waves.RemoveRange(0, num2);
			}
			if (num2 < 0 && !value && Enumerable.Contains(f.Save, "~" + battleScene.name.Replace(' ', '_')))
			{
				GameObject gameObject = new GameObject("Nobody");
				gameObject.transform.SetParent(battleScene.transform, worldPositionStays: false);
				battleScene.waves = new List<BattleWave> { gameObject.AddComponent<BattleWave>() };
			}
		}
	}

	public static bool SendSignal(Fight f, int number)
	{
		string text = f.Save.Where((string e) => e[0] == '!').Skip(number).FirstOrDefault();
		if (text == null)
		{
			return false;
		}
		Signal(text);
		return true;
	}

	internal static void Signal(string entry)
	{
		string text = entry.Substring(1).Replace('_', ' ');
		int num = text.IndexOfAny(new char[2] { ':', '=' });
		string thing = text.Substring(0, num);
		string what = text.Substring(num + 1);
		bool step = text[num] == '=';
		if (what == "START")
		{
			BattleScene battleScene = UnityEngine.Object.FindObjectsByType<BattleScene>(FindObjectsSortMode.None).FirstOrDefault((BattleScene b) => b.name == thing);
			if ((object)battleScene != null)
			{
				battleScene.StartBattle();
				Game.Log.LogInfo("started " + thing);
				return;
			}
		}
		List<PlayMakerFSM> list = (from s in UnityEngine.Object.FindObjectsByType<PlayMakerFSM>(FindObjectsSortMode.None)
			where s.name == thing && (!step || s.Fsm.GetState(what) != null)
			select s).ToList();
		foreach (PlayMakerFSM item in list)
		{
			if (step)
			{
				item.SetState(what);
			}
			else
			{
				item.SendEvent(what);
			}
		}
		foreach (GameObject item2 in list.Select((PlayMakerFSM s) => s.gameObject).Distinct())
		{
			NoSleeper(item2);
		}
		Game.Log.LogInfo("told " + thing + " " + what + ": " + string.Join(", ", list.Select((PlayMakerFSM s) => s.FsmName + " [" + s.ActiveStateName + "]")));
	}

	private static void NoSleeper(GameObject boss)
	{
		foreach (PlayMakerFSM item in from s in boss.GetComponentsInChildren<PlayMakerFSM>(includeInactive: true)
			where s.gameObject != boss && s.FsmVariables.FindFsmGameObject("Sleep Sprite") != null
			select s)
		{
			string[] array = new string[2] { "Sleep Sprite", "Sit Sprite" };
			foreach (string figure in array)
			{
				List<Transform> list = (from t in item.gameObject.scene.GetRootGameObjects().SelectMany((GameObject r) => r.GetComponentsInChildren<Transform>(includeInactive: true))
					where t.name == figure
					select t).ToList();
				Game.Log.LogInfo(figure + ": " + string.Join(", ", list.Select((Transform t) => "under " + (t.parent ? t.parent.name : "nobody") + " " + (t.gameObject.activeSelf ? "on" : "off"))) + ", script " + (item.enabled ? "on" : "off") + " " + item.ActiveStateName);
				foreach (Transform item2 in list)
				{
					item2.gameObject.SetActive(value: false);
				}
			}
			item.enabled = false;
			Game.Log.LogInfo(boss.name + ": the one who sleeps is gone");
		}
	}

	public static bool Noted(Fight f)
	{
		return f.Save.Any((string e) =>
		{
			if (char.IsLetter(e[0]) && e.IndexOf("defeated", StringComparison.OrdinalIgnoreCase) >= 0 && !e.EndsWith("Hornet"))
			{
				object obj = typeof(PlayerData).GetField(e)?.GetValue(PlayerData.instance);
				if (obj is bool)
				{
					return (bool)obj;
				}
				return false;
			}
			return false;
		});
	}

	public static List<HealthManager> Look(Fight fight)
	{
		return (from h in Resources.FindObjectsOfTypeAll<HealthManager>()
			where h.gameObject.scene.isLoaded && h.gameObject.scene.name != "DontDestroyOnLoad" && Enumerable.Contains(fight.Bosses, h.name)
			select h).ToList();
	}
}
