using HarmonyLib;
using UnityEngine;

namespace CrossBosses;

[HarmonyPatch(typeof(KillOnContact), "Kill")]
internal static class NoDeadlyBoundary
{
	private static bool Prefix(GameObject obj)
	{
		if (Game.InHk)
		{
			return !obj.GetComponent<HealthManager>();
		}
		return true;
	}
}
