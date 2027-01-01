using System.Linq;
using HarmonyLib;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using UnityEngine;

namespace CrossBosses;

[HarmonyPatch]
internal static class AskedBlows
{
	private static bool Answer(FsmStateAction step, FsmOwnerDefault of, string note, out GameObject? by)
	{
		by = null;
		if (note != "damages_enemy" || !Game.InArena)
		{
			return false;
		}
		by = step.Fsm.GetOwnerDefaultTarget(of);
		if ((bool)by)
		{
			return !by.GetComponents<PlayMakerFSM>().Any((PlayMakerFSM f) => f.FsmName == note);
		}
		return false;
	}

	[HarmonyPatch(typeof(GetFsmFloat), "DoGetFsmFloat")]
	[HarmonyPrefix]
	private static bool Way(GetFsmFloat __instance)
	{
		if (!Answer(__instance, __instance.gameObject, __instance.fsmName.Value, out GameObject by))
		{
			return true;
		}
		string value = __instance.variableName.Value;
		float? num;
		if (!(value == "direction"))
		{
			num = ((!(value == "magnitudeMult")) ? ((float?)null) : new float?(1f));
		}
		else
		{
			HeroHit componentInParent = by.GetComponentInParent<HeroHit>();
			float? num2;
			if ((object)componentInParent == null || !componentInParent)
			{
				DamageEnemies componentInParent2 = by.GetComponentInParent<DamageEnemies>();
				num2 = (((object)componentInParent2 != null && (bool)componentInParent2) ? new float?(componentInParent2.GetDirection()) : ((float?)null));
			}
			else
			{
				num2 = componentInParent.Direction;
			}
			num = num2;
		}
		float? num3 = num;
		if (!num3.HasValue)
		{
			return true;
		}
		if (!__instance.storeValue.IsNone)
		{
			__instance.storeValue.Value = (num3.Value % 360f + 360f) % 360f;
		}
		return false;
	}
}
