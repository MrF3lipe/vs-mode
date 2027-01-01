using System;
using System.Collections.Generic;
using UnityEngine;

namespace CrossBosses;

internal static class Hall
{
	private const float Ground = 606f;

	private static readonly List<Action> names = new List<Action>();

	private static float Cx => Paint.W / 2f;

	public static Rect Second => new Rect(Paint.W - 148f, 236f, 84f, 84f);

	private static Color Mix(Color c, float a)
	{
		return new Color(c.r, c.g, c.b, a);
	}

	public static void Back(Color own, float mine, float theirs, Texture? place, float seen)
	{
		float w = Paint.W;
		float unscaledTime = Time.unscaledTime;
		Color c = new Color(0.016f, 0.02f, 0.035f);
		Color color = new Color(0.045f, 0.06f, 0.095f);
		Paint.Fill(new Rect(0f, 0f, w, 1080f), c);
		Paint.Quad(new Vector2(0f, 260f), new Vector2(w, 260f), new Vector2(w, 760f), new Vector2(0f, 760f), Mix(color, 0f), Mix(color, 0f), color, color);
		Paint.Fill(new Rect(0f, 760f, w, 320f), color);
		if ((bool)place && seen > 0f)
		{
			float num = Mathf.Max(w / (float)place.width, 1080f / (float)place.height);
			Paint.Picture(new Rect((w - (float)place.width * num) / 2f, (1080f - (float)place.height * num) / 2f, (float)place.width * num, (float)place.height * num), place, new Color(0.5f, 0.5f, 0.55f, seen));
		}
		for (int i = 0; i < 7; i++)
		{
			float num2 = (float)i * 0.618034f % 1f;
			float x = ((float)i * 0.37f * w + unscaledTime * (6f + 9f * num2)) % (w + 1400f) - 700f;
			float y = 620f + 330f * num2 + 26f * Mathf.Sin(unscaledTime * 0.13f + (float)(i * 2));
			Paint.Piece("light_effect_v02", x, y, 3.2f, new Color(0.5f, 0.6f, 0.85f, 0.17f), mirror: false, upside: false, 0f, 1700f);
		}
		Paint.Piece("light_effect_v02", Cx - 590f, 400f, 2.9f, Mix(Color.Lerp(own, new Color(0.86f, 0.89f, 1f), 0.55f), 0.5f * mine));
		Paint.Piece("light_effect_v02", Cx + 590f, 400f, 2.9f, new Color(0.62f, 0.72f, 0.95f, 0.13f + 0.32f * theirs));
		for (int j = 0; j < 34; j++)
		{
			float num3 = (float)j * 0.618034f % 1f;
			float num4 = (float)j * 0.7548777f % 1f;
			float num5 = (unscaledTime * (0.012f + 0.02f * num3) + (float)j * 0.377f) % 1f;
			float x2 = (num4 * w + unscaledTime * (4f + 14f * num3) + Mathf.Sin(unscaledTime * 0.3f + (float)j) * 18f) % w;
			float y2 = 1000f - num5 * 1000f;
			Paint.Dot(x2, y2, 1.8f + 3.2f * num3 * num3, new Color(0.78f, 0.82f, 0.95f, (0.3f + 0.4f * num3) * Mathf.Sin(num5 * MathF.PI)));
		}
		Color color2 = new Color(0f, 0f, 0f, 0f);
		Color color3 = new Color(0.008f, 0.01f, 0.018f, 0.86f);
		Paint.Quad(new Vector2(0f, 520f), new Vector2(w, 520f), new Vector2(w, 720f), new Vector2(0f, 720f), color2, color2, color3, color3);
		Paint.Fill(new Rect(0f, 720f, w, 360f), color3);
		Color color4 = new Color(0f, 0f, 0f, 0.75f);
		Paint.Quad(new Vector2(0f, 0f), new Vector2(260f, 0f), new Vector2(260f, 1080f), new Vector2(0f, 1080f), color4, color2, color2, color4);
		Paint.Quad(new Vector2(w - 260f, 0f), new Vector2(w, 0f), new Vector2(w, 1080f), new Vector2(w - 260f, 1080f), color2, color4, color4, color2);
		Paint.Quad(new Vector2(0f, 0f), new Vector2(w, 0f), new Vector2(w, 210f), new Vector2(0f, 210f), new Color(0f, 0f, 0f, 0.8f), new Color(0f, 0f, 0f, 0.8f), color2, color2);
		Paint.Grain();
	}

