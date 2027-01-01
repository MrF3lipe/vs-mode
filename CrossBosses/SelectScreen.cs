using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CrossBosses;

internal class SelectScreen
{
	internal enum Step
	{
		Mode,
		Fighter,
		Fighter2,
		Support,
		Opponent,
		Second,
		Arena,
		Ready
	}

	private class Spot
	{
		public Rect Box;

		public Action Yes = () =>
		{
		};

		public Action<int>? Turn;

		public Action<Rect, float> Draw = (Rect _, float _) =>
		{
		};

		public Func<string> Hint = () => "";

		public string Key = "";

		public Func<float, bool>? Pick;

		public int Side = -1;

		public bool Line;

		public bool Tile;

		public bool Off;

		public float Heat;

		public bool Shut;

		public float Word;

		public string Title = "";

		public float Level = float.NaN;

		public float High
		{
			get
			{
				if (!float.IsNaN(Level))
				{
					return Level;
				}
				return Box.y;
			}
		}
	}

	private class Glide
	{
		private float now = float.NaN;

		public float To(float to, float speed = 18f)
		{
			return now = Paint.Ease(now, to, speed);
		}
	}

	private class Roll
	{
		public int[] Way = Array.Empty<int>();

		public float Began;

		public float Lasts;

		public int Done = -1;
	}

	private readonly Game game;

	private List<Spot> spots = new List<Spot>();

	private Step step;

	private int at;

	private int page;

	private Fighter shown = Fighters.Hornet;

	private Fighter shown2 = Fighters.Lace;

	private string foe = "";

	private string other = "";

	private string arena = "";

	private bool aside;

	private bool drawn;

	private bool pointer;

	private bool pause;

	private bool inventory;

	private float opened;

	private float release;

	private Vector3 mouse;

	private float width;

	private const string Random = "?";

	private static readonly string[] Games = new string[2] { "Hallownest", "Pharloom" };

	private static readonly string[][] Both = new string[2][]
	{
		Fights.All.Select(((string Room, string Name) f) => f.Room).ToArray(),
		Native.All.Select((Native.Fight f) => f.Key).ToArray()
	};

	internal static readonly Color Red = new Color(0.93f, 0.51f, 0.48f);

	internal static readonly Color Blue = new Color(0.48f, 0.87f, 0.93f);

	internal static readonly Color Gold = new Color(0.93f, 0.79f, 0.48f);

	internal static readonly Color Plain_ = new Color(0.62f, 0.62f, 0.66f);

	internal const float Line = 2.4f;

	private int next;

	private int picked;

	private float lockedWho = -9f;

	private float lockedWho2 = -9f;

	private float lockedFoe = -9f;

	private float lockedOther = -9f;

	private float lockedArena = -9f;

	private Roll? roll;

	private bool lucky;

	private static readonly System.Random dice = new System.Random();

	private List<Spot>? rules;

	private bool controlsMode;

	private P1Action? listeningP1;

	private P2Action? listeningP2;

	private int under;

	private float rulesAt = -9f;

	private List<Spot> gone = new List<Spot>();

	private Step goneStep;

	private int gonePage;

	private int from;

	private int side;

	private float turned = -9f;

	private float closed = -9f;

	private Rect mark = new Rect(float.NaN, 0f, 0f, 0f);

	private readonly Glide dimMine = new Glide();

	private readonly Glide dimTheirs = new Glide();

	private readonly Glide team = new Glide();

	private readonly Glide leftSide = new Glide();

	private readonly Glide rightSide = new Glide();

	private readonly Glide view = new Glide();

	private string hint = "";

	private string seenFoe = "";

	private string seenWho = "";

	private string seenWho2 = "";

	private string seenOther = "";

	private string seenArena = "-";

	private float hintAt;

	private float foeAt;

	private float whoAt;

	private float who2At;

	private float otherAt;

	private float arenaAt;

	private float markAt;

	private int marked = -1;

	private bool Early
	{
		get
		{
			if (step != Step.Fighter)
			{
				if (step == Step.Support)
				{
					return !aside;
				}
				return false;
			}
			return true;
		}
	}

	public bool Open { get; private set; }

	private static string[][] Pages
	{
		get
		{
			if (!OldGame.Here)
			{
				return new string[1][] { Both[1] };
			}
			return Both;
		}
	}

	public static IEnumerable<string> Everyone => Pages.SelectMany((string[] p) => p);

	private Guest.Plan Plan => Guest.Arrange(foe, other, arena);

	private bool Paired => Guest.All.Any((Guest.Who w) => Guest.Can(foe, w.Key));

	private bool Placed => Arenas.For(foe, other).Length != 0;

	private string RulesName => "Rules: " + Rules.Modes[Rules.Mode.Value];

	public bool Settled
	{
		get
		{
			if (Open)
			{
				return Since(opened, 0.3f) >= 1f;
			}
			return false;
		}
	}

	public bool Fading
	{
		get
		{
			if (!Open)
			{
				return Since(closed, 0.2f) < 1f;
			}
			return false;
		}
	}

	public SelectScreen(Game game)
	{
		this.game = game;
	}

	private static string Title_(int i)
	{
		if (!OldGame.Here)
		{
			return Games[1];
		}
		return Games[i];
	}

	public static int Rank(string key)
	{
		int num = Array.IndexOf(Both[0], key);
		if (num < 0)
		{
			return Both[0].Length + Array.IndexOf(Both[1], key);
		}
		return num;
	}

	public void Show(Step where = Step.Mode)
	{
		if (!Open && release == 0f)
		{
			pointer = Cursor.visible;
			pause = PlayerData.instance.disablePause;
			inventory = PlayerData.instance.disableInventory;
		}
		if (!Open)
		{
			opened = Time.unscaledTime;
		}
		Open = true;
		release = 0f;
		mouse = Input.mousePosition;
		Remember();
		rules = null;
		controlsMode = false;
		listeningP1 = null;
		listeningP2 = null;
		roll = null;
		lucky = (aside = false);
		lockedWho = (lockedWho2 = (lockedFoe = (lockedOther = (lockedArena = -9f))));
		PlayerData.instance.disablePause = (PlayerData.instance.disableInventory = true);
		Go(where);
	}

	public void Arrived()
	{
		pause = PlayerData.instance.disablePause;
		inventory = PlayerData.instance.disableInventory;
		PlayerData.instance.disablePause = (PlayerData.instance.disableInventory = true);
	}

	private void Remember()
	{
		foe = game.Opponent;
		other = Guest.Arrange(foe, Guest.Second.Value).Second;
		arena = (Fits(Arenas.Choice) ? Arenas.Choice : "");
		shown = Fighters.Chosen;
		shown2 = PvpManager.P2FighterChoice;
		page = Mathf.Max(0, Array.FindIndex(Pages, (string[] p) => Enumerable.Contains(p, foe)));
	}


	private void EnsurePvpArena()
	{
		string[] valid = Arenas.All.Select(((string Key, string Name) a) => a.Key).Where(Game.Offers).ToArray();
		if (valid.Length > 0 && !valid.Contains(foe))
		{
			string def = valid.Contains("SS_Lace") ? "SS_Lace" : valid[0];
			game.Opponent = (foe = def);
		}
		Guest.Second.Value = (other = "");
		Arenas.Choice = (arena = "");
	}

	private bool Fits(string place)
	{
		if (!(place == ""))
		{
			return Guest.Arrange(foe, other, place).Host == place;
		}
		return true;
	}

	public void Hide()
	{
		if (Open)
		{
			Open = false;
			closed = Time.unscaledTime;
			release = Time.unscaledTime + 0.2f;
			Cursor.visible = pointer;
		}
	}

	private void Release(bool now = false)
	{
		if (release == 0f || (!now && Time.unscaledTime < release))
		{
			return;
		}
		release = 0f;
		if ((bool)HeroController.SilentInstance)
		{
			PlayerData.instance.disablePause = pause;
			PlayerData.instance.disableInventory = inventory;
			if (!Versus.Arriving)
			{
				HeroController.instance.AcceptInput();
				KnightMod.Listen(on: true);
			}
		}
	}

	public void Close()
	{
		Hide();
		closed = -1f;
		Release(now: true);
	}

