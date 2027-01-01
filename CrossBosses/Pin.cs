using System;
using UnityEngine;

namespace CrossBosses;

internal class Pin : MonoBehaviour
{
	private Vector2 way;

	private float left = 0.34f;

	private Transform? into;

	private Vector3 offset;

	public bool Stuck { get; private set; }

	public bool InFoe => into;

	public static Pin Launch(GameObject model, Vector3 from, bool right, float angle, Shell by, int blow)
	{
		GameObject go = UnityEngine.Object.Instantiate(model, new Vector3(from.x, from.y - 0.05f, from.z), Quaternion.Euler(0f, 0f, right ? (0f - angle) : angle));
		go.transform.localScale = new Vector3((!right) ? 1 : (-1), 1f, 1f);
		Rigidbody2D component = go.GetComponent<Rigidbody2D>();
		if ((object)component != null)
		{
			component.bodyType = RigidbodyType2D.Kinematic;
			component.linearVelocity = Vector2.zero;
		}
		Pin pin = go.AddComponent<Pin>();
		float f = angle * (MathF.PI / 180f);
		pin.way = new Vector2(right ? Mathf.Cos(f) : (0f - Mathf.Cos(f)), 0f - Mathf.Sin(f));
		HeroHit component2 = go.GetComponent<HeroHit>();
		component2.Power = 0.8f;
		component2.Fixed = blow;
		component2.Direction = ((!right) ? 180 : 0);
		component2.OnHit = (GameObject who) =>
		{
			pin.into = who.transform;
			pin.offset = go.transform.position - who.transform.position;
			pin.Stick();
			by.Thump(hard: false);
		};
		go.SetActive(value: true);
		component2.OnPlate = pin.Stick;
		go.GetComponent<tk2dSpriteAnimator>()?.Play("Pin Fly");
		return pin;
	}

	private void Stick()
	{
		if (!Stuck)
		{
			Stuck = true;
			GetComponent<tk2dSpriteAnimator>()?.Play("Pin Thunk");
			Collider2D component = GetComponent<Collider2D>();
			if ((object)component != null)
			{
				component.enabled = false;
			}
		}
	}

	private void FixedUpdate()
	{
		if (Stuck)
		{
			if ((bool)into)
			{
				transform.position = into.position + offset;
			}
			return;
		}
		float num = 46f * Time.fixedDeltaTime;
		RaycastHit2D raycastHit2D = Physics2D.Raycast((Vector2)transform.position + way * 1.4f, way, num, 256);
		if ((object)raycastHit2D.collider != null)
		{
			transform.position += (Vector3)(way * raycastHit2D.distance);
			transform.Find("Thunk Effect")?.gameObject.SetActive(value: true);
			Stick();
			return;
		}
		transform.position += (Vector3)(way * num);
		if ((left -= Time.fixedDeltaTime) <= 0f)
		{
			Stick();
		}
	}
}
