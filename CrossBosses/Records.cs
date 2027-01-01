using System;
using System.Collections.Generic;
using System.IO;
using BepInEx;
using Newtonsoft.Json;
using UnityEngine;

namespace CrossBosses;

internal static class Records
{
	internal class Best
	{
		public int Mode;

		public float Time;
	}

	private static Dictionary<string, Best>? all;

	private static string Notes => Path.Combine(Paths.ConfigPath, "VSMode.records.json");

	private static Dictionary<string, Best> All
	{
		get
		{
			if (all != null)
			{
				return all;
			}
			try
			{
				all = (File.Exists(Notes) ? JsonConvert.DeserializeObject<Dictionary<string, Best>>(File.ReadAllText(Notes)) : null);
			}
			catch (Exception ex)
			{
				Game.Log.LogWarning("the list of victories can't be read: " + ex.Message);
			}
			return all ?? (all = new Dictionary<string, Best>());
		}
	}

	public static Best? Of(string key)
	{
		if (!All.TryGetValue(key, out Best value))
		{
			return null;
		}
		return value;
	}

	public static string Line(string key)
	{
		Best best = Of(key);
		if (best == null)
		{
			return "Not beaten yet";
		}
		return "Beaten on " + Rules.Modes[Mathf.Clamp(best.Mode, 1, 3)] + " in " + Clock(best.Time);
	}

	public static string Clock(float t)
	{
		return $"{(int)t / 60}:{(int)t % 60:00}";
	}

	public static Color Medal(int mode)
	{
		if (mode < 3)
		{
			if (mode != 2)
			{
				return new Color(0.78f, 0.5f, 0.32f);
			}
			return new Color(0.8f, 0.86f, 0.95f);
		}
		return new Color(1f, 0.84f, 0.45f);
	}

	public static void Won(string key, int mode, float time)
	{
		if (mode == 0)
		{
			return;
		}
		Best best = Of(key);
		if (best != null && (best.Mode > mode || (best.Mode == mode && best.Time <= time)))
		{
			return;
		}
		All[key] = new Best
		{
			Mode = mode,
			Time = time
		};
		try
		{
			File.WriteAllText(Notes, JsonConvert.SerializeObject(All, Formatting.Indented));
		}
		catch (Exception arg)
		{
			Game.Log.LogError($"The victory couldn't be written down: {arg}");
		}
	}
}
