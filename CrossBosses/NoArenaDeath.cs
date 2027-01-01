using System.Collections;
using System.Linq;
using System.Reflection;
using HarmonyLib;

namespace CrossBosses;

[HarmonyPatch]
internal static class NoArenaDeath
{
	private static MethodBase TargetMethod()
	{
		return AccessTools.GetDeclaredMethods(typeof(HeroController)).Single((MethodInfo m) => m.Name == "Die" && m.ReturnType == typeof(IEnumerator));
	}

	private static bool Prefix(HeroController __instance, ref IEnumerator __result)
	{
		if (!Game.InArena && !Game.Instance.HealOnReturn)
		{
			return true;
		}
		__result = Lost(Shell.Worn ? Shell.Worn.Who.Name : "Hornet");
		return false;
	}

	internal static IEnumerator Lost(string who)
	{
		Game.Instance.HealOnReturn = true;
		if (!Defeat.Now && !Game.Instance.Leaving)
		{
			Game.Instance.StartCoroutine(Defeat.Fall(who));
		}
		yield break;
	}
}
