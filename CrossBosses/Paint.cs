using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using BepInEx;
using HarmonyLib;
using UnityEngine;

namespace CrossBosses;

internal static class Paint
{
	private sealed class Rest
	{
		public string Key = "";

		public tk2dSpriteDefinition[] From;

		public readonly List<Color32[]> Raw = new List<Color32[]>();

		public int Many;

		public int Wide;

		public int High;

		public int Across;

		public int Up;

		public bool Returns;

		public float Pace;

		public float Middle;

		public float Low;

		public Rect At;

		public Vector2[][] Ways;

		public bool[] Full;

		public Texture2D? First;

		public Mesh? Back;

		public Mesh? Front;

		public Vector2[] Spots;
	}

	private sealed class Life
	{
		public Rest Of;

		public Color32[]?[] Large;

		public readonly List<Texture2D> Sheets = new List<Texture2D>();

		public float Began;

		public float Seen = -9f;

		public float Used;

		public int Stage;
	}

	private readonly struct View(Texture2D? sheet, Rect within)
	{
		public readonly Texture2D? Sheet = sheet;

		public readonly Rect Within = within;
	}

	private sealed class Fine
	{
		public Texture2D? Sheet;

		public Rect At;

		public float Used;
	}

	private static readonly Dictionary<string, Rest> rests = new Dictionary<string, Rest>();

	private static readonly Dictionary<string, Life> lives = new Dictionary<string, Life>();

	private const int Lives = 3;

	private const int Version_ = 1;

	private static readonly HashSet<string> tried = new HashSet<string>();

	private static Rest? made;

	private static int making;

	private static float looked = -9f;

	private const float Round_ = 1.25f;

	private static readonly Regex Wanted = new Regex("^(Warning_Fleur|pause_top_fleur|bottom_fleur|Act_card_fleurs|main_menu_cursor_small|h_profile_fleur_\\w+?)\\d+$|^(Inv_0014_selection_cursor|light_effect_v02|bestiary_icon__0000_frame_full|bestiary_icon__0001_frame_empty|button_skin_0003_wide_square_key|button_skin_0004_square_key|RT_LT_arrow|UI_tool_slot_attack0004|Inv_0017_divider)$");

	private static readonly Dictionary<string, Sprite> kit = new Dictionary<string, Sprite>();

	private static readonly Dictionary<string, Sprite[]> families = new Dictionary<string, Sprite[]>();

	private static float kitLook = -9f;

	private static float kitWait = 2f;

	public const string Ring = "bestiary_icon__0001_frame_empty";

	public const string RingDone = "bestiary_icon__0000_frame_full";

	public const string Light = "light_effect_v02";

	public const string Corner = "Inv_0014_selection_cursor";

	public const string Arrow = "RT_LT_arrow";

	public const string Pointer = "main_menu_cursor_small";

	private static readonly Dictionary<string, tk2dSpriteDefinition[]> border = new Dictionary<string, tk2dSpriteDefinition[]>();

	private static float borderLook = -9f;

	private static float borderWait = 2f;

	private const string Faces = "Room_Colosseum_Bronze* 0.350 0.420 0.780 1.22|Ally_Cloth 0.487 0.209 0.400 1.40|Ally_Quirrel 0.161 0.426 0.365 0.60|Room_Colosseum_Bronze 0.245 0.470 0.570 0.51|Room_Final_Boss_Core 0.458 0.120 0.470 1.34|Dream_Final_Boss 0.470 0.270 0.391 0.94|Fighter_BrokenVessel 0.413 0.357 0.548 1.44|Fighter_Mato 0.335 0.225 0.480 1.27|Fighter_Hornet 0.435 0.313 0.513 0.85|Fighter_Knight 0.209 0.383 0.487 0.47|GG_Broken_Vessel 0.652 0.383 0.470 1.56|GG_Lost_Kin 0.652 0.383 0.470 1.56|GG_Brooding_Mawlek 0.522 0.304 0.574 1.13|GG_Collector 0.196 0.370 0.426 1.11|GG_Crystal_Guardian 0.574 0.452 0.461 0.92|GG_Crystal_Guardian_2 0.574 0.452 0.461 0.92|GG_Dung_Defender 0.835 0.174 0.339 1.60|GG_Failed_Champion 0.661 0.209 0.426 1.59|GG_False_Knight 0.661 0.209 0.426 1.59|GG_Flukemarm 0.248 0.357 0.374 0.59|GG_Ghost_Galien 0.348 0.422 0.417 0.61|GG_Ghost_Gorb 0.270 0.426 0.461 0.59|GG_Ghost_Hu 0.283 0.426 0.383 0.66|GG_Ghost_Markoth 0.487 0.435 0.452 0.96|GG_Ghost_Marmu 0.196 0.374 0.391 0.64|GG_Ghost_No_Eyes 0.400 0.426 0.435 0.83|GG_Ghost_Xero 0.457 0.339 0.383 0.90|GG_God_Tamer 0.530 0.183 0.339 1.08|GG_Grey_Prince_Zote 0.313 0.139 0.330 1.59|GG_Grimm 0.226 0.130 0.339 0.61|GG_Grimm_Nightmare 0.361 0.270 0.417 0.65|GG_Gruz_Mother 0.283 0.252 0.470 2.26|GG_Hive_Knight 0.278 0.487 0.435 0.91|GG_Hollow_Knight 0.565 0.270 0.513 0.74|GG_Hornet_1 0.435 0.183 0.400 1.90|GG_Hornet_2 0.443 0.183 0.400 1.90|GG_Mage_Knight 0.196 0.774 0.409 0.59|GG_Mantis_Lords 0.400 0.522 0.313 0.80|GG_Mantis_Lords_V 0.600 0.209 0.313 0.80|GG_Mega_Moss_Charger 0.804 0.443 0.400 1.65|GG_Mighty_Zote 0.250 0.460 0.580 0.63|GG_Nailmasters 0.326 0.226 0.322 1.31|GG_Nosk 0.096 0.713 0.304 1.17|GG_Nosk_Hornet 0.348 0.365 0.435 1.17|GG_Oblobbles 0.326 0.687 0.391 0.96|GG_Painter 0.345 0.265 0.580 0.74|GG_Radiance 0.470 0.270 0.391 0.94|GG_Sly 0.270 0.191 0.365 1.78|GG_Soul_Master 0.478 0.200 0.452 1.15|GG_Soul_Tyrant 0.478 0.200 0.452 1.15|GG_Traitor_Lord 0.413 0.174 0.365 0.72|GG_Uumuu 0.413 0.413 0.487 0.80|GG_Vengefly 0.243 0.687 0.400 1.02|GG_Vengefly_V 0.243 0.687 0.400 1.02|GG_Watcher_Knights 0.413 0.383 0.487 1.14|GG_White_Defender 0.422 0.330 0.339 0.76";

	private static Dictionary<string, float[]>? faces;

	private static readonly Dictionary<string, View> views = new Dictionary<string, View>();

	private static Font? keys;

	private static readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();

	private static AudioSource? speaker;

	private static float clipLook;

	public static readonly Color Cream = new Color(0.96f, 0.9f, 0.78f);

	public static readonly Color Red = new Color(0.62f, 0.13f, 0.17f);

	public static readonly Color Dim = new Color(1f, 1f, 1f, 0.55f);

	public static readonly Color Gold = new Color(1f, 0.84f, 0.45f);

	public static readonly Color Night = new Color(0.03f, 0.03f, 0.05f);

	private static Font? title;

	private static Font? plain;

	private static float nextLook;

	private static GUIStyle? style;

	private static Texture2D? right;

	private static Texture2D? down;

	private static Material? ink;

	private static float show = 1f;

	private static float aside;

	private static Texture2D? round;

	public const float Lean = 0.2f;

	private static readonly Dictionary<string, Texture2D?> pictures = new Dictionary<string, Texture2D>();

	private static readonly HashSet<string> LooksRight = new HashSet<string>
	{
		"GG_Hollow_Knight", "GG_Broken_Vessel", "GG_Lost_Kin", "GG_Dung_Defender", "GG_Mega_Moss_Charger", "SS_BellBeast", "SS_MossMother", "SS_MossMothers", "SS_GurrtheOutcast", "SS_Shakra",
		"SS_Moorwing"
	};

	private static readonly HashSet<Texture> turned = new HashSet<Texture>();

	private static readonly Dictionary<string, string> Journal = (from e in "MossMother=Mossbone Mother|BellBeast=Bone Beast|Lace=Lace|FourthChorus=Song Golem|SavageBeastfly=Bone Flyer Giant|SkullTyrant=Skull King|Moorwing=Vampire Gnat|SisterSplinter=Splinter Queen|Widow=Spinner Boss|GreatConchflies=Coral Conch Driller Giant|RagingConchfly=Coral Conch Driller Giant|LastJudge=Last Judge|Phantom=Phantom|CogworkDancers=Clockwork Dancer|Trobbio=Trobbio|GarmondandZaza=Garmond_Zaza|ForebrothersSignisandGron=Dock Guard Thrower|GroaltheGreat=Swamp Shaman|DisgracedChefLugoli=Roachkeeper Chef|Broodmother=Slab Fly Broodmother|FirstSinner=First Weaver|SecondSentinel=Song Knight|TheUnravelled=Conductor Boss|LaceintheCradle=Lace|GrandMotherSilk=Silk Boss|BellEater=Giant Centipede|Shakra=Shakra|RagingBeastfly=Bone Flyer Giant|MossMothers=Mossbone Mother|CrustKingKhann=Coral King|SkarrsingerKarmelita=Hunter Queen|Nyleth=Flower Queen|CloverDancers=Clover Dancer|Palestag=Cloverstag White|Crawfather=Crawfather|Pinstress=Pinstress Boss|WatcherattheEdge=Coral Warrior Grey|FatheroftheFlame=Wisp Pyre Effigy|ShrineGuardianSeth=Seth|GurrtheOutcast=Bone Hunter Trapper|PlasmifiedZango=Blue Assistant|Voltvyrm=Zap Core Enemy|TormentedTrobbio=Tormented Trobbio|LostGarmond=Garmond|LostLace=Lost Lace|SummonedSaviour=Abyss Mass|Plasmidia=Blueblood Angel|Dreadclaw=Pirate Boss Kelp|AbershamtheInsatiable=Gull Boss|CaptainBlueblood=Pirate Boss|CaptainBluebloodsRaid=Pirate Boss|Craggler=Roof Crab|HugeFlea=Giant Flea|Plasmalax=Blueblood Whale".Split('|')
		select e.Split('=')).ToDictionary((string[] e) => "SS_" + e[0], (string[] e) => e[1]);

	public const float Drawn = 64f;

	public const float Zoom = 1.42f;

	private static readonly Dictionary<object, Fine> fine = new Dictionary<object, Fine>();

	private static readonly Queue<object> wanted = new Queue<object>();

	private static readonly HashSet<object> asked = new HashSet<object>();

	private const int Kept = 56;

	private static int stage;

	private static object? working;

	private static Rect workingAt;

	private static int wide;

	private static int high;

	private static Color32[] result = Array.Empty<Color32>();

	private static float[] between = Array.Empty<float>();

	private static readonly Dictionary<int, Texture2D> hoops = new Dictionary<int, Texture2D>();

	private static Texture2D? grain;

	private static bool Enlivening
	{
		get
		{
			if (made == null)
			{
				return lives.Values.Any((Life l) => Volatile.Read(ref l.Stage) < 3);
			}
			return true;
		}
	}

	public static float U => (float)Screen.height / 1080f;

	public static float W => (float)Screen.width / U;

	private static Texture2D Round
	{
		get
		{
			if ((bool)round)
			{
				return round;
			}
			round = new Texture2D(64, 64, TextureFormat.RGBA32, mipChain: true)
			{
				wrapMode = TextureWrapMode.Clamp,
				hideFlags = HideFlags.DontSave
			};
			for (int i = 0; i < 64; i++)
			{
				for (int j = 0; j < 64; j++)
				{
					round.SetPixel(i, j, new Color(1f, 1f, 1f, Mathf.Clamp01(32f - Vector2.Distance(new Vector2((float)i + 0.5f, (float)j + 0.5f), new Vector2(32f, 32f)))));
				}
			}
			round.Apply();
			return round;
		}
	}

	private static Material Ink
	{
		get
		{
			if (!ink)
			{
				ink = new Material(Shader.Find("Sprites/Default"))
				{
					hideFlags = HideFlags.DontSave
				};
			}
			return ink;
		}
	}

	private static bool Drawing
	{
		get
		{
			Event current = Event.current;
			if (current != null)
			{
				return current.type == EventType.Repaint;
			}
			return true;
		}
	}

	private static string Folder => Path.Combine(Paths.BepInExRootPath, "vsmode", "portraits");

	public static bool Fetched { get; private set; }

	private static MenuAudioController? Voice
	{
		get
		{
			if (!UIManager.instance)
			{
				return null;
			}
			return UIManager.instance.uiAudioPlayer;
		}
	}

