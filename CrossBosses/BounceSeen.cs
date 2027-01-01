using HarmonyLib;
using UnityEngine;

namespace CrossBosses;

[HarmonyPatch(typeof(HeroController), "DownspikeBounce")]
internal static class BounceSeen
{
	private static void Postfix()
	{
		PogoWatch.LastBounce = Time.time;
	}
}
