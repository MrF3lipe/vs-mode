using System.Collections.Generic;
using UnityEngine;

namespace CrossBosses;

internal class AllyHit : MonoBehaviour
{
	public int Damage;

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

	private void Touch(Collider2D other)
	{
		if (other.gameObject.layer == 11)
		{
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
