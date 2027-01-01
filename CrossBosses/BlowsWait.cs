using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace CrossBosses;

[HarmonyPatch(typeof(HitTaker), "Hit", new Type[]
{
	typeof(GameObject),
	typeof(HitInstance),
	typeof(int),
	typeof(HashSet<IHitResponder>)
})]
internal static class BlowsWait
{
	private static bool Prefix(GameObject targetGameObject, HitInstance damageInstance)
	{
		return Armour.Pass(targetGameObject, damageInstance);
	}
}
