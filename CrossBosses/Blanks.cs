using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace CrossBosses;

internal static class Blanks
{
	private static readonly Dictionary<Type, FieldInfo[]> Known = new Dictionary<Type, FieldInfo[]>();

	private static readonly HashSet<string> Filled = new HashSet<string>();

	public static void Fill(Scene scene)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		Filled.Clear();
		int num = 0;
		foreach (MonoBehaviour item in scene.GetRootGameObjects().SelectMany((GameObject r) => r.GetComponentsInChildren<MonoBehaviour>(includeInactive: true)))
		{
			if ((bool)item)
			{
				num++;
				Fill(item, 0);
			}
		}
		MonoBehaviour[] array = Resources.FindObjectsOfTypeAll<MonoBehaviour>();
		foreach (MonoBehaviour monoBehaviour in array)
		{
			if ((bool)monoBehaviour && !monoBehaviour.gameObject.scene.IsValid())
			{
				num++;
				Fill(monoBehaviour, 0);
			}
		}
		Game.Log.LogInfo(string.Format("filled missing settings in {0} ms over {1} parts: {2}", stopwatch.ElapsedMilliseconds, num, string.Join(", ", Filled.OrderBy((string f) => f).Take(60))));
	}

	private static void Fill(object target, int depth)
	{
		FieldInfo[] array = Fields(target.GetType());
		foreach (FieldInfo fieldInfo in array)
		{
			object obj = fieldInfo.GetValue(target);
			if (obj == null)
			{
				obj = Empty(fieldInfo.FieldType);
				if (obj == null)
				{
					continue;
				}
				fieldInfo.SetValue(target, obj);
				if (fieldInfo.FieldType != typeof(string))
				{
					Filled.Add(fieldInfo.DeclaringType.Name + "." + fieldInfo.Name);
				}
			}
			if (depth < 3 && IsGroup(fieldInfo.FieldType))
			{
				Fill(obj, depth + 1);
			}
		}
	}

	private static object? Empty(Type t)
	{
		if (t == typeof(string))
		{
			return "";
		}
		if (t.IsArray)
		{
			return Array.CreateInstance(t.GetElementType(), 0);
		}
		try
		{
			return Activator.CreateInstance(t, nonPublic: true);
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static FieldInfo[] Fields(Type type)
	{
		if (Known.TryGetValue(type, out FieldInfo[] value))
		{
			return value;
		}
		List<FieldInfo> list = new List<FieldInfo>();
		Type type2 = type;
		while (type2 != null && type2 != typeof(MonoBehaviour) && type2 != typeof(object) && Ours(type2))
		{
			list.AddRange(from f in type2.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
				where !f.IsInitOnly && !f.IsNotSerialized && (f.IsPublic || f.IsDefined(typeof(SerializeField), inherit: false)) && !f.IsDefined(typeof(SerializeReference), inherit: false) && Stored(f.FieldType)
				select f);
			type2 = type2.BaseType;
		}
		return Known[type] = list.ToArray();
	}

	private static bool Ours(Type t)
	{
		string name = t.Assembly.GetName().Name;
		if ((name == "Assembly-CSharp" || name == "TeamCherry.SharedUtils") ? true : false)
		{
			return !(t.Namespace ?? "").StartsWith("HutongGames");
		}
		return false;
	}

	private static bool Stored(Type t)
	{
		if (t == typeof(string))
		{
			return true;
		}
		if (t.IsArray)
		{
			if (t.GetArrayRank() == 1)
			{
				return Simple(t.GetElementType());
			}
			return false;
		}
		if (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(List<>))
		{
			return Simple(t.GetGenericArguments()[0]);
		}
		if (!(t == typeof(AnimationCurve)) && !(t == typeof(Gradient)) && !IsGroup(t))
		{
			if (typeof(UnityEventBase).IsAssignableFrom(t))
			{
				return !t.IsAbstract;
			}
			return false;
		}
		return true;
	}

	private static bool Simple(Type t)
	{
		if (!t.IsPrimitive && !t.IsEnum && !(t == typeof(string)) && !typeof(UnityEngine.Object).IsAssignableFrom(t) && (!t.IsValueType || !(t.Namespace ?? "").StartsWith("UnityEngine")))
		{
			if (t.IsSerializable && !t.IsAbstract && Ours(t))
			{
				return !typeof(IEnumerable).IsAssignableFrom(t);
			}
			return false;
		}
		return true;
	}

	private static bool IsGroup(Type t)
	{
		if (t.IsClass && t.IsSerializable && !t.IsAbstract && Ours(t) && !typeof(UnityEngine.Object).IsAssignableFrom(t))
		{
			return !typeof(Delegate).IsAssignableFrom(t);
		}
		return false;
	}
}
