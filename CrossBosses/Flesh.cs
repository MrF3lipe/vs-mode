using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using GlobalEnums;
using UnityEngine;

namespace CrossBosses;

internal static class Flesh
{
	private static Dictionary<string, Dictionary<string, Vector4>>? all;

	private static Dictionary<string, Vector4>? areas;

	private static string of = "";

	private static BoxCollider2D? box;

	private static Vector4 last;

	private static Rect now;

	private static float push = -1f;

	private static readonly Dictionary<string, float> tall = new Dictionary<string, float>();

	private static GameObject? by;

	internal static Action<Vector2>? Hit;

	public static Rect? Now
	{
		get
		{
			if (!Shell.Worn || areas == null || !(now.width > 0f))
			{
				return null;
			}
			return now;
		}
	}

	private static Dictionary<string, Vector4>? Of(string key)
	{
		if (all == null)
		{
			all = new Dictionary<string, Dictionary<string, Vector4>>();
			using Stream stream = typeof(Flesh).Assembly.GetManifestResourceStream("CrossBosses.areas.txt");
			if (stream == null)
			{
				Game.Log.LogError("the table of hit areas is missing");
				return null;
			}
			using StreamReader streamReader = new StreamReader(stream);
			Dictionary<string, Vector4> dictionary = null;
			while (true)
			{
				string text = streamReader.ReadLine();
				if (text == null)
				{
					break;
				}
				if (text.StartsWith("= "))
				{
					string[] array = text.Split(' ');
					dictionary = (all[array[1]] = new Dictionary<string, Vector4>());
					tall[array[1]] = F(array[2]);
					continue;
				}
				string[] array2 = text.Split(' ');
				int num = array2.Length;
				if (num > 4 && dictionary != null)
				{
					dictionary[string.Join(" ", array2, 0, num - 4)] = new Vector4(F(array2[num - 4]), F(array2[num - 3]), F(array2[num - 2]), F(array2[num - 1]));
				}
			}
		}
		if (!all.TryGetValue(key, out Dictionary<string, Vector4> value))
		{
			return null;
		}
		return value;
		static float F(string x)
		{
			return float.Parse(x, CultureInfo.InvariantCulture);
		}
	}

	public static float Tall(string key)
	{
		Of(key);
		if (!tall.TryGetValue(key, out var value))
		{
			return 0f;
		}
		return value;
	}

	private static Vector4? Area(string key, tk2dBaseSprite? look)
	{
		if ((bool)look)
		{
			tk2dSpriteDefinition currentSprite = look.CurrentSprite;
			if (currentSprite != null)
			{
				Dictionary<string, Vector4> dictionary = Of(key);
				if (dictionary != null && dictionary.TryGetValue(currentSprite.name, out var value))
				{
					return value;
				}
			}
		}
		return null;
	}

	public static float Half(Shell s, tk2dBaseSprite look)
	{
		Vector4? vector = Area(s.Who.Key, look);
		float num;
		if (vector.HasValue)
		{
			Vector4 valueOrDefault = vector.GetValueOrDefault();
			num = (valueOrDefault.z - valueOrDefault.x) / 2f;
		}
		else
		{
			num = 0.4f;
		}
		return num * Mathf.Abs(look.transform.lossyScale.y);
	}

	public static void Follow(Shell s, tk2dBaseSprite look, bool ground)
	{
		HeroController silentInstance = HeroController.SilentInstance;
		if (!silentInstance || !silentInstance.heroBox)
		{
			return;
		}
		if (!box || box.gameObject != silentInstance.heroBox.gameObject)
		{
			box = silentInstance.heroBox.GetComponent<BoxCollider2D>();
		}
		if (of != s.Who.Key)
		{
			of = s.Who.Key;
			areas = Of(of);
			last = default;
			Dictionary<string, Vector4> dictionary = areas;
			if (dictionary != null && dictionary.Count > 0)
			{
				last = dictionary.First().Value;
			}
			Push(silentInstance, s.From.Push);
		}
		if (areas != null && (bool)box)
		{
			Vector4? vector = Area(of, look);
			if (vector.HasValue)
			{
				Vector4 valueOrDefault = vector.GetValueOrDefault();
				last = valueOrDefault;
			}
			Transform transform = s.transform;
			float f = transform.eulerAngles.z * (MathF.PI / 180f);
			Vector2 vector2 = transform.TransformPoint((last.x + last.z) / 2f, (last.y + last.w) / 2f, 0f);
			Vector2 vector3 = Vector2.Scale(new Vector2(last.z - last.x, last.w - last.y), new Vector2(Mathf.Abs(transform.lossyScale.x), Mathf.Abs(transform.lossyScale.y)));
			float num = Mathf.Abs(Mathf.Cos(f));
			float num2 = Mathf.Abs(Mathf.Sin(f));
			float num3 = 1f - 0.7f * num * num2;
			vector3 = new Vector2(vector3.x * num + vector3.y * num2, vector3.x * num2 + vector3.y * num) * num3;
			Rect rect = new Rect(vector2 - vector3 / 2f, vector3);
			float num4 = silentInstance.GetComponent<BoxCollider2D>().bounds.min.y + 0.04f;
			if (ground)
			{
				rect.yMin = Mathf.Min(num4, rect.yMax - 0.5f);
			}
			if (Sizes.Silksong && s.From.Stands > 0f)
			{
				rect.yMax = Mathf.Max(rect.yMax, ground ? (num4 + s.From.Stands) : (rect.yMax + 0.35f));
			}
			now = rect;
			Vector2 vector4 = box.transform.InverseTransformPoint(rect.min);
			Vector2 vector5 = box.transform.InverseTransformPoint(rect.max);
			Vector2 vector6 = (vector4 + vector5) / 2f;
			Vector2 vector7 = new Vector2(Mathf.Abs(vector5.x - vector4.x), Mathf.Abs(vector5.y - vector4.y));
			if ((box.offset - vector6).sqrMagnitude > 0.0004f)
			{
				box.offset = vector6;
			}
			if ((box.size - vector7).sqrMagnitude > 0.0004f)
			{
				box.size = vector7;
			}
		}
	}

