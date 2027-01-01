using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using HarmonyLib;
using UnityEngine;

namespace CrossBosses;

internal class Anatomy
{
	public Bounds? Box;

	public string Boxes = "";

	public string Push = "";

	public string Sparks = "";

	public static Anatomy Read(GameObject body)
	{
		Anatomy anatomy = new Anatomy();
		Collider2D[] components = body.GetComponents<Collider2D>();
		foreach (Collider2D collider2D in components)
		{
			Vector2 vector;
			Vector2 vector2;
			if (!(collider2D is BoxCollider2D boxCollider2D))
			{
				if (!(collider2D is PolygonCollider2D polygonCollider2D) || polygonCollider2D.points.Length == 0)
				{
					Vector2 zero = Vector2.zero;
					Vector2 zero2 = Vector2.zero;
					vector = zero2;
					vector2 = zero;
				}
				else
				{
					Vector2 vector3 = new Vector2(polygonCollider2D.points.Min((Vector2 v) => v.x), polygonCollider2D.points.Min((Vector2 v) => v.y)) + polygonCollider2D.offset;
					Vector2 zero2 = new Vector2(polygonCollider2D.points.Max((Vector2 v) => v.x), polygonCollider2D.points.Max((Vector2 v) => v.y)) + polygonCollider2D.offset;
					vector = zero2;
					vector2 = vector3;
				}
			}
			else
			{
				Vector2 vector4 = boxCollider2D.offset - boxCollider2D.size / 2f;
				Vector2 zero2 = boxCollider2D.offset + boxCollider2D.size / 2f;
				vector = zero2;
				vector2 = vector4;
			}
			Anatomy anatomy2 = anatomy;
			anatomy2.Boxes = anatomy2.Boxes + ((anatomy.Boxes == "") ? "" : "; ") + collider2D.GetType().Name + " " + (collider2D.isTrigger ? "trigger" : "solid") + " " + (collider2D.enabled ? "on" : "off") + " " + F(vector2.x) + " " + F(vector2.y) + " " + F(vector.x) + " " + F(vector.y);
			if (!anatomy.Box.HasValue && collider2D is BoxCollider2D)
			{
				Bounds value = default;
				value.SetMinMax(vector2, vector);
				anatomy.Box = value;
			}
		}
		foreach (MonoBehaviour c in from monoBehaviour in body.GetComponents<MonoBehaviour>()
			where (bool)monoBehaviour && (monoBehaviour.GetType().Name == "Recoil" || monoBehaviour.GetType().Name.Contains("HitEffects") || monoBehaviour.GetType().Name.Contains("EnemyEffects") || monoBehaviour.GetType().Name == "HealthManager")
			select monoBehaviour)
		{
			IEnumerable<FieldInfo> source = from f in AccessTools.GetDeclaredFields(c.GetType())
				where !f.IsStatic && (f.FieldType == typeof(float) || f.FieldType == typeof(bool) || f.FieldType == typeof(int) || f.FieldType == typeof(Vector3) || f.FieldType == typeof(Vector2))
				select f;
			string text = c.GetType().Name + ": " + string.Join(" ", from f in source
				where c.GetType().Name != "HealthManager" || f.Name.Contains("ffect") || f.Name.Contains("ecoil")
				select f.Name + "=" + Convert.ToString(f.GetValue(c), CultureInfo.InvariantCulture));
			if (c.GetType().Name == "Recoil")
			{
				anatomy.Push = text;
			}
			else
			{
				anatomy.Sparks = anatomy.Sparks + text + " | ";
			}
		}
		return anatomy;
	}

	internal static string F(float x)
	{
		return x.ToString("0.###", CultureInfo.InvariantCulture);
	}

	private static string Q(string s)
	{
		return "\"" + s.Replace("\\", "\\\\").Replace("\"", "'").Replace("\n", " ") + "\"";
	}

