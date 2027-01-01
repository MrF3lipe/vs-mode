using System;
using BepInEx.Configuration;

namespace CrossBosses;

internal static class Rules
{
	public const int Training = 0;

	public const int Normal = 1;

	public const int Ascended = 2;

	public const int Radiant = 3;

	public static readonly string[] Modes = new string[4] { "Training", "Attuned", "Ascended", "Radiant" };

	public static readonly string[] Meaning = new string[4] { "You can't fall, and Silk and Soul never run out", "The bosses as you know them", "Every hit costs double masks", "One hit ends the fight" };

	public static ConfigEntry<int> Mode = null;

	public static ConfigEntry<int> Masks = null;

	public static ConfigEntry<int> Blade = null;

	public static ConfigEntry<int> Soul = null;

	public static ConfigEntry<bool> Gear = null;

	public static ConfigEntry<bool> Healing = null;

	public static readonly (string Name, string Meaning, int Masks, int Blade, int Soul, bool Gear)[] Sets = new (string, string, int, int, int, bool)[4]
	{
		("Full power", "Everything unlocked and fully upgraded", 10, 4, 2, true),
		("Even fight", "Half of the upgrades", 6, 2, 1, true),
		("All bindings", "Nail, Shell, Soul and Charms bound, as in the Pantheons", 4, 2, 0, false),
		("Bare start", "Five masks and no upgrades", 5, 0, 0, false)
	};

	private static readonly string[] Needles = new string[5] { "Needle", "Sharpened Needle", "Shining Needle", "Hivesteel Needle", "Pale Steel Needle" };

	private static readonly string[] Nails = new string[5] { "Old Nail", "Sharpened Nail", "Channelled Nail", "Coiled Nail", "Pure Nail" };

	public static int Set => Array.FindIndex(Sets, ((string Name, string Meaning, int Masks, int Blade, int Soul, bool Gear) s) => s.Masks == Masks.Value && s.Blade == Blade.Value && s.Soul == Soul.Value && s.Gear == Gear.Value && Healing.Value);

	public static string Power
	{
		get
		{
			if (Set < 0)
			{
				return "Your own mix";
			}
			return Sets[Set].Name;
		}
	}

	public static bool Endless
	{
		get
		{
			if ((bool)Game.Instance)
			{
				if (!Game.Instance.Fighting || Mode.Value != 0)
				{
					if (Versus.On)
					{
						return Game.Instance.AtBench;
					}
					return false;
				}
				return true;
			}
			return false;
		}
	}

	public static void Bind(ConfigFile c)
	{
		Mode = c.Bind("Rules", "Difficulty", 1, "0 Training (you can't fall, Silk and Soul never run out), 1 Attuned, 2 Ascended (double damage), 3 Radiant (one hit).");
		Masks = c.Bind("Rules", "Masks", 10, "The most masks you may have in a fight, 1 to 10. The Knight has 9 of his own; with 10 here, charms may add more.");
		Blade = c.Bind("Rules", "NeedleLevel", 4, "Needle or nail upgrades in a fight, 0 to 4: 5, 9, 13, 17 or 21 damage.");
		Soul = c.Bind("Rules", "SilkLevel", 2, "Silk or soul in a fight: 0 enough for one heal, 1 half, 2 full.");
		Gear = c.Bind("Rules", "ToolsAndCharms", defaultValue: true, "Whether tools and charms work in a fight.");
		Healing = c.Bind("Rules", "Healing", defaultValue: true, "Whether you can heal in a fight.");
	}

	public static string Called(string blade)
	{
		if (!(blade == "Needle"))
		{
			if (!(blade == "Nail"))
			{
				return $"{blade} with {Blade.Value} of 4 upgrades";
			}
			return Nails[Blade.Value];
		}
		return Needles[Blade.Value];
	}

	public static void Take(int set)
	{
		(string, string, int, int, int, bool) tuple = Sets[set];
		Masks.Value = tuple.Item3;
		Blade.Value = tuple.Item4;
		Soul.Value = tuple.Item5;
		Gear.Value = tuple.Item6;
		Healing.Value = true;
	}

	public static int Hit(int amount)
	{
		if (amount <= 0)
		{
			return amount;
		}
		switch (Mode.Value)
		{
		case 2:
			return amount * 2;
		case 3:
			return 9999;
		case 0:
			if ((KnightMod.Active ? KnightMod.Health : PlayerData.instance.health) <= amount * 2)
			{
				if (KnightMod.Active)
				{
					KnightMod.Heal();
				}
				else
				{
					HeroController.instance.MaxHealth();
				}
			}
			return amount;
		default:
			return amount;
		}
	}
}
