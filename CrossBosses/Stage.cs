using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CrossBosses;

internal class Stage
{
	internal enum Verdict
	{
		None,
		Won,
		Lost
	}

	private class Side
	{
		public string Key = "";

		public float Level = 1f;

		public float Trail = 1f;
	}

	private readonly Game game;

	private Fighter who = Fighters.Hornet;

	private Guest.Plan match = new Guest.Plan();

	private string rules = "";

	private float shown = -1f;

	private float going = -1f;

	private float idle;

	internal static readonly HashSet<HealthManager> Corrected = new HashSet<HealthManager>();

	private readonly Dictionary<HealthManager, int> full = new Dictionary<HealthManager, int>();

	private float began;

	private string fighting = "";

	private Side[] sides = Array.Empty<Side>();

	private Verdict ended;

	private float endedAt;

	private string line = "";

	private readonly Dictionary<HealthManager, string> of = new Dictionary<HealthManager, string>();

	private float dark;

	private float lost;

	private float black;

	private float waits;

	private float choice;

	private float lit;

	private int picked = -1;

	private Texture? place;

	private float placeAt = -9f;

	private bool turned;

	private static readonly Color Bone = new Color(0.93f, 0.92f, 0.88f);

	private static readonly Color Spent = new Color(0.72f, 0.3f, 0.28f);

	public bool Card => shown >= 0f;

	public float Clock => Time.time - began;

	public bool Telling
	{
		get
		{
			if (ended == Verdict.Won)
			{
				return Time.unscaledTime - endedAt < 2.6f;
			}
			return false;
		}
	}

	public Stage(Game game)
	{
		this.game = game;
	}

	public void Announce(Guest.Plan plan)
	{
		who = Fighters.Chosen;
		match = plan;
		rules = Rules.Modes[Rules.Mode.Value] + "   ·   " + Rules.Power;
		turned = game.Turning;
		shown = Time.unscaledTime;
		going = -1f;
		idle = 0f;
		ended = Verdict.None;
	}

	public void Drop()
	{
		shown = (going = -1f);
	}

	private static string Whose(HealthManager b)
	{
		return Guest.Of(b.gameObject)?.Is_.Key ?? Guest.Now.Host;
	}

	public void Over(Verdict how)
	{
		if (how == Verdict.Lost && ended == how)
		{
			return;
		}
		ended = how;
		endedAt = Time.unscaledTime;
		if (how != Verdict.None && !(fighting == ""))
		{
			Guest.Plan now = Guest.Now;
			line = ((how == Verdict.Won) ? (now.Title + " beaten in " + Records.Clock(Clock)) : (now.Title + " " + ((now.Second == "") ? "wins" : "win")));
			if (how == Verdict.Won)
			{
				Records.Won(now.Key, Rules.Mode.Value, Clock);
			}
		}
	}

