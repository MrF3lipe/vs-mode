using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using HutongGames.PlayMaker;

namespace CrossBosses;

[HarmonyPatch]
internal static class NoArenaProgress
{
	private static readonly string[] Prefixes = new string[5] { "SetPlayerData", "IncrementPlayerData", "DecrementPlayerData", "PlayerDataIntAdd", "RecordJournalKill" };

	private static IEnumerable<MethodBase> TargetMethods()
	{
		return from t in AllTypes()
			where Prefixes.Any((string p) => t.Name.StartsWith(p)) && !t.IsAbstract && !t.ContainsGenericParameters && typeof(FsmStateAction).IsAssignableFrom(t)
			select t.GetMethod("OnEnter", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public) into m
			where m != null
			select m;
	}

	private static IEnumerable<Type> AllTypes()
	{
		try
		{
			return typeof(GameManager).Assembly.GetTypes();
		}
		catch (ReflectionTypeLoadException ex)
		{
			return ex.Types.Where((Type t) => t != null);
		}
	}

	private static bool Prefix(FsmStateAction __instance)
	{
		if (!__instance.Owner || !Fights.Has(__instance.Owner.scene.name))
		{
			return true;
		}
		__instance.Finish();
		return false;
	}
}
