using UnityEngine;

namespace CrossBosses;

internal static class Note
{
	private static string text = "";

	private static float since = -99f;

	private static float until = -99f;

	private static float busy;

	public static int Working;

	public static void Say(string what, float seconds = 3f)
	{
		if (what != "")
		{
			Game.Log.LogInfo(what);
		}
		if (Time.unscaledTime > until || what != text)
		{
			since = Time.unscaledTime;
		}
		text = what;
		until = Time.unscaledTime + seconds;
	}

	public static void Draw()
	{
		if (Event.current.type == EventType.Repaint)
		{
			busy = Mathf.MoveTowards(busy, (Working > 0 && !Game.Instance.Match.Card) ? 1 : 0, Time.unscaledDeltaTime * 4f);
			Loading.Sign(busy);
			float num = Mathf.Clamp01((Time.unscaledTime - since) / 0.25f) * Mathf.Clamp01((until - Time.unscaledTime) / 0.4f);
			if (!(num <= 0f) && !(text == ""))
			{
				float w = Paint.W;
				float num2 = (Game.Instance.Choosing ? 556 : 874);
				Color color = new Color(0f, 0f, 0f, 0.8f * num);
				Color color2 = new Color(0f, 0f, 0f, 0f);
				Paint.Quad(new Vector2(w / 2f - 620f, num2), new Vector2(w / 2f, num2), new Vector2(w / 2f, num2 + 62f), new Vector2(w / 2f - 620f, num2 + 62f), color2, color, color, color2);
				Paint.Quad(new Vector2(w / 2f, num2), new Vector2(w / 2f + 620f, num2), new Vector2(w / 2f + 620f, num2 + 62f), new Vector2(w / 2f, num2 + 62f), color, color2, color2, color);
				Paint.Text(new Rect(0f, num2, w, 62f), text, 27f, TextAnchor.MiddleCenter, new Color(Paint.Cream.r, Paint.Cream.g, Paint.Cream.b, num));
			}
		}
	}
}
