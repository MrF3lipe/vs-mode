using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace CrossBosses;

internal static class Between
{
	private sealed class Scaled
	{
		public readonly List<(float[] P, int W, int H)> Sizes = new List<(float[], int, int)>();
	}

	private const int Steps = 4;

	private static readonly (int X, int Y)[] Around = new (int, int)[8]
	{
		(1, 0),
		(-1, 0),
		(0, 1),
		(0, -1),
		(1, 1),
		(-1, 1),
		(1, -1),
		(-1, -1)
	};

	private static Scaled Scale(Color32[] from, int w, int h, int first)
	{
		float[] array = new float[w * h * 4];
		for (int i = 0; i < from.Length && i < w * h; i++)
		{
			Color32 color = from[i];
			float num = (float)(int)color.a / 255f;
			array[i * 4] = (float)(int)color.r / 255f * num;
			array[i * 4 + 1] = (float)(int)color.g / 255f * num;
			array[i * 4 + 2] = (float)(int)color.b / 255f * num;
			array[i * 4 + 3] = num;
		}
		while (first > 1)
		{
			array = Half(array, ref w, ref h);
			first /= 2;
		}
		Scaled scaled = new Scaled();
		scaled.Sizes.Add((array, w, h));
		while (scaled.Sizes.Count < 4 && Math.Min(w, h) > 12)
		{
			array = Half(array, ref w, ref h);
			scaled.Sizes.Add((array, w, h));
		}
		return scaled;
	}

	private static float[] Half(float[] p, ref int w, ref int h)
	{
		int num = (w + 1) / 2;
		int num2 = (h + 1) / 2;
		float[] array = new float[num * num2 * 4];
		for (int i = 0; i < num2; i++)
		{
			for (int j = 0; j < num; j++)
			{
				for (int k = 0; k < 4; k++)
				{
					float num3 = 0f;
					for (int l = 0; l < 2; l++)
					{
						for (int m = 0; m < 2; m++)
						{
							int num4 = j * 2 + m;
							int num5 = i * 2 + l;
							if (num4 < w && num5 < h)
							{
								num3 += p[(num5 * w + num4) * 4 + k];
							}
						}
					}
					array[(i * num + j) * 4 + k] = num3 / 4f;
				}
			}
		}
		w = num;
		h = num2;
		return array;
	}

	public static Vector2[][] Ways(Color32[][] all, int w, int h, int across, int up, bool round, int coarse)
	{
		Scaled[] s = new Scaled[all.Length];
		for (int i = 0; i < all.Length; i++)
		{
			s[i] = Scale(all[i], w, h, coarse);
		}
		int num = (round ? all.Length : (all.Length - 1));
		Vector2[][] ways = new Vector2[num][];
		Parallel.For(0, num, new ParallelOptions
		{
			MaxDegreeOfParallelism = Math.Max(1, Math.Min(3, Environment.ProcessorCount / 2))
		}, (int num2) =>
		{
			ways[num2] = Way(s[num2], s[(num2 + 1) % all.Length], (float)w / (float)across, (float)h / (float)up, across, up, coarse);
		});
		return ways;
	}

