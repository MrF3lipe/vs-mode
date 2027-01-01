using System.Linq;
using HarmonyLib;
using UnityEngine;

namespace CrossBosses;

internal static class HitFeel
{
	private static EnemyHitEffectsProfile? kept;

	public static void Offer(EnemyHitEffectsProfile? profile)
	{
		if ((bool)profile && Loud(profile) && (!kept || Plain(profile) > Plain(kept)))
		{
			kept = profile;
			Game.Log.LogInfo("hits sound like " + profile.name);
		}
	}

	private static int Plain(EnemyHitEffectsProfile p)
	{
		if (!p.name.StartsWith("Unthreaded Enemy"))
		{
			if (!p.name.StartsWith("Unthreaded NPC"))
			{
				return p.name.StartsWith("Regular") ? 1 : 0;
			}
			return 2;
		}
		return 3;
	}

	private static bool Loud(EnemyHitEffectsProfile p)
	{
		if (Traverse.Create(p).Field("FullEffects").GetValue() is EnemyHitEffectsProfile.ProfileSection { DamageSounds: { } damageSounds })
		{
			return damageSounds.Length > 0;
		}
		return false;
	}

	private static EnemyHitEffectsProfile? Find()
	{
		if ((bool)kept)
		{
			return kept;
		}
		EnemyHitEffectsProfile[] array = Resources.FindObjectsOfTypeAll<EnemyHitEffectsProfile>();
		if (array.Length != 0)
		{
			Game.Log.LogInfo("hit effects loaded: " + string.Join(", ", array.Select((EnemyHitEffectsProfile p) => p.name)));
		}
		Offer(array.Where((EnemyHitEffectsProfile p) => !new string[9] { "light", "fire", "flame", "poison", "inert", "imbue", "black", "metal", "armour" }.Any(p.name.ToLowerInvariant().Contains)).OrderByDescending(Plain).FirstOrDefault(Loud));
		return kept;
	}

	public static bool Give(HealthManager hm)
	{
		if (hm.GetComponent<IHitEffectReciever>() == null)
		{
			EnemyHitEffectsProfile enemyHitEffectsProfile = Find();
			if ((object)enemyHitEffectsProfile != null)
			{
				GameObject gameObject = hm.gameObject;
				EnemyHitEffectsRegular enemyHitEffectsRegular = gameObject.AddComponent<EnemyHitEffectsRegular>();
				enemyHitEffectsRegular.sendDamageFlashEvent = false;
				enemyHitEffectsRegular.Profile = enemyHitEffectsProfile;
				Collider2D collider2D = gameObject.GetComponents<Collider2D>().FirstOrDefault((Collider2D c) => c.enabled && !c.isTrigger) ?? gameObject.GetComponent<Collider2D>();
				if ((bool)collider2D)
				{
					enemyHitEffectsRegular.SetEffectOrigin(collider2D.offset);
				}
				Traverse.Create(hm).Field("hitEffectReceiver").SetValue(enemyHitEffectsRegular);
				return true;
			}
		}
		return false;
	}
}