	public void Update()
	{
		if (Defeat.Rematch && !Defeat.Now && Time.unscaledTime - endedAt > 40f)
		{
			Defeat.Rematch = false;
		}
		if (Defeat.Told || (ended == Verdict.Lost && game.Leaving))
		{
			lost = Time.unscaledTime;
		}
		ref float reference = ref dark;
		float current = dark;
		float target;
		if (Defeat.Ending || (Defeat.Rematch && !Card) || (ended == Verdict.Lost && game.Leaving))
		{
			target = 1f;
		}
		else
		{
			target = (Defeat.Told ? 0.5f : 0f);
		}
		reference = Mathf.MoveTowards(current, target, Time.unscaledDeltaTime * (float)((Defeat.Told && !Defeat.Ending) ? 1 : 3));
		if (shown >= 0f && going < 0f)
		{
			bool flag = game.Preparing || ((bool)GameManager.SilentInstance && GameManager.instance.IsInSceneTransition);
			idle = (flag ? 0f : (idle + Time.unscaledDeltaTime));
			if (game.Arrived == match.Host || game.Leaving || idle > 6f || Time.unscaledTime - shown > 90f)
			{
				going = Time.unscaledTime;
			}
		}
		else if (shown >= 0f && Time.unscaledTime - going > 0.35f)
		{
			Drop();
		}
		if (game.Fighting)
		{
			if (fighting != game.Arrived)
			{
				fighting = game.Arrived;
				full.Clear();
				of.Clear();
				began = Time.time;
				sides = Guest.Now.Both.Select((string k) => new Side
				{
					Key = k
				}).ToArray();
				line = "";
			}
			foreach (HealthManager item in Corrected)
			{
				full.Remove(item);
			}
			Corrected.Clear();
			foreach (HealthManager boss in game.Bosses)
			{
				if ((bool)boss && (!full.TryGetValue(boss, out var value) || boss.hp > value))
				{
					full[boss] = boss.hp;
				}
			}
			foreach (HealthManager key in full.Keys)
			{
				if ((bool)key && !of.ContainsKey(key))
				{
					of[key] = Whose(key);
				}
			}
			Side[] array = sides;
			foreach (Side side in array)
			{
				float num2 = 0f;
				float num3 = 0f;
				foreach (var (healthManager, num4) in full.Select((KeyValuePair<HealthManager, int> p) => (Key: p.Key, Value: p.Value)))
				{
					if (sides.Length == 1 || (of.TryGetValue(healthManager, out string value2) && value2 == side.Key))
					{
						num2 += (float)num4;
						if ((bool)healthManager)
						{
							num3 += (float)Mathf.Max(0, healthManager.hp);
						}
					}
				}
				if (EggFight.Whole > 0f && fighting == "Room_Final_Boss_Core")
				{
					num2 += EggFight.Whole;
					num3 += EggFight.Spare;
				}
				side.Level = ((num2 > 0f) ? (num3 / num2) : 1f);
				side.Trail = ((side.Level > side.Trail) ? side.Level : Mathf.MoveTowards(side.Trail, side.Level, Time.deltaTime * (0.08f + (side.Trail - side.Level) * 0.9f)));
			}
		}
		else if (game.Arrived != "")
		{
			fighting = "";
		}
	}

	public void Shade()
	{
		if (game.Between || !game.Covered)
		{
			black = Mathf.MoveTowards(black, game.Between ? 1 : 0, Time.unscaledDeltaTime * (game.Between ? 6f : 2.5f));
		}
		if (black > 0f && Event.current.type == EventType.Repaint)
		{
			Paint.Fill(new Rect(0f, 0f, Paint.W, 1080f), new Color(0f, 0f, 0f, black));
		}
		waits = ((game.Between && black >= 1f) ? (waits + Mathf.Min(0.05f, Time.unscaledDeltaTime) / 2f) : 0f);
		if (waits > 0.5f)
		{
			Loading.Sign(Mathf.Clamp01((waits - 0.5f) / 0.4f));
		}
	}

	private static float Part(float t, float from, float lasts)
	{
		return Mathf.Clamp01((t - from) / lasts);
	}

	public void Announced()
	{
		if (shown >= 0f && Event.current.type == EventType.Repaint)
		{
			Versus();
		}
	}