	private void Go(Step to, int way = 0)
	{
		if (way != 0)
		{
			gone = spots;
			goneStep = step;
			gonePage = page;
			turned = Time.unscaledTime;
			from = way;
		}
		step = to;
		spots = new List<Spot>();
		width = Paint.W;
		at = 0;
		drawn = false;
		if (way != 0)
		{
			mark.x = float.NaN;
		}
		switch (to)
		{
		case Step.Mode:
		{
			Spot m1 = null!;
			m1 = new Spot
			{
				Box = new Rect(width / 2f - 450f, 760f, 400f, 92f),
				Word = 140f,
				Off = true,
				Hint = () => "Pelea contra los jefes de VS Mode",
				Yes = () =>
				{
					PvpManager.SetTwoPlayers(false);
					Go(Step.Fighter, 1);
				},
				Draw = (Rect r, float on) =>
				{
					m1.Word = Paint.Wide("1 Jugador", 54f, big: true) / 2f;
					Paint.Write(r, "1 Jugador", 54f + 4f * on, TextAnchor.MiddleCenter, 0.72f + 0.28f * on, big: true);
				}
			};
			spots.Add(m1);
			Spot m2 = null!;
			m2 = new Spot
			{
				Box = new Rect(width / 2f + 50f, 760f, 400f, 92f),
				Word = 155f,
				Off = true,
				Hint = () => "Duelo local: Jugador 1 contra Jugador 2",
				Yes = () =>
				{
					PvpManager.SetTwoPlayers(true, coop: false);
					EnsurePvpArena();
					Go(Step.Fighter, 1);
				},
				Draw = (Rect r, float on) =>
				{
					m2.Word = Paint.Wide("2 Jugadores", 54f, big: true) / 2f;
					Paint.Write(r, "2 Jugadores", 54f + 4f * on, TextAnchor.MiddleCenter, 0.72f + 0.28f * on, big: true);
				}
			};
			spots.Add(m2);
			Spot m3 = null!;
			m3 = new Spot
			{
				Box = new Rect(width / 2f - 280f, 868f, 560f, 84f),
				Word = 250f,
				Off = true,
				Hint = () => "Jugador 1 y Jugador 2 juntos contra un jefe",
				Yes = () =>
				{
					PvpManager.SetTwoPlayers(true, coop: true);
					Go(Step.Fighter, 1);
				},
				Draw = (Rect r, float on) =>
				{
					m3.Word = Paint.Wide("2 Jugadores cooperativo", 42f, big: true) / 2f;
					Paint.Write(r, "2 Jugadores cooperativo", 42f + 4f * on, TextAnchor.MiddleCenter, 0.72f + 0.28f * on, big: true);
				}
			};
			spots.Add(m3);
			Row(970f, ("Controles", "Cambiar teclas y botones de Jugador 1 y Jugador 2", OpenControls), (RulesName, "Attuned, Ascended or Radiant, and what you bring", OpenRules), ("Leave", "Back to the title screen", Leave));
			at = PvpManager.Coop ? 2 : (PvpManager.Duel ? 1 : 0);
			break;
		}
		case Step.Fighter:
		{
			Fighter[] here = Fighters.All.Where((Fighter f) => f.Here || f == Fighters.Knight).ToArray();
			Grid(here.Length + 1, Two(here.Length + 1), 122f, 118f, 716f, (int i, Rect box) =>
			{
				Spot result = ((i < here.Length) ? ((!here[i].Here) ? Away(box, here[i], KnightMod.Why) : Person(box, here[i])) : Lots(box, PvpManager.Enabled ? "Luchador al azar" : "Any fighter"));
				return result;
			});
			if (PvpManager.Enabled)
			{
				Row(970f, ("Controles", "Cambiar teclas y botones de Jugador 1 y Jugador 2", OpenControls), (RulesName, "Attuned, Ascended or Radiant, and what you bring", OpenRules), Gear(), ("Cambiar modo", "Elegir 1 o 2 jugadores", () => Go(Step.Mode, -1)), ("Leave", "Back to the title screen", Leave));
				List<Spot> list2 = spots;
				list2[list2.Count - 3].Hint = () => Wears(shown);
			}
			else
			{
				Row(970f, ("Any match", "Fighter, allies, boss and arena at random", Any), (RulesName, "Attuned, Ascended or Radiant, and what you bring", OpenRules), Gear(), ("Practice", "Try your fighter by the bench. Pause to come back", Practice), ("Leave", "Back to the title screen", Leave));
				List<Spot> list2 = spots;
				list2[list2.Count - 3].Hint = () => Wears(shown);
			}
			at = Mathf.Max(0, Array.IndexOf(here, shown));
			break;
		}
		case Step.Fighter2:
		{
			PvpManager.BeginP2Menu();
			Fighter[] here2 = PvpManager.PlayableP2List.ToArray();
			Grid(here2.Length + 1, Two(here2.Length + 1), 122f, 118f, 716f, (int i, Rect box) => (i < here2.Length) ? Person2(box, here2[i]) : Lots(box, "Luchador al azar para P2"));
			at = Mathf.Max(0, Array.IndexOf(here2, shown2));
			break;
		}
		case Step.Support:
		{
			List<AllyCalls.Slot> all = game.Allies.Slots.Where((AllyCalls.Slot s) => s.Who.With(Fighters.Chosen)).ToList();
			Grid(all.Count + 1, Two(all.Count + 1), 122f, 118f, 716f, (int i, Rect box) => (i >= all.Count) ? Lots(box, "Any allies") : Companion(box, all[i]));
			Row(970f, ("Nobody", "Fight alone", () =>
			{
				game.Allies.Clear();
				Onward();
			}), (aside ? "Done" : "Continue", "", Onward));
			next = (picked = 0);
			List<Spot> list3 = spots;
			list3[list3.Count - 1].Hint = () => (game.Allies.Team.Count != 0) ? ("Call them during the fight with " + string.Join(", ", game.Allies.Team.Select((AllyCalls.Slot _, int i) => game.Allies.KeyOf(i))) + ". Each " + game.Allies.StayText) : $"Pick up to {3}, or fight alone";
			at = spots.Count - 1;
			break;
		}
		case Step.Opponent:
		{
			string[] keys3 = Pages[page];
			Grid(keys3.Length + 1, Mathf.Max(13, (keys3.Length + 6) / 4), 90f, 80f, 722f, (int i, Rect box) => (i >= keys3.Length) ? Lots(box, "Any opponent") : Boss(box, keys3[i], () => Records.Line(keys3[i]), () =>
			{
				Choose(keys3[i]);
			}));
			at = Mathf.Max(0, Array.IndexOf(keys3, foe));
			break;
		}
		case Step.Second:
		{
			string[] keys = (from w in Guest.All
				select w.Key into k
				where k != foe && Guest.Can(foe, k)
				select k).OrderBy(Rank).ToArray();
			Grid(keys.Length + 2, 13, 104f, 104f, 740f, (int i, Rect box) =>
			{
				Spot result = ((i != 0) ? ((i > keys.Length) ? Lots(box, "Any second opponent") : Boss(box, keys[i - 1], () =>
				{
					Guest.Plan plan = Guest.Arrange(foe, keys[i - 1]);
					return $"{Records.Line(plan.Key)}.  Each has {Guest.Portion * 100f:0}% of their health";
				}, () =>
				{
					Beside(keys[i - 1]);
				}, Guest.Arrange(foe, keys[i - 1]).Key)) : Plain(box, "Nobody", Game.Title(foe) + " alone", () =>
				{
					Beside("");
				}));
				return result;
			});
			at = ((!(other == "")) ? Mathf.Max(0, Array.IndexOf(keys, other) + 1) : 0);
			break;
		}
		case Step.Arena:
		{
			if (PvpManager.Duel)
			{
				string[] keys2 = Arenas.All.Select(((string Key, string Name) a) => a.Key).Where(Game.Offers).ToArray();
				Grid(keys2.Length + 1, 8, 172f, (keys2.Length > 23) ? 84 : 100, 700f, (int i, Rect box) => (i >= keys2.Length) ? Lots(box, "Arena al azar", card: true) : GroundPvp(box, keys2[i]), gaps: false);
				at = Mathf.Max(0, Array.IndexOf(keys2, foe));
			}
			else
			{
				string home = Guest.Arrange(foe, other).Host;
				string[] keys2 = (from k in Arenas.For(foe, other)
					where k != home
					select k).OrderBy(Rank).Prepend(home).ToArray();
				Grid(keys2.Length + 1, 8, 172f, (keys2.Length > 23) ? 84 : 100, 700f, (int i, Rect box) => (i >= keys2.Length) ? Lots(box, "Any arena", card: true) : Ground_(box, keys2[i], i == 0), gaps: false);
				at = ((!(arena == "")) ? Mathf.Max(0, Array.IndexOf(keys2, arena)) : 0);
			}
			break;
		}
		default:
		{
			spots.Add(new Spot
			{
				Box = new Rect(width / 2f - 190f, 800f, 380f, 92f),
				Word = 190f,
				Off = true,
				Hint = () => Rules.Modes[Rules.Mode.Value] + ", " + Rules.Power.ToLower(),
				Yes = Fight,
				Draw = (Rect r, float on) =>
				{
					float since = Time.unscaledTime - turned;
					Paint.Grow("pause_top_fleur", since, r.center.x, r.y - 44f, 0.92f, Color.white);
					Paint.Grow("bottom_fleur", since, r.center.x, r.yMax + 26f, 0.92f, Color.white);
					Paint.Write(r, "Fight", 80f + 4f * on, TextAnchor.MiddleCenter, 1f, big: true);
				}
			});
			if (!PvpManager.Duel)
			{
				List<AllyCalls.Slot> team = game.Allies.Team;
				int num = Mathf.Min(team.Count + 1, 3);
				Rect rect = Hall.Ally(0);
				Above(new Rect(rect.x - 12f, rect.y - 12f, rect.width + 24f, Hall.Ally(num - 1).yMax - rect.y + 24f), "Allies", () => (team.Count != 0) ? string.Join(", ", team.Select((AllyCalls.Slot s) => s.Who.Name)) : $"Up to {3}, called during the fight", () =>
				{
					aside = true;
					Go(Step.Support, 1);
				}, (Rect _, float on) =>
				{
					Hall.Label("Allies", right: false, on);
					if (team.Count < 3)
					{
						Free(Hall.Ally(team.Count), on, Gold);
					}
				});
			}
			if (PvpManager.Duel || Placed)
			{
				string place = Arenas.Name(Plan.Host);
				float half = Hall.Wide(place) / 2f;
				Above(new Rect(width / 2f - half - 30f, 520f, half * 2f + 60f, 62f), "", () => "Fight in another arena", () =>
				{
					Go(Step.Arena, 1);
				}, (Rect r, float on) =>
				{
					int[] array = new int[2] { -1, 1 };
					foreach (int num2 in array)
					{
						Paint.Grow("main_menu_cursor_small", 9f, r.center.x + (float)num2 * (half + 46f), r.center.y, 0.6f, new Color(1f, 1f, 1f, 0.4f * (1f - on)), num2 > 0);
					}
				});
				List<Spot> list = spots;
				list[list.Count - 1].Word = half;
			}
			if (!PvpManager.Enabled && Paired)
			{
				Rect place2 = Hall.Second;
				Above(new Rect(place2.x - 12f, place2.y - 12f, place2.width + 24f, place2.height + 24f), (other == "") ? "Second opponent" : Game.Title(other), () => (!(other == "")) ? "Somebody else, or nobody" : "Somebody who fights at their side", () =>
				{
					Go(Step.Second, 1);
				}, (Rect _, float on) =>
				{
					Hall.Label("Second opponent", right: true, on);
					if (other == "")
					{
						Free(place2, on, Blue);
					}
					else
					{
						Round(place2, other, on, Blue, 1f);
					}
				});
			}
			Row(970f, ("Controles", "Cambiar teclas y botones de Jugador 1 y Jugador 2", OpenControls), (RulesName, "Attuned, Ascended or Radiant, and what you bring", OpenRules), Gear());
			break;
		}
		}
		if (at < spots.Count)
		{
			spots[at].Heat = ((way == 0) ? 1 : 0);
			Follow();
		}
	}

	private void Above(Rect box, string title, Func<string> hint, Action yes, Action<Rect, float> draw)
	{
		spots.Add(new Spot
		{
			Box = box,
			Off = true,
			Level = 500f,
			Title = title,
			Hint = hint,
			Yes = yes,
			Draw = draw
		});
	}

	private static void Free(Rect r, float on, Color ring)
	{
		Round(r, "", on, ring, 0.35f + 0.65f * on);
		Color c = new Color(1f, 1f, 1f, 0.6f + 0.4f * on);
		Paint.Fill(new Rect(r.center.x - 13f, r.center.y - 1.25f, 26f, 2.5f), c);
		Paint.Fill(new Rect(r.center.x - 1.25f, r.center.y - 13f, 2.5f, 26f), c);
	}

	private void Onward()
	{
		if (aside)
		{
			Go(Step.Ready, -1);
		}
		else
		{
			Go(Step.Opponent, 1);
		}
	}

	private (string, string, Action) Gear()
	{
		return (KnightMod.Active ? "Charms" : "Crest and tools", Wears(shown), () =>
		{
			if (game.AtBench)
			{
				Take();
				game.Equip(step);
			}
			else
			{
				Paint.SoundNo();
			}
		});
	}

	private static string Wears(Fighter who)
	{
		if (who.Wear != null)
		{
			return "For " + who.Name + ". Blue and yellow tools count, and each one says how";
		}
		return "For " + who.Name + ". Everything can be changed right here";
	}

	private static int Two(int many)
	{
		return Mathf.Max(11, (many + 2) / 2);
	}