	public static void Frame(float since)
	{
		float w = Paint.W;
		Paint.Border("TopLeft", since, 22f, 20f, 0.62f, Color.white);
		Paint.Border("TopRight", since, w - 22f, 20f, 0.62f, Color.white);
		Paint.Border("BottomLeft", since, 22f, 1064f, 0.62f, Color.white);
		Paint.Border("BottomRight", since, w - 22f, 1064f, 0.62f, Color.white);
	}

	public static void Sign(float seen, float since)
	{
		Paint.Through(seen, 0f, () =>
		{
			float since2 = ((!(seen < 0.02f)) ? 9 : 0);
			Paint.Grow("pause_top_fleur", since2, Cx, 262f, 0.8f, Color.white);
			Paint.Write(new Rect(Cx - 250f, 288f, 500f, 140f), "VS", 122f, TextAnchor.MiddleCenter, 1f, big: true);
			Paint.Grow("bottom_fleur", since2, Cx, 452f, 0.8f, Color.white);
		});
	}

	private static void Flare(float x, float locked)
	{
		float num = 1f - Mathf.Clamp01(locked / 0.45f);
		if (num > 0f)
		{
			Paint.Piece("light_effect_v02", x, 400f, 2.2f + 2.4f * (1f - num), new Color(1f, 1f, 1f, 0.85f * num * num));
		}
	}

	public static void Hero(Fighter who, float inside, float light, float since, float locked)
	{
		float x = Cx - 590f;
		Flare(x, locked);
		float b = 0.45f + 0.55f * light;
		Paint.Through(inside, 0f, () =>
		{
			Fighters.Draw(new Rect(x - 330f, 46f, 660f, 560f), who, new Color(b, b, b, 1f), locked);
		});
		names.Add(() =>
		{
			Name(who.Name, who.Line, right: false, inside, 0.6f + 0.4f * light, since);
		});
	}

	public static void HeroesCoop(Fighter first, Fighter second, float in1, float in2, float light, float since1, float since2, float locked1, float locked2)
	{
		float b = 0.45f + 0.55f * light;
		Flare(Cx - 590f, Mathf.Min(locked1, locked2));
		if (second != null && in2 > 0f)
		{
			float x2 = Cx - 770f;
			Paint.Through(in2, 0f, () =>
			{
				Fighters.Draw(new Rect(x2 - 230f, 130f, 460f, 476f), second, new Color(b * 0.92f, b * 0.92f, b * 0.96f, 1f), locked2, facingLeft: false);
			});
		}
		if (first != null && in1 > 0f)
		{
			float x1 = Cx - 430f;
			Paint.Through(in1, 0f, () =>
			{
				Fighters.Draw(new Rect(x1 - 280f, 76f, 560f, 530f), first, new Color(b, b, b, 1f), locked1, facingLeft: false);
			});
		}
		names.Add(() =>
		{
			if (first != null) Name("J1 · " + first.Name, "", right: false, in1, 0.6f + 0.4f * light, since1, 0);
			if (second != null) Name("J2 · " + second.Name, "", right: false, in2, 0.6f + 0.4f * light, since2, 1);
		});
	}

	public static void Hero2(Fighter who, float inside, float light, float since, float locked)
	{
		float x = Cx + 590f;
		Flare(x, locked);
		float b = 0.45f + 0.55f * light;
		Paint.Through(inside, 0f, () =>
		{
			Fighters.Draw(new Rect(x - 330f, 46f, 660f, 560f), who, new Color(b, b, b * 1.02f, 1f), locked, facingLeft: true);
		});
		names.Add(() =>
		{
			Name(who.Name, "Jugador 2 · " + who.Line, right: true, inside, 0.6f + 0.4f * light, since);
		});
	}

