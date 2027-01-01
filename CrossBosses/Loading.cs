using System;
using System.Collections;
using System.Linq;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace CrossBosses;

internal static class Loading
{
	private static Sprite[] walk = Array.Empty<Sprite>();

	private static float speed = 12f;

	private static float strong = 1f;

	private static float sway;

	private static float pulse = 1f;

	private static float looked = -9f;

	private static float step;

	private static float stepped;

	private static Rect place;

	private static Vector2Int screen;

	private static bool open;

	private static float dark;

	private static float since;

	public static bool On
	{
		get
		{
			if (!open)
			{
				return dark > 0.01f;
			}
			return true;
		}
	}

	public static bool Shut
	{
		get
		{
			if (open)
			{
				return dark >= 1f;
			}
			return false;
		}
	}

	private static void Find()
	{
		if ((walk.Length != 0 && (bool)walk[0] && screen == new Vector2Int(Screen.width, Screen.height)) || Time.unscaledTime < looked + 2f)
		{
			return;
		}
		looked = Time.unscaledTime;
		LoadingCanvas[] array = Resources.FindObjectsOfTypeAll<LoadingCanvas>();
		foreach (LoadingCanvas loadingCanvas in array)
		{
			if (!loadingCanvas.gameObject.scene.IsValid())
			{
				continue;
			}
			LoadingSpinner value = Traverse.Create(loadingCanvas).Field("defaultLoadingSpinner").GetValue<LoadingSpinner>();
			if ((object)value == null || !value)
			{
				continue;
			}
			Traverse t = Traverse.Create(value);
			Sprite[] array2 = Of<Sprite[]>("sprites");
			if (array2 == null || array2.Length <= 0)
			{
				continue;
			}
			walk = array2.Where((Sprite s) => s).ToArray();
			float num = Of<float>("frameRate");
			speed = ((num > 0f) ? num : 12f);
			strong = Of<float>("fadeAmount");
			sway = Of<float>("fadeVariance");
			pulse = Mathf.Max(0.1f, Of<float>("fadePulseDuration"));
			screen = new Vector2Int(Screen.width, Screen.height);
			place = new Rect(Paint.W - 210f, 880f, 130f, 130f);
			Image image = Of<Image>("image");
			if ((object)image == null || !image)
			{
				break;
			}
			Canvas canvas = image.GetComponentsInParent<Canvas>(includeInactive: true).LastOrDefault();
			if ((object)canvas == null)
			{
				break;
			}
			Vector3[] array3 = new Vector3[4];
			image.rectTransform.GetWorldCorners(array3);
			Camera cam = ((canvas.renderMode == RenderMode.ScreenSpaceOverlay) ? null : canvas.worldCamera);
			Vector2 vector = RectTransformUtility.WorldToScreenPoint(cam, array3[0]);
			Vector2 vector2 = RectTransformUtility.WorldToScreenPoint(cam, array3[2]);
			Rect rect = Rect.MinMaxRect(vector.x / Paint.U, 1080f - vector2.y / Paint.U, vector2.x / Paint.U, 1080f - vector.y / Paint.U);
			float width = rect.width;
			if (width > 20f && width < 500f)
			{
				width = rect.height;
				if (width > 20f && width < 500f && rect.x > 0f && rect.y > 0f && rect.xMax < Paint.W + 5f && rect.yMax < 1085f)
				{
					place = rect;
				}
			}
			Game.Log.LogInfo($"loading sign: {walk.Length} pictures of {walk[0].rect.size}, {speed} a second, strength {strong} and {sway}, at {rect} on {canvas.name} ({canvas.renderMode}), used {place}");
			break;
			T Of<T>(string name)
			{
				return t.Field(name).GetValue<T>();
			}
		}
	}

	public static void Sign(float seen)
	{
		if (Event.current.type == EventType.Repaint && !(seen <= 0f))
		{
			Find();
			if (walk.Length != 0 && (bool)walk[0])
			{
				step += Mathf.Min(0.1f, Time.unscaledTime - stepped) * speed;
				stepped = Time.unscaledTime;
				Paint.Within(walk[(int)step % walk.Length], place, new Color(1f, 1f, 1f, seen * Mathf.Clamp01(strong + sway * Mathf.Sin(Time.unscaledTime * MathF.PI * 2f / pulse))));
			}
		}
	}

	public static void Open()
	{
		if (!open)
		{
			since = Time.unscaledTime;
		}
		open = true;
	}

	public static void Close()
	{
		open = false;
	}

	public static void Update()
	{
		if (open && Time.unscaledTime - since > 120f)
		{
			Game.Log.LogError("the way in took too long");
			open = false;
		}
		dark = Mathf.MoveTowards(dark, open ? 1 : 0, Mathf.Min(Time.unscaledDeltaTime, 0.05f) * (open ? 4f : 2.6f));
	}

	public static void Draw()
	{
		if (!(dark <= 0f) && Event.current.type == EventType.Repaint)
		{
			Paint.Fill(new Rect(0f, 0f, Paint.W, 1080f), new Color(0f, 0f, 0f, dark));
			Sign(dark * Mathf.Clamp01((Time.unscaledTime - since - 0.4f) / 0.4f));
		}
	}

	public static IEnumerator While(IEnumerator work)
	{
		Open();
		while (!Shut)
		{
			yield return null;
		}
		yield return work;
		Close();
	}

	public static IEnumerator Everything(Game game)
	{
		float last;
		float began = (last = Time.realtimeSinceStartup);
		string log = "";
		float t = Time.unscaledTime;
		while ((!Paint.Fetched || !Arenas.Fetched) && Time.unscaledTime - t < 25f)
		{
			yield return null;
		}
		Done("pictures");
		yield return Paint.Prime();
		Done("ornaments");
		yield return game.LoadFighter(Fighters.Chosen);
		t = Time.unscaledTime;
		while (!KnightMod.Settled && Time.unscaledTime - t < 4f)
		{
			yield return null;
		}
		Done(Fighters.Chosen.Name);
		yield return game.Introduce();
		Done("allies");
		yield return MenuMusic.Fetch();
		Done("music");
		int n = 0;
		foreach (string item in (from k in SelectScreen.Everyone.Concat(Fighters.All.Select(SelectScreen.Picture)).Concat(game.Allies.Slots.Select((AllyCalls.Slot s) => s.Who.Picture))
			where k != ""
			select k).Distinct().ToList())
		{
			Paint.Acquaint(item);
			int num = n + 1;
			n = num;
			if (num % 4 == 0)
			{
				yield return null;
			}
		}
		Done($"{n} faces");
		yield return Paint.Recollect();
		Done("drawings");
		Fighters.Prepare(Fighters.Chosen);
		string[] both = Guest.Arrange(game.Opponent, Guest.Second.Value).Both;
		foreach (string text in both)
		{
			if (text != "")
			{
				Paint.Polish(Paint.Portrait(text));
			}
		}
		t = Time.unscaledTime;
		while (Paint.Polishing && Time.unscaledTime - t < 5f)
		{
			yield return null;
		}
		Done("larger copies");
		Game.Log.LogInfo($"everything ready in {Time.realtimeSinceStartup - began:F1}s{log}");
		void Done(string what)
		{
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			log += $", {what} {realtimeSinceStartup - last:F1}";
			last = realtimeSinceStartup;
		}
	}
}
