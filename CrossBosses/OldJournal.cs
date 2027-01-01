using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

namespace CrossBosses;

internal static class OldJournal
{
	private class Page
	{
		public Vector2[] At = new Vector2[0];

		public Vector2[] On = new Vector2[0];

		public int[] Order = new int[0];
	}

	private class Bytes
	{
		private readonly byte[] all;

		public int At;

		public bool Big;

		public int Length => all.Length;

		public Bytes(byte[] all)
		{
			this.all = all;
		}

		private byte[] Take(int n)
		{
			byte[] array = new byte[n];
			Array.Copy(all, At, array, 0, n);
			At += n;
			if (Big)
			{
				Array.Reverse(array);
			}
			return array;
		}

		public byte Byte()
		{
			return all[At++];
		}

		public int Int()
		{
			return BitConverter.ToInt32(Take(4), 0);
		}

		public long Long()
		{
			return BitConverter.ToInt64(Take(8), 0);
		}

		public float Float()
		{
			return BitConverter.ToSingle(Take(4), 0);
		}

		public int Short()
		{
			return BitConverter.ToUInt16(Take(2), 0);
		}

		public void Skip(int n)
		{
			At += n;
		}

		public void Even()
		{
			At = (At + 3) & -4;
		}

		public string Hex(int n)
		{
			return BitConverter.ToString(Take(n));
		}

		public string Text()
		{
			int num = Int();
			if (num < 0 || num > 4096 || At + num > all.Length)
			{
				throw new Exception("not the text that was expected");
			}
			string result = Encoding.UTF8.GetString(all, At, num);
			At += num;
			Even();
			return result;
		}

		public string Line()
		{
			int at = At;
			while (all[At] != 0)
			{
				At++;
			}
			return Encoding.UTF8.GetString(all, at, At++ - at);
		}
	}

	private static readonly Dictionary<string, string> Pages = (from p in "GG_Gruz_Mother=bestiary_big-bouncer_f|GG_Vengefly=bestiary_big-buzzer_f|GG_Vengefly_V=bestiary_big-buzzer_f|GG_Brooding_Mawlek=bestiary_mawlek_f|GG_False_Knight=bestiary_false-knight_f|GG_Failed_Champion=bestiary_false-knight_f|GG_Hornet_1=bestiary_hornet|GG_Hornet_2=bestiary_hornet|GG_Mega_Moss_Charger=bestiary_mega_moss_charger_f|GG_Flukemarm=bestiary__0057_fluke-mother|GG_Mantis_Lords=bestiary_mantis_lords_f|GG_Mantis_Lords_V=bestiary_mantis_lords_f|GG_Oblobbles=bestiary__0063_giant-fat-bee|GG_Hive_Knight=bestiary_hive_knight_f|GG_Broken_Vessel=bestiary_infected_knight_f|GG_Lost_Kin=bestiary_infected_knight_f|GG_Nosk=bestiary__0059_mimic-spider|GG_Nosk_Hornet=bestiary__0059_mimic-spider|GG_Collector=bestiary__0069_collector|GG_God_Tamer=bestiary__0067_lobster-lancer|GG_Crystal_Guardian=bestiary__0065_mega-beam-miner|GG_Crystal_Guardian_2=bestiary__0065_mega-beam-miner|GG_Uumuu=bestiary__0073_giant-jellyfish|GG_Traitor_Lord=bestiary__0061_traitor-lord|GG_Grey_Prince_Zote=bestiary_mighty_zote_full|GG_Mage_Knight=bestiary_mage_knight_f|GG_Soul_Master=bestiary_mage_lord_f|GG_Soul_Tyrant=bestiary_mage_lord_f|GG_Dung_Defender=bestiary__0005_dung-defender|GG_White_Defender=bestiary_White_Defender_full|GG_Watcher_Knights=bestiary_black_knight_f|GG_Ghost_No_Eyes=bestiary_ghosts__0006_no-eyes|GG_Ghost_Marmu=bestiary_ghosts__0005_marmu|GG_Ghost_Galien=bestiary_ghosts__0003_galien|GG_Ghost_Markoth=bestiary_ghosts__0004_markoth|GG_Ghost_Xero=bestiary_ghosts__0001_xero|GG_Ghost_Gorb=bestiary_ghosts__0000_brain-slug|GG_Ghost_Hu=bestiary_ghosts__0002_elderhu|GG_Nailmasters=bestiary_gg__0006_nailmasters|GG_Painter=bestiary_gg__0007_paintmaster|GG_Sly=bestiary_gg__0005_sage|GG_Hollow_Knight=bestiary_gg__0008_HK_prime|GG_Grimm=Bestiary_Grimm_boss|GG_Grimm_Nightmare=Bestiary_Grimm_Nightmare_boss|GG_Radiance=bestiary__0001_radiant_moth|Dream_Final_Boss=bestiary__0001_radiant_moth|Room_Final_Boss_Core=bestiary__0003_hollow-knight|Room_Colosseum_Bronze=bestiary__0049_zote|GG_Mighty_Zote=bestiary_mighty_zote_hopper_full".Split('|')
		select p.Split('=')).ToDictionary((string[] p) => p[0], (string[] p) => p[1]);

