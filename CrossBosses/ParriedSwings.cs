using System.Collections;
using System.Reflection;
using GlobalEnums;
using HarmonyLib;
using UnityEngine;

namespace CrossBosses;

[HarmonyPatch(typeof(DamageHero), "TryClashTinkCollider")]
internal static class ParriedSwings
{
	private static readonly MethodInfo Clash = AccessTools.Method(typeof(DamageHero), "NailClash");

	[HarmonyPriority(800)]
	private static bool Prefix(DamageHero __instance, Collider2D collision, bool ___preventClashTink, HealthManager ___healthManager, ref Coroutine ___nailClashRoutine, out bool __state)
	{
		__state = ___nailClashRoutine != null;
		if ((bool)Shell.Worn && collision.gameObject.layer == 16)
		{
			HeroHit componentInParent = collision.GetComponentInParent<HeroHit>();
			if ((object)componentInParent != null && (bool)componentInParent)
			{
				if (((__state || !__instance.canClashTink) | ___preventClashTink) || componentInParent.Landed(___healthManager))
				{
					return false;
				}
				Armour.Spare(___healthManager, componentInParent.gameObject);
				if (!__instance.noClashFreeze)
				{
					GameManager.instance.FreezeMoment(FreezeMomentTypes.NailClashEffect);
				}
				___nailClashRoutine = __instance.StartCoroutine((IEnumerator)Clash.Invoke(__instance, new object[3] { componentInParent.Direction, "Nail Attack", componentInParent.Middle }));
				return false;
			}
		}
		return true;
	}

	private static void Postfix(Collider2D collision, HealthManager ___healthManager, Coroutine ___nailClashRoutine, bool __state)
	{
		if (!__state && ___nailClashRoutine != null && KnightMod.Active && (bool)collision && collision.CompareTag("Nail Attack") && (bool)collision.transform.parent)
		{
			Armour.Spare(___healthManager, collision.transform.parent.gameObject);
		}
	}
}
