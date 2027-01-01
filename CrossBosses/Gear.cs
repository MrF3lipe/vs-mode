using System;
using System.Collections.Generic;
using GlobalSettings;
using UnityEngine;

namespace CrossBosses;

internal static class Gear
{
	private static ToolItem? quick;

	private const string Nothing = "";

	private const string Same = "same";

	private static readonly Dictionary<string, Func<Fighter, string>> Means = new Dictionary<string, Func<Fighter, string>>
	{
		["Barbed Wire"] = (Fighter f) => "plain and held blows " + Percent(Gameplay.BarbedWireDamageDealtMultiplier) + " harder, but every hit costs twice as much",
		["Zap Imbuement"] = (Fighter f) => f.Soul.ToLower() + " attacks " + Percent(Volt) + " harder",
		["Longneedle"] = (Fighter f) => "plain and held blows reach a quarter further",
		["Flea Charm"] = (Fighter f) => "the big " + f.Soul.ToLower() + " attacks cost 1 less while no mask is missing",
		["Quickbind"] = (Fighter f) => "healing takes a third less time",
		["Multibind"] = (Fighter f) => (!Binds(f)) ? "heals 2 masks at a time for less soul, but takes longer" : "heals 4 masks at once instead of 3, but takes longer",
		["Pinstress Tool"] = (Fighter f) => "held blows are ready a third sooner",
		["Sprintmaster"] = (Fighter f) => "sprints faster, and it costs nothing",
		["Brolly Spike"] = (Fighter f) => (!f.Floats) ? "" : "same",
		["Weighted Anklet"] = (Fighter _) => "same",
		["Lava Charm"] = (Fighter _) => "same",
		["Mosscreep Tool 1"] = (Fighter _) => "same",
		["Mosscreep Tool 2"] = (Fighter _) => "same",
		["White Ring"] = (Fighter _) => "same",
		["Spool Extender"] = (Fighter _) => "same",
		["Magnetite Dice"] = (Fighter _) => "same",
		["Fractured Mask"] = (Fighter _) => "same",
		["Revenge Crystal"] = (Fighter _) => "same",
		["Wisp Lantern"] = (Fighter _) => "same",
		["Wallcling"] = (Fighter _) => "same",
		["Scuttlebrace"] = (Fighter _) => "same"
	};

	private static float Volt
	{
		get
		{
			if (!(Gameplay.ZapDamageMult > 1f))
			{
				return 1.25f;
			}
			return Gameplay.ZapDamageMult;
		}
	}

	public static Vector2 Longer
	{
		get
		{
			if (!On(Gameplay.LongNeedleTool))
			{
				return Vector2.one;
			}
			return Gameplay.LongNeedleMultiplier;
		}
	}

	public static bool Twice => On(Gameplay.MultibindTool);

	public static float Draw
	{
		get
		{
			if (!HeroController.SilentInstance || !On(HeroController.instance.NailChargeTimeQuickTool))
			{
				return 1f;
			}
			return 0.65f;
		}
	}

	public static float Sprint
	{
		get
		{
			if (!On(Gameplay.SprintmasterTool))
			{
				return 1.38f;
			}
			return 1.55f;
		}
	}

	private static ToolItem? Quick
	{
		get
		{
			if (!quick)
			{
				return quick = ToolItemManager.GetToolByName("Quickbind");
			}
			return quick;
		}
	}

	private static bool On(ToolItem? t)
	{
		if ((bool)Shell.Worn && (bool)t)
		{
			return t.IsEquipped;
		}
		return false;
	}

	public static float Harder(bool blade)
	{
		if (!blade)
		{
			if (!On(Gameplay.ZapImbuementTool))
			{
				return 1f;
			}
			return Volt;
		}
		if (!On(Gameplay.BarbedWireTool))
		{
			return 1f;
		}
		return Gameplay.BarbedWireDamageDealtMultiplier;
	}

	public static int Price(int silk)
	{
		if (silk >= 4 && On(Gameplay.FleaCharmTool))
		{
			PlayerData instance = PlayerData.instance;
			if (instance != null && instance.health >= instance.CurrentMaxHealth)
			{
				return silk - 1;
			}
		}
		return silk;
	}

	public static float Mending(bool twice)
	{
		return (On(Quick) ? 0.65f : 1f) * (twice ? 1.5f : 1f);
	}

	private static string Percent(float k)
	{
		return $"{Mathf.RoundToInt((k - 1f) * 100f)}%";
	}

	private static bool Binds(Fighter f)
	{
		return f.Soul == "Silk";
	}

	private static bool Speaks(out Fighter who)
	{
		who = Fighters.Chosen;
		if (Versus.On)
		{
			return who.Wear != null;
		}
		return false;
	}

	public static string About(ToolItem tool)
	{
		if (!Speaks(out Fighter who))
		{
			return "";
		}
		ToolItemType type = tool.Type;
		bool flag = ((type == ToolItemType.Red || type == ToolItemType.Skill) ? true : false);
		string text;
		if (flag)
		{
			text = "not used. That button is for their own attacks";
		}
		else
		{
			text = (Means.TryGetValue(tool.name, out Func<Fighter, string> value) ? value(who) : "");
		}
		Fighter who2 = who;
		string what;
		if (text == "same")
		{
			what = "works the same";
		}
		else
		{
			what = ((text == "") ? "does nothing here" : text);
		}
		return Say(who2, what);
	}

	public static string AboutCrest()
	{
		if (!Speaks(out Fighter who))
		{
			return "";
		}
		return Say(who, "only its slots count. The attacks stay their own");
	}

	private static string Say(Fighter who, string what)
	{
		return "\n\n<color=#EDC97A>" + who.Name + ": " + what + ".</color>";
	}
}
