using HarmonyLib;
using UnityEngine;

namespace CrossBosses;

[HarmonyPatch(typeof(HeroBox), "CheckForDamage")]
internal static class FleshHazards
{
	private static bool Prefix(GameObject otherGameObject)
	{
		if ((bool)otherGameObject)
		{
			return Flesh.Touches(otherGameObject);
		}
		return true;
	}
}
