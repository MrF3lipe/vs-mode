using System.Collections.Generic;
using System.Linq;
using BepInEx.Configuration;
using UnityEngine;

namespace CrossBosses;

internal static class Fighters
{
	private static ConfigEntry<string> choice = null;

	public static readonly Fighter Hornet = new Fighter
	{
		Key = "Hornet",
		Name = "Hornet",
		Line = "Princess-Knight of Hallownest",
		Blade = "Needle",
		Soul = "Silk",
		Gear = "Tools",
		Colour = new Color(0.62f, 0.13f, 0.17f),
		Double = new HornetCostume(),
		Second = new SecondLook
		{
			Hue = 0.62f,
			Third = 0.36f
		},
		Helps = "Needle and silk, and once each time she binds an opponent for a moment",
		Body = () => (!HeroController.SilentInstance) ? null : HeroController.SilentInstance.GetComponent<tk2dSpriteAnimator>()
	};

	private static readonly KnightCostume knight = new KnightCostume();

	public static readonly Fighter Knight = new Fighter
	{
		Key = "Knight",
		Name = "The Knight",
		Line = "Vessel of the Void",
		Blade = "Nail",
		Soul = "Soul",
		Gear = "Charms",
		Colour = new Color(0.36f, 0.42f, 0.62f),
		Asks = () => KnightMod.Installed,
		Body = () =>
		{
			tk2dSpriteAnimator animator = KnightMod.Animator;
			return ((object)animator == null || !animator) ? knight.Animator : animator;
		},
		Double = knight,
		Helps = "Nail and pogo, and a dark spell for every three hits"
	};

	private static readonly PhantomCostume phantom = new PhantomCostume();

	public static readonly Fighter Phantom = new Fighter
	{
		Key = "Phantom",
		Name = "Phantom",
		Line = "Guardian of the Exhaust Organ",
		Blade = "Pin",
		Soul = "Silk",
		Gear = "Tools",
		Colour = new Color(0.5f, 0.42f, 0.3f),
		Picture = "SS_Phantom",
		Cheer = "Rage Roar",
		Helps = "Stabs, burning steam, and a dive from above",
		Second = new SecondLook
		{
			Glow = new Color(0.55f, 0.82f, 1f),
			Dim = new Color(1f, 0.72f, 0.35f)
		},
		Wear = phantom,
		Body = () => phantom.Animator
	};

	private static readonly LaceCostume lace = new LaceCostume();

	public static readonly Fighter Lace = new Fighter
	{
		Key = "Lace",
		Name = "Lace",
		Line = "Fencer in white",
		Blade = "Pin",
		Soul = "Silk",
		Gear = "Tools",
		Colour = new Color(0.66f, 0.62f, 0.7f),
		Picture = "SS_LaceintheCradle",
		Cheer = "Engarde",
		Helps = "Lunges, a flurry of stabs, and crossed blades",
		Second = new SecondLook
		{
			Glow = new Color(1f, 0.5f, 0.58f),
			Dim = new Color(0.45f, 0.75f, 1f)
		},
		Wear = lace,
		Body = () => lace.Animator
	};

	private static readonly LostLaceCostume lost = new LostLaceCostume();

	public static readonly Fighter LostLace = new Fighter
	{
		Key = "LostLace",
		Name = "Lost Lace",
		Line = "Fencer taken by the void",
		Blade = "Pin",
		Soul = "Silk",
		Gear = "Tools",
		Colour = new Color(0.3f, 0.27f, 0.36f),
		Picture = "SS_LostLace",
		Cheer = "Laugh",
		Helps = "Comes out of the floor, lashes with thorned whips and calls up tendrils",
		Second = new SecondLook
		{
			Glow = new Color(0.72f, 0.42f, 1f),
			Dim = new Color(1f, 0.4f, 0.4f)
		},
		Wear = lost,
		Body = () => lost.Animator
	};

	private static readonly KarmelitaCostume karmelita = new KarmelitaCostume();

	public static readonly Fighter Karmelita = new Fighter
	{
		Key = "Karmelita",
		Name = "Karmelita",
		Line = "Skarrsinger and queen",
		Blade = "Sickles",
		Soul = "Soul",
		Gear = "Tools",
		Colour = new Color(0.66f, 0.27f, 0.16f),
		Picture = "SS_SkarrsingerKarmelita",
		Cheer = "Roar",
		Helps = "Whirls through opponents and throws her sickles",
		Second = new SecondLook
		{
			Hue = 0.62f,
			Third = 0.36f
		},
		Wear = karmelita,
		Body = () => karmelita.Animator
	};