	private static Vector2[] Way(Scaled a, Scaled b, float cw, float ch, int across, int up, int coarse)
	{
		int nx = across + 1;
		int ny = up + 1;
		Vector2[] d = new Vector2[nx * ny];
		for (int num = a.Sizes.Count - 1; num >= 0; num--)
		{
			(float[], int, int) tuple = a.Sizes[num];
			float[] pa = tuple.Item1;
			int w = tuple.Item2;
			int h = tuple.Item3;
			float[] pb = b.Sizes[num].P;
			float one = coarse * (1 << num);
			float reach = Math.Max(2.5f, Math.Max(cw, ch) * 1.1f / one);
			int num2 = ((num == 0) ? 4 : 6);
			float stiff = 0.35f / (cw * ch);
			for (int i = 0; i < num2; i++)
			{
				float num3 = one * ((num != 0) ? ((float)((i >= 2) ? 1 : 2)) : ((i >= 2) ? 0.5f : 1f));
				bool flag = (i & 1) == 1;
				for (int j = 0; j < nx * ny; j++)
				{
					int num4 = (flag ? (nx * ny - 1 - j) : j);
					int x = num4 % nx;
					int y = num4 / nx;
					float px = (float)x * cw / one;
					float py = (float)y * ch / one;
					Vector2 vector = d[num4];
					Vector2 to = default;
					int beside = 0;
					for (int k = 0; k < 4; k++)
					{
						int num5 = x + Around[k].X;
						int num6 = y + Around[k].Y;
						if (num5 >= 0 && num6 >= 0 && num5 < nx && num6 < ny)
						{
							to += d[num6 * nx + num5];
							beside++;
						}
					}
					to /= (float)beside;
					Vector2 best = vector;
					float least = float.MaxValue;
					least = Cost(vector);
					if (least < 1E-05f && vector.x * vector.x + vector.y * vector.y < 0.01f)
					{
						continue;
					}
					Try(to);
					for (int l = 0; l < 4; l++)
					{
						int num7 = x + Around[l].X;
						int num8 = y + Around[l].Y;
						if (num7 >= 0 && num8 >= 0 && num7 < nx && num8 < ny)
						{
							Vector2 to2 = d[num8 * nx + num7];
							if (Math.Abs(to2.x - vector.x) + Math.Abs(to2.y - vector.y) > 0.1f)
							{
								Try(to2);
							}
						}
					}
					for (int m = 0; m < 8; m++)
					{
						Try(vector + new Vector2((float)Around[m].X * num3, (float)Around[m].Y * num3));
					}
					d[num4] = best;
					float Cost(Vector2 vector3)
					{
						float num9 = 0f;
						for (int n = 0; n < 4; n++)
						{
							int num10 = x + Around[n].X;
							int num11 = y + Around[n].Y;
							if (num10 >= 0 && num11 >= 0 && num10 < nx && num11 < ny)
							{
								Vector2 vector2 = vector3 - d[num11 * nx + num10];
								num9 += vector2.x * vector2.x + vector2.y * vector2.y;
							}
						}
						float num12 = stiff * num9 / (float)beside + 0.0004f * (vector3.x * vector3.x + vector3.y * vector3.y) / (cw * ch);
						if (!(num12 >= least))
						{
							return num12 + Differ(pa, pb, w, h, px, py, vector3.x / one / 2f, vector3.y / one / 2f, reach, least - num12);
						}
						return float.MaxValue;
					}
					void Try(Vector2 vector2)
					{
						float num9 = Cost(vector2);
						if (num9 < least)
						{
							least = num9;
							best = vector2;
						}
					}
				}
			}
		}
		return d;
	}

	private static float Differ(float[] a, float[] b, int w, int h, float x, float y, float dx, float dy, float reach, float limit)
	{
		float num = 0f;
		limit *= 49f;
		for (int i = -3; i <= 3; i++)
		{
			for (int j = -3; j <= 3; j++)
			{
				float num2 = (float)j * reach / 3f;
				float num3 = (float)i * reach / 3f;
				num += Off(a, b, w, h, x + num2 - dx, y + num3 - dy, x + num2 + dx, y + num3 + dy);
			}
			if (num > limit)
			{
				break;
			}
		}
		return num / 49f;
	}

	private static float Off(float[] a, float[] b, int w, int h, float x0, float y0, float x1, float y1)
	{
		Spread(w, h, x0, y0, out var a2, out var b2, out var c, out var d, out var u, out var v);
		Spread(w, h, x1, y1, out var a3, out var b3, out var c2, out var d2, out var u2, out var v2);
		float num = 0f;
		for (int i = 0; i < 4; i++)
		{
			float num2 = (At(a, a2 + i) * (1f - u) + At(a, b2 + i) * u) * (1f - v) + (At(a, c + i) * (1f - u) + At(a, d + i) * u) * v;
			float num3 = (At(b, a3 + i) * (1f - u2) + At(b, b3 + i) * u2) * (1f - v2) + (At(b, c2 + i) * (1f - u2) + At(b, d2 + i) * u2) * v2;
			num += (num2 - num3) * (num2 - num3);
		}
		return num;
	}

	private static float At(float[] p, int i)
	{
		if (i >= 0)
		{
			return p[i];
		}
		return 0f;
	}

	private static void Spread(int w, int h, float x, float y, out int a, out int b, out int c, out int d, out float u, out float v)
	{
		x -= 0.5f;
		y -= 0.5f;
		int num = (int)Math.Floor(x);
		int num2 = (int)Math.Floor(y);
		u = x - (float)num;
		v = y - (float)num2;
		bool flag = num >= 0 && num < w;
		bool flag2 = num + 1 >= 0 && num + 1 < w;
		bool flag3 = num2 >= 0 && num2 < h;
		bool flag4 = num2 + 1 >= 0 && num2 + 1 < h;
		int num3 = (num2 * w + num) * 4;
		int num4 = -1048576;
		a = ((flag & flag3) ? num3 : num4);
		b = ((flag2 & flag3) ? (num3 + 4) : num4);
		c = ((flag & flag4) ? (num3 + w * 4) : num4);
		d = ((flag2 & flag4) ? (num3 + w * 4 + 4) : num4);
	}
}
