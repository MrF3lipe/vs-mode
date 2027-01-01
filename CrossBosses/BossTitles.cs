using System;
using System.Collections.Generic;
using HarmonyLib;
using TeamCherry.Localization;

namespace CrossBosses;

[HarmonyPatch(typeof(Language), "Get", new Type[]
{
	typeof(string),
	typeof(string)
})]
internal static class BossTitles
{
	private static readonly Dictionary<string, (string, string, string)> Names = new Dictionary<string, (string, string, string)>
	{
		["ABSOLUTE_RADIANCE"] = ("ABSOLUTE", "RADIANCE", ""),
		["BIGFLY"] = ("", "Gruz", "Mother"),
		["BLACK_KNIGHT"] = ("Watcher", "Knight", ""),
		["COLLECTOR"] = ("The", "Collector", ""),
		["CRYSTAL_GUARDIAN"] = ("", "Crystal", "Guardian"),
		["DUNG_DEFENDER"] = ("", "Dung", "Defender"),
		["ENRAGED_GUARDIAN"] = ("Enraged", "Guardian", ""),
		["FALSE_KNIGHT"] = ("", "False Knight", ""),
		["FALSE_KNIGHT_DREAM"] = ("", "Failed", "Champion"),
		["FINAL_BOSS"] = ("The", "Radiance", ""),
		["FLUKEMARM"] = ("", "Flukemarm", ""),
		["GREY_PRINCE"] = ("Grey Prince", "", ""),
		["GRIMM"] = ("Troupe Master", "Grimm", ""),
		["HIVE_KNIGHT"] = ("", "Hive", "Knight"),
		["HK_PRIME"] = ("", "Pure Vessel", ""),
		["HOLLOW_KNIGHT"] = ("The", "Hollow Knight", ""),
		["HORNET"] = ("", "Hornet", ""),
		["INFECTED_KNIGHT"] = ("Broken", "Vessel", ""),
		["INFECTED_KNIGHT_DREAM"] = ("Lost", "Kin", ""),
		["LOBSTER_LANCER"] = ("", "God", "Tamer"),
		["LOBSTER_LANCER_C"] = ("God", "Tamer", ""),
		["LOBSTER_LANCER_NC"] = ("", "God", "Tamer"),
		["MAGE_KNIGHT"] = ("Soul", "Warrior", ""),
		["MAGE_LORD"] = ("Soul", "Master", ""),
		["MAGE_LORD_DREAM"] = ("Soul", "Tyrant", ""),
		["MANTIS_LORDS"] = ("Mantis", "Lords", ""),
		["MAWLEK"] = ("Brooding", "Mawlek", ""),
		["MEGA_JELLY"] = ("", "Uumuu", ""),
		["MEGA_MOSS"] = ("Massive", "Moss Charger", ""),
		["MIMIC_SPIDER"] = ("", "Nosk", ""),
		["NIGHTMARE_GRIMM"] = ("Nightmare King", "Grimm", ""),
		["NM_MATO"] = ("Nailmaster", "Mato", ""),
		["NM_ORO"] = ("Nailmaster", "Oro", ""),
		["NM_SHEO"] = ("Nailmaster", "Sheo", ""),
		["OBLOBBLES"] = ("", "Oblobbles", ""),
		["PAINTMASTER"] = ("Paintmaster", "Sheo", ""),
		["SISTERS"] = ("", "Sisters", "Of Battle"),
		["SLY_BOSS"] = ("Great Nailsage", "Sly", ""),
		["TEMP_NM"] = ("Brothers", "Oro & Mato", ""),
		["TRAITOR_LORD"] = ("", "Traitor", "Lord"),
		["VENGEFLY"] = ("Vengefly", "King", ""),
		["WHITE_DEFENDER"] = ("", "White", "Defender"),
		["ZOTE"] = ("", "Zote", "The Mighty"),
		["GH_ALADAR_C"] = ("", "Gorb", ""),
		["GH_ALADAR_NC"] = ("", "Gorb", ""),
		["GH_GALIEN_C"] = ("", "Galien", ""),
		["GH_GALIEN_NC"] = ("", "Galien", ""),
		["GH_HU_C"] = ("", "Elder Hu", ""),
		["GH_HU_NC"] = ("", "Elder Hu", ""),
		["GH_MARKOTH_C"] = ("", "Markoth", ""),
		["GH_MARKOTH_NC"] = ("", "Markoth", ""),
		["GH_MUMCAT_C"] = ("", "Marmu", ""),
		["GH_MUMCAT_NC"] = ("", "Marmu", ""),
		["GH_NOEYES_C"] = ("", "No Eyes", ""),
		["GH_NOEYES_NC"] = ("", "No Eyes", ""),
		["GH_XERO_C"] = ("", "Xero", ""),
		["GH_XERO_NC"] = ("", "Xero", "")
	};

	private static void Postfix(string key, ref string __result)
	{
		if (__result != null && __result.StartsWith("#!#"))
		{
			Say(key, ref __result);
		}
	}

	internal static void Say(string? key, ref string text)
	{
		int num = key?.LastIndexOf('_') ?? (-1);
		if (num >= 0 && Names.TryGetValue(key.Substring(0, num), out (string, string, string) value))
		{
			switch (key.Substring(num))
			{
			case "_SUPER":
				(text, _, _) = value;
				break;
			case "_MAIN":
				text = value.Item2;
				break;
			case "_SUB":
				text = value.Item3;
				break;
			}
		}
	}
}
