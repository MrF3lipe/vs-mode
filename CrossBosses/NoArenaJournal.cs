using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;

namespace CrossBosses;

[HarmonyPatch]
internal static class NoArenaJournal
{
	private static IEnumerable<MethodBase> TargetMethods()
	{
		return from m in typeof(EnemyJournalManager).GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.Public)
			where m.Name == "RecordKill" && m.ReturnType == typeof(void)
			select m;
	}

	private static bool Prefix()
	{
		return !Game.InArena;
	}
}
