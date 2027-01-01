using System.Collections;
using HarmonyLib;
using UnityEngine;

namespace CrossBosses;

[HarmonyPatch(typeof(MegaJellyZap), "OnEnable")]
internal static class OldLightning
{
	private static bool Prefix(MegaJellyZap __instance, CircleCollider2D ___col, ColorFader ___fade, ref Coroutine ___routine, float ___originX, float ___originY)
	{
		if (__instance.type != MegaJellyZap.Type.Zap || (bool)__instance.anticRing)
		{
			return true;
		}
		___routine = __instance.StartCoroutine(Strike(__instance, ___col, ___fade));
		float shift = __instance.shift;
		Vector3 position = __instance.transform.position;
		if (shift != 0f)
		{
			__instance.transform.position = new Vector3(___originX + Random.Range(0f - shift, shift), ___originY + Random.Range(0f - shift, shift), position.z);
		}
		return false;
	}

	private static IEnumerator Strike(MegaJellyZap zap, CircleCollider2D touch, ColorFader fade)
	{
		touch.enabled = false;
		zap.ptAttack.Stop();
		zap.ptAntic.Play();
		if ((bool)fade)
		{
			fade.Fade(up: true);
		}
		yield return new WaitForSeconds(0.5f);
		zap.zapBugPt1.SpawnAndPlayOneShot(zap.audioSourcePrefab, zap.transform.position);
		touch.enabled = true;
		zap.ptAttack.Play();
		yield return new WaitForSeconds(1f);
		zap.zapBugPt2.SpawnAndPlayOneShot(zap.audioSourcePrefab, zap.transform.position);
		if ((bool)fade)
		{
			fade.Fade(up: false);
		}
		zap.ptAttack.Stop();
		zap.ptAntic.Stop();
		touch.enabled = false;
		yield return new WaitForSeconds(1f);
		if (ObjectPool.IsSpawned(zap.gameObject))
		{
			zap.gameObject.Recycle();
		}
		else
		{
			zap.gameObject.SetActive(value: false);
		}
	}
}
