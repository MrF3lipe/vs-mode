using System.Collections.Generic;
using HarmonyLib;

namespace CrossBosses;

[HarmonyPatch(typeof(TinkEffect), "TryPreventDamage")]
internal static class PlatesProtect
{
	private static void Prefix(DamageEnemies damager, int bit, int ___preventDamageDirection, List<HealthManager> ___preventDamageHealthManagers)
	{
		if (!damager)
		{
			Armour.Protect(___preventDamageDirection, bit, ___preventDamageHealthManagers);
		}
	}
}