	private void Grid(int many, int columns, float w, float h, float top, Func<int, Rect, Spot> make, bool gaps = true)
	{
		float num = width / 2f;
		float num2 = Mathf.Min(1f, (width - 340f) / ((float)columns * w));
		w *= num2;
		int num3 = 0;
		int num4 = 0;
		while (num3 < many)
		{
			int num5 = Mathf.Min((gaps && num4 % 2 == 1) ? (columns - 1) : columns, many - num3);
			float num6 = num - (float)num5 * w / 2f;
			if (gaps && num4 > 1 && (columns - num5 - num4 % 2) % 2 != 0)
			{
				num6 += w / 2f;
			}
			for (int i = 0; i < num5; i++)
			{
				Spot spot = make(num3 + i, new Rect(num6 + (float)i * w + 4f, top + (float)num4 * h + 4f, w - 8f, h - 8f));
				spot.Tile = true;
				spots.Add(spot);
			}
			num3 += num5;
			num4++;
		}
	}

	private void Row(float y, params (string Name, string Hint, Action Do)[] all)
	{
		float num = Mathf.Clamp((width - 540f - all.Sum(((string Name, string Hint, Action Do) a) => (float)a.Name.Length * 18f)) / (float)Mathf.Max(1, all.Length - 1), 24f, (all.Length < 3) ? 130 : 84);
		float num2 = width / 2f - (all.Sum(((string Name, string Hint, Action Do) a) => (float)a.Name.Length * 18f) + num * (float)(all.Length - 1)) / 2f;
		for (int num3 = 0; num3 < all.Length; num3++)
		{
			(string, string, Action) tuple = all[num3];
			string name = tuple.Item1;
			string hint = tuple.Item2;
			Action item = tuple.Item3;
			Spot s = null;
			float num4 = (float)name.Length * 18f;
			s = new Spot
			{
				Box = new Rect(num2 - 30f, y, num4 + 60f, 46f),
				Off = true,
				Word = 100f,
				Hint = () => hint,
				Yes = item,
				Draw = (Rect r, float on) =>
				{
					s.Word = Paint.Wide(name, 28f, big: true) / 2f;
					Paint.Write(r, name, 28f, TextAnchor.MiddleCenter, 0.72f + 0.28f * on, big: true);
				}
			};
			spots.Add(s);
			num2 += num4 + num;
		}
	}

	private static Color Shade(float on)
	{
		return Color.Lerp(new Color(0.62f, 0.62f, 0.66f), Color.white, on);
	}

	internal static void Round(Rect r, string face, float on, Color ring, float bright, Color? done = null, bool mirror = false)
	{
		float x = r.center.x;
		float y = r.center.y;
		float num = Mathf.Min(r.width, r.height) * (0.92f + 0.06f * on);
		float num2 = num / 2f;
		if (on > 0.01f)
		{
			Paint.Piece("light_effect_v02", x, y, num * 2.6f / 395f, new Color(1f, 1f, 1f, 0.55f * on));
		}
		Paint.Dot(x, y, num2, new Color(0.02f, 0.02f, 0.035f, 1f));
		if (face != "" && !Paint.Disc(face, x, y, num2 * 0.97f, Shade(bright), mirror))
		{
			Paint.Text(new Rect(x - num2, y - num2, num, num), Letters(face), num2 * 0.72f, TextAnchor.MiddleCenter, Alpha(Shade(bright), 0.8f), big: true);
		}
		Paint.Hoop(x, y, num + 1f, 2.4f, Color.Lerp(Alpha(Plain_, 0.75f), ring, Mathf.Max(on, bright)));
		if (done.HasValue)
		{
			Color valueOrDefault = done.GetValueOrDefault();
			Paint.Hoop(x, y, num + 9f, 3.1200001f, Color.Lerp(Color.Lerp(valueOrDefault, Color.black, 0.25f), valueOrDefault, on));
		}
	}

	private static string Letters(string key)
	{
		return string.Concat(from w in ((key.StartsWith("Fighter_") || key.StartsWith("Ally_")) ? key.Substring(key.IndexOf('_') + 1) : Game.Title(key)).Split(' ', '_').Where((string w) =>
			{
				bool flag = w.Length > 0 && char.IsUpper(w[0]);
				if (flag)
				{
					bool flag2 = ((w == "The" || w == "Hornet's") ? true : false);
					flag = !flag2;
				}
				return flag;
			}).Take(2)
			select w[0]);
	}

	internal static string Picture(Fighter f)
	{
		if (f != Fighters.Hornet)
		{
			if (f != Fighters.Knight)
			{
				if (!(f.Picture != "") || (f.Slumped && (bool)Paint.Portrait("Fighter_" + f.Key)))
				{
					return "Fighter_" + f.Key;
				}
				return f.Picture;
			}
			return "Fighter_Knight";
		}
		return "Fighter_Hornet";
	}

	private Spot Person(Rect box, Fighter f)
	{
		return new Spot
		{
			Box = box,
			Key = f.Key,
			Hint = () => "",
			Yes = () =>
			{
				Lock(ref lockedWho);
				game.Choose(f);
				aside = false;
				Go(PvpManager.Enabled ? Step.Fighter2 : Step.Support, 1);
			},
			Draw = (Rect r, float on) =>
			{
				if (f.Picture == "" || f.Slumped)
				{
					Fighters.Face(f);
				}
				Round(r, Picture(f), on, Red, on, null, mirror: true);
			}
		};
	}


	private Spot Person2(Rect box, Fighter f)
	{
		return new Spot
		{
			Box = box,
			Key = f.Key,
			Hint = () => "",
			Yes = () =>
			{
				Lock(ref lockedWho2);
				shown2 = f;
				PvpManager.SetP2Fighter(f);
				if (PvpManager.Coop)
				{
					Go(Step.Support, 1);
				}
				else
				{
					EnsurePvpArena();
					Go(Step.Ready, 1);
				}
			},
			Draw = (Rect r, float on) =>
			{
				if (f.Picture == "" || f.Slumped)
				{
					Fighters.Face(f);
				}
				Round(r, Picture(f), on, Blue, on, null, mirror: false);
			}
		};
	}

	private Spot GroundPvp(Rect box, string key)
	{
		return new Spot
		{
			Box = box,
			Key = key,
			Hint = () => Arenas.Name(key),
			Yes = () =>
			{
				Lock(ref lockedArena);
				game.Opponent = (foe = key);
				Guest.Second.Value = (other = "");
				Arenas.Choice = (arena = "");
				Go(Step.Ready, -1);
			},
			Draw = (Rect r, float on) =>
			{
				Rect b = new Rect(r.x + 4f, r.y + 3f, r.width - 8f, r.height - 6f);
				if (on > 0.01f)
				{
					Paint.PieceIn("light_effect_v02", new Rect(b.x - 70f, b.y - 60f, b.width + 140f, b.height + 120f), new Color(1f, 1f, 1f, 0.6f * on));
				}
				Paint.Fill(b, new Color(0.03f, 0.03f, 0.05f));
				Texture2D texture2D = Arenas.Picture(key);
				if ((object)texture2D != null)
				{
					Paint.Cut(b, texture2D, Shade(on), mirror: false, 0f, 0f);
				}
				else
				{
					Color c = Alpha(Plain_, 0.45f + 0.4f * on);
					Paint.Fill(new Rect(b.x, b.y, b.width, 1.5f), c);
					Paint.Fill(new Rect(b.x, b.yMax - 1.5f, b.width, 1.5f), c);
					Paint.Fill(new Rect(b.x, b.y, 1.5f, b.height), c);
					Paint.Fill(new Rect(b.xMax - 1.5f, b.y, 1.5f, b.height), c);
					string[] array = Halves(Arenas.Name(key));
					float num = array.Min((string l) => Paint.Fit(l, 23f, b.width - 16f));
					float num2 = num * 1.15f;
					for (int num3 = 0; num3 < array.Length; num3++)
					{
						Paint.Write(new Rect(b.x, b.center.y + ((float)num3 - (float)array.Length / 2f) * num2, b.width, num2), array[num3], num, TextAnchor.MiddleCenter, 0.75f + 0.25f * on, big: true);
					}
				}
			}
		};
	}

	private void Join(AllyCalls.Slot s, int place)
	{
		bool flag = game.Allies.Team.Contains(s);
		if ((place < 0) & flag)
		{
			game.Allies.Leave(s);
			return;
		}
		if (place < 0 && game.Allies.Team.Count >= 3)
		{
			place = next;
			next = (next + 1) % 3;
		}
		game.Allies.Join(s, place);
		if (++picked == 3)
		{
			picked = 0;
			Point(spots.Count - 1, quiet: true);
		}
	}

	private Spot Companion(Rect box, AllyCalls.Slot s)
	{
		Glide lit = new Glide();
		return new Spot
		{
			Box = box,
			Key = "with " + s.Who.Setting,
			Title = s.Who.Name,
			Hint = () => (game.Allies.Team.Count < 3 || game.Allies.Team.Contains(s)) ? s.Who.Line : ("Comes instead of " + game.Allies.Team[next].Who.Name),
			Yes = () =>
			{
				Join(s, -1);
			},
			Draw = (Rect r, float on) =>
			{
				int num = game.Allies.Team.IndexOf(s);
				float num2 = lit.To((num >= 0) ? 1 : 0, 14f);
				Round(r, s.Who.Picture, on, Gold, Mathf.Max(on, num2), null, mirror: true);
				if (num >= 0)
				{
					Number(r.center.x, r.yMax - 4f, game.Allies.KeyOf(num), num2);
				}
			}
		};
	}

	internal static void Number(float x, float y, string key, float seen = 1f)
	{
		Paint.Dot(x, y, 17f, new Color(0.02f, 0.02f, 0.035f, seen));
		Paint.PieceIn("button_skin_0004_square_key", new Rect(x - 14f, y - 14f, 28f, 28f), new Color(1f, 1f, 1f, seen));
		Paint.Letter(x, y, key, 15f, seen);
	}

	private Spot Boss(Rect box, string key, Func<string> hint, Action yes, string record = "")
	{
		return new Spot
		{
			Box = box,
			Key = key,
			Hint = hint,
			Yes = yes,
			Draw = (Rect r, float on) =>
			{
				string face = key;
				Color blue = Blue;
				Records.Best best = Records.Of((record == "") ? key : record);
				Round(r, face, on, blue, on, (best != null) ? new Color?(Records.Medal(best.Mode)) : ((Color?)null));
			}
		};
	}