	private static readonly SethCostume seth = new SethCostume();

	public static readonly Fighter Seth = new Fighter
	{
		Key = "Seth",
		Name = "Seth",
		Line = "Guardian of the shrine",
		Blade = "Spear",
		Soul = "Soul",
		Gear = "Tools",
		Colour = new Color(0.33f, 0.42f, 0.25f),
		Picture = "SS_ShrineGuardianSeth",
		Cheer = "Roar",
		Helps = "Throws the shield, charges, and slams down from above",
		Second = new SecondLook
		{
			Hue = 0.72f,
			Third = 0.5f,
			Glow = new Color(0.8f, 0.5f, 1f),
			Dim = new Color(0.45f, 0.75f, 1f)
		},
		Wear = seth,
		Body = () => seth.Animator
	};

	private static readonly VesselCostume vessel = new VesselCostume();

	public static readonly Fighter Vessel = new Fighter
	{
		Key = "PureVessel",
		Name = "Pure Vessel",
		Line = "No mind to think, no will to break",
		Blade = "Nail",
		Soul = "Soul",
		Gear = "Tools",
		Colour = new Color(0.5f, 0.53f, 0.6f),
		Picture = "GG_Hollow_Knight",
		Cheer = "Roar",
		Helps = "Slashes, daggers, tendrils and pillars of light",
		Second = new SecondLook
		{
			Glow = new Color(1f, 0.55f, 0.2f),
			Dim = new Color(0.5f, 0.8f, 1f)
		},
		Wear = vessel,
		Body = () => vessel.Animator
	};

	private static readonly GrimmCostume grimm = new GrimmCostume();

	public static readonly Fighter Grimm = new Fighter
	{
		Key = "Grimm",
		Name = "Grimm",
		Line = "Master of the Troupe",
		Blade = "Cape",
		Soul = "Soul",
		Gear = "Tools",
		Colour = new Color(0.55f, 0.1f, 0.16f),
		Picture = "GG_Grimm",
		Cheer = "Bow",
		Helps = "Bats of fire, the balloon, and spikes from the ground",
		Second = new SecondLook
		{
			Version = "GG_Grimm_Nightmare",
			Hue = 0.6f,
			Third = 0.6f
		},
		Wear = grimm,
		Body = () => grimm.Animator
	};

	private static readonly SentinelCostume sentinel = new SentinelCostume();

	public static readonly Fighter Sentinel = new Fighter
	{
		Key = "SecondSentinel",
		Pictured = 0.88f,
		Name = "Second Sentinel",
		Line = "Clockwork champion of the Citadel",
		Blade = "Blades",
		Soul = "Soul",
		Gear = "Tools",
		Colour = new Color(0.62f, 0.52f, 0.28f),
		Picture = "SS_SecondSentinel",
		Cheer = "Bow",
		Helps = "Cuts through opponents and sends blades of wind",
		Second = new SecondLook
		{
			Hue = 0.5f,
			Third = 0.25f
		},
		Wear = sentinel,
		Body = () => sentinel.Animator
	};

	private static readonly PinstressCostume pinstress = new PinstressCostume();

	public static readonly Fighter Pinstress = new Fighter
	{
		Key = "Pinstress",
		Floats = true,
		Name = "Pinstress",
		Line = "Needle master of the Blasted Steps",
		Blade = "Pins",
		Soul = "Soul",
		Gear = "Tools",
		Colour = new Color(0.5f, 0.32f, 0.36f),
		Picture = "SS_Pinstress",
		Cheer = "Flourish",
		Helps = "Pins from every side and a cut like lightning",
		Second = new SecondLook
		{
			Hue = 0.4f,
			Third = 0.7f
		},
		Wear = pinstress,
		Body = () => pinstress.Animator
	};

	private static readonly TrobbioCostume trobbio = new TrobbioCostume();