	private static Dictionary<string, Page>? pages;

	private static Texture2D? sheet;

	private static bool read;

	private const int Pictures = 213;

	private const int Sheets = 28;

	private const int Atlases = 687078895;

	public static Texture2D? Picture(string key)
	{
		if (!Pages.TryGetValue(key, out string value) || !OldGame.Here)
		{
			return null;
		}
		if (!read)
		{
			read = true;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			try
			{
				Read();
				Game.Log.LogInfo($"the old journal is open: {pages.Count} pages, {Time.realtimeSinceStartup - realtimeSinceStartup:F2} s");
			}
			catch (Exception ex)
			{
				pages = null;
				Game.Log.LogWarning("Hollow Knight's journal can't be read, so its bosses get a picture when they are met: " + ex.Message);
			}
		}
		if (pages == null || !sheet || !pages.TryGetValue(value, out Page value2))
		{
			return null;
		}
		return Paint.Print(key, sheet, value2.At, value2.On.Select((Vector2 o) => new Vector2(o.x / (float)sheet.width, o.y / (float)sheet.height)).ToArray(), value2.Order, mirror: false, 64f, trim: true);
	}

	public static void Close()
	{
		if ((bool)sheet)
		{
			UnityEngine.Object.Destroy(sheet);
		}
		sheet = null;
		pages = null;
		read = false;
	}

	public static bool Known(string made)
	{
		if (!made.StartsWith("2020.2"))
		{
			return made.StartsWith("6000.0");
		}
		return true;
	}

	public static string Made(string path)
	{
		using FileStream fileStream = File.OpenRead(path);
		return new Bytes(Part(fileStream, 48L, 64)).Line();
	}