	public void Draw()
	{
		if (Event.current.type != EventType.Repaint)
		{
			return;
		}
		if (!PvpManager.Duel && game.Fighting && fighting != "" && fighting != "GG_Mighty_Zote" && !Card && game.ShowsHealth && (!GameManager.SilentInstance || !GameManager.instance.isPaused))
		{
			Health();
		}
		if (dark > 0f)
		{
			Paint.Fill(new Rect(0f, 0f, Paint.W, 1080f), new Color(0f, 0f, 0f, dark));
		}
		if (shown < 0f && game.Fighting && fighting != "" && Clock < 1.7f && Guest.Now.Host != "GG_Mighty_Zote")
		{
			Paint.Through(Part(Clock, 0.05f, 0.2f) * (1f - Part(Clock, 1.25f, 0.45f)), 0f, () =>
			{
				Word("Fight", "", 400f, Clock);
			});
		}
		float cx = Paint.W / 2f;
		if (PvpManager.Enabled && PvpManager.InMatch && PvpManager.MatchEnded && (PvpManager.P1Won || PvpManager.Coop))
		{
			float pt = Time.unscaledTime - PvpManager.EndedAt;
			Paint.Fill(new Rect(0f, 0f, Paint.W, 1080f), new Color(0f, 0f, 0f, 0.45f * Part(pt, 0f, 0.45f)));
			Paint.Through(Part(pt, 0f, 0.35f), 0f, () =>
			{
				Word(PvpManager.WinnerTitle, PvpManager.WinnerSub, 440f, pt);
				choice = Mathf.MoveTowards(choice, (PvpManager.VictoryAsks && pt > 0.7f) ? 1 : 0, Time.unscaledDeltaTime * 4f);
				if (!(choice <= 0f))
				{
					if (picked != PvpManager.VictoryPick)
					{
						picked = PvpManager.VictoryPick;
						lit = Time.unscaledTime;
					}
					Paint.Through(choice, 0f, () =>
					{
						string[] array = new string[2] { "Revancha", "Cambiar duelo" };
						for (int i = 0; i < 2; i++)
						{
							float num2 = cx + (float)((i == 0) ? (-230) : 230);
							float num3 = Paint.Wide(array[i], 34f, big: true) / 2f + 44f;
							float since = Time.unscaledTime - lit;
							bool flag = i == PvpManager.VictoryPick;
							Paint.Write(new Rect(num2 - 300f, 690f, 600f, 60f), array[i], 34f, TextAnchor.MiddleCenter, flag ? 1f : 0.6f, big: true);
							if (flag)
							{
								Paint.Grow("main_menu_cursor_small", since, num2 - num3, 720f, 0.8f, Color.white, mirror: false, upside: false, 40f);
								Paint.Grow("main_menu_cursor_small", since, num2 + num3, 720f, 0.8f, Color.white, mirror: true, upside: false, 40f);
							}
						}
						Paint.Write(new Rect(cx - 100f, 770f, 200f, 36f), $"{Mathf.CeilToInt(Mathf.Max(0f, PvpManager.VictoryLeft))}", 26f, TextAnchor.MiddleCenter, 0.55f);
					});
				}
			});
			return;
		}
		float t = Time.unscaledTime - endedAt;
		float num = ((ended == Verdict.Lost) ? (lost + 0.5f - Time.unscaledTime) : (2.9f - t));
		if (ended == Verdict.None || num <= 0f)
		{
			choice = (lit = 0f);
			return;
		}
		Paint.Through(Part(t, 0f, 0.35f) * Mathf.Clamp01(num / 0.5f), 0f, () =>
		{
			string titleWord = (PvpManager.Enabled && ended == Verdict.Lost && PvpManager.WinnerTitle != "") ? PvpManager.WinnerTitle : ((ended == Verdict.Won) ? "Victory" : "Defeat");
			string subLine = (PvpManager.Enabled && ended == Verdict.Lost && PvpManager.WinnerSub != "") ? PvpManager.WinnerSub : line;
			Word(titleWord, subLine, 440f, t);
			choice = Mathf.MoveTowards(choice, (Defeat.Asks && t > 0.7f) ? 1 : 0, Time.unscaledDeltaTime * 4f);
			if (!(choice <= 0f))
			{
				if (picked != Defeat.Pick)
				{
					picked = Defeat.Pick;
					lit = Time.unscaledTime;
				}
				Paint.Through(choice, 0f, () =>
				{
					string[] array = new string[2] { "Fight again", "Choose another" };
					for (int i = 0; i < 2; i++)
					{
						float num2 = cx + (float)((i == 0) ? (-230) : 230);
						float num3 = Paint.Wide(array[i], 34f, big: true) / 2f + 44f;
						float since = Time.unscaledTime - lit;
						bool flag = i == Defeat.Pick;
						Paint.Write(new Rect(num2 - 300f, 690f, 600f, 60f), array[i], 34f, TextAnchor.MiddleCenter, flag ? 1f : 0.6f, big: true);
						if (flag)
						{
							Paint.Grow("main_menu_cursor_small", since, num2 - num3, 720f, 0.8f, Color.white, mirror: false, upside: false, 40f);
							Paint.Grow("main_menu_cursor_small", since, num2 + num3, 720f, 0.8f, Color.white, mirror: true, upside: false, 40f);
						}
					}
					Paint.Write(new Rect(cx - 100f, 770f, 200f, 36f), $"{Mathf.CeilToInt(Mathf.Max(0f, Defeat.Left))}", 26f, TextAnchor.MiddleCenter, 0.55f);
				});
			}
		});
	}

