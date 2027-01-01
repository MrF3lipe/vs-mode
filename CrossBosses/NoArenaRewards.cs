using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;

namespace CrossBosses;

[HarmonyPatch]
internal static class NoArenaRewards
{
	private static IEnumerable<MethodBase> TargetMethods()
	{
		return from m in ((IEnumerable<string>)new string[4] { "AwardAchievementToPlayer", "UpdateAchievementProgress", "QueueAchievement", "QueueAchievementProgress" }).Select((Func<string, MethodBase>)((string n) => typeof(AchievementHandler).GetMethod(n)))
			where m != null
			select m;
	}

	private static bool Prefix()
	{
		return !Game.InArena;
	}
}