	public static bool Polishing
	{
		get
		{
			if (stage == 0 && wanted.Count <= 0)
			{
				return Enlivening;
			}
			return true;
		}
	}

	private static string Kept_(string key)
	{
		return Path.Combine(Folder, "rest_" + key + ".bin");
	}

	private static Rest? Begin(string key, tk2dSpriteAnimationClip clip)
	{
		int count = ((clip.wrapMode == tk2dSpriteAnimationClip.WrapMode.LoopSection) ? Mathf.Clamp(clip.loopStart, 0, clip.frames.Length - 1) : 0);
		tk2dSpriteDefinition[] array = clip.frames.Skip(count).Select(Definition).ToArray();
		if (array.Length < 2 || array.Any((tk2dSpriteDefinition d) => d == null))
		{
			return null;
		}
		tk2dSpriteDefinition tk2dSpriteDefinition2 = array[0];
		Material material = (tk2dSpriteDefinition2.materialInst ? tk2dSpriteDefinition2.materialInst : tk2dSpriteDefinition2.material);
		if (!material || !material.mainTexture)
		{
			return null;
		}
		Vector3[] source = array.SelectMany((tk2dSpriteDefinition d) => d.positions).ToArray();
		float num = Dense(tk2dSpriteDefinition2, material.mainTexture);
		Rest rest = new Rest();
		rest.Key = key;
		rest.From = array;
		rest.Many = array.Length;
		Rest rest2 = rest;
		tk2dSpriteAnimationClip.WrapMode wrapMode = clip.wrapMode;
		bool returns = (uint)(wrapMode - 2) <= 1u;
		rest2.Returns = returns;
		Rest rest3 = rest;
		int num2 = (rest3.Returns ? (2 * (array.Length - 1)) : array.Length);
		rest3.Pace = Mathf.Min(clip.fps, (float)num2 / 1.25f);
		float num3 = tk2dSpriteDefinition2.positions.Min((Vector3 p) => p.x);
		float num4 = tk2dSpriteDefinition2.positions.Min((Vector3 p) => p.y);
		float num5 = num3 - (Mathf.Ceil((num3 - source.Min((Vector3 p) => p.x)) * num) + 12f) / num;
		float num6 = num4 - (Mathf.Ceil((num4 - source.Min((Vector3 p) => p.y)) * num) + 12f) / num;
		rest3.Middle = (num3 + tk2dSpriteDefinition2.positions.Max((Vector3 p) => p.x)) / 2f;
		rest3.Low = num4;
		rest3.Wide = Mathf.CeilToInt((source.Max((Vector3 p) => p.x) - num5) * num) + 12;
		rest3.High = Mathf.CeilToInt((source.Max((Vector3 p) => p.y) - num6) * num) + 12;
		if (rest3.Wide > 1100 || rest3.High > 1100)
		{
			return null;
		}
		rest3.At = new Rect(num5, num6, (float)rest3.Wide / num, (float)rest3.High / num);
		rest3.Across = Mathf.Max(6, Mathf.RoundToInt(rest3.At.width / 0.24f));
		rest3.Up = Mathf.Max(6, Mathf.RoundToInt(rest3.At.height / 0.24f));
		return rest3;
	}

	private static void Keep(Rest r)
	{
		Directory.CreateDirectory(Folder);
		string text = Kept_(r.Key);
		string text2 = text + ".new";
		using (BinaryWriter binaryWriter = new BinaryWriter(File.Create(text2)))
		{
			binaryWriter.Write(1);
			binaryWriter.Write(r.Many);
			binaryWriter.Write(r.Wide);
			binaryWriter.Write(r.High);
			binaryWriter.Write(r.Across);
			binaryWriter.Write(r.Up);
			binaryWriter.Write(r.Returns);
			binaryWriter.Write(r.Pace);
			binaryWriter.Write(r.Middle);
			binaryWriter.Write(r.Low);
			binaryWriter.Write(r.At.x);
			binaryWriter.Write(r.At.y);
			binaryWriter.Write(r.At.width);
			binaryWriter.Write(r.At.height);
			bool[] full = r.Full;
			foreach (bool value in full)
			{
				binaryWriter.Write(value);
			}
			binaryWriter.Write(r.Ways.Length);
			Vector2[][] ways = r.Ways;
			foreach (Vector2[] array in ways)
			{
				for (int j = 0; j < array.Length; j++)
				{
					Vector2 vector = array[j];
					binaryWriter.Write(vector.x);
					binaryWriter.Write(vector.y);
				}
			}
			foreach (Color32[] item in r.Raw)
			{
				using MemoryStream memoryStream = new MemoryStream();
				using (DeflateStream deflateStream = new DeflateStream(memoryStream, System.IO.Compression.CompressionLevel.Fastest, leaveOpen: true))
				{
					byte[] array2 = new byte[item.Length * 4];
					for (int k = 0; k < item.Length; k++)
					{
						array2[k * 4] = item[k].r;
						array2[k * 4 + 1] = item[k].g;
						array2[k * 4 + 2] = item[k].b;
						array2[k * 4 + 3] = item[k].a;
					}
					deflateStream.Write(array2, 0, array2.Length);
				}
				binaryWriter.Write((int)memoryStream.Length);
				binaryWriter.Write(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);
			}
		}
		if (File.Exists(text))
		{
			File.Delete(text);
		}
		File.Move(text2, text);
	}

	private static (Rest R, Color32[][] All) Recall(string key, bool whole)
	{
		using BinaryReader binaryReader = new BinaryReader(File.OpenRead(Kept_(key)));
		if (binaryReader.ReadInt32() != 1)
		{
			throw new InvalidDataException("made by another version");
		}
		Rest rest = new Rest
		{
			Key = key,
			Many = binaryReader.ReadInt32(),
			Wide = binaryReader.ReadInt32(),
			High = binaryReader.ReadInt32(),
			Across = binaryReader.ReadInt32(),
			Up = binaryReader.ReadInt32(),
			Returns = binaryReader.ReadBoolean(),
			Pace = binaryReader.ReadSingle(),
			Middle = binaryReader.ReadSingle(),
			Low = binaryReader.ReadSingle(),
			At = new Rect(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle())
		};
		int many = rest.Many;
		bool flag = ((many < 2 || many > 200) ? true : false);
		bool flag2 = flag;
		if (!flag2)
		{
			int num = rest.Wide;
			bool flag3 = ((num < 4 || num > 1100) ? true : false);
			flag2 = flag3;
		}
		bool flag4 = flag2;
		if (!flag4)
		{
			int num = rest.High;
			bool flag3 = ((num < 4 || num > 1100) ? true : false);
			flag4 = flag3;
		}
		bool flag5 = flag4;
		if (!flag5)
		{
			int num = rest.Across;
			bool flag3 = ((num < 1 || num > 400) ? true : false);
			flag5 = flag3;
		}
		bool flag6 = flag5;
		if (!flag6)
		{
			int num = rest.Up;
			bool flag3 = ((num < 1 || num > 400) ? true : false);
			flag6 = flag3;
		}
		if (flag6)
		{
			throw new InvalidDataException("not readable");
		}
		rest.Full = new bool[rest.Across * rest.Up];
		for (int i = 0; i < rest.Full.Length; i++)
		{
			rest.Full[i] = binaryReader.ReadBoolean();
		}
		rest.Ways = new Vector2[binaryReader.ReadInt32()][];
		for (int j = 0; j < rest.Ways.Length; j++)
		{
			rest.Ways[j] = new Vector2[(rest.Across + 1) * (rest.Up + 1)];
			for (int k = 0; k < rest.Ways[j].Length; k++)
			{
				rest.Ways[j][k] = new Vector2(binaryReader.ReadSingle(), binaryReader.ReadSingle());
			}
		}
		Color32[][] array = new Color32[(!whole) ? 1 : rest.Many][];
		for (int l = 0; l < array.Length; l++)
		{
			byte[] buffer = binaryReader.ReadBytes(binaryReader.ReadInt32());
			byte[] array2 = new byte[rest.Wide * rest.High * 4];
			using (DeflateStream deflateStream = new DeflateStream(new MemoryStream(buffer), CompressionMode.Decompress))
			{
				int num2;
				for (int m = 0; m < array2.Length; m += num2)
				{
					if ((num2 = deflateStream.Read(array2, m, array2.Length - m)) <= 0)
					{
						break;
					}
				}
			}
			Color32[] array3 = (array[l] = new Color32[rest.Wide * rest.High]);
			for (int n = 0; n < array3.Length; n++)
			{
				array3[n] = new Color32(array2[n * 4], array2[n * 4 + 1], array2[n * 4 + 2], array2[n * 4 + 3]);
			}
		}
		return (R: rest, All: array);
	}

	public static IEnumerator Recollect()
	{
		Fighter[] all = Fighters.All;
		foreach (Fighter fighter in all)
		{
			if (!rests.ContainsKey(fighter.Key) && File.Exists(Kept_(fighter.Key)))
			{
				Remember(fighter.Key);
				yield return null;
			}
		}
	}

	private static void Remember(string key)
	{
		try
		{
			(Rest R, Color32[][] All) tuple = Recall(key, whole: false);
			Rest item = tuple.R;
			Color32[][] item2 = tuple.All;
			item.First = new Texture2D(item.Wide, item.High, TextureFormat.RGBA32, mipChain: false)
			{
				wrapMode = TextureWrapMode.Clamp,
				hideFlags = HideFlags.DontSave
			};
			item.First.SetPixels32(item2[0]);
			item.First.Apply(updateMipmaps: false, makeNoLongerReadable: true);
			rests[key] = item;
		}
		catch (Exception ex)
		{
			Game.Log.LogWarning("the drawings of " + key + " are made again: " + ex.Message);
			try
			{
				File.Delete(Kept_(key));
			}
			catch
			{
			}
		}
	}

	private static void Live()
	{
		try
		{
			Make();
		}
		catch (Exception ex)
		{
			Game.Log.LogWarning("no drawings kept: " + ex.Message);
			made = null;
			making = 0;
		}
		Show();
	}

	private static void Make()
	{
		switch (Volatile.Read(ref making))
		{
		case 1:
			return;
		case 2:
		{
			Rest rest = made;
			made = null;
			making = 0;
			if (File.Exists(Kept_(rest.Key)))
			{
				Remember(rest.Key);
			}
			return;
		}
		}
		if (made != null)
		{
			tk2dSpriteDefinition tk2dSpriteDefinition2 = made.From[made.Raw.Count];
			if (!(tk2dSpriteDefinition2.materialInst ? tk2dSpriteDefinition2.materialInst : tk2dSpriteDefinition2.material))
			{
				tried.Remove(made.Key);
				made = null;
				return;
			}
			made.Raw.Add(Lift(tk2dSpriteDefinition2, made.At, made.Wide, made.High));
			if (made.Raw.Count < made.Many)
			{
				return;
			}
			making = 1;
			Rest r = made;
			ThreadPool.QueueUserWorkItem((object _) =>
			{
				try
				{
					Stopwatch stopwatch = Stopwatch.StartNew();
					Color32[][] all2 = r.Raw.ToArray();
					r.Full = Filled(all2, r);
					r.Ways = Between.Ways(all2, r.Wide, r.High, r.Across, r.Up, !r.Returns, 2);
					long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
					Keep(r);
					Game.Log.LogInfo($"{r.Many} drawings of {r.Key} kept, {r.Wide} x {r.High}, {elapsedMilliseconds} + {stopwatch.ElapsedMilliseconds - elapsedMilliseconds} ms");
				}
				catch (Exception ex)
				{
					Game.Log.LogWarning(r.Key + " stays a single picture: " + ex.Message);
				}
				Volatile.Write(ref making, 2);
			});
			return;
		}
		if (Native.Current != Native.Bench || Time.unscaledTime < looked + 0.5f)
		{
			return;
		}
		looked = Time.unscaledTime;
		Fighter[] all = Fighters.All;
		foreach (Fighter fighter in all)
		{
			if (rests.ContainsKey(fighter.Key) || tried.Contains(fighter.Key))
			{
				continue;
			}
			tk2dSpriteAnimationClip tk2dSpriteAnimationClip2 = fighter.Clip(fighter.Wear?.Rest ?? "Idle");
			if (tk2dSpriteAnimationClip2 == null)
			{
				continue;
			}
			tk2dSpriteAnimationFrame[] frames = tk2dSpriteAnimationClip2.frames;
			if (frames == null || frames.Length <= 1)
			{
				continue;
			}
			tried.Add(fighter.Key);
			if (File.Exists(Kept_(fighter.Key)))
			{
				Remember(fighter.Key);
				if (rests.ContainsKey(fighter.Key))
				{
					break;
				}
			}
			made = Begin(fighter.Key, tk2dSpriteAnimationClip2);
			break;
		}
	}