	public static string Export(string folder, string name, tk2dSpriteAnimator look, string more)
	{
		StringBuilder stringBuilder = new StringBuilder("{" + more + ",\"per\":" + 24 + ",\"clips\":[");
		Dictionary<(int, int), int> dictionary = new Dictionary<(int, int), int>();
		List<string> list = new List<string>();
		long num = 0L;
		bool flag = true;
		Material material = new Material(Shader.Find("Sprites/Default"));
		using FileStream fileStream = File.Create(Path.Combine(folder, "anatomy_" + name + ".bin"));
		foreach (tk2dSpriteAnimationClip item in look.Library.clips.Where((tk2dSpriteAnimationClip c) =>
		{
			if (c != null && !string.IsNullOrEmpty(c.name))
			{
				tk2dSpriteAnimationFrame[] frames2 = c.frames;
				if (frames2 != null)
				{
					return frames2.Length > 0;
				}
				return false;
			}
			return false;
		}))
		{
			List<int> list2 = new List<int>();
			tk2dSpriteAnimationFrame[] frames = item.frames;
			foreach (tk2dSpriteAnimationFrame tk2dSpriteAnimationFrame2 in frames)
			{
				if (!tk2dSpriteAnimationFrame2.spriteCollection)
				{
					continue;
				}
				tk2dSpriteCollectionData inst = tk2dSpriteAnimationFrame2.spriteCollection.inst;
				if ((object)inst == null || !inst || tk2dSpriteAnimationFrame2.spriteId < 0 || tk2dSpriteAnimationFrame2.spriteId >= inst.spriteDefinitions.Length)
				{
					continue;
				}
				(int, int) key = (inst.GetInstanceID(), tk2dSpriteAnimationFrame2.spriteId);
				tk2dSpriteDefinition tk2dSpriteDefinition2;
				float num3;
				float num5;
				int num7;
				int num8;
				byte[] rawTextureData;
				object obj;
				if (!dictionary.TryGetValue(key, out var value))
				{
					tk2dSpriteDefinition2 = inst.spriteDefinitions[tk2dSpriteAnimationFrame2.spriteId];
					Vector3[] positions = tk2dSpriteDefinition2.positions;
					if (positions == null || positions.Length <= 0)
					{
						continue;
					}
					Material material2 = (tk2dSpriteDefinition2.materialInst ? tk2dSpriteDefinition2.materialInst : tk2dSpriteDefinition2.material);
					if (!material2 || !material2.mainTexture)
					{
						continue;
					}
					num3 = tk2dSpriteDefinition2.positions.Min((Vector3 p) => p.x);
					float num4 = tk2dSpriteDefinition2.positions.Max((Vector3 p) => p.x);
					num5 = tk2dSpriteDefinition2.positions.Min((Vector3 p) => p.y);
					float num6 = tk2dSpriteDefinition2.positions.Max((Vector3 p) => p.y);
					num7 = Mathf.CeilToInt((num4 - num3) * 24f) + 2;
					num8 = Mathf.CeilToInt((num6 - num5) * 24f) + 2;
					if (num7 > 1500 || num8 > 1500)
					{
						continue;
					}
					RenderTexture temporary = RenderTexture.GetTemporary(num7, num8, 0, RenderTextureFormat.ARGB32);
					RenderTexture active = RenderTexture.active;
					RenderTexture.active = temporary;
					GL.Clear(clearDepth: true, clearColor: true, Color.clear);
					GL.PushMatrix();
					GL.LoadPixelMatrix(0f, num7, 0f, num8);
					material.mainTexture = material2.mainTexture;
					material.SetPass(0);
					GL.Begin(4);
					GL.Color(Color.white);
					int[] indices = tk2dSpriteDefinition2.indices;
					foreach (int num10 in indices)
					{
						GL.TexCoord(tk2dSpriteDefinition2.uvs[num10]);
						GL.Vertex3((tk2dSpriteDefinition2.positions[num10].x - num3) * 24f + 1f, (tk2dSpriteDefinition2.positions[num10].y - num5) * 24f + 1f, 0f);
					}
					GL.End();
					GL.PopMatrix();
					Texture2D texture2D = new Texture2D(num7, num8, TextureFormat.RGBA32, mipChain: false);
					texture2D.ReadPixels(new Rect(0f, 0f, num7, num8), 0, 0);
					rawTextureData = texture2D.GetRawTextureData();
					fileStream.Write(rawTextureData, 0, rawTextureData.Length);
					UnityEngine.Object.DestroyImmediate(texture2D);
					RenderTexture.active = active;
					RenderTexture.ReleaseTemporary(temporary);
					if (tk2dSpriteDefinition2.colliderType == tk2dSpriteDefinition.ColliderType.Box)
					{
						Vector3[] colliderVertices = tk2dSpriteDefinition2.colliderVertices;
						if (colliderVertices != null && colliderVertices.Length >= 2)
						{
							obj = "[[" + F(colliderVertices[0].x - colliderVertices[1].x) + "," + F(colliderVertices[0].y - colliderVertices[1].y) + "," + F(colliderVertices[0].x + colliderVertices[1].x) + "," + F(colliderVertices[0].y - colliderVertices[1].y) + "," + F(colliderVertices[0].x + colliderVertices[1].x) + "," + F(colliderVertices[0].y + colliderVertices[1].y) + "," + F(colliderVertices[0].x - colliderVertices[1].x) + "," + F(colliderVertices[0].y + colliderVertices[1].y) + "]]";
							goto IL_05ee;
						}
					}
					tk2dCollider2DData[] polygonCollider2D = tk2dSpriteDefinition2.polygonCollider2D;
					obj = ((polygonCollider2D != null && polygonCollider2D.Length > 0) ? ("[" + string.Join(",", polygonCollider2D.Select((tk2dCollider2DData s) => "[" + string.Join(",", s.points.Select((Vector2 p) => F(p.x) + "," + F(p.y))) + "]")) + "]") : "[]");
					goto IL_05ee;
				}
				goto IL_068e;
				IL_05ee:
				string text = (string)obj;
				int num9 = (dictionary[key] = list.Count);
				value = num9;
				list.Add($"{{\"n\":{Q(tk2dSpriteDefinition2.name)},\"at\":{num},\"w\":{num7},\"h\":{num8},\"x\":{F(num3 - 1f / 24f)},\"y\":{F(num5 - 1f / 24f)},\"type\":{Q(tk2dSpriteDefinition2.colliderType.ToString())},\"area\":{text}}}");
				num += rawTextureData.Length;
				goto IL_068e;
				IL_068e:
				list2.Add(value);
			}
			stringBuilder.Append((flag ? "" : ",") + "{\"n\":" + Q(item.name) + ",\"fps\":" + F(item.fps) + ",\"wrap\":" + Q(item.wrapMode.ToString()) + ",\"f\":[" + string.Join(",", list2) + "]}");
			flag = false;
		}
		stringBuilder.Append("],\"sprites\":[" + string.Join(",\n", list) + "]}");
		File.WriteAllText(Path.Combine(folder, "anatomy_" + name + ".json"), stringBuilder.ToString());
		UnityEngine.Object.Destroy(material);
		return $"{list.Count} pictures of {name}";
	}

	internal string Json(Costume? c)
	{
		return "\"boxes\":" + Q(Boxes) + ",\"push\":" + Q(Push) + ",\"sparks\":" + Q(Sparks) + ((c != null) ? (",\"size\":" + F(c.Size) + ",\"feet\":" + F(c.Whole) + ",\"right\":" + (c.DrawnRight ? "true" : "false") + ",\"stance\":" + Q(c.Stance)) : ",\"size\":1");
	}
}
