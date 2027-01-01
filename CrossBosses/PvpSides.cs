using UnityEngine;

namespace CrossBosses;

internal static class PvpSides
{
	internal static void Mark(GameObject root, PvpFighter owner)
	{
		if (root == null || owner == null)
		{
			return;
		}
		foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
		{
			PvpMark mark = t.GetComponent<PvpMark>();
			if (mark == null)
			{
				mark = t.gameObject.AddComponent<PvpMark>();
			}
			mark.Owner = owner;
			HeroHit hit = t.GetComponent<HeroHit>();
			if (hit != null)
			{
				hit.PvpOwner = owner;
			}
			DamageHero dh = t.GetComponent<DamageHero>();
			if (dh != null)
			{
				dh.damageDealt = 0;
				dh.enabled = false;
			}
		}
	}

	internal static void Claim(GameObject? go, Shell? shell)
	{
		if (go == null || shell == null || shell.PvpOwner == null)
		{
			return;
		}
		Mark(go, shell.PvpOwner);
	}
}