	private static void Read()
	{
		string data = OldGame.Data;
		FileStream file = File.OpenRead(Path.Combine(data, "resources.assets"));
		try
		{
			Bytes bytes = new Bytes(Part(file, 0L, 48))
			{
				Big = true,
				At = 8
			};
			int num = bytes.Int();
			if (num < 22)
			{
				throw new Exception($"an older version of the game (file version {num})");
			}
			bytes.At = 20;
			int size = bytes.Int();
			bytes.Long();
			long num2 = bytes.Long();
			Bytes bytes2 = new Bytes(Part(file, 48L, size));
			string text = bytes2.Line();
			if (!Known(text))
			{
				throw new Exception("made with Unity " + text);
			}
			bytes2.Int();
			if (bytes2.Byte() != 0)
			{
				throw new Exception("comes with a description of itself");
			}
			int num3 = bytes2.Int();
			int[] array = new int[num3];
			for (int i = 0; i < num3; i++)
			{
				array[i] = bytes2.Int();
				bytes2.At += 3 + ((array[i] == 114) ? 32 : 16);
			}
			List<(long, long, int, int)> list = new List<(long, long, int, int)>();
			for (int num4 = bytes2.Int(); num4 > 0; num4--)
			{
				bytes2.Even();
				long item = bytes2.Long();
				long num5 = bytes2.Long();
				int item2 = bytes2.Int();
				int num6 = array[bytes2.Int()];
				if ((num6 == 28 || num6 == 213 || num6 == 687078895) ? true : false)
				{
					list.Add((item, num2 + num5, item2, num6));
				}
			}
			HashSet<string> hashSet = new HashSet<string>(Pages.Values);
			Dictionary<string, Bytes> dictionary = new Dictionary<string, Bytes>();
			long atlas = 0L;
			foreach (var item9 in list.Where(((long Id, long At, int Size, int Kind) t) => t.Kind == 213))
			{
				string text2 = new Bytes(Part(file, item9.Item2, Mathf.Min(item9.Item3, 100))).Text();
				if (hashSet.Contains(text2) && !dictionary.ContainsKey(text2))
				{
					dictionary[text2] = Open(item9);
				}
			}
			Dictionary<string, (string, Vector2[], int[])> dictionary2 = new Dictionary<string, (string, Vector2[], int[])>();
			foreach (var (key, bytes3) in dictionary.Select((KeyValuePair<string, Bytes> f) => (Key: f.Key, Value: f.Value)))
			{
				bytes3.Text();
				bytes3.At += 60;
				string item3 = bytes3.Hex(24);
				for (int num7 = bytes3.Int(); num7 > 0; num7--)
				{
					bytes3.Text();
				}
				bytes3.Int();
				atlas = bytes3.Long();
				bytes3.At += 24;
				for (int num8 = bytes3.Int(); num8 > 0; num8--)
				{
					bytes3.At += 12;
					bytes3.Text();
				}
				bytes3.Skip(bytes3.Int() * 48);
				int[] array2 = new int[bytes3.Int() / 2];
				for (int num9 = 0; num9 < array2.Length; num9++)
				{
					array2[num9] = bytes3.Short();
				}
				bytes3.Even();
				int num10 = bytes3.Int();
				bytes3.Skip(bytes3.Int() * 4);
				bytes3.Int();
				Vector2[] array3 = new Vector2[num10];
				for (int num11 = 0; num11 < num10; num11++)
				{
					array3[num11] = new Vector2(bytes3.Float(), bytes3.Float());
					bytes3.Float();
				}
				dictionary2[key] = (item3, array3, array2);
			}
			Bytes bytes4 = Open(list.First(((long Id, long At, int Size, int Kind) t) => t.Kind == 687078895 && t.Id == atlas));
			bytes4.Text();
			bytes4.Skip(bytes4.Int() * 12);
			for (int num12 = bytes4.Int(); num12 > 0; num12--)
			{
				bytes4.Text();
			}
			Dictionary<string, (long, Rect, Vector4, int)> dictionary3 = new Dictionary<string, (long, Rect, Vector4, int)>();
			for (int num13 = bytes4.Int(); num13 > 0; num13--)
			{
				string key2 = bytes4.Hex(24);
				bytes4.Int();
				long item4 = bytes4.Long();
				bytes4.At += 12;
				Rect item5 = new Rect(bytes4.Float(), bytes4.Float(), bytes4.Float(), bytes4.Float());
				bytes4.At += 16;
				Vector4 item6 = new Vector4(bytes4.Float(), bytes4.Float(), bytes4.Float(), bytes4.Float());
				bytes4.Float();
				int num14 = bytes4.Int();
				for (int num15 = bytes4.Int(); num15 > 0; num15--)
				{
					bytes4.At += 12;
					bytes4.Text();
				}
				dictionary3[key2] = (item4, item5, item6, (num14 >> 2) & 0xF);
			}
			pages = new Dictionary<string, Page>();
			long whole = 0L;
			foreach (var item10 in dictionary2.Select((KeyValuePair<string, (string Key, Vector2[] At, int[] Order)> o) => (Key: o.Key, Value: o.Value)))
			{
				string item7 = item10.Key;
				(string, Vector2[], int[]) item8 = item10.Value;
				if (!dictionary3.TryGetValue(item8.Item1, out (long Sheet, Rect Within, Vector4 Way, int Turn) place) || place.Turn > 3 || (whole != 0L && place.Sheet != whole))
				{
					continue;
				}
				whole = place.Sheet;
				pages[item7] = new Page
				{
					At = item8.Item2,
					Order = item8.Item3,
					On = item8.Item2.Select((Vector2 v) =>
					{
						float num16 = v.x * place.Way.x + place.Way.y;
						float num17 = v.y * place.Way.z + place.Way.w;
						if ((place.Turn & 1) != 0)
						{
							num16 = 2f * place.Within.center.x - num16;
						}
						if ((place.Turn & 2) != 0)
						{
							num17 = 2f * place.Within.center.y - num17;
						}
						return new Vector2(num16, num17);
					}).ToArray()
				};
			}
			Bytes bytes5 = Open(list.First(((long Id, long At, int Size, int Kind) t) => t.Kind == 28 && t.Id == whole));
			bytes5.Text();
			bytes5.At += (text.StartsWith("2020") ? 8 : 4);
			int width = bytes5.Int();
			int height = bytes5.Int();
			bytes5.At += 8;
			TextureFormat textureFormat = (TextureFormat)bytes5.Int();
			bytes5.At = bytes5.Length - 28;
			if (bytes5.Text() != "resources.assets.resS")
			{
				throw new Exception("the sheet isn't where it should be");
			}
			bytes5.At = bytes5.Length - 40;
			long at = bytes5.Long();
			int size2 = bytes5.Int();
			sheet = new Texture2D(width, height, textureFormat, mipChain: false)
			{
				hideFlags = HideFlags.DontSave,
				wrapMode = TextureWrapMode.Clamp
			};
			using FileStream fileStream = File.OpenRead(Path.Combine(data, "resources.assets.resS"));
			sheet.LoadRawTextureData(Part(fileStream, at, size2));
			sheet.Apply(updateMipmaps: false, makeNoLongerReadable: true);
		}
		finally
		{
			if (file != null)
			{
				((IDisposable)file).Dispose();
			}
		}
		Bytes Open((long Id, long At, int Size, int Kind) t)
		{
			return new Bytes(Part(file, t.At, t.Size));
		}
	}

	private static byte[] Part(Stream from, long at, int size)
	{
		if (size < 0 || at < 0 || at + size > from.Length)
		{
			throw new Exception("not the file that was expected");
		}
		byte[] array = new byte[size];
		from.Position = at;
		int num;
		for (int i = 0; i < size; i += num)
		{
			num = from.Read(array, i, size - i);
			if (num <= 0)
			{
				throw new EndOfStreamException();
			}
		}
		return array;
	}
}
