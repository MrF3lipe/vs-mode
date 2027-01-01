using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using HutongGames.PlayMaker;

namespace CrossBosses;

[HarmonyPatch]
internal static class NoArenaPages
{
	private static IEnumerable<MethodBase> TargetMethods()
	{
		return new MethodBase[3]
		{
			AccessTools.Method(typeof(EnemyDeathEffects), "RecordKillForJournal"),
			AccessTools.Method(typeof(CompleteJournalRecord), "OnEnter"),
			AccessTools.Method(typeof(CompleteJournalRecordV2), "OnEnter")
		};
	}

	private static bool Prefix(object __instance)
	{
		if (!Game.InArena)
		{
			return true;
		}
		(__instance as FsmStateAction)?.Finish();
		return false;
	}
}