	private static void Push(HeroController hero, float part)
	{
		if (push < 0f)
		{
			push = hero.RECOIL_VELOCITY;
		}
		hero.RECOIL_VELOCITY = push * part;
	}

	public static void Restore()
	{
		of = "";
		areas = null;
		now = default;
		HeroController silentInstance = HeroController.SilentInstance;
		if (!silentInstance)
		{
			push = -1f;
			return;
		}
		if (push >= 0f)
		{
			silentInstance.RECOIL_VELOCITY = push;
		}
		push = -1f;
		if ((bool)silentInstance.heroBox)
		{
			BoxCollider2D component = silentInstance.heroBox.GetComponent<BoxCollider2D>();
			if ((object)component != null && (bool)component)
			{
				bool enabled = component.enabled;
				silentInstance.heroBox.HeroBoxNormal();
				component.enabled = enabled;
			}
		}
	}

	internal static void From(GameObject? who)
	{
		by = who;
	}

	internal static Vector3 Met(Transform hero)
	{
		Rect? rect = Now;
		if (rect.HasValue)
		{
			Rect valueOrDefault = rect.GetValueOrDefault();
			Vector2 obj = valueOrDefault.center;
			if ((bool)by)
			{
				Collider2D collider2D = by.GetComponentsInChildren<Collider2D>().FirstOrDefault((Collider2D c) => c.enabled);
				if ((object)collider2D != null)
				{
					Vector2 vector = collider2D.bounds.ClosestPoint(new Vector3(obj.x, obj.y, collider2D.bounds.center.z));
					obj = new Vector2(Mathf.Clamp(vector.x, valueOrDefault.xMin + valueOrDefault.width * 0.1f, valueOrDefault.xMax - valueOrDefault.width * 0.1f), Mathf.Clamp(vector.y, valueOrDefault.yMin + valueOrDefault.height * 0.15f, valueOrDefault.yMax - valueOrDefault.height * 0.12f));
				}
			}
			Hit?.Invoke(obj);
			return new Vector3(obj.x, obj.y, hero.position.z);
		}
		Hit?.Invoke(hero.position);
		return hero.position;
	}

	internal static bool Touches(GameObject what)
	{
		DamageHero component = default;
		bool flag = !Now.HasValue || !what.TryGetComponent<DamageHero>(out component);
		if (!flag)
		{
			bool flag2;
			switch (component.hazardType)
			{
			case HazardType.SPIKES:
			case HazardType.ACID:
			case HazardType.LAVA:
			case HazardType.PIT:
			case HazardType.COAL:
			case HazardType.SINK:
			case HazardType.RESPAWN_PIT:
			case HazardType.COAL_SPIKES:
				flag2 = true;
				break;
			default:
				flag2 = false;
				break;
			}
			flag = !flag2;
		}
		if (flag)
		{
			return true;
		}
		BoxCollider2D feet = HeroController.instance.GetComponent<BoxCollider2D>();
		return what.GetComponents<Collider2D>().Any((Collider2D c) =>
		{
			if (c.enabled)
			{
				ColliderDistance2D colliderDistance2D = feet.Distance(c);
				if (colliderDistance2D.isValid)
				{
					return colliderDistance2D.distance < 0.3f;
				}
				return false;
			}
			return false;
		});
	}
}
