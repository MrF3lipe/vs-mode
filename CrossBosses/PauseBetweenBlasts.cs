using System.Linq;
using System.Runtime.CompilerServices;
using HarmonyLib;
using UnityEngine;

namespace CrossBosses;

[HarmonyPatch(typeof(HealthManager), "Hit")]
internal static class PauseBetweenBlasts
{
	private static readonly ConditionalWeakTable<HealthManager, StrongBox<float>> safeUntil = new ConditionalWeakTable<HealthManager, StrongBox<float>>();

	private static bool Scripted(in HitInstance hit)
	{
		if (!hit.IsHeroDamage && (bool)hit.Source)
		{
			return hit.Source.GetComponents<PlayMakerFSM>().Any((PlayMakerFSM f) => f.FsmName == "damages_enemy");
		}
		return false;
	}

	private static bool Prefix(HealthManager __instance, HitInstance hitInstance, ref IHitResponder.HitResponse __result)
	{
		if (!Game.InHk || !safeUntil.TryGetValue(__instance, out StrongBox<float> value) || Time.time >= value.Value || !Scripted(in hitInstance))
		{
			return true;
		}
		__result = IHitResponder.Response.None;
		return false;
	}

	private static void Postfix(HealthManager __instance, HitInstance hitInstance, IHitResponder.HitResponse __result)
	{
		if (Game.InHk && __result.response != IHitResponder.Response.None)
		{
			bool flag = __result.response == IHitResponder.Response.DamageEnemy;
			safeUntil.GetOrCreateValue(__instance).Value = Time.time + (flag ? 0.2f : 0.15f);
			if (flag && Scripted(in hitInstance))
			{
				Game.Log.LogInfo($"{hitInstance.Source.name} hurt {__instance.name} for {hitInstance.DamageDealt}, {__instance.hp} left");
			}
		}
	}
}