	private Spot Ground_(Rect box, string key, bool home)
	{
		return new Spot
		{
			Box = box,
			Key = key,
			Hint = () =>
			{
				if (!home)
				{
					if (!(key == other))
					{
						return "Nobody is at home here";
					}
					return "Where " + Game.Title(other) + " is at home";
				}
				return (!(key == foe)) ? (Game.Title(foe) + " comes here") : "Where they are at home";
			},
			Yes = () =>
			{
				Lock(ref lockedArena);
				Arenas.Choice = (arena = (home ? "" : key));
				Go(Step.Ready, -1);
			},
			Draw = (Rect r, float on) =>
			{
				Rect b = new Rect(r.x + 4f, r.y + 3f, r.width - 8f, r.height - 6f);
				if (on > 0.01f)
				{
					Paint.PieceIn("light_effect_v02", new Rect(b.x - 70f, b.y - 60f, b.width + 140f, b.height + 120f), new Color(1f, 1f, 1f, 0.6f * on));
				}
				Paint.Fill(b, new Color(0.03f, 0.03f, 0.05f));
				Texture2D texture2D = Arenas.Picture(key);
				if ((object)texture2D != null)
				{
					Paint.Cut(b, texture2D, Shade(on), mirror: false, 0f, 0f);
				}
				else
				{
					Color c = Alpha(Plain_, 0.45f + 0.4f * on);
					Paint.Fill(new Rect(b.x, b.y, b.width, 1.5f), c);
					Paint.Fill(new Rect(b.x, b.yMax - 1.5f, b.width, 1.5f), c);
					Paint.Fill(new Rect(b.x, b.y, 1.5f, b.height), c);
					Paint.Fill(new Rect(b.xMax - 1.5f, b.y, 1.5f, b.height), c);
					string[] array = Halves(Arenas.Name(key));
					float num = array.Min((string l) => Paint.Fit(l, 23f, b.width - 16f));
					float num2 = num * 1.15f;
					for (int num3 = 0; num3 < array.Length; num3++)
					{
						Paint.Write(new Rect(b.x, b.center.y + ((float)num3 - (float)array.Length / 2f) * num2, b.width, num2), array[num3], num, TextAnchor.MiddleCenter, 0.75f + 0.25f * on, big: true);
					}
				}
			}
		};
	}

	private static string[] Halves(string name)
	{
		if (name.Length >= 12 && name.Contains(' '))
		{
			int num = (from i in Enumerable.Range(0, name.Length)
				where name[i] == ' '
				orderby Mathf.Abs((float)i - (float)name.Length / 2f)
				select i).First();
			return new string[2]
			{
				name.Substring(0, num),
				name.Substring(num + 1)
			};
		}
		return new string[1] { name };
	}

	private static Spot Plain(Rect box, string name, string hint, Action yes)
	{
		return new Spot
		{
			Box = box,
			Key = "",
			Title = name,
			Hint = () => hint,
			Yes = yes,
			Draw = (Rect r, float on) =>
			{
				Round(r, "", on, Blue, on);
				Paint.Piece("Inv_0017_divider", r.center.x, r.center.y, 1f, new Color(1f, 1f, 1f, 0.5f + 0.5f * on), mirror: false, upside: false, 0f, r.width * 0.42f);
			}
		};
	}

	private static Spot Away(Rect box, Fighter f, string why)
	{
		return new Spot
		{
			Box = box,
			Key = f.Key,
			Off = true,
			Shut = true,
			Title = f.Name,
			Hint = () => why,
			Draw = (Rect r, float on) =>
			{
				Paint.Through(0.4f + 0.2f * on, 0f, () =>
				{
					Fighters.Face(f);
					Round(r, Picture(f), on, Plain_, 0f, null, mirror: true);
				});
			}
		};
	}

	private Spot Lots(Rect box, string hint, bool card = false)
	{
		return new Spot
		{
			Box = box,
			Key = "?",
			Off = true,
			Hint = () => hint,
			Yes = ByLot,
			Draw = (Rect r, float on) =>
			{
				Round(r, "", on, Gold, 0.35f + 0.65f * on);
				Paint.Write(new Rect(r.x, r.y + 2f, r.width, r.height), "?", Mathf.Min(r.width, r.height) * 0.52f, TextAnchor.MiddleCenter, 0.7f + 0.3f * on, big: true);
			}
		};
	}

	private static void Lock(ref float when)
	{
		when = Time.unscaledTime;
	}

	private void Choose(string key)
	{
		if (game.Opponent != key)
		{
			Guest.Second.Value = (other = "");
		}
		game.Opponent = (foe = key);
		if (!Fits(arena))
		{
			Arenas.Choice = (arena = "");
		}
		Lock(ref lockedFoe);
		Go(Step.Ready, 1);
	}

	private void Beside(string key)
	{
		Guest.Second.Value = (other = key);
		if (key != "")
		{
			Lock(ref lockedOther);
		}
		if (!Fits(arena))
		{
			Arenas.Choice = (arena = "");
		}
		Go(Step.Ready, -1);
	}

	private void Fight()
	{
		Hide();
		Paint.SoundStart();
		game.StartCoroutine(game.Begin());
	}

	private void Practice()
	{
		if (!game.AtBench)
		{
			Paint.SoundNo();
			return;
		}
		Take();
		Hide();
		game.Practise();
	}

	private void Take()
	{
		if (step == Step.Fighter && shown != Fighters.Chosen)
		{
			game.Choose(shown);
		}
	}

	private void Leave()
	{
		if (Versus.On)
		{
			if (Versus.Arriving)
			{
				Paint.SoundNo();
				return;
			}
			Hide();
			Versus.Leave();
		}
		else
		{
			Hide();
		}
	}

	private void ByLot()
	{
		if (step == Step.Ready)
		{
			if (PvpManager.Duel)
			{
				string[] valid = Arenas.All.Select(((string Key, string Name) a) => a.Key).Where(Game.Offers).ToArray();
				if (valid.Length > 0)
				{
					game.Opponent = (foe = valid[dice.Next(valid.Length)]);
					Guest.Second.Value = (other = "");
					Arenas.Choice = (arena = "");
					Paint.SoundYes();
				}
				return;
			}
			Any();
			return;
		}
		if (step == Step.Support)
		{
			DrawAllies();
			return;
		}
		int[] able = (from i in Enumerable.Range(0, spots.Count)
			where !spots[i].Off
			select i).ToArray();
		if (able.Length != 0)
		{
			int[] way = (from _ in Enumerable.Range(0, 13)
				select able[dice.Next(able.Length)]).ToArray();
			roll = new Roll
			{
				Way = way,
				Began = Time.unscaledTime,
				Lasts = (lucky ? 0.75f : 1.1f)
			};
		}
	}

	private void DrawAllies()
	{
		game.Allies.Clear();
		foreach (AllyCalls.Slot item in (from _ in game.Allies.Slots
			where _.Who.With(Fighters.Chosen)
			orderby dice.Next()
			select _).Take(3).ToList())
		{
			game.Allies.Join(item, -1);
		}
		if (step == Step.Support)
		{
			Point(spots.Count - 1, quiet: true);
		}
		Paint.SoundYes();
	}

	private void TheRest()
	{
		string[] array = (from w in Guest.All
			select w.Key into k
			where k != foe && Guest.Can(foe, k)
			select k).ToArray();
		Guest.Second.Value = (other = ((array.Length != 0 && dice.Next(3) == 0) ? array[dice.Next(array.Length)] : ""));
		if (other != "")
		{
			Lock(ref lockedOther);
		}
		string[] array2 = Arenas.For(foe, other).Append("").ToArray();
		Arenas.Choice = (arena = array2[dice.Next(array2.Length)]);
		if (!Fits(arena))
		{
			Arenas.Choice = (arena = "");
		}
		Go(Step.Ready);
	}

	private void Any()
	{
		if (step != Step.Fighter)
		{
			Go(Step.Fighter, -1);
		}
		lucky = true;
	}

	private void Rolling()
	{
		Roll roll = this.roll;
		if (roll == null)
		{
			if (!lucky || Time.unscaledTime < turned + 0.3f)
			{
				return;
			}
			if (step == Step.Ready)
			{
				lucky = false;
				TheRest();
				return;
			}
			if (step == Step.Support)
			{
				if (!drawn)
				{
					drawn = true;
					DrawAllies();
				}
				else if (Time.unscaledTime > turned + 1.1f)
				{
					Go(Step.Opponent, 1);
				}
				return;
			}
			if (step == Step.Opponent)
			{
				int num = dice.Next(Pages.Length);
				if (num != page)
				{
					Turn(num, 0, (num > page) ? 1 : (-1));
					return;
				}
			}
			ByLot();
			return;
		}
		float num2 = Mathf.Clamp01((Time.unscaledTime - roll.Began) / roll.Lasts);
		int num3 = Mathf.Min(roll.Way.Length - 1, (int)((float)roll.Way.Length * (1f - Mathf.Pow(1f - num2, 2.2f))));
		if (num3 != roll.Done)
		{
			roll.Done = num3;
			Point(roll.Way[num3]);
		}
		if (!(Time.unscaledTime < roll.Began + roll.Lasts + 0.22f))
		{
			this.roll = null;
			if (!spots[at].Off)
			{
				Press();
			}
		}
	}

	private void OpenRules()
	{
		under = at;
		rules = spots;
		spots = new List<Spot>();
		BuildRules(width / 2f);
		rulesAt = Time.unscaledTime;
		mark.x = float.NaN;
	}


	private void OpenControls()
	{
		controlsMode = true;
		listeningP1 = null;
		listeningP2 = null;
		rules = spots;
		under = at;
		rulesAt = Time.unscaledTime;
		spots = new List<Spot>();
		BuildControls(Paint.W / 2f);
		marked = -1;
		mark.x = float.NaN;
	}