	public static readonly Fighter Trobbio = new Fighter
	{
		Key = "Trobbio",
		Floats = true,
		Name = "Trobbio",
		Line = "Star of the Whispering Vaults",
		Blade = "Cape",
		Soul = "Soul",
		Gear = "Tools",
		Colour = new Color(0.6f, 0.2f, 0.42f),
		Picture = "SS_Trobbio",
		Cheer = "Pose Victory",
		Helps = "Bombs, whirlwinds and a grand finale",
		Second = new SecondLook
		{
			Version = "SS_TormentedTrobbio",
			Hue = 0.5f,
			Third = 0.5f
		},
		Wear = trobbio,
		Body = () => trobbio.Animator
	};

	private static readonly WatcherCostume watcher = new WatcherCostume();

	public static readonly Fighter Watcher = new Fighter
	{
		Key = "Watcher",
		Pictured = 0.88f,
		Name = "Watcher at the Edge",
		Line = "Last of the coral warriors",
		Blade = "Blade",
		Soul = "Soul",
		Gear = "Tools",
		Colour = new Color(0.45f, 0.45f, 0.42f),
		Picture = "SS_WatcherattheEdge",
		Cheer = "Roar",
		Helps = "Sand, long lunges and a hail of cuts",
		Second = new SecondLook
		{
			Hue = 0.5f,
			Third = 0.25f,
			Glow = new Color(0.45f, 0.75f, 1f),
			Dim = new Color(0.6f, 1f, 0.5f)
		},
		Wear = watcher,
		Body = () => watcher.Animator
	};

	private static readonly SinnerCostume sinner = new SinnerCostume();

	public static readonly Fighter Sinner = new Fighter
	{
		Key = "FirstSinner",
		Name = "First Sinner",
		Line = "Weaver chained in the Slab",
		Blade = "Claws",
		Soul = "Silk",
		Gear = "Tools",
		Colour = new Color(0.52f, 0.5f, 0.55f),
		Picture = "SS_FirstSinner",
		Cheer = "Roar",
		Helps = "Pins of silk, bursting knots and cuts out of nowhere",
		Second = new SecondLook
		{
			Glow = new Color(1f, 0.4f, 0.42f),
			Dim = new Color(0.45f, 0.75f, 1f)
		},
		Wear = sinner,
		Body = () => sinner.Animator
	};

	private static readonly KhannCostume khann = new KhannCostume();

	public static readonly Fighter Khann = new Fighter
	{
		Key = "Khann",
		Pictured = 0.8f,
		Name = "Crust King Khann",
		Line = "King of the coral tower",
		Blade = "Blades",
		Soul = "Soul",
		Gear = "Tools",
		Colour = new Color(0.62f, 0.3f, 0.3f),
		Picture = "SS_CrustKingKhann",
		Cheer = "Roar",
		Helps = "Coral out of the ground and from the ceiling",
		Second = new SecondLook
		{
			Hue = 0.5f,
			Third = 0.25f
		},
		Wear = khann,
		Body = () => khann.Animator
	};

	private static readonly JudgeCostume judge = new JudgeCostume();

	public static readonly Fighter Judge = new Fighter
	{
		Key = "LastJudge",
		Pictured = 0.9f,
		Name = "Last Judge",
		Line = "Last trial before the Citadel",
		Blade = "Censer",
		Soul = "Soul",
		Gear = "Tools",
		Colour = new Color(0.56f, 0.34f, 0.2f),
		Picture = "SS_LastJudge",
		Cheer = "Roar",
		Helps = "Flings the censer, charges in flames and leaps onto opponents",
		Second = new SecondLook
		{
			Hue = 0.5f,
			Third = 0.25f
		},
		Wear = judge,
		Body = () => judge.Animator
	};

	private static readonly ShakraCostume shakra = new ShakraCostume();

	public static readonly Fighter Shakra = new Fighter
	{
		Key = "Shakra",
		Name = "Shakra",
		Line = "Mapmaker and warrior",
		Blade = "Rings",
		Soul = "Soul",
		Gear = "Tools",
		Colour = new Color(0.6f, 0.42f, 0.2f),
		Picture = "SS_Shakra",
		Cheer = "Ring Shout",
		Helps = "",
		Second = new SecondLook
		{
			Hue = 0.5f,
			Third = 0.25f
		},
		Wear = shakra,
		Body = () => shakra.Animator
	};

	private static readonly BrokenCostume broken = new BrokenCostume();

