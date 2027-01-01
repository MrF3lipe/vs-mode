using System;
using UnityEngine;

namespace CrossBosses;

internal class Shot : MonoBehaviour
{
	private Vector2 speed;

	private Vector2 pull;

	private float left;

	private Shell by;

	internal Shell By => by;

	private HeroHit hit;

	private bool back;

	private bool gone;

	public Action? Caught;

	public Func<bool>? Stays;

	private float stayed;

	private int round;

	public float Little = 0.1f;

	public string Break = "";

	public bool Stops;

	public Action<Vector2>? Ends;

	public float Drop;

	public Func<Vector2?>? Goal;

	public float Turn;

	public float Wave;

	public float Beat = 0.3f;

	private float flown;

	public int Bounces;

	public float Spring = 20f;

	public float Girth = 0.5f;

	public float Spin;

	public Action? Bounced;

	public bool Back => back;

	public Shot Along(bool drawnRight = false)
	{
		bool flag = speed.x < 0f;
		transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(flag ? (0f - speed.y) : speed.y, Mathf.Abs(speed.x)) * 57.29578f);
		if (drawnRight)
		{
			Vector3 localScale = transform.localScale;
			transform.localScale = new Vector3(0f - localScale.x, localScale.y, localScale.z);
		}
		return this;
	}

	public static Shot Throw(GameObject model, Vector2 from, Vector2 speed, Vector2 pull, float seconds, Shell by, float power, int blow, string clip = "", float? nose = null)
	{
		Vector3 lossyScale = model.transform.lossyScale;
		GameObject gameObject = UnityEngine.Object.Instantiate(model, new Vector3(from.x, from.y, model.transform.position.z), Quaternion.identity);
		gameObject.transform.localScale = new Vector3((speed.x < 0f) ? Mathf.Abs(lossyScale.x) : (0f - Mathf.Abs(lossyScale.x)), Mathf.Abs(lossyScale.y), 1f);
		if (nose.HasValue)
		{
			float valueOrDefault = nose.GetValueOrDefault();
			gameObject.transform.localScale = new Vector3(Mathf.Abs(lossyScale.x), Mathf.Abs(lossyScale.y), 1f);
			gameObject.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(speed.y, speed.x) * 57.29578f - valueOrDefault);
		}
		Rigidbody2D rigidbody2D = gameObject.GetComponent<Rigidbody2D>();
		if (!rigidbody2D)
		{
			rigidbody2D = gameObject.AddComponent<Rigidbody2D>();
		}
		rigidbody2D.bodyType = RigidbodyType2D.Kinematic;
		rigidbody2D.linearVelocity = Vector2.zero;
		Shot s = gameObject.AddComponent<Shot>();
		s.speed = speed;
		s.pull = pull;
		s.left = seconds;
		s.by = by;
		foreach (DamageHero dh in gameObject.GetComponentsInChildren<DamageHero>(true))
		{
			dh.damageDealt = 0;
			dh.enabled = false;
		}
		s.hit = gameObject.GetComponent<HeroHit>();
		if (s.hit != null && by != null)
		{
			s.hit.PvpOwner = by.PvpOwner;
		}
		s.hit.Power = power;
		s.hit.Fixed = blow;
		s.hit.Direction = ((speed.x < 0f) ? 180 : 0);
		s.hit.OnHit = (GameObject _) =>
		{
			if ((bool)by)
			{
				by.Thump(hard: false);
			}
			if (s.Stops)
			{
				s.left = 0f;
			}
			if (s.Stays != null && s.stayed <= 0f && s.Stays())
			{
				s.left = Mathf.Min(s.left, 0.02f);
			}
		};
		gameObject.SetActive(value: true);
		s.hit.OnPlate = s.Over;
		if (clip != "")
		{
			gameObject.GetComponent<tk2dSpriteAnimator>()?.Play(clip);
		}
		return s;
	}

	private void Over()
	{
		if (gone || back)
		{
			return;
		}
		if (Stays != null && stayed < 1f && Stays())
		{
			left = 0f;
			speed = Vector2.zero;
			stayed += Time.fixedDeltaTime;
			int num = (int)(stayed / 0.17f);
			if (num != round)
			{
				round = num;
				hit.Power = Little;
				hit.Again();
			}
			return;
		}
		Stays = null;
		if ((Caught != null || stayed > 0f) && (bool)by)
		{
			back = true;
			left = 1.5f;
			gameObject.SetActive(value: false);
			gameObject.SetActive(value: true);
			return;
		}
		gone = true;
		Ends?.Invoke(transform.position);
		Collider2D[] components = GetComponents<Collider2D>();
		for (int i = 0; i < components.Length; i++)
		{
			components[i].enabled = false;
		}
		if (Break != "")
		{
			tk2dSpriteAnimator component = GetComponent<tk2dSpriteAnimator>();
			if ((object)component != null && component.GetClipByName(Break) != null)
			{
				component.Play(Break);
				UnityEngine.Object.Destroy(gameObject, 0.2f);
				return;
			}
		}
		UnityEngine.Object.Destroy(gameObject);
	}

	private void FixedUpdate()
	{
		if (gone)
		{
			return;
		}
		float fixedDeltaTime = Time.fixedDeltaTime;
		left -= fixedDeltaTime;
		if (!by)
		{
			UnityEngine.Object.Destroy(gameObject);
			return;
		}
		if (back)
		{
			Vector2 vector = by.Middle - (Vector2)transform.position;
			if (vector.magnitude < 1.3f || left < 0f)
			{
				gone = true;
				if (left >= 0f)
				{
					Caught?.Invoke();
				}
				UnityEngine.Object.Destroy(gameObject);
				return;
			}
			speed = Vector2.MoveTowards(speed, vector.normalized * 48f, 330f * fixedDeltaTime);
			if ((bool)hit)
			{
				hit.Direction = ((speed.x < 0f) ? 180 : 0);
			}
		}
		else
		{
			speed += pull * fixedDeltaTime;
			Vector2? vector2 = Goal?.Invoke();
			if (vector2.HasValue)
			{
				Vector2 valueOrDefault = vector2.GetValueOrDefault();
				speed = Vector3.RotateTowards(speed, (valueOrDefault - (Vector2)transform.position).normalized * speed.magnitude, Turn * (MathF.PI / 180f) * fixedDeltaTime, 0f);
			}
			if (Wave != 0f)
			{
				flown += fixedDeltaTime;
				speed.y = Wave * MathF.PI / 2f / Beat * Mathf.Sin(MathF.PI * flown / Beat);
			}
			RaycastHit2D raycastHit2D = ((left < 0f) ? default(RaycastHit2D) : Physics2D.Raycast(transform.position, speed.normalized, speed.magnitude * fixedDeltaTime + Girth, 256));
			if (left < 0f || (bool)raycastHit2D.collider)
			{
				if (left < 0f || Bounces-- <= 0)
				{
					Over();
					return;
				}
				if (raycastHit2D.normal.y > 0.5f)
				{
					speed.y = Spring;
				}
				else if (raycastHit2D.normal.y < -0.5f)
				{
					speed.y = (0f - Mathf.Abs(speed.y)) * 0.5f;
				}
				else
				{
					speed.x = 0f - speed.x;
				}
				Bounced?.Invoke();
				return;
			}
			if (Spin != 0f)
			{
				transform.Rotate(0f, 0f, Spin * fixedDeltaTime);
			}
		}
		transform.position += (Vector3)(speed * fixedDeltaTime);
		if (!(Drop <= 0f))
		{
			float num = Mathf.Min(speed.magnitude * 0.012f, 0.6f);
			transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(speed.y, speed.x) * 57.29578f);
			transform.localScale = new Vector3(Drop * (1f + num), Drop * Mathf.Max(0.75f, 1f - num), 1f);
		}
	}
}
