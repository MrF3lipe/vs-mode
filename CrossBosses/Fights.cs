using System.Collections.Generic;
using System.Linq;

namespace CrossBosses;

internal static class Fights
{
	public const string Lords = "GG_Mantis_Lords";

	public const string Sisters = "GG_Mantis_Lords_V";

	public const string Endless = "GG_Mighty_Zote";

	public static readonly (string Room, string Name)[] All = new (string, string)[49]
	{
		("GG_Gruz_Mother", "Gruz Mother"),
		("GG_Vengefly", "Vengefly King"),
		("GG_Vengefly_V", "Vengefly Kings"),
		("GG_Brooding_Mawlek", "Brooding Mawlek"),
		("GG_False_Knight", "False Knight"),
		("GG_Failed_Champion", "Failed Champion"),
		("GG_Hornet_1", "Hornet Protector"),
		("GG_Hornet_2", "Hornet Sentinel"),
		("GG_Mega_Moss_Charger", "Massive Moss Charger"),
		("GG_Flukemarm", "Flukemarm"),
		("GG_Mantis_Lords", "Mantis Lords"),
		("GG_Mantis_Lords_V", "Sisters of Battle"),
		("GG_Oblobbles", "Oblobbles"),
		("GG_Hive_Knight", "Hive Knight"),
		("GG_Broken_Vessel", "Broken Vessel"),
		("GG_Lost_Kin", "Lost Kin"),
		("GG_Nosk", "Nosk"),
		("GG_Nosk_Hornet", "Winged Nosk"),
		("GG_Collector", "The Collector"),
		("GG_God_Tamer", "God Tamer"),
		("GG_Crystal_Guardian", "Crystal Guardian"),
		("GG_Crystal_Guardian_2", "Enraged Guardian"),
		("GG_Uumuu", "Uumuu"),
		("GG_Traitor_Lord", "Traitor Lord"),
		("Room_Colosseum_Bronze", "Zote the Mighty"),
		("GG_Grey_Prince_Zote", "Grey Prince Zote"),
		("GG_Mage_Knight", "Soul Warrior"),
		("GG_Soul_Master", "Soul Master"),
		("GG_Soul_Tyrant", "Soul Tyrant"),
		("GG_Dung_Defender", "Dung Defender"),
		("GG_White_Defender", "White Defender"),
		("GG_Watcher_Knights", "Watcher Knights"),
		("GG_Ghost_No_Eyes", "No Eyes"),
		("GG_Ghost_Marmu", "Marmu"),
		("GG_Ghost_Galien", "Galien"),
		("GG_Ghost_Markoth", "Markoth"),
		("GG_Ghost_Xero", "Xero"),
		("GG_Ghost_Gorb", "Gorb"),
		("GG_Ghost_Hu", "Elder Hu"),
		("GG_Nailmasters", "Oro & Mato"),
		("GG_Painter", "Paintmaster Sheo"),
		("GG_Sly", "Nailsage Sly"),
		("GG_Hollow_Knight", "Pure Vessel"),
		("GG_Grimm", "Troupe Master Grimm"),
		("GG_Grimm_Nightmare", "Nightmare King Grimm"),
		("Room_Final_Boss_Core", "The Hollow Knight"),
		("Dream_Final_Boss", "The Radiance"),
		("GG_Radiance", "Absolute Radiance"),
		("GG_Mighty_Zote", "The Eternal Ordeal")
	};

	private static readonly Dictionary<string, string> ByRoom = All.ToDictionary(((string Room, string Name) f) => f.Room, ((string Room, string Name) f) => f.Name);

	public static string Door(string room)
	{
		switch (room)
		{
		default:
			return "door_dreamEnter";
		case "Room_Final_Boss_Core":
		case "Room_Colosseum_Bronze":
			return "door_crossbosses_start";
		case "Dream_Final_Boss":
			return "door1";
		}
	}

	public static bool Story(string room)
	{
		if (!(room == "Dream_Final_Boss") && !(room == "Room_Final_Boss_Core"))
		{
			return room == "Room_Colosseum_Bronze";
		}
		return true;
	}

	public static bool Has(string? room)
	{
		if (room != null)
		{
			return ByRoom.ContainsKey(room);
		}
		return false;
	}

	public static string Name(string room)
	{
		if (!ByRoom.TryGetValue(room, out string value))
		{
			return room;
		}
		return value;
	}
}
