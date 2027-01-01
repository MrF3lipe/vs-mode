using System.Collections;
using HarmonyLib;
using UnityEngine;

namespace CrossBosses;

[HarmonyPatch(typeof(HealthManager), "Hit")]
internal static class PogoWatch
{
	internal static float LastBounce;

	private static float lastNote;

	internal static string Side(int direction)
	{
		return direction switch
		{
			0 => "the left", 
			1 => "below", 
			2 => "the right", 
			3 => "above", 
			_ => "?", 
		};
	}

	private static void Postfix(HealthManager __instance, HitInstance hitInstance, IHitResponder.HitResponse __result, int ___directionOfLastAttack)
	{
		if (!Game.InHk || __result.response == IHitResponder.Response.None)
		{
			return;
		}
		if (__result.response == IHitResponder.Response.Invincible && Time.time - lastNote > 0.5f)
		{
			lastNote = Time.time;
			Game.Log.LogInfo(__instance.name + " blocked a hit from " + Side(___directionOfLastAttack));
		}
		if ((bool)hitInstance.Source && (bool)hitInstance.Source.GetComponent<HeroDownAttack>())
		{
			NonBouncer component = __instance.GetComponent<NonBouncer>();
			if ((object)component != null && (bool)component && component.active)
			{
				Game.Log.LogInfo(__instance.name + " doesn't allow a bounce right now");
			}
			else
			{
				Game.Instance.StartCoroutine(Ensure(__instance.name, Time.time, (__result.response == IHitResponder.Response.Invincible) ? 0.03f : 0.22f));
			}
		}
	}

	private static IEnumerator Ensure(string boss, float when, float wait)
	{
		yield return new WaitForSeconds(wait);
		HeroController silentInstance = HeroController.SilentInstance;
		if ((bool)silentInstance && !(LastBounce >= when) && !silentInstance.cState.onGround && !silentInstance.cState.dashing && !silentInstance.cState.recoiling && !silentInstance.cState.dead && silentInstance.CanCustomRecoil())
		{
			Game.Log.LogInfo("a down attack on " + boss + " gave no bounce, so one was added");
			silentInstance.DownspikeBounce(harpoonRecoil: false);
		}
	}
}