	private static void Word(string word, string below, float y, float since)
	{
		float num = Paint.W / 2f;
		Paint.Shade(num, y + (float)((!(below == "")) ? 20 : 0), 1500f, (below == "") ? 460 : 560, 0.8f);
		Paint.Grow("pause_top_fleur", since, num, y - 92f, 0.8f, Color.white);
		Paint.Write(new Rect(num - 500f, y - 70f, 1000f, 140f), word, 116f, TextAnchor.MiddleCenter, 1f, big: true);
		Paint.Grow("bottom_fleur", since, num, y + 98f, 0.8f, Color.white);
		if (below != "")
		{
			Paint.Write(new Rect(num - 700f, y + 122f, 1400f, 44f), below, 31f, TextAnchor.MiddleCenter, 0.9f);
		}
	}

	private void Versus()
	{
		float now = Time.unscaledTime;
		float t = now - shown;
		float visible;
		if (going < 0f)
		{
			visible = (turned ? 1f : Part(t, 0f, 0.35f));
		}
		else
		{
			visible = 1f - Part(now, going, 0.35f);
		}
		float old = (turned ? 9f : t);
		if (t < 0.02f && place != Arenas.Picture(match.Host))
		{
			place = null;
		}
		Texture2D texture2D = Arenas.Picture(match.Host);
		if (texture2D != place)
		{
			place = texture2D;
			placeAt = ((turned && t < 0.3f) ? (-9f) : now);
		}
		Paint.Through(visible, 0f, () =>
		{
			Hall.Back(who.Colour, 1f, 1f, place, place ? Part(now, placeAt, 0.4f) : 0f);
			if (PvpManager.Duel)
			{
				Hall.Hero2(PvpManager.P2FighterChoice, 1f, 1f, old, 99f);
				Hall.Hero(who, 1f, 1f, old, 99f);
				Hall.Names();
			}
			else if (PvpManager.Coop)
			{
				Hall.Foes(match.First, match.Second, 1f, 1f, 1f, old, old, 99f, 99f);
				Hall.HeroesCoop(who, PvpManager.P2FighterChoice, 1f, 1f, 1f, old, old, 99f, 99f);
				Hall.Names();
				Hall.Team(game.Allies);
			}
			else
			{
				Hall.Foes(match.First, match.Second, 1f, 1f, 1f, old, old, 99f, 99f);
				Hall.Hero(who, 1f, 1f, old, 99f);
				Hall.Names();
				Hall.Team(game.Allies);
			}
			Hall.Sign(1f, old);
			Hall.Place(match);
			Paint.Write(new Rect(Paint.W / 2f - 480f, 640f, 960f, 36f), rules, 27f, TextAnchor.MiddleCenter, 0.88f);
			Hall.Frame(old);
			Loading.Sign(Part(t, 0.7f, 0.5f));
		});
	}


