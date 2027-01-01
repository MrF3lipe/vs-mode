using System.Collections.Generic;
using UnityEngine;

namespace CrossBosses;

internal class AllyHit : MonoBehaviour
{
	public int Damage;

	internal bool FromP2;

	private readonly HashSet<GameObject> done = new HashSet<GameObject>();

	private void OnEnable()
	{
		done.Clear();
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		Touch(other);
	}

	private void OnTriggerStay2D(Collider2D other)
	{
		Touch(other);
	}

	private bool OwnedByP2()
	{
		if (FromP2)
		{
			return true;
		}
		PvpMark? mark = GetComponentInParent<PvpMark>();
		return mark != null && mark.Owner != null;
	}

	private void Touch(Collider2D other)
	{
		bool p2 = OwnedByP2();
		if (PvpManager.Enabled && p2 && !PvpManager.Coop)
		{
			HeroController? hero = other.GetComponentInParent<HeroController>();
			if (hero != null && hero == HeroController.instance && done.Add(hero.gameObject))
			{
				PvpFighter? owner = PvpManager.P2;
				PvpMark? mark = GetComponentInParent<PvpMark>();
				if (mark != null && mark.Owner != null)
				{
					owner = mark.Owner;
				}
				if (owner != null)
				{
					PvpManager.HitPlayer1(gameObject, (other.transform.position.x < transform.position.x) ? 180f : 0f, owner);
				}
			}
			return;
		}
		if (other.gameObject.layer == 11)
		{
			PvpHurtbox? mate = other.GetComponentInParent<PvpHurtbox>();
			if (mate != null && PvpManager.Coop)
			{
				return;
			}
			if (mate != null && p2 && PvpManager.Enabled)
			{
				return;
			}
			HashSet<GameObject> hashSet = done;
			HealthManager componentInParent = other.GetComponentInParent<HealthManager>();
			if (hashSet.Add(((object)componentInParent != null && (bool)componentInParent) ? componentInParent.gameObject : other.gameObject))
			{
				HitTaker.Hit(other.gameObject, new HitInstance
				{
					Source = gameObject,
					IsFirstHit = true,
					AttackType = AttackTypes.Generic,
					DamageDealt = Damage,
					Multiplier = 1f,
					MagnitudeMultiplier = 1f,
					Direction = ((other.transform.position.x < transform.position.x) ? 180f : 0f)
				});
			}
		}
	}
}