	public static readonly Fighter Broken = new Fighter
	{
		Key = "BrokenVessel",
		Slumped = true,
		Name = "Broken Vessel",
		Line = "What the infection left of it",
		Blade = "Nail",
		Soul = "Soul",
		Gear = "Tools",
		Colour = new Color(0.72f, 0.4f, 0.2f),
		Picture = "GG_Broken_Vessel",
		Cheer = "Roar Loop",
		Helps = "A hail of cuts, and infection raining down",
		Second = new SecondLook
		{
			Also = new string[1] { "GG_Lost_Kin" },
			Hue = 0.5f,
			Third = 0.25f
		},
		Wear = broken,
		Body = () => broken.Animator
	};

	private static readonly HiveCostume hive = new HiveCostume();

	public static readonly Fighter Hive = new Fighter
	{
		Key = "HiveKnight",
		Name = "Hive Knight",
		Line = "Last guard of the queen",
		Blade = "Stinger",
		Soul = "Soul",
		Gear = "Tools",
		Colour = new Color(0.66f, 0.5f, 0.18f),
		Picture = "GG_Hive_Knight",
		Cheer = "Roar",
		Helps = "Bees, honey and a long stab",
		Second = new SecondLook
		{
			Hue = 0.5f,
			Third = 0.25f
		},
		Wear = hive,
		Body = () => hive.Animator
	};

	private static readonly DungCostume dung = new DungCostume();

	public static readonly Fighter Dung = new Fighter
	{
		Key = "DungDefender",
		Name = "Dung Defender",
		Line = "Ogrim, knight of the king",
		Blade = "Claws",
		Soul = "Soul",
		Gear = "Tools",
		Colour = new Color(0.45f, 0.34f, 0.42f),
		Picture = "GG_Dung_Defender",
		Cheer = "Roar",
		Helps = "Dung, pillars, and up from below the ground",
		Second = new SecondLook
		{
			Version = "GG_White_Defender",
			Hue = 0.4f
		},
		Wear = dung,
		Body = () => dung.Animator
	};

	private static readonly SlyCostume sly = new SlyCostume();

	public static readonly Fighter Sly = new Fighter
	{
		Key = "Sly",
		Name = "Sly",
		Line = "Great Nailsage",
		Blade = "Great nail",
		Soul = "Soul",
		Gear = "Tools",
		Colour = new Color(0.42f, 0.36f, 0.4f),
		Picture = "GG_Sly",
		Cheer = "Nail Catch",
		Helps = "The three nail arts and his rage from wall to wall",
		Second = new SecondLook
		{
			Hue = 0.4f,
			Third = 0.65f,
			Glow = new Color(1f, 0.8f, 0.4f),
			Dim = new Color(0.45f, 0.75f, 1f)
		},
		Wear = sly,
		Body = () => sly.Animator
	};

	private static readonly SheoCostume sheo = new SheoCostume();

	public static readonly Fighter Sheo = new Fighter
	{
		Key = "Sheo",
		Name = "Sheo",
		Line = "Paintmaster",
		Blade = "Brush",
		Soul = "Soul",
		Gear = "Tools",
		Colour = new Color(0.35f, 0.42f, 0.66f),
		Picture = "GG_Painter",
		Cheer = "Roar",
		Helps = "Strokes of paint in four colours",
		Second = new SecondLook
		{
			Hue = 0.5f,
			Third = 0.25f
		},
		Wear = sheo,
		Body = () => sheo.Animator
	};

	private static readonly TraitorCostume traitor = new TraitorCostume();

	public static readonly Fighter Traitor = new Fighter
	{
		Key = "TraitorLord",
		Pictured = 0.9f,
		Name = "Traitor Lord",
		Line = "Mantis Lord who took the infection",
		Blade = "Scythes",
		Soul = "Soul",
		Gear = "Tools",
		Colour = new Color(0.12f, 0.4f, 0.38f),
		Picture = "GG_Traitor_Lord",
		Cheer = "Roar",
		Helps = "Leaps, lunges and throws sickles, and calls his two guards",
		Second = new SecondLook
		{
			Hue = 0.5f,
			Third = 0.25f
		},
		Wear = traitor,
		Body = () => traitor.Animator
	};

	private static readonly MasterCostume master = new MasterCostume();