	private void BuildControls(float cx)
	{
		float left = cx - 660f;
		float right = cx + 60f;
		int l = 0;
		int r = 0;

		foreach (var item in PvpBindings.AllP1)
		{
			P1Action act = item.Action;
			string label = item.Label;
			spots.Add(new Spot
			{
				Box = new Rect(left, 340 + l++ * 48, 600f, 44f),
				Side = 0,
				Line = true,
				Hint = () => (listeningP1 == act) ? "Pulsa la nueva tecla o botón para Jugador 1 (Esc cancela)" : $"Jugador 1 · {label}: pulsa Enter o clic para reasignar",
				Yes = () =>
				{
					listeningP2 = null;
					listeningP1 = act;
				},
				Draw = (Rect b, float on) =>
				{
					bool waiting = listeningP1 == act;
					Paint.Write(new Rect(b.x + 20f, b.y, 280f, b.height), label, 26f, TextAnchor.MiddleLeft, 0.72f + 0.28f * on);
					string val = waiting ? "Pulsa una tecla..." : PvpBindings.DisplayP1(act);
					Paint.Write(new Rect(b.xMax - 290f, b.y, 270f, b.height), val, 26f, TextAnchor.MiddleRight, waiting ? 1f : (0.72f + 0.28f * on));
				}
			});
		}
		spots.Add(new Spot
		{
			Box = new Rect(left, 340 + l++ * 48 + 8, 600f, 44f),
			Side = 0,
			Line = true,
			Hint = () => "Devuelve los controles de Jugador 1 a los originales",
			Yes = () =>
			{
				PvpBindings.ResetP1();
				Paint.SoundTurn();
			},
			Draw = (Rect b, float on) =>
			{
				Paint.Write(new Rect(b.x + 20f, b.y, 560f, b.height), "Restablecer Jugador 1", 26f, TextAnchor.MiddleLeft, 0.65f + 0.35f * on);
			}
		});

		foreach (var item in PvpBindings.AllP2)
		{
			P2Action act = item.Action;
			string label = item.Label;
			spots.Add(new Spot
			{
				Box = new Rect(right, 340 + r++ * 44, 600f, 40f),
				Side = 1,
				Line = true,
				Hint = () => (listeningP2 == act) ? "Pulsa una tecla (teclado P2) o botón (mando P2) · Esc cancela" : $"Jugador 2 · {label}: tecla o botón de mando (Enter/clic para cambiar)",
				Yes = () =>
				{
					listeningP1 = null;
					listeningP2 = act;
				},
				Draw = (Rect b, float on) =>
				{
					bool waiting = listeningP2 == act;
					Paint.Write(new Rect(b.x + 20f, b.y, 240f, b.height), label, 25f, TextAnchor.MiddleLeft, 0.72f + 0.28f * on);
					string val = waiting ? "Pulsa tecla/botón..." : PvpBindings.DisplayP2(act);
					Paint.Write(new Rect(b.xMax - 330f, b.y, 310f, b.height), val, 24f, TextAnchor.MiddleRight, waiting ? 1f : (0.72f + 0.28f * on));
				}
			});
		}
		spots.Add(new Spot
		{
			Box = new Rect(right, 340 + r++ * 44 + 8, 600f, 42f),
			Side = 1,
			Line = true,
			Hint = () => "Devuelve los controles de Jugador 2 a los valores iniciales",
			Yes = () =>
			{
				PvpBindings.ResetP2();
				Paint.SoundTurn();
			},
			Draw = (Rect b, float on) =>
			{
				Paint.Write(new Rect(b.x + 20f, b.y, 560f, b.height), "Restablecer Jugador 2", 25f, TextAnchor.MiddleLeft, 0.65f + 0.35f * on);
			}
		});

		spots.Add(new Spot
		{
			Box = new Rect(cx - 150f, 892f, 300f, 56f),
			Off = true,
			Word = 56f,
			Hint = () => "Los cambios se guardan automáticamente",
			Yes = CloseRules,
			Draw = (Rect b, float on) =>
			{
				Paint.Write(b, "Listo", 34f, TextAnchor.MiddleCenter, 0.72f + 0.28f * on, big: true);
			}
		});
		at = 0;
	}

	private void CloseRules()
	{
		spots = rules;
		rules = null;
		controlsMode = false;
		listeningP1 = null;
		listeningP2 = null;
		at = under;
		rulesAt = Time.unscaledTime;
		mark.x = float.NaN;
		int a = at;
		Go(step);
		at = Mathf.Min(a, spots.Count - 1);
	}

	private void BuildRules(float cx)
	{
		float left = cx - 660f;
		float right = cx + 60f;
		int l = 0;
		int r = 0;
		Fighter who = Fighters.Chosen;
		Choice(mine: true, () => (Rules.Set < 0) ? "Your power: own mix" : "Your power", Rules.Sets.Select(((string Name, string Meaning, int Masks, int Blade, int Soul, bool Gear) s) => s.Name).ToArray(), () => Rules.Set, Rules.Take, () => (Rules.Set < 0) ? "Set by the lines below" : Rules.Sets[Rules.Set].Meaning);
		Pips("Masks", 10, () => Rules.Masks.Value, (int v) =>
		{
			Rules.Masks.Value = v;
		}, () =>
		{
			object arg = Rules.Masks.Value;
			string arg2 = ((Rules.Masks.Value == 1) ? "mask" : "masks");
			string arg3 = ((who != Fighters.Knight) ? "How much you can take" : ((Rules.Masks.Value < 10) ? "Charms can't add any" : "The Knight has 9, and charms may add more"));
			return $"{arg} {arg2}. {arg3}";
		});
		Pips(who.Blade, 5, () => Rules.Blade.Value + 1, (int v) =>
		{
			Rules.Blade.Value = v - 1;
		}, () => $"{Rules.Called(who.Blade)}: {5 + 4 * Rules.Blade.Value} damage");
		Pips(who.Soul, 3, () => Rules.Soul.Value + 1, (int v) =>
		{
			Rules.Soul.Value = v - 1;
		}, () => (new string[3]
		{
			(who.Soul == "Silk") ? "Enough Silk to bind once" : "Enough Soul to focus once",
			"Half of the " + who.Soul + " you could hold",
			"All the " + who.Soul + " you can hold"
		})[Rules.Soul.Value]);
		Switch(mine: true, who.Gear, () => Rules.Gear.Value, () =>
		{
			Rules.Gear.Value = !Rules.Gear.Value;
		}, () => (!Rules.Gear.Value) ? "You fight without them" : "What you wear counts");
		Switch(mine: true, "Healing", () => Rules.Healing.Value, () =>
		{
			Rules.Healing.Value = !Rules.Healing.Value;
		}, () => (!Rules.Healing.Value) ? "No healing during the fight" : "You can heal during the fight");
		Choice(mine: false, () => "Difficulty", Rules.Modes, () => Rules.Mode.Value, (int v) =>
		{
			Rules.Mode.Value = v;
		}, () => Rules.Meaning[Rules.Mode.Value]);
		Glide level = new Glide();
		Row(mine: false, "Boss health", (int d) =>
		{
			game.BossHealth = Mathf.Clamp(Mathf.Round(game.BossHealth * 4f + (float)d) / 4f, 0.25f, 4f);
		}, () => "Of what the boss has in its own game", (float end, float y, float on) =>
		{
			float num = level.To(game.BossHealth / 4f, 16f);
			float num2 = 0.75f + 0.25f * on;
			Paint.Fill(new Rect(end - 220f, y - 0.75f, 220f, 1.5f), new Color(1f, 1f, 1f, 0.4f));
			Paint.Pill(new Rect(end - 220f, y - 2.5f, 220f * num, 5f), new Color(1f, 1f, 1f, num2));
			Paint.Fill(new Rect(end - 165f - 1f, y - 9f, 2f, 18f), new Color(1f, 1f, 1f, 0.55f));
			Paint.Dot(end - 220f + 220f * num, y, 7f, new Color(1f, 1f, 1f, num2));
			Paint.Write(new Rect(end - 220f - 110f, y - 24f, 90f, 48f), $"{Mathf.RoundToInt(game.BossHealth * 100f)}%", 28f, TextAnchor.MiddleRight, num2);
			return 310f;
		}, (float x) =>
		{
			float num = (x * 600f - 360f) / 220f;
			if (num < 0f || num > 1f)
			{
				return false;
			}
			game.BossHealth = Mathf.Clamp(Mathf.Ceil(num * 16f) / 4f, 0.25f, 4f);
			return true;
		});
		Switch(mine: false, "Boss health bar", () => game.ShowsHealth, () =>
		{
			game.ShowsHealth = !game.ShowsHealth;
		}, () => (!game.ShowsHealth) ? "Nothing on the screen but the fight" : "Name, health and time at the top right");
		Row(mine: false, "Allies stay", (int d) =>
		{
			float[] array = new float[4] { 6f, 10f, 16f, 24f };
			int now = (game.Allies.WhenCalled.Value ? Mathf.Max(0, Array.FindLastIndex(array, (float x) => x <= game.Allies.Stay.Value)) : array.Length);
			now = Cycle(now, d, 0, array.Length);
			game.Allies.WhenCalled.Value = now < array.Length;
			if (now < array.Length)
			{
				game.Allies.Stay.Value = array[now];
			}
		}, () =>
		{
			string result = ((game.Allies.Team.Count != 0) ? ((!game.Allies.WhenCalled.Value) ? "They are there from the beginning to the end" : "How long an ally stays when you call") : "You have picked no allies");
			return result;
		}, (float end, float y, float on) =>
		{
			Paint.Write(new Rect(end - 240f, y - 24f, 240f, 48f), game.Allies.WhenCalled.Value ? $"{game.Allies.Stay.Value:0} seconds" : "The whole fight", 30f, TextAnchor.MiddleRight, 0.75f + 0.25f * on);
			return game.Allies.WhenCalled.Value ? 116 : 150;
		});
		Row(mine: false, "Allies rest", (int d) =>
		{
			float[] array = new float[4] { 5f, 10f, 15f, 25f };
			game.Allies.Rest.Value = array[Cycle(Mathf.Max(0, Array.FindLastIndex(array, (float x) => x <= game.Allies.Rest.Value)), d, 0, array.Length - 1)];
		}, () => (!game.Allies.WhenCalled.Value) ? "Only counts for allies you call" : "How long until the same ally can come again", (float end, float y, float on) =>
		{
			Paint.Write(new Rect(end - 240f, y - 24f, 240f, 48f), $"{game.Allies.Rest.Value:0} seconds", 30f, TextAnchor.MiddleRight, (0.75f + 0.25f * on) * (game.Allies.WhenCalled.Value ? 1f : 0.5f));
			return 116f;
		});
		spots.Add(new Spot
		{
			Box = new Rect(cx - 150f, 838f, 300f, 56f),
			Off = true,
			Word = 56f,
			Hint = () => Rules.Modes[Rules.Mode.Value] + ", " + Rules.Power.ToLower(),
			Yes = CloseRules,
			Draw = (Rect b, float on) =>
			{
				Paint.Write(b, "Done", 34f, TextAnchor.MiddleCenter, 0.72f + 0.28f * on, big: true);
			}
		});
		at = 0;
		void Choice(bool mine, Func<string> title, string[] names, Func<int> now, Action<int> take, Func<string> hint)
		{
			Glide place = new Glide();
			Glide lit = new Glide();
			int last = Mathf.Max(0, now());
			int n = names.Length;
			spots.Add(new Spot
			{
				Box = new Rect(mine ? left : right, 372f, 600f, 52f),
				Side = ((!mine) ? 1 : 0),
				Hint = hint,
				Yes = () =>
				{
					take((now() >= 0) ? Cycle(now(), 1, 0, n - 1) : 0);
				},
				Turn = (int d) =>
				{
					take((now() >= 0) ? Cycle(now(), d, 0, n - 1) : ((d <= 0) ? (n - 1) : 0));
				},
				Pick = (float x) =>
				{
					take(Mathf.Clamp((int)(x * (float)n), 0, n - 1));
					return true;
				},
				Draw = (Rect b, float on) =>
				{
					int num = now();
					if (num >= 0)
					{
						last = num;
					}
					float num2 = b.width / (float)n;
					float num3 = place.To(last, 20f);
					float num4 = lit.To((num >= 0) ? 1 : 0, 12f);
					float num5 = b.x + num2 * (num3 + 0.5f);
					Paint.Write(new Rect(b.x, b.y - 74f, b.width, 50f), title(), 34f, TextAnchor.MiddleCenter, 1f, big: true);
					Paint.PieceIn("light_effect_v02", new Rect(num5 - num2 * 0.85f, b.center.y - 62f, num2 * 1.7f, 124f), new Color(1f, 1f, 1f, num4 * (0.34f + 0.3f * on)));
					for (int i = 0; i < n; i++)
					{
						Paint.Write(new Rect(b.x + num2 * (float)i, b.y, num2, b.height), names[i], 29f, TextAnchor.MiddleCenter, 0.5f + 0.5f * num4 * Mathf.Clamp01(1f - Mathf.Abs(num3 - (float)i)));
					}
				}
			});
		}
		static int Cycle(int now, int by, int from, int to)
		{
			return from + (now - from + by + (to - from + 1)) % (to - from + 1);
		}
		void Pips(string name, int n, Func<int> lit, Action<int> set, Func<string> hint)
		{
			Glide full = new Glide();
			Row(mine: true, name, (int d) =>
			{
				set(Cycle(lit(), d, 1, n));
			}, hint, (float end, float y, float on) =>
			{
				float num = full.To(lit(), 16f);
				for (int i = 0; i < n; i++)
				{
					float num2 = Mathf.Clamp01(num - (float)i);
					Paint.Dot(end - 27f * (float)(n - i) + 13.5f, y, 3.5f + 4f * num2, new Color(1f, 1f, 1f, Mathf.Lerp(0.3f, 0.8f + 0.2f * on, num2)));
				}
				return 27f * (float)n;
			}, (float x) =>
			{
				float num = (x * 600f - (580f - 27f * (float)n)) / 27f;
				if (num < 0f || num >= (float)n)
				{
					return false;
				}
				set((int)num + 1);
				return true;
			});
		}
		void Row(bool mine, string name, Action<int> turn, Func<string> hint, Func<float, float, float, float> state, Func<float, bool>? pick = null)
		{
			spots.Add(new Spot
			{
				Box = new Rect(mine ? left : right, 452 + (mine ? l++ : r++) * 54, 600f, 48f),
				Side = ((!mine) ? 1 : 0),
				Line = true,
				Turn = turn,
				Yes = () =>
				{
					turn(1);
				},
				Hint = hint,
				Pick = pick,
				Draw = (Rect b, float on) =>
				{
					Paint.Write(new Rect(b.x + 20f, b.y, 320f, b.height), name, 30f, TextAnchor.MiddleLeft, 0.7f + 0.3f * on);
					state(b.xMax - 20f, b.center.y, on);
				}
			});
		}
		void Switch(bool mine, string name, Func<bool> now, Action flip, Func<string> hint)
		{
			Glide place = new Glide();
			Row(mine, name, (int _) =>
			{
				flip();
			}, hint, (float end, float y, float on) =>
			{
				float num = place.To(now() ? 1 : 0, 20f);
				Rect r2 = new Rect(end - 200f, y - 24f, 200f, 48f);
				float num2 = 0.75f + 0.25f * on;
				Paint.Write(r2, "On", 30f, TextAnchor.MiddleRight, num2 * Mathf.Clamp01(num * 2f - 1f));
				Paint.Write(r2, "Off", 30f, TextAnchor.MiddleRight, num2 * Mathf.Clamp01(1f - num * 2f));
				return 60f;
			});
		}
	}

