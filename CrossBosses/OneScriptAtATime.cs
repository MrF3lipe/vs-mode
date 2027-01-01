using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using HarmonyLib;
using HutongGames.PlayMaker;

namespace CrossBosses;

[HarmonyPatch]
internal static class OneScriptAtATime
{
	private static readonly object gate = new object();

	private static IEnumerable<MethodBase> TargetMethods()
	{
		return AccessTools.GetDeclaredMethods(typeof(ActionData)).Where((MethodInfo m) =>
		{
			string name = m.Name;
			return (name == "LoadActions" || name == "SaveActions") ? true : false;
		}).Cast<MethodBase>();
	}

	[HarmonyPriority(800)]
	private static void Prefix()
	{
		Monitor.Enter(gate);
	}

	private static void Finalizer()
	{
		Monitor.Exit(gate);
	}
}
