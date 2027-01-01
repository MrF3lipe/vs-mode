using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace CrossBosses;

[HarmonyPatch]
internal static class ScenerySafety
{
	private static readonly HashSet<string> Told = new HashSet<string>();

	private static IEnumerable<MethodBase> TargetMethods()
	{
		yield return typeof(Breakable).GetMethod("Hit", new Type[1] { typeof(HitInstance) });
		yield return typeof(GrassCut).GetMethod("Cut", new Type[1] { typeof(Collider2D) });
	}

	private static Exception? Finalizer(Exception? __exception, MonoBehaviour __instance)
	{
		if (__exception == null || !Game.InHk)
		{
			return __exception;
		}
		if (Told.Add(__instance.name))
		{
			Game.Log.LogWarning($"{__instance.GetType().Name} {__instance.name} still fails when struck: {__exception}");
		}
		return null;
	}
}
