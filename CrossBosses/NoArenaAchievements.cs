using System;
using HarmonyLib;

namespace CrossBosses;

[HarmonyPatch(typeof(GameManager), "AwardAchievement", new Type[] { typeof(string) })]
internal static class NoArenaAchievements
{
	private static bool Prefix()
	{
		return !Game.InArena;
	}
}