	private static void Show()
	{
		if (lives.Count == 0)
		{
			return;
		}
		if (lives.Values.All((Life life) => Volatile.Read(ref life.Stage) != 1 && Time.unscaledTime - life.Used > 4f))
		{
			Bury();
			return;
		}
		if (lives.Count > 3)
		{
			KeyValuePair<string, Life> keyValuePair = lives.OrderBy((KeyValuePair<string, Life> p) => p.Value.Used).FirstOrDefault((KeyValuePair<string, Life> p) => Volatile.Read(ref p.Value.Stage) != 1);
			Life value = keyValuePair.Value;
			if (value != null)
			{
				foreach (Texture2D sheet in value.Sheets)
				{
					if ((bool)sheet)
					{
						UnityEngine.Object.Destroy(sheet);
					}
				}
				lives.Remove(keyValuePair.Key);
				return;
			}
		}
		foreach (Life l in lives.Values.OrderByDescending((Life life) => life.Used))
		{
			switch (Volatile.Read(ref l.Stage))
			{
			case 1:
				return;
			case 2:
			{
				Texture2D texture2D = new Texture2D(l.Of.Wide * 2, l.Of.High * 2, TextureFormat.RGBA32, mipChain: false)
				{
					wrapMode = TextureWrapMode.Clamp,
					hideFlags = HideFlags.DontSave
				};
				texture2D.SetPixelData(l.Large[l.Sheets.Count], 0);
				texture2D.Apply(updateMipmaps: false, makeNoLongerReadable: true);
				l.Large[l.Sheets.Count] = null;
				l.Sheets.Add(texture2D);
				if (l.Sheets.Count == l.Of.Many)
				{
					l.Stage = 3;
				}
				return;
			}
			case 0:
			{
				l.Stage = 1;
				string key = l.Of.Key;
				ThreadPool.QueueUserWorkItem((object _) =>
				{
					try
					{
						(Rest, Color32[][]) tuple = Recall(key, whole: true);
						Rest r = tuple.Item1;
						Color32[][] raw = tuple.Item2;
						Color32[][] large = new Color32[raw.Length][];
						Parallel.For(0, raw.Length, new ParallelOptions
						{
							MaxDegreeOfParallelism = Math.Max(1, Math.Min(4, Environment.ProcessorCount / 2))
						}, () => new float[r.Wide * 2 * r.High * 4], (int i, ParallelLoopState parallelLoopState, float[] mid) =>
						{
							Double(raw[i], r.Wide, r.High, mid, large[i] = new Color32[r.Wide * r.High * 4]);
							return mid;
						}, (float[] array) =>
						{
						});
						l.Large = large;
						Volatile.Write(ref l.Stage, 2);
					}
					catch (Exception ex)
					{
						Game.Log.LogWarning(key + " stands still: " + ex.Message);
						Volatile.Write(ref l.Stage, 4);
					}
				});
				return;
			}
			}
		}
	}

	private static bool[] Filled(Color32[][] all, Rest l)
	{
		bool[] array = new bool[l.Across * l.Up];
		foreach (Color32[] array2 in all)
		{
			for (int j = 0; j < l.High; j += 2)
			{
				for (int k = 0; k < l.Wide; k += 2)
				{
					if (array2[j * l.Wide + k].a > 0)
					{
						array[Math.Min(l.Up - 1, j * l.Up / l.High) * l.Across + Math.Min(l.Across - 1, k * l.Across / l.Wide)] = true;
					}
				}
			}
		}
		bool[] array3 = new bool[array.Length];
		for (int m = 0; m < l.Up; m++)
		{
			for (int n = 0; n < l.Across; n++)
			{
				if (!array[m * l.Across + n])
				{
					continue;
				}
				for (int num = -1; num <= 1; num++)
				{
					for (int num2 = -1; num2 <= 1; num2++)
					{
						if (n + num2 >= 0 && m + num >= 0 && n + num2 < l.Across && m + num < l.Up)
						{
							array3[(m + num) * l.Across + n + num2] = true;
						}
					}
				}
			}
		}
		return array3;
	}

