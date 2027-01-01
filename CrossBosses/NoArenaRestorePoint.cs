using System;
using HarmonyLib;

namespace CrossBosses;

[HarmonyPatch(typeof(GameManager), "CreateRestorePoint", new Type[]
{
	typeof(int),
	typeof(AutoSaveName),
	typeof(Action<bool>)
})]
internal static class NoArenaRestorePoint
{
	private static bool Prefix(Action<bool>? callback)
	{
		if (!Game.InArena)
		{
			return true;
		}
		Game.Log.LogInfo("skipped a restore point");
		callback?.Invoke(obj: true);
		return false;
	}
}