	private void PvpHealth()
	{
		PvpFighter? p2 = PvpManager.P2;
		if (p2 == null)
		{
			return;
		}
		float num = Paint.W - 64f;
		float num2 = 40f;
		float level = (p2.MaxMasks > 0) ? Mathf.Clamp01((float)p2.Masks / p2.MaxMasks) : 0f;
		float trail = Mathf.Clamp01(PvpManager.P2HealthTrail);
		Paint.PieceIn("light_effect_v02", new Rect(num - 560f - 190f, num2 - 130f, 980f, 330f), new Color(0f, 0f, 0f, 0.5f));
		float num3 = ((level > 0f || trail > 0.01f) ? 1f : 0.4f);
		float num4 = num2 + 54f;
		float num5 = 8f;
		string s = $"P2 · {p2.Fighter.Name}";
		Paint.Text(new Rect(num - 560f, num2, 560f, 46f), s, Paint.Fit(s, 33f, 560f), TextAnchor.LowerRight, new Color(1f, 1f, 1f, num3), big: true, 0.6f);
		Paint.Fill(new Rect(num - 560f, num4 + num5 / 2f - 0.75f, 560f, 1.5f), new Color(1f, 1f, 1f, 0.4f * num3));
		if (trail > 0.003f)
		{
			Paint.Pill(new Rect(num - 560f * trail, num4, 560f * trail, num5), Spent);
		}
		if (level > 0f)
		{
			Paint.Pill(new Rect(num - 560f * level, num4, 560f * level, num5), Bone);
		}
		string silkText = PvpConfig.InfiniteSilk.Value ? "Seda ∞" : $"Seda {p2.Silk}/{p2.MaxSilk}";
		string info = $"{p2.Masks}/{p2.MaxMasks}   ·   {silkText}   ·   {Records.Clock(Clock)}";
		Paint.Text(new Rect(num - 560f, num4 + num5 + 10f, 560f, 30f), info, 22f, TextAnchor.UpperRight, new Color(1f, 1f, 1f, 0.75f), big: false, 0.6f);
	}

	private void Health()
	{
		float num = Paint.W - 64f;
		float num2 = 40f;
		bool flag = sides.Length > 1;
		Paint.PieceIn("light_effect_v02", new Rect(num - 560f - 190f, num2 - 130f, 980f, flag ? 420 : 330), new Color(0f, 0f, 0f, 0.5f));
		Side[] array = sides;
		foreach (Side side in array)
		{
			float num3 = ((side.Level > 0f || side.Trail > 0.01f) ? 1f : 0.4f);
			float num4 = num2 + (float)(flag ? 48 : 54);
			float num5 = (flag ? 6 : 8);
			string s = Game.Title(side.Key);
			Paint.Text(new Rect(num - 560f, num2, 560f, flag ? 40 : 46), s, Paint.Fit(s, flag ? 28 : 33, 560f), TextAnchor.LowerRight, new Color(1f, 1f, 1f, num3), big: true, 0.6f);
			Paint.Fill(new Rect(num - 560f, num4 + num5 / 2f - 0.75f, 560f, 1.5f), new Color(1f, 1f, 1f, 0.4f * num3));
			if (side.Trail > 0.003f)
			{
				Paint.Pill(new Rect(num - 560f * side.Trail, num4, 560f * side.Trail, num5), Spent);
			}
			if (side.Level > 0f)
			{
				Paint.Pill(new Rect(num - 560f * side.Level, num4, 560f * side.Level, num5), Bone);
			}
			num2 = num4 + num5 + (float)((!flag) ? 4 : 0);
		}
		Paint.Text(new Rect(num - 560f, num2 + 6f, 560f, 30f), (Rules.Mode.Value == 1) ? Records.Clock(Clock) : (Rules.Modes[Rules.Mode.Value] + "   " + Records.Clock(Clock)), 22f, TextAnchor.UpperRight, new Color(1f, 1f, 1f, 0.7f), big: false, 0.6f);
	}
}