	private static Color Alpha(Color c, float a)
	{
		return new Color(c.r, c.g, c.b, a);
	}

	public void Update()
	{
		if (!Open)
		{
			Release();
			return;
		}
		HeroController silentInstance = HeroController.SilentInstance;
		GameManager silentInstance2 = GameManager.SilentInstance;
		if (!Versus.Arriving)
		{
			if (!silentInstance || !silentInstance2 || silentInstance2.IsInSceneTransition || silentInstance.cState.dead)
			{
				Hide();
				return;
			}
			silentInstance.IgnoreInput();
			KnightMod.Listen(on: false);
		}
		Cursor.visible = true;
		if (Mathf.Abs(width - Paint.W) > 1f)
		{
			int a = at;
			if (rules != null)
			{
				CloseRules();
				return;
			}
			Go(step);
			at = Mathf.Min(a, spots.Count - 1);
		}
		if (rules != null && controlsMode && (listeningP1.HasValue || listeningP2.HasValue))
		{
			if (PvpBindings.PollCapture(out KeyCode kc, out InControl.InputControlType btn, out bool cancelled))
			{
				if (cancelled)
				{
					Paint.SoundNo();
				}
				else if (listeningP1.HasValue)
				{
					if (kc != KeyCode.None) PvpBindings.SetP1Key(listeningP1.Value, kc);
					else if (btn != InControl.InputControlType.None) PvpBindings.SetP1Button(listeningP1.Value, btn);
					Paint.SoundYes();
				}
				else if (listeningP2.HasValue)
				{
					if (kc != KeyCode.None) PvpBindings.SetP2Key(listeningP2.Value, kc);
					else if (btn != InControl.InputControlType.None) PvpBindings.SetP2Button(listeningP2.Value, btn);
					Paint.SoundYes();
				}
				listeningP1 = null;
				listeningP2 = null;
			}
			return;
		}
		bool flag = Time.unscaledTime < opened + 0.45f;
		Pad.Look(flag);
		if (rules == null && PvpManager.Enabled && (step == Step.Fighter2 || step == Step.Ready || step == Step.Arena))
		{
			PvpManager.PollP2Menu(flag, out int p2x, out int p2y, out bool p2yes, out bool p2no, out bool p2lot);
			if (Pad.X == 0 && p2x != 0) Pad.X = p2x;
			if (Pad.Y == 0 && p2y != 0) Pad.Y = p2y;
			if (p2yes) Pad.Yes = true;
			if (p2no) Pad.No = true;
			if (p2lot) Pad.Lot = true;
		}
		if (flag)
		{
			return;
		}
		if (lucky || roll != null)
		{
			if (Pad.No)
			{
				lucky = false;
				roll = null;
				Paint.SoundNo();
			}
			else
			{
				Rolling();
			}
			return;
		}
		Vector3 mousePosition = Input.mousePosition;
		bool flag2 = mousePosition != mouse;
		mouse = mousePosition;
		Vector2 point = new Vector2(mousePosition.x / Paint.U, ((float)Screen.height - mousePosition.y) / Paint.U);
		int num = spots.FindIndex((Spot s) => s.Box.Contains(point));
		if ((flag2 || Input.GetMouseButtonDown(0)) && num >= 0)
		{
			Point(num);
		}
		if (Input.GetMouseButtonDown(0))
		{
			if (num >= 0)
			{
				Spot spot = spots[num];
				if (spot != null)
				{
					Func<float, bool> pick = spot.Pick;
					if (pick != null)
					{
						Rect box = spot.Box;
						if (pick((point.x - box.x) / box.width))
						{
							Paint.SoundTurn();
							return;
						}
					}
				}
				Press();
				return;
			}
			if (step == Step.Opponent && rules == null)
			{
				for (int num2 = 0; num2 < Pages.Length; num2++)
				{
					if (Tab(num2).Contains(point) && num2 != page)
					{
						Turn(num2, 0, (num2 > page) ? 1 : (-1));
						return;
					}
				}
			}
		}
		if (Input.GetMouseButtonDown(1))
		{
			if (num >= 0)
			{
				Action<int> turn = spots[num].Turn;
				if (turn != null)
				{
					turn(-1);
					Paint.SoundTurn();
					return;
				}
			}
			Back();
			return;
		}
		if (step == Step.Support && rules == null)
		{
			int num3 = game.Allies.Pressed();
			if (num3 >= 0 && spots[at].Key.StartsWith("with "))
			{
				AllyCalls.Slot slot = game.Allies.Slots.FirstOrDefault((AllyCalls.Slot s) => "with " + s.Who.Setting == spots[at].Key);
				if (slot != null)
				{
					Paint.SoundYes();
					Join(slot, num3);
					return;
				}
			}
		}
		if (Pad.No)
		{
			Back();
		}
		else if (Pad.Lot)
		{
			if (rules == null)
			{
				ByLot();
			}
			else
			{
				Paint.SoundNo();
			}
		}
		else if (Pad.Yes)
		{
			Press();
		}
		else if (Pad.Page != 0)
		{
			if (rules != null)
			{
				Across();
			}
			else if (step == Step.Opponent && Pages.Length > 1)
			{
				Turn((page + Pad.Page + Pages.Length) % Pages.Length, at, Pad.Page);
			}
		}
		else
		{
			if (Pad.X == 0 && Pad.Y == 0)
			{
				return;
			}
			if (rules != null)
			{
				if (Pad.X != 0)
				{
					Action<int> turn2 = spots[at].Turn;
					if (turn2 != null)
					{
						turn2(Pad.X);
						Paint.SoundTurn();
						return;
					}
				}
				InRules();
				return;
			}
			Rect here = spots[at].Box;
			List<int> list = (from i in Enumerable.Range(0, spots.Count)
				where Mathf.Abs(spots[i].High - spots[at].High) < 4f
				orderby spots[i].Box.x
				select i).ToList();
			if (Pad.X != 0)
			{
				if (step == Step.Ready && at == 0)
				{
					Point((from i in Enumerable.Range(1, spots.Count - 1)
						where !float.IsNaN(spots[i].Level) && (spots[i].Box.center.x - here.center.x) * (float)Pad.X > 100f
						select i).DefaultIfEmpty(0).First());
					return;
				}
				if (step == Step.Ready && list.Count == 1)
				{
					Point(0);
					return;
				}
				int num4 = list.IndexOf(at) + Pad.X;
				if (num4 >= 0 && num4 < list.Count)
				{
					Point(list[num4]);
				}
				else if (step == Step.Opponent && Pages.Length > 1)
				{
					float y = here.y;
					Turn((page + 1) % Pages.Length, 0, Pad.X);
					List<int> list2 = (from i in Enumerable.Range(0, spots.Count)
						where Mathf.Abs(spots[i].Box.y - y) < 40f
						orderby spots[i].Box.x * (float)Pad.X
						select i).ToList();
					if (list2.Count > 0)
					{
						Point(list2[0], quiet: true);
					}
				}
				else
				{
					Point(list[(num4 + list.Count) % list.Count]);
				}
			}
			else
			{
				List<float> rows = (from result in spots.Select((Spot s) => Mathf.Round(s.High)).Distinct()
					orderby result
					select result).ToList();
				int num5 = rows.FindIndex((float num6) => Mathf.Abs(num6 - spots[at].High) < 4f);
				int next = (num5 + Pad.Y + rows.Count) % rows.Count;
				Point((from i in Enumerable.Range(0, spots.Count)
					where Mathf.Abs(spots[i].High - rows[next]) < 4f
					orderby Mathf.Abs(spots[i].Box.center.x - here.center.x)
					select i).First());
			}
		}
	}