	public static void Foes(string first, string second, float in1, float in2, float seen, float since1, float since2, float locked1, float locked2)
	{
		if (first == "")
		{
			return;
		}
		Flare(Cx + 590f, Mathf.Min(locked1, (second != "") ? locked2 : 99f));
		if (second == "")
		{
			One(first, Cx + 590f, 700f, in1, 0);
			names.Add(() =>
			{
				Name(Game.Title(first), Fights.Has(first) ? "Hallownest" : "Pharloom", right: true, in1 * seen, 1f, since1);
			});
			return;
		}
		One(second, Cx + 770f, 420f, in2, 1);
		One(first, Cx + 420f, 480f, in1, 0);
		names.Add(() =>
		{
			Name(Game.Title(first), "", right: true, in1 * seen, 1f, since1, 0);
			Name(Game.Title(second), "", right: true, in2 * seen, 1f, since2, 1);
		});
		void One(string key, float x, float wide, float inside, int number)
		{
			if (!(inside <= 0f))
			{
				float b = 0.02f + 0.98f * seen;
				Paint.Through(inside * (0.8f + 0.2f * seen), 0f, () =>
				{
					Color tint = new Color(b, b, b * 1.02f, 1f);
					float tallest = 606f - (float)((second == "") ? 34 : 130);
					if (!Fighters.Draw(key, x, 606f, tallest, tint))
					{
						Paint.Stand(Paint.Portrait(key), x, 606f, wide, tallest, tint);
					}
				});
			}
		}
	}

	public static void Place(Guest.Plan plan)
	{
		string s = Arenas.Name(plan.Host);
		Paint.Write(new Rect(Cx - 300f, 498f, 600f, 34f), (plan.Neutral || plan.Host != plan.First) ? "Arena" : "Home ground", 24f, TextAnchor.MiddleCenter, 0.7f);
		Paint.Write(new Rect(Cx - 300f, 526f, 600f, 54f), s, Paint.Fit(s, 40f, 500f), TextAnchor.MiddleCenter, 1f, big: true);
	}

	public static float Wide(string place)
	{
		return Paint.Wide(place, Paint.Fit(place, 40f, 500f), big: true);
	}

	public static Rect Ally(int i)
	{
		return new Rect(64f, 236 + 104 * i, 84f, 84f);
	}

	public static void Label(string text, bool right, float on)
	{
		Paint.Text(new Rect(right ? (Paint.W - 464f) : 64f, 158f, 400f, 34f), text, 24f, right ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft, new Color(1f, 1f, 1f, 0.75f + 0.25f * on), big: false, 0.9f);
	}

	public static void Team(AllyCalls allies, float on = 0f)
	{
		for (int i = 0; i < allies.Team.Count; i++)
		{
			Rect r = Ally(i);
			SelectScreen.Round(r, allies.Team[i].Who.Picture, on, SelectScreen.Gold, 1f, null, mirror: true);
			SelectScreen.Number(r.center.x, r.yMax - 2f, allies.KeyOf(i));
		}
	}

	public static void Names()
	{
		float w = Paint.W;
		Color color = new Color(0.008f, 0.01f, 0.018f, 0f);
		Color color2 = new Color(0.008f, 0.01f, 0.018f, 0.76f);
		Paint.Quad(new Vector2(0f, 490f), new Vector2(w, 490f), new Vector2(w, 600f), new Vector2(0f, 600f), color, color, color2, color2);
		Paint.Fill(new Rect(0f, 600f, w, 120f), color2);
		foreach (Action name in names)
		{
			name();
		}
		names.Clear();
	}

	private static void Name(string name, string line, bool right, float seen, float bright, float since, int row = -1)
	{
		float wide = 640f;
		float y = ((row < 0) ? 588 : (584 + 50 * row));
		float x = (right ? (Paint.W - 84f - wide) : 84f);
		TextAnchor anchor = (right ? TextAnchor.LowerRight : TextAnchor.LowerLeft);
		float size = Paint.Fit(name, (row < 0) ? 62 : 42, wide - 40f);
		Paint.Through(seen, 0f, () =>
		{
			if (line != "")
			{
				Paint.Text(new Rect(x, y - 34f, wide, 34f), line, 27f, anchor, new Color(1f, 1f, 1f, 0.78f * bright), big: false, 0.5f);
			}
			Paint.Text(new Rect(x, y, wide, (row < 0) ? 70 : 48), name, size, anchor, new Color(1f, 1f, 1f, bright), big: true, 0.5f);
			if (row <= 0)
			{
				Paint.Grow("Act_card_fleurs", since, right ? (x + wide - 225f) : (x + 225f), y + (float)((row < 0) ? 84 : 108), 0.9f, new Color(1f, 1f, 1f, bright), right, upside: false, 24f, 450f);
			}
		});
	}
}