	public static readonly Fighter Master = new Fighter
	{
		Key = "SoulMaster",
		Floats = true,
		Name = "Soul Master",
		Line = "Head of the Soul Sanctum",
		Blade = "Orbs",
		Soul = "Soul",
		Gear = "Tools",
		Colour = new Color(0.45f, 0.22f, 0.34f),
		Picture = "GG_Soul_Master",
		Cheer = "Roar",
		Helps = "Orbs that seek opponents, and dives out of nowhere",
		Second = new SecondLook
		{
			Also = new string[1] { "GG_Soul_Tyrant" },
			Hue = 0.5f,
			Third = 0.25f
		},
		Wear = master,
		Body = () => master.Animator
	};

	private static readonly MatoCostume mato = new MatoCostume();

	public static readonly Fighter Mato = new Fighter
	{
		Key = "Mato",
		Slumped = true,
		Name = "Mato",
		Line = "Nailmaster, and brother of Oro",
		Blade = "Great nail",
		Soul = "Soul",
		Gear = "Tools",
		Colour = new Color(0.36f, 0.34f, 0.55f),
		Picture = "GG_Nailmasters",
		Cheer = "Roar",
		Helps = "Cuts, dashes and the Cyclone, and his brother joins in",
		Second = new SecondLook
		{
			Hue = 0.5f,
			Third = 0.25f
		},
		Wear = mato,
		Body = () => mato.Animator
	};

	private static readonly QuirrelCostume quirrel = new QuirrelCostume();

	public static readonly Fighter Quirrel = new Fighter
	{
		Key = "Quirrel",
		Name = "Quirrel",
		Line = "Wandering scholar",
		Blade = "Nail",
		Colour = new Color(0.36f, 0.42f, 0.55f),
		Picture = "Ally_Quirrel",
		Helps = "Leaps out of sight and cuts through opponents in a flash",
		Wear = quirrel,
		Body = () => quirrel.Animator
	};

	public static readonly Fighter[] All = new Fighter[25]
	{
		Hornet, Shakra, Judge, Phantom, Trobbio, Sentinel, Sinner, Watcher, Seth, Karmelita,
		Khann, Pinstress, Lace, LostLace, Knight, Master, Dung, Broken, Hive, Traitor,
		Mato, Sheo, Sly, Grimm, Vessel
	};

	public const float Unit = 0.16228572f;

	public static IEnumerable<Fighter> Helpers => from f in All.SelectMany((Fighter f) => (f == Knight) ? new Fighter[2] { f, Quirrel } : new Fighter[1] { f })
		where f.Comes
		select f;

	public static Fighter[] Here => All.Where((Fighter f) => f.Here).ToArray();

	public static Fighter Chosen
	{
		get
		{
			return Here.FirstOrDefault((Fighter f) => f.Key == choice.Value) ?? Hornet;
		}
		set
		{
			choice.Value = value.Key;
		}
	}

	public static Fighter Now
	{
		get
		{
			if (!KnightMod.Active)
			{
				if (!Shell.Worn)
				{
					return Hornet;
				}
				return Shell.Worn.Who;
			}
			return Knight;
		}
	}

	public static Fighter Other { get; private set; } = Hornet;

	public static void Bind(ConfigFile c)
	{
		choice = c.Bind("Fight", "Fighter", Hornet.Key, "Who you play: " + string.Join(", ", All.Select((Fighter f) => f.Key)) + ". The Knight needs the mod 'Knight in Silksong'.");
	}

	public static Texture2D? Face(Fighter who)
	{
		string text = ((who.Picture != "" && !who.Slumped) ? who.Picture : ("Fighter_" + who.Key));
		Texture2D texture2D = Paint.Portrait(text);
		if ((object)texture2D != null)
		{
			return texture2D;
		}
		tk2dSpriteAnimationClip tk2dSpriteAnimationClip2 = who.Clip(who.Wear?.Stance ?? "Idle");
		if (tk2dSpriteAnimationClip2 == null)
		{
			if (!who.Slumped)
			{
				return null;
			}
			return Paint.Portrait(who.Picture);
		}
		return Paint.Photograph(text, tk2dSpriteAnimationClip2, who.Wear?.DrawnRight ?? false);
	}

	public static void Become(Fighter who)
	{
		if (who != Knight)
		{
			Other = who;
		}
		if (who != Now)
		{
			Shell.TakeOff();
			KnightMod.Become(who == Knight);
			if (!KnightMod.Active)
			{
				who.Wear?.Wear(who);
			}
		}
	}

