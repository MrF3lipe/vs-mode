using GlobalEnums;
using HarmonyLib;
using UnityEngine;

namespace CrossBosses;

[HarmonyPatch(typeof(HeroController), "TakeDamage")]
internal static class ShellHits
{
	[HarmonyPriority(600)]
	private static bool Prefix(GameObject go, HazardType hazardType)
	{
		if ((bool)Shell.Worn)
		{
			return !Shell.Worn.Catch(go, hazardType);
		}
		return true;
	}
}
