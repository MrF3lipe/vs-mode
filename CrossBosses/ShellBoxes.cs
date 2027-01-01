using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;

namespace CrossBosses;

[HarmonyPatch]
internal static class ShellBoxes
{
	private static IEnumerable<MethodBase> TargetMethods()
	{
		return from n in new string[2] { "UpdateCollider", "CreateCollider" }
			select AccessTools.Method(typeof(tk2dBaseSprite), n) into m
			where m != null
			select m;
	}

	private static bool Prefix(tk2dBaseSprite __instance)
	{
		return !__instance.GetComponent<Shell>();
	}
}