	public static float Tall(Fighter who)
	{
		if (who != Hornet)
		{
			if (who != Knight)
			{
				return Flesh.Tall(who.Key) * (who.Wear?.Size ?? 1f);
			}
			return 2.254f;
		}
		return 3.33f;
	}

	public static float Tall(string key)
	{
		if (key == "")
		{
			return 0f;
		}
		string name = Game.Title(key);
		if (!name.Contains("Hornet"))
		{
			Fighter fighter = All.FirstOrDefault((Fighter f) => f.Picture == key || (f.Picture != "" && name.Contains(f.Name)));
			if (fighter == null)
			{
				return 0f;
			}
			return Flesh.Tall(fighter.Key) * fighter.Pictured;
		}
		return 3.3f;
	}

	public static void Draw(Rect box, Fighter who, Color tint, float since = 99f, bool facingLeft = false)
	{
		float num = Tall(who);
		float unit = box.height * 0.16228572f * ((who == Knight) ? 1.15f : (who.Wear?.Size ?? 1f));
		bool faceRight = facingLeft ? (who.Wear?.DrawnRight ?? false) : !(who.Wear?.DrawnRight ?? false);
		bool flag = Paint.Knows(who.Key);
		if (flag)
		{
			Paint.Enliven(who.Key);
		}
		tk2dSpriteAnimationClip tk2dSpriteAnimationClip2 = who.Clip(who.Wear?.Rest ?? "Idle");
		if (tk2dSpriteAnimationClip2 != null)
		{
			if (who.Cheer != "" && since < 5f)
			{
				tk2dSpriteAnimationClip tk2dSpriteAnimationClip3 = who.Clip(who.Cheer);
				if (tk2dSpriteAnimationClip3 != null)
				{
					tk2dSpriteAnimationFrame[] frames = tk2dSpriteAnimationClip3.frames;
					if (frames != null && frames.Length > 0 && since < (float)tk2dSpriteAnimationClip3.frames.Length / tk2dSpriteAnimationClip3.fps)
					{
						Paint.Figure(box, tk2dSpriteAnimationClip3, tint, faceRight, Time.unscaledTime - since, tk2dSpriteAnimationClip2, unit);
						return;
					}
				}
			}
			if (flag)
			{
				Paint.Living(who.Key, box.center.x, box.yMax, tint, faceRight, unit);
			}
			else
			{
				Paint.Figure(box, tk2dSpriteAnimationClip2, tint, faceRight, Time.unscaledTime, null, unit);
			}
		}
		else if (flag)
		{
			Paint.Living(who.Key, box.center.x, box.yMax, tint, faceRight, unit);
		}
		else
		{
			Texture2D texture2D = Face(who);
			if ((object)texture2D != null)
			{
				Paint.Stand(texture2D, box.center.x, box.yMax, box.width, box.height * 1.02f, tint, (Made(who) && num > 0f) ? (box.height * 0.16228572f * num / (float)texture2D.height) : (1.42f * box.height / 560f * (who.Wear?.Size ?? 1f)), mirror: !facingLeft);
			}
			else if (who.Picture != "")
			{
				Paint.Stand(Paint.Portrait(who.Picture), box.center.x, box.yMax, box.width, box.height, tint, 1.42f, mirror: !facingLeft);
			}
		}
	}

	public static bool Draw(string key, float x, float ground, float tallest, Color tint)
	{
		if (!(key == "") && !(key == Mato.Picture))
		{
			Fighter fighter = All.FirstOrDefault((Fighter f) => f.Wear != null && f.Picture == key);
			if (fighter != null && Paint.Knows(fighter.Key))
			{
				float num = 90.88f;
				float num2 = Paint.Height(fighter.Key);
				if (num2 * num > tallest)
				{
					num = tallest / num2;
				}
				Paint.Living(fighter.Key, x, ground, tint, fighter.Wear.DrawnRight, num);
				return true;
			}
		}
		return false;
	}

	private static bool Made(Fighter who)
	{
		if (!(who.Picture == ""))
		{
			return who.Slumped;
		}
		return true;
	}

	public static void Prepare(Fighter who)
	{
		if (Paint.Knows(who.Key))
		{
			Paint.Enliven(who.Key);
		}
		else if (!Made(who))
		{
			Paint.Polish(Face(who));
		}
	}
}
