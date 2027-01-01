using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;

namespace CrossBosses;

[HarmonyPatch]
internal static class NoArenaSave
{
	private static MethodBase TargetMethod()
	{
		return AccessTools.GetDeclaredMethods(typeof(GameManager)).Single((MethodInfo m) => m.Name == "SaveGame" && m.GetParameters().Length == 4);
	}

	[HarmonyPriority(800)]
	private static bool Prefix(Action<bool> ogCallback)
	{
		if (!Game.InArena)
		{
			return true;
		}
		if (Native.Quitting && !Versus.On && Native.PutBackForSaving())
		{
			Game.Log.LogInfo("quitting during a trip: saving the player's own state");
			return true;
		}
		Game.Log.LogInfo("skipped a save");
		ogCallback?.Invoke(obj: true);
		return false;
	}
}