	private void InRules()
	{
		Vector2 center = spots[at].Box.center;
		int num = -1;
		float num2 = float.MaxValue;
		for (int i = 0; i < spots.Count; i++)
		{
			Vector2 vector = spots[i].Box.center - center;
			float num3 = vector.x * (float)Pad.X + vector.y * (float)Pad.Y;
			float num4 = Mathf.Abs((Pad.X != 0) ? vector.y : vector.x);
			if (i != at && !(num3 < 5f) && (Pad.X == 0 || !(num4 > 60f)))
			{
				float num5 = num3 + num4 * 2f - (float)((spots[i].Side == side) ? 1 : 0);
				if (num5 < num2)
				{
					num2 = num5;
					num = i;
				}
			}
		}
		if (num < 0 && Pad.Y != 0)
		{
			num = (from index in Enumerable.Range(0, spots.Count)
				orderby Mathf.Round(spots[index].Box.center.y / 20f) * (float)Pad.Y
				select index).ThenBy((int index) =>
			{
				if (spots[index].Side != side)
				{
					Action yes = spots[index].Yes;
					List<Spot> list = spots;
					if (yes != list[list.Count - 1].Yes)
					{
						return 1;
					}
				}
				return 0;
			}).First();
		}
		if (num >= 0)
		{
			Point(num);
		}
	}

	private void Point(int to, bool quiet = false)
	{
		if (to == at || to < 0 || to >= spots.Count)
		{
			return;
		}
		at = to;
		if (!quiet)
		{
			if (spots[at].Tile)
			{
				Paint.SoundGlide();
			}
			else
			{
				Paint.SoundMove();
			}
		}
		if (spots[at].Side >= 0)
		{
			side = spots[at].Side;
		}
		Follow();
	}

	private void Follow()
	{
		if (rules != null || spots[at].Off)
		{
			return;
		}
		string key = spots[at].Key;
		if (step == Step.Fighter)
		{
			Fighter fighter = Fighters.All.FirstOrDefault((Fighter f) => f.Key == key);
			if (fighter != null)
			{
				shown = fighter;
				return;
			}
		}
		if (step == Step.Fighter2)
		{
			Fighter fighter2 = PvpManager.PlayableP2List.FirstOrDefault((Fighter f) => f.Key == key);
			if (fighter2 != null)
			{
				shown2 = fighter2;
				return;
			}
		}
		if (step == Step.Opponent)
		{
			foe = key;
		}
		else if (step == Step.Second)
		{
			other = key;
		}
		else if (step == Step.Arena)
		{
			if (PvpManager.Enabled)
			{
				foe = key;
				arena = "";
			}
			else
			{
				arena = ((key == Guest.Arrange(foe, other).Host) ? "" : key);
			}
		}
	}

	private void Press()
	{
		if (spots[at].Shut)
		{
			Paint.SoundNo();
			return;
		}
		if (spots[at].Turn == null)
		{
			Paint.SoundYes();
		}
		else
		{
			Paint.SoundTurn();
		}
		spots[at].Yes();
	}

	private void Turn(int to, int near, int way)
	{
		Paint.SoundPane();
		int num = page;
		page = to;
		Go(Step.Opponent, way);
		gonePage = num;
		at = -1;
		Point(Mathf.Clamp(near, 0, spots.Count - 1));
	}

	private void Across()
	{
		Rect box = spots[at].Box;
		int num = -1;
		float num2 = float.MaxValue;
		for (int i = 0; i < spots.Count; i++)
		{
			if (Mathf.Abs(spots[i].Box.x - box.x) > 100f && (spots[i].Turn != null || controlsMode) && spots[i].Side >= 0 && Mathf.Abs(spots[i].Box.y - box.y) < num2)
			{
				num2 = Mathf.Abs(spots[i].Box.y - box.y);
				num = i;
			}
		}
		if (num >= 0)
		{
			Point(num);
		}
	}

	private void Back()
	{
		Paint.SoundNo();
		if (rules != null)
		{
			CloseRules();
			return;
		}
		Step step = this.step;
		Remember();
		int num;
		switch (step)
		{
		case Step.Mode:
		{
			int num2 = spots.Count - 1;
			if (at == num2 || !Versus.On)
			{
				spots[num2].Yes();
			}
			else
			{
				Point(num2, quiet: true);
			}
			return;
		}
		case Step.Fighter:
			Go(Step.Mode, -1);
			return;
		case Step.Fighter2:
			Go(Step.Fighter, -1);
			return;
		case Step.Support:
			if (PvpManager.Coop && !aside)
			{
				Go(Step.Fighter2, -1);
				return;
			}
			num = ((!aside) ? 1 : 0);
			break;
		default:
			num = 0;
			break;
		}
		bool flag = (byte)num != 0;
		if (step == Step.Opponent)
		{
			aside = false;
		}
		Go(step switch
		{
			Step.Ready => PvpManager.Duel ? Step.Fighter2 : Step.Opponent, 
			Step.Opponent => Step.Support, 
			_ => (!flag) ? Step.Ready : Step.Fighter, 
		}, -1);
	}

	private Rect Tab(int i)
	{
		return new Rect(width / 2f + (float)((i - 1) * 270), 668f, 270f, 44f);
	}

	private static float Since(float t, float lasts)
	{
		return Mathf.Clamp01((Time.unscaledTime - t) / lasts);
	}

	private static float Settle(float t)
	{
		return 1f - Mathf.Pow(1f - t, 3f);
	}

	public void Draw()
	{
		if (Event.current.type == EventType.Repaint)
		{
			float num = (Open ? Since(opened, 0.3f) : (1f - Since(closed, 0.2f)));
			if (!(num <= 0f) && spots.Count != 0)
			{
				Paint.Through(num, 0f, All);
			}
		}
	}

	private void All()
	{
		float cx = Paint.W / 2f;
		float unscaledTime = Time.unscaledTime;
		if (seenFoe != foe)
		{
			seenFoe = foe;
			foeAt = unscaledTime;
		}
		if (seenWho != shown.Key)
		{
			seenWho = shown.Key;
			whoAt = unscaledTime;
		}
		if (seenWho2 != shown2.Key)
		{
			seenWho2 = shown2.Key;
			who2At = unscaledTime;
		}
		if (seenOther != other)
		{
			seenOther = other;
			otherAt = unscaledTime;
		}
		bool previewDuel = (this.step == Step.Mode) ? (at == 1) : PvpManager.Duel;
		bool previewCoop = (this.step == Step.Mode) ? (at == 2) : PvpManager.Coop;
		bool showArena = (this.step == Step.Ready || this.step == Step.Arena || this.step == Step.Second || (this.step == Step.Support && aside));
		string text = showArena ? Plan.Host : "";
		if (seenArena != text)
		{
			seenArena = text;
			arenaAt = unscaledTime;
		}
		Texture2D texture2D = ((text == "") ? null : Arenas.Picture(text));
		bool mineBright = (this.step == Step.Mode || this.step == Step.Fighter || (previewCoop && this.step == Step.Fighter2) || this.step == Step.Support || this.step == Step.Ready);
		float num = dimMine.To(mineBright ? 1f : 0.62f, 10f);
		float to;
		if (this.step == Step.Mode)
		{
			to = 0.85f;
		}
		else if (this.step == Step.Fighter || (previewCoop && this.step == Step.Fighter2) || (this.step == Step.Support && !aside))
		{
			to = 0f;
		}
		else if (this.step == Step.Support)
		{
			to = 0.5f;
		}
		else
		{
			to = 1f;
		}
		float num2 = dimTheirs.To(to, 10f);
		float visible = team.To((!previewDuel && this.step != Step.Mode && this.step != Step.Fighter && this.step != Step.Fighter2) ? 1 : 0, 10f);
		Hall.Back(shown.Colour, num, num2, texture2D, view.To(((bool)texture2D) ? 1 : 0, 7f) * Settle(Since(arenaAt, 0.35f)));
		if (previewDuel)
		{
			Hall.Hero2(shown2, Settle(Since(who2At, 0.25f)) * num2, num2, unscaledTime - who2At, unscaledTime - lockedWho2);
			Hall.Hero(shown, Settle(Since(whoAt, 0.25f)), num, unscaledTime - whoAt, unscaledTime - lockedWho);
		}
		else if (previewCoop)
		{
			Hall.Foes(second: (Early || this.step == Step.Mode || this.step == Step.Opponent) ? "" : other, first: foe, in1: Settle(Since(foeAt, 0.25f)), in2: Settle(Since(otherAt, 0.25f)), seen: num2, since1: unscaledTime - foeAt, since2: unscaledTime - otherAt, locked1: unscaledTime - lockedFoe, locked2: unscaledTime - lockedOther);
			if (this.step == Step.Fighter)
			{
				Hall.Hero(shown, Settle(Since(whoAt, 0.25f)), num, unscaledTime - whoAt, unscaledTime - lockedWho);
			}
			else
			{
				Hall.HeroesCoop(shown, shown2, Settle(Since(whoAt, 0.25f)), Settle(Since(who2At, 0.25f)), num, unscaledTime - whoAt, unscaledTime - who2At, unscaledTime - lockedWho, unscaledTime - lockedWho2);
			}
		}
		else
		{
			Hall.Foes(second: (Early || this.step == Step.Mode || this.step == Step.Opponent) ? "" : other, first: foe, in1: Settle(Since(foeAt, 0.25f)), in2: Settle(Since(otherAt, 0.25f)), seen: num2, since1: unscaledTime - foeAt, since2: unscaledTime - otherAt, locked1: unscaledTime - lockedFoe, locked2: unscaledTime - lockedOther);
			Hall.Hero(shown, Settle(Since(whoAt, 0.25f)), num, unscaledTime - whoAt, unscaledTime - lockedWho);
		}
		Hall.Names();
		Paint.Through(visible, 0f, () =>
		{
			Hall.Team(game.Allies, (this.step == Step.Ready && rules == null && spots.Count > 1) ? spots[1].Heat : 0f);
		});
		Hall.Sign(num2, unscaledTime - opened);
		if (text != "")
		{
			Paint.Through(Settle(Since(arenaAt, 0.3f)), 0f, () =>
			{
				Hall.Place(Plan);
			});
		}
		Hall.Frame(unscaledTime - opened);
		Head(cx, unscaledTime);
		float visible2 = Since(turned, 0.3f);
		float num3 = Since(turned, 0.14f);
		if (rules != null)
		{
			float num4 = Settle(Since(rulesAt, 0.2f));
			Paint.Through(1f - 0.75f * num4, 0f, () =>
			{
				Page(this.step, rules, page, live: false);
			});
			Panel(cx, num4);
			return;
		}
		if (num3 < 1f)
		{
			Paint.Through(1f - num3, 0f, () =>
			{
				Page(goneStep, gone, gonePage, live: false);
			});
		}
		Paint.Through(visible2, 0f, () =>
		{
			Page(this.step, spots, page, live: true);
		});
		Paint.Write(new Rect(78f + Paint.Key(78f, 1006f, "Esc", 0.9f) + 14f, 986f, 300f, 40f), (this.step == Step.Mode) ? "Leave" : "Back", 26f, TextAnchor.MiddleLeft, 0.9f);
		if (this.step != Step.Mode)
		{
			Paint.Write(new Rect(78f + Paint.Key(78f, 956f, "R", 0.9f) + 14f, 936f, 300f, 40f), (this.step == Step.Ready && !PvpManager.Enabled) ? "Any match" : "Random", 26f, TextAnchor.MiddleLeft, 0.9f);
		}
		if (this.step == Step.Fighter2)
		{
			Paint.Write(new Rect(cx - 560f, 968f, 1120f, 38f), PvpManager.MenuControlsHint, Paint.Fit(PvpManager.MenuControlsHint, 22f, 1100f), TextAnchor.MiddleCenter, 0.78f);
		}
		if (this.step == Step.Support)
		{
			for (int num5 = 0; num5 < 3; num5++)
			{
				Number(Paint.W - 146f + (float)(34 * num5), 906f, game.Allies.KeyOf(num5), 0.9f);
			}
			Paint.Write(new Rect(Paint.W - 472f, 886f, 300f, 40f), "Place", 26f, TextAnchor.MiddleRight, 0.9f);
		}
		string s;
		if (this.step == Step.Support && at < spots.Count - 2)
		{
			s = ((spots[at].Tile && spots[at].Key != "?" && game.Allies.Team.Any((AllyCalls.Slot slot) => "with " + slot.Who.Setting == spots[at].Key)) ? "Send away" : "Pick");
		}
		else
		{
			s = "Choose";
		}
		Paint.Key(Paint.W - 152f, 1006f, "Enter", 0.9f);
		Paint.Write(new Rect(Paint.W - 466f, 986f, 300f, 40f), s, 26f, TextAnchor.MiddleRight, 0.9f);
	}