	private static Color32[] Lift(tk2dSpriteDefinition d, Rect at, int w, int h)
	{
		Material material = (d.materialInst ? d.materialInst : d.material);
		RenderTexture temporary = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32);
		RenderTexture active = RenderTexture.active;
		Texture2D texture2D = null;
		try
		{
			RenderTexture.active = temporary;
			GL.Clear(clearDepth: true, clearColor: true, Color.clear);
			GL.PushMatrix();
			GL.LoadPixelMatrix(0f, w, h, 0f);
			Ink.mainTexture = material.mainTexture;
			Ink.SetPass(0);
			GL.Begin(4);
			GL.Color(Color.white);
			int[] indices = d.indices;
			foreach (int num in indices)
			{
				GL.TexCoord(d.uvs[num]);
				GL.Vertex3((d.positions[num].x - at.x) / at.width * (float)w, (float)h - (d.positions[num].y - at.y) / at.height * (float)h, 0f);
			}
			GL.End();
			GL.PopMatrix();
			texture2D = new Texture2D(w, h, TextureFormat.RGBA32, mipChain: false)
			{
				hideFlags = HideFlags.DontSave
			};
			texture2D.ReadPixels(new Rect(0f, 0f, w, h), 0, 0);
			Color32[] pixels = texture2D.GetPixels32();
			for (int j = 0; j < pixels.Length; j++)
			{
				int a = pixels[j].a;
				if (a > 0 && a < 255)
				{
					pixels[j] = new Color32((byte)Mathf.Min(255, pixels[j].r * 255 / a), (byte)Mathf.Min(255, pixels[j].g * 255 / a), (byte)Mathf.Min(255, pixels[j].b * 255 / a), (byte)a);
				}
			}
			return pixels;
		}
		finally
		{
			RenderTexture.active = active;
			RenderTexture.ReleaseTemporary(temporary);
			if ((bool)texture2D)
			{
				UnityEngine.Object.Destroy(texture2D);
			}
		}
	}

	public static bool Knows(string key)
	{
		return rests.ContainsKey(key);
	}

	public static float Height(string key)
	{
		if (!rests.TryGetValue(key, out Rest value))
		{
			return 0f;
		}
		return value.At.yMax - value.Low - 12f * value.At.height / (float)value.High;
	}

	public static void Enliven(string key)
	{
		if (rests.TryGetValue(key, out Rest value))
		{
			Awake(value);
		}
	}

	private static Life Awake(Rest r)
	{
		if (!lives.TryGetValue(r.Key, out Life value))
		{
			Dictionary<string, Life> dictionary = lives;
			string key = r.Key;
			Life life = new Life
			{
				Of = r
			};
			Life life2 = life;
			dictionary[key] = life;
			value = life2;
		}
		value.Used = Time.unscaledTime;
		return value;
	}

	public static void Living(string key, float x, float ground, Color tint, bool faceRight, float unit)
	{
		if (!Drawing || !rests.TryGetValue(key, out Rest r))
		{
			return;
		}
		Life life = Awake(r);
		bool flag = Volatile.Read(ref life.Stage) == 3;
		float unscaledTime = Time.unscaledTime;
		if (!flag || unscaledTime - life.Seen > 0.5f)
		{
			life.Began = unscaledTime;
		}
		life.Seen = unscaledTime;
		float s = unit * U;
		float cx = (x + aside) * U;
		float y0 = ground * U;
		int turn = ((!faceRight) ? 1 : (-1));
		if (!flag)
		{
			if ((bool)r.First)
			{
				Net(r.First, 0f, 1f, r.Ways[0]);
			}
			return;
		}
		int many = r.Many;
		int num = (r.Returns ? (2 * (many - 1)) : many);
		float num2 = (unscaledTime - life.Began) * r.Pace % (float)num;
		int num3 = Mathf.Min(num - 1, (int)num2);
		float num4 = num2 - (float)num3;
		if (r.Returns && num3 >= many - 1)
		{
			num3 = num - 1 - num3;
			num4 = 1f - num4;
		}
		float num5 = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.35f, 0.6f, num4));
		float num6 = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.5f, 0.75f, num4));
		if (num6 > 0f)
		{
			Net(life.Sheets[num3], 0f - num4, num6, r.Ways[num3]);
		}
		if (num5 > 0f)
		{
			Net(life.Sheets[(num3 + 1) % many], 1f - num4, num5, r.Ways[num3]);
		}
		void Net(Texture2D sheet, float part, float seen, Vector2[] way)
		{
			object obj;
			if (!(part <= 0f))
			{
				Rest rest = r;
				obj = rest.Front ?? (rest.Front = Weave(r));
			}
			else
			{
				Rest rest = r;
				obj = rest.Back ?? (rest.Back = Weave(r));
			}
			Mesh mesh = (Mesh)obj;
			int num7 = r.Across + 1;
			for (int i = 0; i < way.Length; i++)
			{
				r.Spots[i] = new Vector2((float)(i % num7) / (float)r.Across + way[i].x * part / (float)r.Wide, (float)(i / num7) / (float)r.Up + way[i].y * part / (float)r.High);
			}
			mesh.SetUVs(0, r.Spots);
			Ink.mainTexture = sheet;
			Ink.color = Seen(new Color(tint.r, tint.g, tint.b, tint.a * seen));
			Ink.SetPass(0);
			Graphics.DrawMeshNow(mesh, Matrix4x4.TRS(new Vector3(cx - r.Middle * s * (float)turn, y0 + r.Low * s, 0f), Quaternion.identity, new Vector3(s * (float)turn, 0f - s, 1f)));
			Ink.color = Color.white;
		}
	}

	private static Mesh Weave(Rest r)
	{
		int num = r.Across + 1;
		int num2 = num * (r.Up + 1);
		Vector3[] array = new Vector3[num2];
		Color32[] array2 = new Color32[num2];
		for (int i = 0; i < num2; i++)
		{
			array[i] = new Vector3(r.At.x + (float)(i % num) / (float)r.Across * r.At.width, r.At.y + (float)(i / num) / (float)r.Up * r.At.height, 0f);
			array2[i] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		}
		List<int> list = new List<int>();
		for (int j = 0; j < r.Up; j++)
		{
			for (int k = 0; k < r.Across; k++)
			{
				if (r.Full[j * r.Across + k])
				{
					int num3 = j * num + k;
					list.AddRange(new int[6]
					{
						num3,
						num3 + 1,
						num3 + num + 1,
						num3,
						num3 + num + 1,
						num3 + num
					});
				}
			}
		}
		r.Spots = new Vector2[num2];
		Mesh mesh = new Mesh();
		mesh.hideFlags = HideFlags.DontSave;
		mesh.MarkDynamic();
		mesh.vertices = array;
		mesh.colors32 = array2;
		mesh.SetUVs(0, r.Spots);
		mesh.SetTriangles(list, 0);
		return mesh;
	}

	private static void Bury()
	{
		foreach (Life value in lives.Values)
		{
			foreach (Texture2D sheet in value.Sheets)
			{
				if ((bool)sheet)
				{
					UnityEngine.Object.Destroy(sheet);
				}
			}
		}
		lives.Clear();
	}

	private static void Forsake()
	{
		Bury();
		foreach (Rest value in rests.Values)
		{
			if ((bool)value.First)
			{
				UnityEngine.Object.Destroy(value.First);
			}
			if ((bool)value.Back)
			{
				UnityEngine.Object.Destroy(value.Back);
			}
			if ((bool)value.Front)
			{
				UnityEngine.Object.Destroy(value.Front);
			}
		}
		rests.Clear();
		tried.Clear();
	}

	private static void Gather()
	{
		if (Time.unscaledTime < kitLook + kitWait)
		{
			return;
		}
		kitLook = Time.unscaledTime;
		kitWait = Mathf.Min(60f, kitWait * 2f);
		families.Clear();
		Sprite[] array = Resources.FindObjectsOfTypeAll<Sprite>();
		foreach (Sprite sprite in array)
		{
			if ((bool)sprite.texture && Wanted.IsMatch(sprite.name) && (!kit.TryGetValue(sprite.name, out Sprite value) || !value || value.rect.width * value.rect.height < sprite.rect.width * sprite.rect.height))
			{
				kit[sprite.name] = sprite;
			}
		}
	}

	private static Sprite? Piece(string name)
	{
		if (kit.TryGetValue(name, out Sprite value) && (bool)value)
		{
			return value;
		}
		Gather();
		if (!kit.TryGetValue(name, out value) || !value)
		{
			return null;
		}
		return value;
	}

	private static Sprite[] Family(string name)
	{
		if (families.TryGetValue(name, out Sprite[] value) && value.Length != 0 && (bool)value[0])
		{
			return value;
		}
		if (!kit.Keys.Any((string k) => k.StartsWith(name) && (bool)kit[k]))
		{
			Gather();
		}
		return families[name] = (from k in kit
			where (bool)k.Value && k.Key.StartsWith(name) && k.Key.Substring(name.Length).All(char.IsDigit)
			orderby k.Key
			select k.Value).ToArray();
	}

	public static void Piece(string name, float x, float y, float scale, Color c, bool mirror = false, bool upside = false, float turn = 0f, float wide = 0f)
	{
		if (Drawing)
		{
			Sprite sprite = Piece(name);
			if ((object)sprite != null)
			{
				Mesh(sprite, x, y, (wide > 0f) ? (wide / sprite.rect.width) : scale, scale, c, mirror, upside, turn);
			}
		}
	}

	public static void Grow(string name, float since, float x, float y, float scale, Color c, bool mirror = false, bool upside = false, float speed = 24f, float wide = 0f)
	{
		if (Drawing && !(since < 0f))
		{
			Sprite[] array = Family(name);
			if (array != null && array.Length > 0)
			{
				Sprite sprite = array[Mathf.Clamp((int)(since * speed), 0, array.Length - 1)];
				Mesh(sprite, x, y, (wide > 0f) ? (wide / sprite.rect.width) : scale, scale, c, mirror, upside, 0f);
			}
		}
	}

	public static void PieceIn(string name, Rect r, Color c)
	{
		if (Drawing)
		{
			Sprite sprite = Piece(name);
			if ((object)sprite != null)
			{
				Mesh(sprite, r.center.x, r.center.y, r.width / sprite.rect.width, r.height / sprite.rect.height, c, mirror: false, upside: false, 0f);
			}
		}
	}

	public static void Within(Sprite s, Rect r, Color c)
	{
		if (Drawing && (bool)s && (bool)s.texture)
		{
			float num = Mathf.Min(r.width / s.rect.width, r.height / s.rect.height);
			Mesh(s, r.center.x, r.center.y, num, num, c, mirror: false, upside: false, 0f);
		}
	}

	private static void Mesh(Sprite s, float x, float y, float sx, float sy, Color c, bool mirror, bool upside, float turn)
	{
		Vector2[] vertices = s.vertices;
		Vector2[] uv = s.uv;
		float num = Mathf.Cos(turn * (MathF.PI / 180f));
		float num2 = Mathf.Sin(turn * (MathF.PI / 180f));
		float pixelsPerUnit = s.pixelsPerUnit;
		Vector2 vector = s.pivot - s.rect.size / 2f;
		if (mirror)
		{
			sx = 0f - sx;
		}
		if (upside)
		{
			sy = 0f - sy;
		}
		Ink.mainTexture = s.texture;
		Ink.SetPass(0);
		GL.Begin(4);
		GL.Color(Seen(c));
		ushort[] triangles = s.triangles;
		foreach (int num3 in triangles)
		{
			float num4 = (vertices[num3].x * pixelsPerUnit + vector.x) * sx;
			float num5 = (0f - (vertices[num3].y * pixelsPerUnit + vector.y)) * sy;
			GL.TexCoord(uv[num3]);
			GL.Vertex3((x + aside + num4 * num - num5 * num2) * U, (y + num4 * num2 + num5 * num) * U, 0f);
		}
		GL.End();
	}

	private static void Edges()
	{
		if (Time.unscaledTime < borderLook + borderWait)
		{
			return;
		}
		borderLook = Time.unscaledTime;
		borderWait = Mathf.Min(60f, borderWait * 2f);
		tk2dSpriteCollectionData sheet = Resources.FindObjectsOfTypeAll<tk2dSpriteCollectionData>().FirstOrDefault((tk2dSpriteCollectionData c) => c.spriteDefinitions != null && c.spriteDefinitions.Any((tk2dSpriteDefinition d) => d?.name == "Border_Fleur_bottom0005"));
		if (!sheet)
		{
			return;
		}
		(string, int)[] array = new (string, int)[3]
		{
			("top_corner", 7),
			("corner", 8),
			("bottom", 5)
		};
		for (int num = 0; num < array.Length; num++)
		{
			(string, int) tuple = array[num];
			string part = tuple.Item1;
			int item = tuple.Item2;
			tk2dSpriteDefinition[] array2 = (from d in (from i in Enumerable.Range(0, item + 1)
					select sheet.spriteDefinitions.FirstOrDefault((tk2dSpriteDefinition d) => d?.name == $"Border_Fleur_{part}{i:0000}")).Where((tk2dSpriteDefinition d) =>
				{
					if (d != null)
					{
						Vector3[] positions = d.positions;
						if (positions != null)
						{
							return positions.Length > 0;
						}
					}
					return false;
				})
				select (d)).ToArray();
			if (array2.Length != 0)
			{
				border[part] = array2;
			}
		}
	}

	public static void Border(string corner, float since, float x, float y, float scale, Color c)
	{
		if (!Drawing)
		{
			return;
		}
		if (border.Count == 0)
		{
			Edges();
		}
		if (since < 0f || !border.TryGetValue((corner == "TopLeft") ? "top_corner" : ((corner == "BottomRight") ? "corner" : "bottom"), out tk2dSpriteDefinition[] value))
		{
			return;
		}
		tk2dSpriteDefinition tk2dSpriteDefinition2 = value[Mathf.Clamp((int)(since * 20f), 0, value.Length - 1)];
		Vector3[] positions = value[^1].positions;
		Material material = (tk2dSpriteDefinition2.materialInst ? tk2dSpriteDefinition2.materialInst : tk2dSpriteDefinition2.material);
		if ((bool)material && (bool)material.mainTexture)
		{
			float num = ((!(corner == "TopRight")) ? 1 : (-1));
			float num2 = 69f * scale * num;
			float num3 = ((corner == "BottomRight") ? positions.Max((Vector3 q) => q.x) : positions.Min((Vector3 q) => q.x));
			float num4 = ((corner == "TopLeft") ? positions.Max((Vector3 q) => q.y) : positions.Min((Vector3 q) => q.y));
			Ink.mainTexture = material.mainTexture;
			Ink.SetPass(0);
			GL.Begin(4);
			GL.Color(Seen(c));
			int[] indices = tk2dSpriteDefinition2.indices;
			foreach (int num6 in indices)
			{
				GL.TexCoord(tk2dSpriteDefinition2.uvs[num6]);
				GL.Vertex3((x + aside + (tk2dSpriteDefinition2.positions[num6].x - num3) * num2) * U, (y - (tk2dSpriteDefinition2.positions[num6].y - num4) * num2) * U, 0f);
			}
			GL.End();
		}
	}

	private static View Face(string key)
	{
		if (views.TryGetValue(key, out var value) && (bool)value.Sheet)
		{
			return value;
		}
		if (Journal.TryGetValue(key, out string value2))
		{
			EnemyJournalRecord record = EnemyJournalManager.GetRecord(value2);
			if ((object)record != null && (bool)record)
			{
				Sprite iconSprite = record.IconSprite;
				if ((object)iconSprite != null && (bool)iconSprite)
				{
					Vector2[] uv = iconSprite.uv;
					if (uv != null && uv.Length > 2)
					{
						float num = uv.Min((Vector2 p) => p.x);
						float num2 = uv.Max((Vector2 p) => p.x);
						float num3 = uv.Min((Vector2 p) => p.y);
						float num4 = uv.Max((Vector2 p) => p.y);
						return views[key] = Small(iconSprite.texture, new Rect(num, num3, num2 - num, num4 - num3), whole: false);
					}
				}
			}
		}
		Texture2D texture2D = Portrait(key);
		if ((object)texture2D == null)
		{
			return default;
		}
		Measured();
		float num5 = texture2D.width;
		float num6 = texture2D.height;
		float num7 = Mathf.Max(num5, num6);
		float num8 = num5 / 2f;
		float num9 = Mathf.Min(num5, num6) * 0.42f;
		float num10 = Mathf.Min(num5, num6) * 0.84f;
		if ((faces.TryGetValue(key, out float[] value3) && Mathf.Abs(value3[3] - num5 / num6) < 0.06f) || (faces.TryGetValue(key + "*", out value3) && Mathf.Abs(value3[3] - num5 / num6) < 0.06f))
		{
			num8 = value3[0] * num7;
			num9 = value3[1] * num7;
			num10 = value3[2] * num7;
		}
		View view2 = Small(texture2D, new Rect((num8 - num10 / 2f) / num5, 1f - (num9 + num10 / 2f) / num6, num10 / num5, num10 / num6), whole: true);
		if ((bool)view2.Sheet && turned.Contains(texture2D))
		{
			turned.Add(view2.Sheet);
		}
		return views[key] = view2;
	}

	private static void Measured()
	{
		if (faces != null)
		{
			return;
		}
		faces = (from f in "Room_Colosseum_Bronze* 0.350 0.420 0.780 1.22|Ally_Cloth 0.487 0.209 0.400 1.40|Ally_Quirrel 0.161 0.426 0.365 0.60|Room_Colosseum_Bronze 0.245 0.470 0.570 0.51|Room_Final_Boss_Core 0.458 0.120 0.470 1.34|Dream_Final_Boss 0.470 0.270 0.391 0.94|Fighter_BrokenVessel 0.413 0.357 0.548 1.44|Fighter_Mato 0.335 0.225 0.480 1.27|Fighter_Hornet 0.435 0.313 0.513 0.85|Fighter_Knight 0.209 0.383 0.487 0.47|GG_Broken_Vessel 0.652 0.383 0.470 1.56|GG_Lost_Kin 0.652 0.383 0.470 1.56|GG_Brooding_Mawlek 0.522 0.304 0.574 1.13|GG_Collector 0.196 0.370 0.426 1.11|GG_Crystal_Guardian 0.574 0.452 0.461 0.92|GG_Crystal_Guardian_2 0.574 0.452 0.461 0.92|GG_Dung_Defender 0.835 0.174 0.339 1.60|GG_Failed_Champion 0.661 0.209 0.426 1.59|GG_False_Knight 0.661 0.209 0.426 1.59|GG_Flukemarm 0.248 0.357 0.374 0.59|GG_Ghost_Galien 0.348 0.422 0.417 0.61|GG_Ghost_Gorb 0.270 0.426 0.461 0.59|GG_Ghost_Hu 0.283 0.426 0.383 0.66|GG_Ghost_Markoth 0.487 0.435 0.452 0.96|GG_Ghost_Marmu 0.196 0.374 0.391 0.64|GG_Ghost_No_Eyes 0.400 0.426 0.435 0.83|GG_Ghost_Xero 0.457 0.339 0.383 0.90|GG_God_Tamer 0.530 0.183 0.339 1.08|GG_Grey_Prince_Zote 0.313 0.139 0.330 1.59|GG_Grimm 0.226 0.130 0.339 0.61|GG_Grimm_Nightmare 0.361 0.270 0.417 0.65|GG_Gruz_Mother 0.283 0.252 0.470 2.26|GG_Hive_Knight 0.278 0.487 0.435 0.91|GG_Hollow_Knight 0.565 0.270 0.513 0.74|GG_Hornet_1 0.435 0.183 0.400 1.90|GG_Hornet_2 0.443 0.183 0.400 1.90|GG_Mage_Knight 0.196 0.774 0.409 0.59|GG_Mantis_Lords 0.400 0.522 0.313 0.80|GG_Mantis_Lords_V 0.600 0.209 0.313 0.80|GG_Mega_Moss_Charger 0.804 0.443 0.400 1.65|GG_Mighty_Zote 0.250 0.460 0.580 0.63|GG_Nailmasters 0.326 0.226 0.322 1.31|GG_Nosk 0.096 0.713 0.304 1.17|GG_Nosk_Hornet 0.348 0.365 0.435 1.17|GG_Oblobbles 0.326 0.687 0.391 0.96|GG_Painter 0.345 0.265 0.580 0.74|GG_Radiance 0.470 0.270 0.391 0.94|GG_Sly 0.270 0.191 0.365 1.78|GG_Soul_Master 0.478 0.200 0.452 1.15|GG_Soul_Tyrant 0.478 0.200 0.452 1.15|GG_Traitor_Lord 0.413 0.174 0.365 0.72|GG_Uumuu 0.413 0.413 0.487 0.80|GG_Vengefly 0.243 0.687 0.400 1.02|GG_Vengefly_V 0.243 0.687 0.400 1.02|GG_Watcher_Knights 0.413 0.383 0.487 1.14|GG_White_Defender 0.422 0.330 0.339 0.76".Split('|')
			select f.Split(' ')).ToDictionary((string[] f) => f[0], (string[] f) => (from n in f.Skip(1)
			select float.Parse(n, CultureInfo.InvariantCulture)).ToArray());
	}

	private static float Shape(string key)
	{
		Measured();
		if (!faces.TryGetValue(key, out float[] value))
		{
			return 0f;
		}
		return value[3];
	}

	private static View Small(Texture sheet, Rect a, bool whole)
	{
		Texture2D texture2D = Lift(sheet, a, 512, small: true);
		if (!texture2D)
		{
			return default;
		}
		texture2D.Apply(updateMipmaps: true, makeNoLongerReadable: true);
		texture2D.filterMode = FilterMode.Trilinear;
		return new View(texture2D, whole ? Rect.MinMaxRect(Mathf.Max(-1f, (0.003f - a.x) / a.width * 2f - 1f), Mathf.Max(-1f, (0.003f - a.y) / a.height * 2f - 1f), Mathf.Min(1f, (0.997f - a.x) / a.width * 2f - 1f), Mathf.Min(1f, (0.997f - a.y) / a.height * 2f - 1f)) : Rect.MinMaxRect(-1f, -1f, 1f, 1f));
	}

	public static void Acquaint(string key)
	{
		try
		{
			Face(key);
		}
		catch (Exception ex)
		{
			Game.Log.LogWarning("no face of " + key + ": " + ex.Message);
		}
	}

	public static IEnumerator Prime()
	{
		Fonts();
		if (!keys)
		{
			keys = Resources.FindObjectsOfTypeAll<Font>().FirstOrDefault((Font f) => f.name == "ARIAL");
		}
		yield return null;
		kitWait = 2f;
		Gather();
		yield return null;
		if (border.Count == 0)
		{
			borderWait = 2f;
			Edges();
		}
		yield return null;
		AudioClip[] source = Resources.FindObjectsOfTypeAll<AudioClip>();
		string[] array = new string[3] { "ui_change_selection", "ui_change_pane", "ui_tool_equip" };
		foreach (string n in array)
		{
			AudioClip audioClip = source.FirstOrDefault((AudioClip c) => c.name == n);
			if ((object)audioClip != null)
			{
				clips[n] = audioClip;
			}
		}
		yield return null;
	}

	public static bool Disc(string key, float x, float y, float radius, Color tint, bool mirror = false)
	{
		float x2 = x;
		bool mirror2 = mirror;
		float radius2 = radius;
		float y2 = y;
		if (!Drawing)
		{
			return true;
		}
		View view = Face(key);
		if (!view.Sheet)
		{
			return false;
		}
		if (mirror2 && turned.Contains(view.Sheet))
		{
			mirror2 = false;
		}
		Material material = Ink;
		Texture2D? sheet;
		if (radius2 * 2f * U > (float)view.Sheet.width * 1.05f)
		{
			Fine fine = Larger(view.Sheet);
			if (fine != null)
			{
				sheet = fine.Sheet;
				goto IL_00aa;
			}
		}
		sheet = view.Sheet;
		goto IL_00aa;
		IL_00aa:
		material.mainTexture = sheet;
		Ink.SetPass(0);
		GL.Begin(7);
		GL.Color(Seen(tint));
		float left = view.Within.xMin;
		float right_ = view.Within.xMax;
		float yMin = view.Within.yMin;
		float yMax = view.Within.yMax;
		for (int i = 0; i < 48; i++)
		{
			float value = 0f - Mathf.Cos(MathF.PI * (float)i / 48f);
			float value2 = 0f - Mathf.Cos(MathF.PI * (float)(i + 1) / 48f);
			value = Mathf.Clamp(value, yMin, yMax);
			value2 = Mathf.Clamp(value2, yMin, yMax);
			if (!(value2 <= value))
			{
				float num = Mathf.Sqrt(1f - value * value);
				float num2 = Mathf.Sqrt(1f - value2 * value2);
				Point(0f - num, value);
				Point(num, value);
				Point(num2, value2);
				Point(0f - num2, value2);
			}
		}
		GL.End();
		return true;
		void Point(float u, float w)
		{
			u = Mathf.Clamp(u, left, right_);
			GL.TexCoord2((u + 1f) / 2f, (w + 1f) / 2f);
			GL.Vertex3((x2 + aside + (mirror2 ? (0f - u) : u) * radius2) * U, (y2 - w * radius2) * U, 0f);
		}
	}

	public static float Key(float x, float y, string name, float seen = 1f)
	{
		if (!keys)
		{
			keys = Resources.FindObjectsOfTypeAll<Font>().FirstOrDefault((Font f) => f.name == "ARIAL");
		}
		bool flag = name.Length > 1;
		float width = (flag ? 68 : 40);
		PieceIn(flag ? "button_skin_0003_wide_square_key" : "button_skin_0004_square_key", new Rect(x, y - 20f, width, 40f), new Color(1f, 1f, 1f, seen));
		if (style == null)
		{
			style = new GUIStyle(GUI.skin.label)
			{
				wordWrap = false,
				clipping = TextClipping.Overflow,
				padding = new RectOffset(0, 0, 0, 0)
			};
		}
		style.font = keys;
		style.fontSize = Mathf.RoundToInt(20f * U);
		style.alignment = TextAnchor.MiddleCenter;
		style.normal.textColor = Seen(new Color(1f, 1f, 1f, seen));
		GUI.Label(Scale(new Rect(x, y - 20f, width, 40f)), name, style);
		return width;
	}

	public static void Letter(float x, float y, string name, float size, float seen = 1f)
	{
		if (!keys)
		{
			keys = Resources.FindObjectsOfTypeAll<Font>().FirstOrDefault((Font f) => f.name == "ARIAL");
		}
		if (style == null)
		{
			style = new GUIStyle(GUI.skin.label)
			{
				wordWrap = false,
				clipping = TextClipping.Overflow,
				padding = new RectOffset(0, 0, 0, 0)
			};
		}
		style.font = keys;
		style.fontSize = Mathf.RoundToInt(size * U);
		style.alignment = TextAnchor.MiddleCenter;
		style.normal.textColor = Seen(new Color(1f, 1f, 1f, seen));
		GUI.Label(Scale(new Rect(x - 30f, y - 30f, 60f, 60f)), name, style);
	}

	public static float Wide(string s, float size, bool big)
	{
		Fonts();
		if (style == null)
		{
			style = new GUIStyle(GUI.skin.label)
			{
				wordWrap = false,
				clipping = TextClipping.Overflow,
				padding = new RectOffset(0, 0, 0, 0)
			};
		}
		style.font = (big ? title : plain);
		style.fontSize = Mathf.Max(1, Mathf.RoundToInt(size * U * ((big || !plain) ? 1f : 1.18f)));
		return style.CalcSize(new GUIContent(s)).x / U;
	}

	public static void Write(Rect r, string s, float size, TextAnchor anchor, float seen = 1f, bool big = false)
	{
		Text(r, s, size, anchor, new Color(1f, 1f, 1f, seen), big, 0f);
	}

	private static bool Play(string name)
	{
		if (!clips.TryGetValue(name, out AudioClip value) || !value)
		{
			if (Time.unscaledTime < clipLook)
			{
				return false;
			}
			clipLook = Time.unscaledTime + 20f;
			value = Resources.FindObjectsOfTypeAll<AudioClip>().FirstOrDefault((AudioClip c) => c.name == name);
			if (!value)
			{
				return false;
			}
			clips[name] = value;
			clipLook = 0f;
		}
		if (!speaker)
		{
			MenuAudioController voice = Voice;
			if ((object)voice != null && (bool)voice)
			{
				speaker = Traverse.Create(voice).Field("audioSource").GetValue<AudioSource>();
			}
		}
		if (!speaker)
		{
			return false;
		}
		speaker.PlayOneShot(value);
		return true;
	}

	public static void SoundGlide()
	{
		if (!Play("ui_change_selection"))
		{
			SoundMove();
		}
	}

	public static void SoundPane()
	{
		if (!Play("ui_change_pane"))
		{
			SoundTurn();
		}
	}

	public static void SoundPut()
	{
		if (!Play("ui_tool_equip"))
		{
			SoundYes();
		}
	}

	public static void Through(float visible, float shift, Action draw)
	{
		if (visible <= 0.004f)
		{
			return;
		}
		float num = show;
		float num2 = aside;
		show *= visible;
		aside += shift;
		try
		{
			draw();
		}
		finally
		{
			show = num;
			aside = num2;
		}
	}

	private static Color Seen(Color c)
	{
		return new Color(c.r, c.g, c.b, c.a * show);
	}

	private static Rect Scale(Rect r)
	{
		return new Rect((r.x + aside) * U, r.y * U, r.width * U, r.height * U);
	}

	public static float Ease(float now, float to, float speed)
	{
		if (!float.IsNaN(now) && !(Mathf.Abs(now - to) < 0.0005f))
		{
			return Mathf.Lerp(now, to, 1f - Mathf.Exp((0f - speed) * Time.unscaledDeltaTime));
		}
		return to;
	}

	private static void Fonts()
	{
		if ((!title || !plain) && !(Time.unscaledTime < nextLook))
		{
			nextLook = Time.unscaledTime + 3f;
			Font[] source = Resources.FindObjectsOfTypeAll<Font>();
			title = source.FirstOrDefault((Font f) => f.name == "TrajanPro-Bold");
			plain = source.FirstOrDefault((Font f) => f.name == "Perpetua") ?? source.FirstOrDefault((Font f) => f.name == "TrajanPro-Regular");
		}
	}

	public static void Text(Rect r, string s, float size, TextAnchor anchor, Color c, bool big = false, float shade = 0.8f)
	{
		c = Seen(c);
		Fonts();
		if (style == null)
		{
			style = new GUIStyle(GUI.skin.label)
			{
				wordWrap = false,
				clipping = TextClipping.Overflow,
				padding = new RectOffset(0, 0, 0, 0)
			};
		}
		style.font = (big ? title : plain);
		style.fontSize = Mathf.Max(1, Mathf.RoundToInt(size * U * ((big || !plain) ? 1f : 1.18f)));
		style.alignment = anchor;
		Rect position = Scale(r);
		float num = Mathf.Max(1f, size * U * 0.05f);
		if (shade > 0f)
		{
			style.normal.textColor = new Color(0f, 0f, 0f, c.a * shade);
			GUI.Label(new Rect(position.x + num, position.y + num, position.width, position.height), s, style);
		}
		style.normal.textColor = c;
		GUI.Label(position, s, style);
	}

	public static void Fill(Rect r, Color c)
	{
		GUI.color = Seen(c);
		GUI.DrawTexture(Scale(r), Texture2D.whiteTexture);
		GUI.color = Color.white;
	}

	public static void Frame(Rect r, Color c, float t)
	{
		Fill(new Rect(r.x, r.y, r.width, t), c);
		Fill(new Rect(r.x, r.yMax - t, r.width, t), c);
		Fill(new Rect(r.x, r.y, t, r.height), c);
		Fill(new Rect(r.xMax - t, r.y, t, r.height), c);
	}

	public static void Fade(Rect r, Color c, bool toLeft = false)
	{
		if ((object)right == null)
		{
			right = Ramp(across: true);
		}
		GUI.color = Seen(c);
		GUI.DrawTextureWithTexCoords(Scale(r), right, toLeft ? new Rect(1f, 0f, -1f, 1f) : new Rect(0f, 0f, 1f, 1f));
		GUI.color = Color.white;
	}

	public static void Rise(Rect r, Color c)
	{
		if ((object)down == null)
		{
			down = Ramp(across: false);
		}
		GUI.color = Seen(c);
		GUI.DrawTexture(Scale(r), down);
		GUI.color = Color.white;
	}

	public static void Dot(float x, float y, float radius, Color c)
	{
		GUI.color = Seen(c);
		GUI.DrawTexture(Scale(new Rect(x - radius, y - radius, radius * 2f, radius * 2f)), Round);
		GUI.color = Color.white;
	}

	public static void Pill(Rect r, Color c)
	{
		float num = r.height / 2f;
		if (r.width < r.height)
		{
			Dot(r.x + num, r.center.y, num * r.width / r.height, c);
			return;
		}
		GUI.color = Seen(c);
		GUI.DrawTextureWithTexCoords(Scale(new Rect(r.x, r.y, num, r.height)), Round, new Rect(0f, 0f, 0.5f, 1f));
		GUI.DrawTextureWithTexCoords(Scale(new Rect(r.xMax - num, r.y, num, r.height)), Round, new Rect(0.5f, 0f, 0.5f, 1f));
		GUI.DrawTexture(Scale(new Rect(r.x + num, r.y, r.width - r.height, r.height)), Texture2D.whiteTexture);
		GUI.color = Color.white;
	}

	private static Texture2D Ramp(bool across)
	{
		Texture2D texture2D = new Texture2D((!across) ? 1 : 64, across ? 1 : 64, TextureFormat.RGBA32, mipChain: false)
		{
			wrapMode = TextureWrapMode.Clamp,
			hideFlags = HideFlags.DontSave
		};
		for (int i = 0; i < 64; i++)
		{
			float a = 1f - (float)i / 63f;
			texture2D.SetPixel(across ? i : 0, (!across) ? i : 0, new Color(1f, 1f, 1f, a));
		}
		texture2D.Apply();
		return texture2D;
	}

	public static void Quad(Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color ca, Color cb, Color cc, Color cd)
	{
		if (Drawing)
		{
			Ink.mainTexture = Texture2D.whiteTexture;
			Ink.SetPass(0);
			GL.Begin(7);
			Corner(a, ca);
			Corner(b, cb);
			Corner(c, cc);
			Corner(d, cd);
			GL.End();
		}
		static void Corner(Vector2 p, Color k)
		{
			GL.Color(Seen(k));
			GL.Vertex3((p.x + aside) * U, p.y * U, 0f);
		}
	}

	private static float Off(Rect r, float y, float lean)
	{
		return (r.center.y - y) * lean;
	}

	public static void Slab(Rect r, Color top, Color bottom, float lean = 0.2f)
	{
		float num = Off(r, r.y, lean);
		float num2 = Off(r, r.yMax, lean);
		Quad(new Vector2(r.x + num, r.y), new Vector2(r.xMax + num, r.y), new Vector2(r.xMax + num2, r.yMax), new Vector2(r.x + num2, r.yMax), top, top, bottom, bottom);
	}

	public static void Slab(Rect r, Color c, float lean = 0.2f)
	{
		Slab(r, c, c, lean);
	}

	public static void Edge(Rect r, Color c, float t, float lean = 0.2f)
	{
		Bar(r.x, r.y, r.width, t);
		Bar(r.x, r.yMax - t, r.width, t);
		Bar(r.x, r.y + t, t, r.height - t * 2f);
		Bar(r.xMax - t, r.y + t, t, r.height - t * 2f);
		void Bar(float x, float y, float w, float h)
		{
			float num = Off(r, y, lean);
			float num2 = Off(r, y + h, lean);
			Quad(new Vector2(x + num, y), new Vector2(x + w + num, y), new Vector2(x + w + num2, y + h), new Vector2(x + num2, y + h), c, c, c, c);
		}
	}

	public static void Cut(Rect r, Texture? t, Color tint, bool mirror = false, float fill = 1f, float lean = 0.2f, float low = 0f)
	{
		if (!Drawing || !t)
		{
			return;
		}
		if (turned.Contains(t))
		{
			mirror = !mirror;
		}
		float a = r.width / (float)t.width;
		float b = r.height / (float)t.height;
		float num = ((fill > 0f) ? (Mathf.Min(a, b) * fill) : Mathf.Max((r.width + r.height * Mathf.Abs(lean)) / (float)t.width, b));
		float w = (float)t.width * num;
		float h = (float)t.height * num;
		float left = r.center.x - w / 2f;
		float top = ((fill > 0f) ? (r.yMax - h * (1f - low)) : (r.center.y - h / 2f));
		Ink.mainTexture = t;
		Ink.SetPass(0);
		GL.Begin(7);
		GL.Color(Seen(tint));
		float num2 = Mathf.Max(r.y, top);
		float num3 = Mathf.Min(r.yMax, top + h);
		if (num3 > num2)
		{
			for (int i = 0; i < 14; i++)
			{
				float y = Mathf.Lerp(num2, num3, (float)i / 14f);
				float y2 = Mathf.Lerp(num2, num3, ((float)i + 1f) / 14f);
				float num4 = Off(r, y, lean);
				float num5 = Off(r, y2, lean);
				float x = Mathf.Clamp(left, r.x + num4, r.xMax + num4);
				float x2 = Mathf.Clamp(left + w, r.x + num4, r.xMax + num4);
				float x3 = Mathf.Clamp(left, r.x + num5, r.xMax + num5);
				float x4 = Mathf.Clamp(left + w, r.x + num5, r.xMax + num5);
				Corner(x, y);
				Corner(x2, y);
				Corner(x4, y2);
				Corner(x3, y2);
			}
		}
		GL.End();
		void Corner(float num7, float num8)
		{
			float num6 = (num7 - left) / w;
			GL.TexCoord2(mirror ? (1f - num6) : num6, 1f - (num8 - top) / h);
			GL.Vertex3((num7 + aside) * U, num8 * U, 0f);
		}
	}

	public static float Fit(string s, float size, float width, bool big = true)
	{
		Fonts();
		if (style == null)
		{
			style = new GUIStyle(GUI.skin.label)
			{
				wordWrap = false,
				clipping = TextClipping.Overflow,
				padding = new RectOffset(0, 0, 0, 0)
			};
		}
		style.font = (big ? title : plain);
		style.fontSize = Mathf.Max(1, Mathf.RoundToInt(size * U * ((big || !plain) ? 1f : 1.18f)));
		float num = style.CalcSize(new GUIContent(s)).x / U;
		if (!(num <= width))
		{
			return size * width / num;
		}
		return size;
	}

	public static void Picture(Rect box, Texture? t, Color tint, bool mirror = false, float fill = 1f)
	{
		if ((bool)t)
		{
			if (turned.Contains(t))
			{
				mirror = !mirror;
			}
			float num = Mathf.Min(box.width / (float)t.width, box.height / (float)t.height) * fill;
			float num2 = (float)t.width * num;
			float num3 = (float)t.height * num;
			Rect texCoords = (mirror ? new Rect(1f, 0f, -1f, 1f) : new Rect(0f, 0f, 1f, 1f));
			GUI.color = Seen(tint);
			if (fill > 1f)
			{
				GUI.BeginClip(Scale(box));
				GUI.DrawTextureWithTexCoords(new Rect((box.width - num2) / 2f * U, (box.height - num3) / 2f * U, num2 * U, num3 * U), t, texCoords);
				GUI.EndClip();
			}
			else
			{
				GUI.DrawTextureWithTexCoords(Scale(new Rect(box.x + (box.width - num2) / 2f, box.yMax - num3, num2, num3)), t, texCoords);
			}
			GUI.color = Color.white;
		}
	}

	public static void Figure(Rect box, tk2dSpriteAnimationClip? clip, Color tint, bool faceRight, float since = 0f, tk2dSpriteAnimationClip? still = null, float unit = 0f)
	{
		if (Event.current.type != EventType.Repaint)
		{
			return;
		}
		tk2dSpriteAnimationFrame[] array = clip?.frames;
		if (array == null || array.Length <= 0)
		{
			return;
		}
		int num = Mathf.Max(0, (int)((Time.unscaledTime - since) * ((still == null) ? Shell.Breath(clip) : clip.fps)));
		int num2 = Mathf.Clamp(clip.loopStart, 0, array.Length - 1);
		if (num < array.Length)
		{
			num = num;
		}
		else
		{
			num = ((clip.wrapMode == tk2dSpriteAnimationClip.WrapMode.Once) ? (array.Length - 1) : (num2 + (num - num2) % (array.Length - num2)));
		}
		tk2dSpriteDefinition tk2dSpriteDefinition2 = Definition((still?.frames ?? array)[0]);
		if (tk2dSpriteDefinition2 == null)
		{
			return;
		}
		tk2dSpriteDefinition tk2dSpriteDefinition3 = Definition(array[num]);
		if (tk2dSpriteDefinition3 == null)
		{
			return;
		}
		float num3 = tk2dSpriteDefinition2.positions.Min((Vector3 p) => p.x);
		float num4 = tk2dSpriteDefinition2.positions.Max((Vector3 p) => p.x);
		float num5 = tk2dSpriteDefinition2.positions.Min((Vector3 p) => p.y);
		float num6 = tk2dSpriteDefinition2.positions.Max((Vector3 p) => p.y);
		float num7 = ((unit > 0f) ? unit : Mathf.Min(box.width / (num4 - num3), box.height / (num6 - num5))) * U;
		float num8 = (box.center.x + aside) * U;
		float num9 = box.yMax * U;
		float num10 = (num3 + num4) / 2f;
		int num11 = ((!faceRight) ? 1 : (-1));
		Material material = (tk2dSpriteDefinition3.materialInst ? tk2dSpriteDefinition3.materialInst : tk2dSpriteDefinition3.material);
		if (!material || !material.mainTexture)
		{
			return;
		}
		if (num7 > 67.2f)
		{
			Fine fine = Larger(tk2dSpriteDefinition3);
			if (fine != null)
			{
				Rect at = fine.At;
				float x = num8 + (at.xMin - num10) * num7 * (float)num11;
				float x2 = num8 + (at.xMax - num10) * num7 * (float)num11;
				float y = num9 - (at.yMax - num5) * num7;
				float y2 = num9 - (at.yMin - num5) * num7;
				Ink.mainTexture = fine.Sheet;
				Ink.SetPass(0);
				GL.Begin(7);
				GL.Color(Seen(tint));
				GL.TexCoord2(0f, 1f);
				GL.Vertex3(x, y, 0f);
				GL.TexCoord2(1f, 1f);
				GL.Vertex3(x2, y, 0f);
				GL.TexCoord2(1f, 0f);
				GL.Vertex3(x2, y2, 0f);
				GL.TexCoord2(0f, 0f);
				GL.Vertex3(x, y2, 0f);
				GL.End();
				return;
			}
		}
		Ink.mainTexture = material.mainTexture;
		Ink.SetPass(0);
		GL.Begin(4);
		GL.Color(Seen(tint));
		int[] indices = tk2dSpriteDefinition3.indices;
		foreach (int num13 in indices)
		{
			GL.TexCoord(tk2dSpriteDefinition3.uvs[num13]);
			GL.Vertex3(num8 + (tk2dSpriteDefinition3.positions[num13].x - num10) * num7 * (float)num11, num9 - (tk2dSpriteDefinition3.positions[num13].y - num5) * num7, 0f);
		}
		GL.End();
	}

	public static Texture2D? Photograph(string name, tk2dSpriteAnimationClip clip, bool mirror = false)
	{
		tk2dSpriteAnimationFrame[] frames = clip.frames;
		if (frames != null && frames.Length > 0)
		{
			tk2dSpriteDefinition tk2dSpriteDefinition2 = Definition(clip.frames[0]);
			if (tk2dSpriteDefinition2 != null)
			{
				Material material = (tk2dSpriteDefinition2.materialInst ? tk2dSpriteDefinition2.materialInst : tk2dSpriteDefinition2.material);
				if (!material || !material.mainTexture)
				{
					return null;
				}
				return Print(name, material.mainTexture, ((IEnumerable<Vector3>)tk2dSpriteDefinition2.positions).Select((Func<Vector3, Vector2>)((Vector3 p) => p)).ToArray(), tk2dSpriteDefinition2.uvs, tk2dSpriteDefinition2.indices, mirror, Dense(tk2dSpriteDefinition2, material.mainTexture));
			}
		}
		return null;
	}

	internal static Texture2D? Print(string name, Texture sheet, Vector2[] at, Vector2[] uv, IEnumerable<int> order, bool mirror, float dense, bool trim = false)
	{
		float num = at.Min((Vector2 p) => p.x);
		float num2 = at.Max((Vector2 p) => p.x);
		float num3 = at.Min((Vector2 p) => p.y);
		float num4 = at.Max((Vector2 p) => p.y);
		float num5 = Mathf.Min(dense, 900f / Mathf.Max(num2 - num, num4 - num3));
		int num6 = Mathf.CeilToInt((num2 - num) * num5) + 4;
		int num7 = Mathf.CeilToInt((num4 - num3) * num5) + 4;
		RenderTexture temporary = RenderTexture.GetTemporary(num6, num7, 0, RenderTextureFormat.ARGB32);
		RenderTexture active = RenderTexture.active;
		Texture2D t = null;
		try
		{
			RenderTexture.active = temporary;
			GL.Clear(clearDepth: true, clearColor: true, Color.clear);
			GL.PushMatrix();
			GL.LoadPixelMatrix(0f, num6, num7, 0f);
			Ink.mainTexture = sheet;
			Ink.SetPass(0);
			GL.Begin(4);
			GL.Color(Color.white);
			foreach (int item in order)
			{
				float num8 = (at[item].x - num) * num5 + 2f;
				GL.TexCoord(uv[item]);
				GL.Vertex3(mirror ? ((float)num6 - num8) : num8, (float)(num7 - 2) - (at[item].y - num3) * num5, 0f);
			}
			GL.End();
			GL.PopMatrix();
			t = new Texture2D(num6, num7, TextureFormat.RGBA32, mipChain: false)
			{
				wrapMode = TextureWrapMode.Clamp,
				hideFlags = HideFlags.DontSave
			};
			t.ReadPixels(new Rect(0f, 0f, num6, num7), 0, 0);
			Color[] all = t.GetPixels();
			for (int num9 = 0; num9 < all.Length; num9++)
			{
				float a = all[num9].a;
				if (a > 0f && a < 1f)
				{
					all[num9] = new Color(all[num9].r / all[num9].a, all[num9].g / all[num9].a, all[num9].b / all[num9].a, all[num9].a);
				}
			}
			if (trim)
			{
				Trim(ref t, ref all, num6, num7);
			}
			t.SetPixels(all);
			t.Apply();
			Directory.CreateDirectory(Folder);
			File.WriteAllBytes(Path.Combine(Folder, name + ".png"), t.EncodeToPNG());
			Game.Log.LogInfo($"picture of {name} made, {num6} x {num7}");
		}
		catch (Exception ex)
		{
			Game.Log.LogWarning("no picture of " + name + ": " + ex.Message);
		}
		finally
		{
			RenderTexture.active = active;
			RenderTexture.ReleaseTemporary(temporary);
		}
		return pictures[name] = t;
	}

	private static void Trim(ref Texture2D t, ref Color[] all, int w, int h)
	{
		int num = w;
		int num2 = -1;
		int num3 = h;
		int num4 = -1;
		for (int i = 0; i < h; i++)
		{
			for (int j = 0; j < w; j++)
			{
				if (all[i * w + j].a > 0.05f)
				{
					if (j < num)
					{
						num = j;
					}
					if (j > num2)
					{
						num2 = j;
					}
					if (i < num3)
					{
						num3 = i;
					}
					if (i > num4)
					{
						num4 = i;
					}
				}
			}
		}
		if (num2 >= num)
		{
			int num5 = num2 - num + 1;
			int num6 = num4 - num3 + 1;
			Color[] array = new Color[num5 * num6];
			for (int k = 0; k < num6; k++)
			{
				Array.Copy(all, (k + num3) * w + num, array, k * num5, num5);
			}
			UnityEngine.Object.Destroy(t);
			t = new Texture2D(num5, num6, TextureFormat.RGBA32, mipChain: false)
			{
				wrapMode = TextureWrapMode.Clamp,
				hideFlags = HideFlags.DontSave
			};
			all = array;
		}
	}

	private static tk2dSpriteDefinition? Definition(tk2dSpriteAnimationFrame f)
	{
		if ((bool)f.spriteCollection)
		{
			tk2dSpriteCollectionData inst = f.spriteCollection.inst;
			if ((object)inst != null && (bool)inst && f.spriteId >= 0 && f.spriteId < inst.spriteDefinitions.Length)
			{
				tk2dSpriteDefinition tk2dSpriteDefinition2 = inst.spriteDefinitions[f.spriteId];
				if (tk2dSpriteDefinition2 != null)
				{
					Vector3[] positions = tk2dSpriteDefinition2.positions;
					if (positions != null && positions.Length > 0)
					{
						return tk2dSpriteDefinition2;
					}
				}
			}
		}
		return null;
	}

	public static Texture2D? Portrait(string key)
	{
		if (pictures.TryGetValue(key, out Texture2D value))
		{
			return value;
		}
		string path = Path.Combine(Folder, key + ".png");
		if (File.Exists(path))
		{
			try
			{
				value = new Texture2D(2, 2, TextureFormat.RGBA32, mipChain: true)
				{
					wrapMode = TextureWrapMode.Clamp,
					hideFlags = HideFlags.DontSave
				};
				value.LoadImage(File.ReadAllBytes(path), markNonReadable: true);
			}
			catch (Exception ex)
			{
				Game.Log.LogWarning("picture " + key + ": " + ex.Message);
				value = null;
			}
		}
		if (!value && Journal.TryGetValue(key, out string value2))
		{
			if (!EnemyJournalManager.GetRecord(value2) || !Drawing)
			{
				return null;
			}
			Sprite enemySprite = EnemyJournalManager.GetRecord(value2).EnemySprite;
			if ((object)enemySprite != null && (bool)enemySprite)
			{
				value = Print(key, enemySprite.texture, enemySprite.vertices, enemySprite.uv, ((IEnumerable<ushort>)enemySprite.triangles).Select((Func<ushort, int>)((ushort i) => i)), mirror: false, enemySprite.pixelsPerUnit);
			}
		}
		if (!value && Drawing)
		{
			value = OldJournal.Picture(key);
		}
		if ((bool)value && LooksRight.Contains(key))
		{
			turned.Add(value);
		}
		return pictures[key] = value;
	}

	public static void Meet(string key, GameObject? boss)
	{
		if (!boss || (!key.StartsWith("GG_") && !key.StartsWith("Dream_") && !key.StartsWith("Room_") && !key.StartsWith("Ally_")) || (bool)Portrait(key))
		{
			return;
		}
		tk2dSpriteAnimator tk2dSpriteAnimator2 = (from a in boss.GetComponentsInChildren<tk2dSpriteAnimator>(includeInactive: true)
			where a.Library
			orderby a.gameObject == boss descending, a.Library.clips.Length descending
			select a).FirstOrDefault();
		if ((object)tk2dSpriteAnimator2 == null)
		{
			return;
		}
		tk2dSpriteAnimationClip tk2dSpriteAnimationClip2 = tk2dSpriteAnimator2.Library.clips.FirstOrDefault((tk2dSpriteAnimationClip c) => c.name == "Idle") ?? tk2dSpriteAnimator2.Library.clips.FirstOrDefault((tk2dSpriteAnimationClip c) => c.name.Contains("Idle") && c.frames.Length != 0) ?? tk2dSpriteAnimator2.CurrentClip;
		float shape = Shape(key);
		if (shape > 0f && (tk2dSpriteAnimationClip2 == null || Off(tk2dSpriteAnimationClip2.frames[0]) > 0.04f))
		{
			tk2dSpriteAnimationFrame tk2dSpriteAnimationFrame2 = tk2dSpriteAnimator2.Library.clips.Where((tk2dSpriteAnimationClip c) => c.frames != null).SelectMany((tk2dSpriteAnimationClip c) => c.frames).OrderBy(Off)
				.FirstOrDefault();
			if (tk2dSpriteAnimationFrame2 != null && Off(tk2dSpriteAnimationFrame2) < 0.05f)
			{
				tk2dSpriteAnimationClip tk2dSpriteAnimationClip3 = new tk2dSpriteAnimationClip();
				tk2dSpriteAnimationClip3.name = "like";
				tk2dSpriteAnimationClip3.fps = 10f;
				tk2dSpriteAnimationClip3.frames = new tk2dSpriteAnimationFrame[1] { tk2dSpriteAnimationFrame2 };
				tk2dSpriteAnimationClip2 = tk2dSpriteAnimationClip3;
			}
		}
		if (tk2dSpriteAnimationClip2 != null)
		{
			Photograph(key, tk2dSpriteAnimationClip2);
		}
		float Off(tk2dSpriteAnimationFrame f)
		{
			tk2dSpriteDefinition tk2dSpriteDefinition2 = Definition(f);
			if (tk2dSpriteDefinition2 == null)
			{
				return 99f;
			}
			return Mathf.Abs((tk2dSpriteDefinition2.positions.Max((Vector3 p) => p.x) - tk2dSpriteDefinition2.positions.Min((Vector3 p) => p.x)) / Mathf.Max(0.01f, tk2dSpriteDefinition2.positions.Max((Vector3 p) => p.y) - tk2dSpriteDefinition2.positions.Min((Vector3 p) => p.y)) - shape);
		}
	}

	public static IEnumerator Fetch(IEnumerable<string> keys)
	{
		foreach (string item in keys.ToList())
		{
			Portrait(item);
			yield return Loading.On ? null : new WaitForSecondsRealtime(0.03f);
		}
		OldJournal.Close();
		Fetched = true;
	}

	public static void Close()
	{
		foreach (Texture2D item in pictures.Values.Append(right).Append(down).Append(round))
		{
			if ((bool)item)
			{
				UnityEngine.Object.Destroy(item);
			}
		}
		Forget();
		if ((bool)ink)
		{
			UnityEngine.Object.Destroy(ink);
		}
		pictures.Clear();
		views.Clear();
		kit.Clear();
		families.Clear();
		border.Clear();
		clips.Clear();
		right = (down = (round = null));
		ink = null;
	}

	public static void SoundMove()
	{
		MenuAudioController voice = Voice;
		if ((object)voice != null && (bool)voice)
		{
			voice.PlaySelect();
		}
	}

	public static void SoundYes()
	{
		MenuAudioController voice = Voice;
		if ((object)voice != null && (bool)voice)
		{
			voice.PlaySubmit();
		}
	}

	public static void SoundNo()
	{
		MenuAudioController voice = Voice;
		if ((object)voice != null && (bool)voice)
		{
			voice.PlayCancel();
		}
	}

	public static void SoundTurn()
	{
		MenuAudioController voice = Voice;
		if ((object)voice != null && (bool)voice)
		{
			voice.PlaySlider();
		}
	}

	public static void SoundStart()
	{
		MenuAudioController voice = Voice;
		if ((object)voice != null && (bool)voice)
		{
			voice.PlayStartGame();
		}
	}

	private static Fine? Larger(object what)
	{
		if (fine.TryGetValue(what, out Fine value))
		{
			value.Used = Time.unscaledTime;
			if (!value.Sheet)
			{
				return null;
			}
			return value;
		}
		if (asked.Add(what))
		{
			wanted.Enqueue(what);
		}
		return null;
	}

	public static void Polish(tk2dSpriteAnimationClip? clip)
	{
		if (clip?.frames == null)
		{
			return;
		}
		tk2dSpriteAnimationFrame[] frames = clip.frames;
		for (int i = 0; i < frames.Length; i++)
		{
			tk2dSpriteDefinition tk2dSpriteDefinition2 = Definition(frames[i]);
			if (tk2dSpriteDefinition2 != null)
			{
				Larger(tk2dSpriteDefinition2);
			}
		}
	}

	public static void Polish(Texture2D? t)
	{
		if ((bool)t)
		{
			Larger(t);
		}
	}

	public static void Update()
	{
		Live();
		try
		{
			if (Volatile.Read(ref stage) == 2)
			{
				Texture2D texture2D = new Texture2D(wide * 2, high * 2, TextureFormat.RGBA32, mipChain: false)
				{
					wrapMode = TextureWrapMode.Clamp,
					hideFlags = HideFlags.DontSave
				};
				texture2D.SetPixelData(result, 0);
				texture2D.Apply(updateMipmaps: false, makeNoLongerReadable: true);
				fine[working] = new Fine
				{
					Sheet = texture2D,
					At = workingAt,
					Used = Time.unscaledTime
				};
				working = null;
				stage = 0;
				if (fine.Count > 56)
				{
					KeyValuePair<object, Fine> keyValuePair = fine.OrderBy((KeyValuePair<object, Fine> f) => f.Value.Used).First();
					if ((bool)keyValuePair.Value.Sheet)
					{
						UnityEngine.Object.Destroy(keyValuePair.Value.Sheet);
					}
					fine.Remove(keyValuePair.Key);
					asked.Remove(keyValuePair.Key);
				}
			}
			else
			{
				if (stage != 0 || wanted.Count == 0)
				{
					return;
				}
				object obj = wanted.Dequeue();
				if (obj is UnityEngine.Object obj2 && !obj2)
				{
					return;
				}
				Texture2D texture2D2 = ((obj is tk2dSpriteDefinition d) ? Lift(d, out workingAt) : Lift((Texture)obj, new Rect(0f, 0f, 1f, 1f), 4096));
				if ((object)texture2D2 == null)
				{
					return;
				}
				wide = texture2D2.width;
				high = texture2D2.height;
				Color32[] points = texture2D2.GetPixels32();
				UnityEngine.Object.Destroy(texture2D2);
				working = obj;
				stage = 1;
				if (result.Length < wide * high * 4)
				{
					result = new Color32[wide * high * 4];
				}
				if (between.Length < wide * 2 * high * 4)
				{
					between = new float[wide * 2 * high * 4];
				}
				int w = wide;
				int h = high;
				ThreadPool.QueueUserWorkItem((object _) =>
				{
					try
					{
						Double(points, w, h, between, result);
					}
					catch
					{
					}
					Volatile.Write(ref stage, 2);
				});
			}
		}
		catch (Exception ex)
		{
			Game.Log.LogWarning("a picture couldn't be enlarged: " + ex.Message);
			working = null;
			stage = 0;
		}
	}

	private static void Double(Color32[] from, int w, int h, float[] mid, Color32[] to)
	{
		float[] array = Weights(0.25f);
		float[] array2 = Weights(0.75f);
		int num = w * 2;
		for (int i = 0; i < h; i++)
		{
			for (int j = 0; j < num; j++)
			{
				bool flag = (j & 1) == 1;
				int num2 = (flag ? (j / 2) : (j / 2 - 1));
				float[] array3 = (flag ? array : array2);
				int num3 = (i * num + j) * 4;
				float num4 = 0f;
				float num5 = 0f;
				float num6 = 0f;
				float num7 = 0f;
				for (int k = -2; k <= 3; k++)
				{
					Color32 color = from[i * w + Math.Min(w - 1, Math.Max(0, num2 + k))];
					float num8 = array3[k + 2];
					float num9 = num8 * (float)(int)color.a / 255f;
					num4 += (float)(int)color.r * num9;
					num5 += (float)(int)color.g * num9;
					num6 += (float)(int)color.b * num9;
					num7 += (float)(int)color.a * num8;
				}
				Color32 color2 = from[i * w + Math.Min(w - 1, Math.Max(0, num2))];
				Color32 color3 = from[i * w + Math.Min(w - 1, num2 + 1)];
				float num10 = (float)(int)color2.a / 255f;
				float num11 = (float)(int)color3.a / 255f;
				mid[num3] = Keep(num4, (float)(int)color2.r * num10, (float)(int)color3.r * num11);
				mid[num3 + 1] = Keep(num5, (float)(int)color2.g * num10, (float)(int)color3.g * num11);
				mid[num3 + 2] = Keep(num6, (float)(int)color2.b * num10, (float)(int)color3.b * num11);
				mid[num3 + 3] = Keep(num7, (int)color2.a, (int)color3.a);
			}
		}
		for (int l = 0; l < h * 2; l++)
		{
			bool flag2 = (l & 1) == 1;
			int num12 = (flag2 ? (l / 2) : (l / 2 - 1));
			float[] array4 = (flag2 ? array : array2);
			int num13 = Math.Max(0, num12) * num * 4;
			int num14 = Math.Min(h - 1, num12 + 1) * num * 4;
			for (int m = 0; m < num; m++)
			{
				float num15 = 0f;
				float num16 = 0f;
				float num17 = 0f;
				float num18 = 0f;
				int num19 = m * 4;
				for (int n = -2; n <= 3; n++)
				{
					int num20 = Math.Min(h - 1, Math.Max(0, num12 + n)) * num * 4 + num19;
					float num21 = array4[n + 2];
					num15 += mid[num20] * num21;
					num16 += mid[num20 + 1] * num21;
					num17 += mid[num20 + 2] * num21;
					num18 += mid[num20 + 3] * num21;
				}
				int num22 = num13 + num19;
				int num23 = num14 + num19;
				float num24 = Keep(num18, mid[num22 + 3], mid[num23 + 3]);
				if (num24 < 0.5f)
				{
					to[l * num + m] = default;
					continue;
				}
				float num25 = 255f / num24;
				to[l * num + m] = new Color32(Byte(Keep(num15, mid[num22], mid[num23]) * num25), Byte(Keep(num16, mid[num22 + 1], mid[num23 + 1]) * num25), Byte(Keep(num17, mid[num22 + 2], mid[num23 + 2]) * num25), Byte(num24));
			}
		}
	}

	private static float Keep(float v, float a, float b)
	{
		float num = ((a < b) ? a : b);
		float num2 = ((a < b) ? b : a);
		if (!(v < num))
		{
			if (!(v > num2))
			{
				return v;
			}
			return num2;
		}
		return num;
	}

	private static byte Byte(float v)
	{
		return (byte)((v < 0f) ? 0f : ((v > 255f) ? 255f : (v + 0.5f)));
	}

	private static float[] Weights(float part)
	{
		float[] array = new float[6];
		float num = 0f;
		for (int i = 0; i < 6; i++)
		{
			double num2 = Math.PI * (double)((float)(i - 2) - part);
			array[i] = ((Math.Abs(num2) < 1E-06) ? 1f : ((float)(3.0 * Math.Sin(num2) * Math.Sin(num2 / 3.0) / (num2 * num2))));
			num += array[i];
		}
		for (int j = 0; j < 6; j++)
		{
			array[j] /= num;
		}
		return array;
	}

	private static Texture2D? Lift(Texture sheet, Rect uv, int most, bool small = false)
	{
		int num = Mathf.Clamp(Mathf.RoundToInt(Mathf.Abs(uv.width) * (float)sheet.width), 4, most);
		int num2 = Mathf.Clamp(Mathf.RoundToInt(Mathf.Abs(uv.height) * (float)sheet.height), 4, most);
		RenderTexture temporary = RenderTexture.GetTemporary(num, num2, 0, RenderTextureFormat.ARGB32);
		RenderTexture active = RenderTexture.active;
		try
		{
			Graphics.Blit(sheet, temporary, new Vector2(uv.width, uv.height), new Vector2(uv.x, uv.y));
			RenderTexture.active = temporary;
			Texture2D texture2D = new Texture2D(num, num2, TextureFormat.RGBA32, small);
			texture2D.wrapMode = TextureWrapMode.Clamp;
			texture2D.hideFlags = HideFlags.DontSave;
			texture2D.ReadPixels(new Rect(0f, 0f, num, num2), 0, 0);
			return texture2D;
		}
		finally
		{
			RenderTexture.active = active;
			RenderTexture.ReleaseTemporary(temporary);
		}
	}

	private static Texture2D? Lift(tk2dSpriteDefinition d, out Rect at)
	{
		float num = d.positions.Min((Vector3 p) => p.x);
		float xmax = d.positions.Max((Vector3 p) => p.x);
		float num2 = d.positions.Min((Vector3 p) => p.y);
		float ymax = d.positions.Max((Vector3 p) => p.y);
		at = Rect.MinMaxRect(num, num2, xmax, ymax);
		Material material = (d.materialInst ? d.materialInst : d.material);
		if (!material || !material.mainTexture || at.width <= 0f || at.height <= 0f)
		{
			return null;
		}
		Texture mainTexture = material.mainTexture;
		float num3 = Dense(d, mainTexture);
		int num4 = Mathf.Clamp(Mathf.CeilToInt(at.width * num3), 4, 1024);
		int num5 = Mathf.Clamp(Mathf.CeilToInt(at.height * num3), 4, 1024);
		RenderTexture temporary = RenderTexture.GetTemporary(num4, num5, 0, RenderTextureFormat.ARGB32);
		RenderTexture active = RenderTexture.active;
		try
		{
			RenderTexture.active = temporary;
			GL.Clear(clearDepth: true, clearColor: true, Color.clear);
			GL.PushMatrix();
			GL.LoadPixelMatrix(0f, num4, num5, 0f);
			Ink.mainTexture = mainTexture;
			Ink.SetPass(0);
			GL.Begin(4);
			GL.Color(Color.white);
			int[] indices = d.indices;
			foreach (int num7 in indices)
			{
				GL.TexCoord(d.uvs[num7]);
				GL.Vertex3((d.positions[num7].x - num) / at.width * (float)num4, (float)num5 - (d.positions[num7].y - num2) / at.height * (float)num5, 0f);
			}
			GL.End();
			GL.PopMatrix();
			Texture2D texture2D = new Texture2D(num4, num5, TextureFormat.RGBA32, mipChain: false)
			{
				hideFlags = HideFlags.DontSave
			};
			texture2D.ReadPixels(new Rect(0f, 0f, num4, num5), 0, 0);
			Color32[] pixels = texture2D.GetPixels32();
			for (int num8 = 0; num8 < pixels.Length; num8++)
			{
				int a = pixels[num8].a;
				if (a > 0 && a < 255)
				{
					pixels[num8] = new Color32((byte)Mathf.Min(255, pixels[num8].r * 255 / a), (byte)Mathf.Min(255, pixels[num8].g * 255 / a), (byte)Mathf.Min(255, pixels[num8].b * 255 / a), (byte)a);
				}
			}
			texture2D.SetPixels32(pixels);
			return texture2D;
		}
		finally
		{
			RenderTexture.active = active;
			RenderTexture.ReleaseTemporary(temporary);
		}
	}

	private static float Dense(tk2dSpriteDefinition d, Texture sheet)
	{
		for (int i = 0; i + 2 < d.indices.Length; i += 3)
		{
			int num = d.indices[i];
			int num2 = d.indices[i + 1];
			int num3 = d.indices[i + 2];
			Vector2 vector = d.positions[num2] - d.positions[num];
			Vector2 vector2 = d.positions[num3] - d.positions[num];
			Vector2 vector3 = d.uvs[num2] - d.uvs[num];
			Vector2 vector4 = d.uvs[num3] - d.uvs[num];
			float num4 = Mathf.Abs(vector.x * vector2.y - vector.y * vector2.x);
			float num5 = Mathf.Abs(vector3.x * vector4.y - vector3.y * vector4.x) * (float)sheet.width * (float)sheet.height;
			if (num4 > 0.001f && num5 > 1f)
			{
				return Mathf.Clamp(Mathf.Sqrt(num5 / num4), 16f, 200f);
			}
		}
		return 64f;
	}

	public static void Stand(Texture2D? t, float x, float ground, float most, float tallest, Color tint, float scale = 1.42f, bool mirror = false)
	{
		if (!Drawing || !t)
		{
			return;
		}
		if (turned.Contains(t))
		{
			mirror = !mirror;
		}
		float num = Mathf.Min(scale, most / (float)t.width, tallest / (float)t.height);
		float num2 = (float)t.width * num;
		float num3 = (float)t.height * num;
		Texture2D? texture2D;
		if (num * U > 1.05f)
		{
			Fine fine = Larger(t);
			if (fine != null)
			{
				Texture2D sheet = fine.Sheet;
				if ((object)sheet != null)
				{
					texture2D = sheet;
					goto IL_008e;
				}
			}
		}
		texture2D = t;
		goto IL_008e;
		IL_008e:
		Texture image = texture2D;
		GUI.color = Seen(tint);
		GUI.DrawTextureWithTexCoords(Scale(new Rect(x - num2 / 2f, ground - num3, num2, num3)), image, mirror ? new Rect(1f, 0f, -1f, 1f) : new Rect(0f, 0f, 1f, 1f));
		GUI.color = Color.white;
	}

	public static void Hoop(float x, float y, float size, float thick, Color c, float part = 1f)
	{
		if (!Drawing || part <= 0.001f)
		{
			return;
		}
		int num = Mathf.Max(6, Mathf.RoundToInt(size * U));
		float num2 = Mathf.Max(1f, thick * U);
		int key = num * 100 + Mathf.RoundToInt(num2 * 10f);
		int num3 = num + 4 + (num & 1);
		if (!hoops.TryGetValue(key, out Texture2D value) || !value)
		{
			value = new Texture2D(num3, num3, TextureFormat.RGBA32, mipChain: false)
			{
				wrapMode = TextureWrapMode.Clamp,
				hideFlags = HideFlags.DontSave
			};
			Color32[] array = new Color32[num3 * num3];
			float num4 = (float)num3 / 2f;
			float num5 = (float)num / 2f - num2 / 2f;
			for (int i = 0; i < num3; i++)
			{
				for (int j = 0; j < num3; j++)
				{
					float num6 = Mathf.Sqrt(((float)j + 0.5f - num4) * ((float)j + 0.5f - num4) + ((float)i + 0.5f - num4) * ((float)i + 0.5f - num4));
					array[i * num3 + j] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, Byte(255f * Mathf.Clamp01(0.5f + num2 / 2f - Mathf.Abs(num6 - num5))));
				}
			}
			value.SetPixels32(array);
			value.Apply(updateMipmaps: false, makeNoLongerReadable: true);
			hoops[key] = value;
		}
		float cx = Mathf.Round((x + aside) * U);
		float cy = Mathf.Round(y * U);
		float r = (float)num3 / 2f;
		Ink.mainTexture = value;
		Ink.SetPass(0);
		if (part >= 0.999f)
		{
			GL.Begin(7);
			GL.Color(Seen(c));
			P(-1f, -1f);
			P(1f, -1f);
			P(1f, 1f);
			P(-1f, 1f);
			GL.End();
			return;
		}
		GL.Begin(4);
		GL.Color(Seen(c));
		int num7 = Mathf.CeilToInt(40f * part);
		for (int k = 0; k < num7; k++)
		{
			Q(0f, 0f);
			A(part * (float)k / (float)num7);
			A(part * (float)(k + 1) / (float)num7);
		}
		GL.End();
		void A(float turn)
		{
			float f = turn * MathF.PI * 2f;
			Q(Mathf.Sin(f), 0f - Mathf.Cos(f));
		}
		void P(float u, float v)
		{
			GL.TexCoord2((u + 1f) / 2f, (1f - v) / 2f);
			GL.Vertex3(cx + u * r, cy + v * r, 0f);
		}
		void Q(float u, float v)
		{
			GL.TexCoord2((u + 1f) / 2f, (1f - v) / 2f);
			GL.Vertex3(cx + u * r, cy + v * r, 0f);
		}
	}

	public static void Grain()
	{
		if (!grain)
		{
			grain = new Texture2D(128, 128, TextureFormat.RGBA32, mipChain: false)
			{
				wrapMode = TextureWrapMode.Repeat,
				filterMode = FilterMode.Point,
				hideFlags = HideFlags.DontSave
			};
			System.Random random = new System.Random(7);
			Color32[] array = new Color32[16384];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)random.Next(0, 6));
			}
			grain.SetPixels32(array);
			grain.Apply(updateMipmaps: false, makeNoLongerReadable: true);
		}
		GUI.color = Seen(Color.white);
		GUI.DrawTextureWithTexCoords(new Rect(0f, 0f, Screen.width, Screen.height), grain, new Rect(0f, 0f, (float)Screen.width / 128f, (float)Screen.height / 128f));
		GUI.color = Color.white;
	}

	public static void Shade(float x, float y, float w, float h, float dark)
	{
		PieceIn("light_effect_v02", new Rect(x - w / 2f, y - h / 2f, w, h), new Color(0f, 0f, 0f, dark));
	}

	private static void Forget()
	{
		Forsake();
		foreach (Texture2D item in fine.Values.Select((Fine f) => f.Sheet).Concat(hoops.Values).Append(grain))
		{
			if ((bool)item)
			{
				UnityEngine.Object.Destroy(item);
			}
		}
		grain = null;
		fine.Clear();
		hoops.Clear();
		wanted.Clear();
		asked.Clear();
		foreach (View value in views.Values)
		{
			if ((bool)value.Sheet)
			{
				UnityEngine.Object.Destroy(value.Sheet);
			}
		}
	}
}
