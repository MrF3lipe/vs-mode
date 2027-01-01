using System.Runtime.CompilerServices;
using HarmonyLib;
using UnityEngine;

namespace CrossBosses;

[HarmonyPatch(typeof(HealthManager), "ApplyStunDamage")]
internal static class CountedStagger
{
	private static readonly ConditionalWeakTable<PlayMakerFSM, float[]> Saved = new ConditionalWeakTable<PlayMakerFSM, float[]>();

	private static bool Prefix(float stunDamage, PlayMakerFSM ___stunControlFsm)
	{
		if (!___stunControlFsm || ___stunControlFsm.FsmVariables.FindFsmFloat("Stun Damage") != null)
		{
			return true;
		}
		float[] value = Saved.GetValue(___stunControlFsm, (PlayMakerFSM _) => new float[1]);
		value[0] += Mathf.Clamp(stunDamage, 0f, 3f);
		while (value[0] > 0.99f)
		{
			value[0]--;
			___stunControlFsm.SendEvent("STUN DAMAGE");
		}
		return false;
	}
}