	private void Head(float cx, float now)
	{
		string title = step switch
		{
			Step.Mode => "VS Mode", 
			Step.Fighter => PvpManager.Enabled ? "Jugador 1 · Elige tu luchador" : "Choose your fighter", 
			Step.Fighter2 => "Jugador 2 · Elige tu luchador", 
			Step.Support => "Choose your allies", 
			Step.Opponent => "Choose your opponent", 
			Step.Second => "One more opponent?", 
			Step.Arena => PvpManager.Enabled ? "Elige la arena" : "Choose the arena", 
			_ => PvpManager.Enabled ? "¿Listos?" : "Ready?", 
		};
		Paint.Through(Since(turned, 0.3f), 0f, () =>
		{
			Paint.Write(new Rect(cx - 600f, 26f, 1200f, 70f), title, 56f, TextAnchor.MiddleCenter, 1f, big: true);
			Paint.Grow("Warning_Fleur", now - turned, cx, 122f, 0.7f, Color.white);
		});
		int num = PvpManager.Enabled
			? (step switch { Step.Mode => 0, Step.Fighter => 1, Step.Fighter2 => 2, _ => 3 })
			: ((step == Step.Mode || step == Step.Fighter) ? 0 : (Early ? 1 : ((step == Step.Opponent) ? 2 : 3)));
		for (int num2 = 0; num2 < 4; num2++)
		{
			float num3 = cx + ((float)num2 - 1.5f) * 30f;
			bool flag = num2 == num;
			if (flag)
			{
				Paint.Piece("light_effect_v02", num3, 172f, 0.16f, new Color(1f, 1f, 1f, 0.9f));
			}
			float x = num3;
			float radius = (flag ? 5.5f : 4f);
			float a;
			if (flag)
			{
				a = 1f;
			}
			else
			{
				a = ((num2 < num) ? 0.75f : 0.22f);
			}
			Paint.Dot(x, 172f, radius, new Color(1f, 1f, 1f, a));
		}
	}

	private void Page(Step s, List<Spot> list, int which, bool live)
	{
		float num = Paint.W / 2f;
		if (s == Step.Opponent && Pages.Length > 1)
		{
			for (int i = 0; i < Pages.Length; i++)
			{
				Paint.Write(Tab(i), Title_(i), 30f, TextAnchor.MiddleCenter, (i == which) ? 1f : 0.4f, big: true);
			}
			float num2 = (float)(270 * Pages.Length) / 2f + 16f;
			Paint.Piece("RT_LT_arrow", num - num2, 690f, 0.8f, Color.white, mirror: true);
			Paint.Piece("RT_LT_arrow", num + num2, 690f, 0.8f, Color.white);
		}
		if (live && at < list.Count)
		{
			string title = list[at].Title;
			string text = list[at].Hint();
			if (text != hint)
			{
				hint = text;
				hintAt = Time.unscaledTime;
			}
			float num3 = 0.35f + 0.65f * Since(hintAt, 0.14f);
			float num4 = s switch
			{
				Step.Opponent => 622, 
				Step.Ready => 640, 
				Step.Arena => 580, 
				_ => 650, 
			};
			if (title != "")
			{
				Paint.Write(new Rect(num - 400f, num4 - 48f, 800f, 50f), title, Paint.Fit(title, 38f, 520f), TextAnchor.MiddleCenter, num3, big: true);
			}
			if (hint != "")
			{
				Paint.Write(new Rect(num - 480f, num4, 960f, 36f), hint, 27f, TextAnchor.MiddleCenter, 0.88f * num3);
			}
			for (int j = 0; j < list.Count; j++)
			{
				list[j].Heat = Paint.Ease(list[j].Heat, (j == at) ? 1 : 0, (j == at) ? 26 : 12);
			}
		}
		if (live && at < list.Count && list[at].Word == 0f)
		{
			Marker(list[at], behind: true);
		}
		foreach (Spot item in list.OrderBy((Spot x) => (!(x.Heat < 0.01f)) ? x.Heat : 0f))
		{
			item.Draw(item.Box, item.Heat);
		}
		if (live && at < list.Count)
		{
			Marker(list[at], behind: false);
		}
	}

	private void Marker(Spot s, bool behind)
	{
		Rect rect = s.Box;
		if (s.Tile && rect.width < 150f)
		{
			float num = Mathf.Min(rect.width, rect.height);
			rect = new Rect(rect.center.x - num / 2f, rect.center.y - num / 2f, num, num);
		}
		if (behind)
		{
			mark = (float.IsNaN(mark.x) ? rect : new Rect(Paint.Ease(mark.x, rect.x, 26f), Paint.Ease(mark.y, rect.y, 26f), Paint.Ease(mark.width, rect.width, 26f), Paint.Ease(mark.height, rect.height, 26f)));
			return;
		}
		if (marked != at || s.Word == 0f)
		{
			marked = at;
			markAt = Time.unscaledTime;
		}
		if (s.Word > 0f)
		{
			mark.x = float.NaN;
			float num2 = s.Word + 46f;
			float scale = ((s.Word > 150f) ? 1.1f : 0.8f);
			float since = Time.unscaledTime - markAt;
			Paint.Grow("main_menu_cursor_small", since, rect.center.x - num2, rect.center.y, scale, Color.white, mirror: false, upside: false, 40f);
			Paint.Grow("main_menu_cursor_small", since, rect.center.x + num2, rect.center.y, scale, Color.white, mirror: true, upside: false, 40f);
		}
		else
		{
			float num3 = Mathf.Clamp(mark.height / 88f, 0.72f, 1f);
			float num4 = 7f * num3;
			Paint.Piece("Inv_0014_selection_cursor", mark.x + num4, mark.y + num4, num3, Color.white);
			Paint.Piece("Inv_0014_selection_cursor", mark.xMax - num4, mark.yMax - num4, num3, Color.white, mirror: false, upside: false, 180f);
		}
	}

	private void Panel(float cx, float a)
	{
		Paint.Through(a, 0f, () =>
		{
			Paint.Fill(new Rect(0f, 0f, Paint.W, 1080f), new Color(0.008f, 0.01f, 0.018f, 0.965f));
			Paint.Grain();
			float unscaledTime = Time.unscaledTime;
			Hall.Frame(9f);
			Paint.Write(new Rect(cx - 600f, 96f, 1200f, 80f), controlsMode ? "Controles" : "Rules", 60f, TextAnchor.MiddleCenter, 1f, big: true);
			if (controlsMode)
			{
				Paint.Write(new Rect(cx - 660f, 286f, 600f, 44f), "Jugador 1", 34f, TextAnchor.MiddleCenter, 0.95f, big: true);
				Paint.Write(new Rect(cx + 60f, 286f, 600f, 44f), "Jugador 2 (Teclado / Mando)", 34f, TextAnchor.MiddleCenter, 0.95f, big: true);
			}
			Paint.Grow("Warning_Fleur", unscaledTime - rulesAt, cx, 196f, 0.8f, Color.white);
			if (at < spots.Count)
			{
				string text = spots[at].Hint();
				if (text != hint)
				{
					hint = text;
					hintAt = unscaledTime;
				}
				Paint.Write(new Rect(cx - 700f, 224f, 1400f, 40f), hint, 29f, TextAnchor.MiddleCenter, 0.9f * (0.35f + 0.65f * Since(hintAt, 0.14f)));
				for (int i = 0; i < spots.Count; i++)
				{
					spots[i].Heat = Paint.Ease(spots[i].Heat, (i == at) ? 1 : 0, (i == at) ? 24 : 14);
				}
				int num = spots[at].Side;
				float num2 = leftSide.To((num == 1) ? 0.6f : 1f, 12f);
				float num3 = rightSide.To((num == 0) ? 0.6f : 1f, 12f);
				foreach (Spot spot in spots)
				{
					float visible = ((spot.Side == 0) ? num2 : ((spot.Side == 1) ? num3 : 1f));
					Paint.Through(visible, 0f, () =>
					{
						spot.Draw(spot.Box, spot.Heat);
					});
				}
				if (marked != at)
				{
					marked = at;
					markAt = unscaledTime;
				}
				Rect box = spots[at].Box;
				float num4 = ((spots[at].Word > 0f) ? (spots[at].Word + 46f) : (box.width / 2f + 26f));
				Paint.Grow("main_menu_cursor_small", unscaledTime - markAt, box.center.x - num4, box.center.y, 0.8f, Color.white, mirror: false, upside: false, 40f);
				Paint.Grow("main_menu_cursor_small", unscaledTime - markAt, box.center.x + num4, box.center.y, 0.8f, Color.white, mirror: true, upside: false, 40f);
				Paint.Write(new Rect(78f + Paint.Key(78f, 1006f, "Esc", 0.9f) + 14f, 986f, 300f, 40f), "Back", 26f, TextAnchor.MiddleLeft, 0.9f);
				Paint.Write(new Rect(cx - 500f, 986f, 1000f, 40f), controlsMode ? "Enter o clic para reasignar.  Tab cambia de columna" : "Left and right change it.  Tab goes to the other side", 26f, TextAnchor.MiddleCenter, 0.6f);
			}
		});
	}
}
