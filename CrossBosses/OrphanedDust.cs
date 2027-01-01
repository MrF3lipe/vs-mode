using HarmonyLib;
using UnityEngine;

namespace CrossBosses;

[HarmonyPatch(typeof(SetParticleScale), "OnUpdate")]
internal static class OrphanedDust
{
	private static void Prefix(ref bool ___hasParentBody, Rigidbody2D ___parentBody, ref bool ___hasParent, Transform ___parent)
	{
		if (___hasParentBody && !___parentBody)
		{
			___hasParentBody = false;
		}
		if (___hasParent && !___parent)
		{
			___hasParent = false;
		}
	}
}
