using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BepInEx;
using BepInEx.Configuration;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CrossBosses;

internal static class Arenas
{
	public static readonly (string Key, string Name)[] All = new (string, string)[28]
	{
		("GG_Hollow_Knight", "White Palace"),
		("GG_Grimm", "Grimm's Tent"),
		("GG_Hornet_1", "Greenpath"),
		("GG_Broken_Vessel", "Ancient Basin"),
		("GG_Hive_Knight", "The Hive"),
		("GG_Dung_Defender", "Royal Waterways"),
		("GG_Mage_Knight", "Soul Sanctum"),
		("GG_Traitor_Lord", "Queen's Gardens"),
		("GG_Painter", "Sheo's Hall"),
		("GG_Sly", "Nailsage's Hall"),
		("GG_Grey_Prince_Zote", "The Grey Prince's Hall"),
		("GG_Watcher_Knights", "Watcher's Spire"),
		("SS_Phantom", "Exhaust Organ"),
		("SS_LaceintheCradle", "The Cradle"),
		("SS_Trobbio", "The Grand Stage"),
		("SS_CogworkDancers", "Cogwork Core"),
		("SS_SecondSentinel", "High Halls"),
		("SS_Lace", "Deep Docks"),
		("SS_Widow", "Bellhart Shrine"),
		("SS_Moorwing", "Greymoor"),
		("SS_ShrineGuardianSeth", "Shellwood Shrine"),
		("SS_Pinstress", "Mount Fay"),
		("SS_CloverDancers", "Verdania"),
		("SS_SkarrsingerKarmelita", "Skarrsinger's Hall"),
		("SS_FirstSinner", "The Slab"),
		("SS_LastJudge", "Blasted Steps"),
		("SS_WatcherattheEdge", "Sands of Karak"),
		("SS_Crawfather", "Craw Court")
	};

	private static ConfigEntry<string> choice = null;

	private static readonly Dictionary<string, Texture2D?> pictures = new Dictionary<string, Texture2D>();

	public static string Choice
	{
		get
		{
			return choice.Value;
		}
		set
		{
			choice.Value = value;
		}
	}

	private static string Folder => Path.Combine(Paths.BepInExRootPath, "vsmode", "arenas");

	public static bool Fetched { get; private set; }

	public static void Bind(ConfigFile c)
	{
		choice = c.Bind("Fight", "Arena", "", "Where to fight. Empty for the opponent's own room. One of: " + string.Join(", ", All.Select(((string Key, string Name) a) => a.Key)) + ". Only counts for opponents who can leave their own room.");
	}

	public static string Name(string key)
	{
		string item = All.FirstOrDefault(((string Key, string Name) a) => a.Key == key).Name;
		if (item == null)
		{
			return Game.Title(key) + "'s ground";
		}
		return item;
	}

	public static string[] For(string first, string second)
	{
		return (from a in All
			select a.Key into k
			where Game.Offers(k) && k != first && Guest.Arrange(first, second, k).Host == k
			select k).ToArray();
	}

	private static string File_(string key)
	{
		return Path.Combine(Folder, key + ".jpg");
	}

	public static Texture2D? Picture(string key)
	{
		if (key == "")
		{
			return null;
		}
		if (pictures.TryGetValue(key, out Texture2D value))
		{
			return value;
		}
		string path = File_(key);
		if (File.Exists(path))
		{
			try
			{
				value = new Texture2D(2, 2, TextureFormat.RGB24, mipChain: true)
				{
					wrapMode = TextureWrapMode.Clamp,
					hideFlags = HideFlags.DontSave
				};
				value.LoadImage(File.ReadAllBytes(path), markNonReadable: true);
			}
			catch (Exception ex)
			{
				Game.Log.LogWarning("arena picture " + key + ": " + ex.Message);
				value = null;
			}
		}
		return pictures[key] = value;
	}

	public static IEnumerator Fetch()
	{
		(string Key, string Name)[] all = All;
		for (int i = 0; i < all.Length; i++)
		{
			Picture(all[i].Key);
			yield return Loading.On ? null : new WaitForSecondsRealtime(0.05f);
		}
		Fetched = true;
	}

	public static void Close()
	{
		foreach (Texture2D value in pictures.Values)
		{
			if ((bool)value)
			{
				UnityEngine.Object.Destroy(value);
			}
		}
		pictures.Clear();
	}

	public static IEnumerator Snap(string key, bool again = false)
	{
		if (!again && File.Exists(File_(key)))
		{
			yield break;
		}
		yield return new WaitForEndOfFrame();
		Camera camera = (GameCameras.instance ? GameCameras.instance.mainCamera : null);
		if (!camera)
		{
			yield break;
		}
		List<Renderer> list = new List<Renderer>();
		RenderTexture renderTexture = null;
		Texture2D texture2D = null;
		RenderTexture targetTexture = camera.targetTexture;
		RenderTexture active = RenderTexture.active;
		try
		{
			foreach (Renderer item in (from p in (from b in Game.Instance.Bosses
					where b
					select b.gameObject).Append(HeroController.instance.gameObject).Append(KnightMod.Hero).Concat(from g in Guest.Here
					where g.Body
					select g.Body.gameObject)
				where p
				select p).Distinct().SelectMany((GameObject p) => p.GetComponentsInChildren<Renderer>()))
			{
				if (!item.forceRenderingOff)
				{
					item.forceRenderingOff = true;
					list.Add(item);
				}
			}
			renderTexture = (camera.targetTexture = RenderTexture.GetTemporary(960, 540, 24, RenderTextureFormat.ARGB32));
			camera.Render();
			camera.targetTexture = targetTexture;
			RenderTexture.active = renderTexture;
			texture2D = new Texture2D(960, 540, TextureFormat.RGB24, mipChain: false);
			texture2D.ReadPixels(new Rect(0f, 0f, 960f, 540f), 0, 0);
			texture2D.Apply();
			Directory.CreateDirectory(Folder);
			File.WriteAllBytes(File_(key), texture2D.EncodeToJPG(86));
			pictures.Remove(key);
			Game.Log.LogInfo("picture of " + key + " taken");
		}
		catch (Exception ex)
		{
			Game.Log.LogWarning("no picture of " + key + ": " + ex.Message);
		}
		finally
		{
			camera.targetTexture = targetTexture;
			RenderTexture.active = active;
			foreach (Renderer item2 in list)
			{
				if ((bool)item2)
				{
					item2.forceRenderingOff = false;
				}
			}
			if ((bool)renderTexture)
			{
				RenderTexture.ReleaseTemporary(renderTexture);
			}
			if ((bool)texture2D)
			{
				UnityEngine.Object.Destroy(texture2D);
			}
		}
	}

	public static void Fence(Scene room, ArenaSpace ground)
	{
		float[] array = new float[2]
		{
			ground.Left - 1.4f,
			ground.Right + 1.4f
		};
		foreach (float x in array)
		{
			GameObject gameObject = new GameObject("VS Mode wall")
			{
				layer = 8
			};
			SceneManager.MoveGameObjectToScene(gameObject, room);
			gameObject.transform.position = new Vector3(x, ground.Floor + 18f, 0f);
			gameObject.AddComponent<BoxCollider2D>().size = new Vector2(1f, 44f);
		}
	}
}
