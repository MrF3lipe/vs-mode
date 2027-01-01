using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CrossBosses;

internal class HeroHit : MonoBehaviour
{
	public class Several
	{
		public int Most = 1;

		private readonly Dictionary<GameObject, int> met = new Dictionary<GameObject, int>();

		public bool May(GameObject who)
		{
			met.TryGetValue(who, out var value);
			if (value >= Most)
			{
				return false;
			}
			met[who] = value + 1;
			return true;
		}
	}

	private class Sweep : MonoBehaviour
	{
		public HeroHit Blade;

		private void OnTriggerEnter2D(Collider2D other)
		{
			Meet(other);
		}

		private void OnTriggerStay2D(Collider2D other)
		{
			Meet(other);
		}

		private void Meet(Collider2D other)
		{
			bool flag = other.attachedRigidbody;
			if (flag)
			{
				int layer = other.gameObject.layer;
				bool flag2 = ((layer == 12 || layer == 17) ? true : false);
				flag = flag2;
			}
			if (flag && (bool)Armour.Plate(other.gameObject) && !other.GetComponentInParent<HealthManager>())
			{
				Blade.Touch(other);
			}
		}
	}

	public float Power = 1f;

	public float Direction;

	public Action<GameObject>? OnHit;

	public Action? OnPlate;

	public GameObject? Except;

	public int Fixed;

	public bool Once;

	public bool Nail;

	public bool Earns;

	public Several? Of;

	internal PvpFighter? PvpOwner;

	private readonly HashSet<GameObject> done = new HashSet<GameObject>();

	public Vector3 Middle
	{
		get
		{
			Collider2D component = GetComponent<Collider2D>();
			if ((object)component == null || !component)
			{
				return transform.position;
			}
			return component.bounds.center;
		}
	}

	public void Again()
	{
		done.Clear();
	}

	private void OnEnable()
	{
		if (!Once)
		{
			done.Clear();
			Except = null;
			OnPlate = null;
		}
	}

	public bool Landed(HealthManager? on)
	{
		if ((bool)on)
		{
			return done.Contains(on.gameObject);
		}
		return false;
	}

	private void Awake()
	{
		if (Nail && Fixed == 0)
		{
			tag = "Nail Attack";
		}
		if (!new string[5] { "Stab", "Slash", "Charge", "MultiHit", "Reach" }.Any(name.Contains))
		{
			return;
		}
		Collider2D[] components = GetComponents<Collider2D>();
		if (name.Contains("Stab"))
		{
			Widen();
		}
		if (Fixed > 0)
		{
			return;
		}
		GameObject gameObject = new GameObject("Edge")
		{
			layer = 16,
			tag = "Nail Attack"
		};
		gameObject.SetActive(value: false);
		gameObject.transform.SetParent(transform, worldPositionStays: false);
		Collider2D[] array = components;
		foreach (Collider2D collider2D in array)
		{
			Collider2D collider2D2 = null;
			if (collider2D is BoxCollider2D boxCollider2D)
			{
				BoxCollider2D boxCollider2D2 = gameObject.AddComponent<BoxCollider2D>();
				boxCollider2D2.size = boxCollider2D.size;
				collider2D2 = boxCollider2D2;
			}
			else if (collider2D is PolygonCollider2D polygonCollider2D)
			{
				PolygonCollider2D polygonCollider2D2 = gameObject.AddComponent<PolygonCollider2D>();
				polygonCollider2D2.pathCount = polygonCollider2D.pathCount;
				for (int j = 0; j < polygonCollider2D.pathCount; j++)
				{
					polygonCollider2D2.SetPath(j, polygonCollider2D.GetPath(j));
				}
				collider2D2 = polygonCollider2D2;
			}
			else if (collider2D is CircleCollider2D circleCollider2D)
			{
				CircleCollider2D circleCollider2D2 = gameObject.AddComponent<CircleCollider2D>();
				circleCollider2D2.radius = circleCollider2D.radius;
				collider2D2 = circleCollider2D2;
			}
			else if (collider2D is CapsuleCollider2D capsuleCollider2D)
			{
				CapsuleCollider2D capsuleCollider2D2 = gameObject.AddComponent<CapsuleCollider2D>();
				capsuleCollider2D2.size = capsuleCollider2D.size;
				capsuleCollider2D2.direction = capsuleCollider2D.direction;
				collider2D2 = capsuleCollider2D2;
			}
			if ((bool)collider2D2)
			{
				collider2D2.offset = collider2D.offset;
				collider2D2.isTrigger = true;
			}
		}
		gameObject.SetActive(value: true);
	}

	private void Widen()
	{
		List<Vector2> list = GetComponents<PolygonCollider2D>().SelectMany((PolygonCollider2D c) => c.points.Select((Vector2 p) => p + c.offset)).ToList();
		if (list.Count != 0)
		{
			float num = list.Min((Vector2 p) => p.x);
			float num2 = list.Max((Vector2 p) => p.x);
			float num3 = (list.Min((Vector2 p) => p.y) + list.Max((Vector2 p) => p.y)) / 2f;
			BoxCollider2D boxCollider2D = base.gameObject.AddComponent<BoxCollider2D>();
			boxCollider2D.isTrigger = true;
			boxCollider2D.offset = new Vector2((num + num2) / 2f, num3);
			boxCollider2D.size = new Vector2((num2 - num) * 0.92f, 1.5f);
			GameObject gameObject = new GameObject("Sweep");
			gameObject.layer = 17;
			gameObject.SetActive(value: false);
			gameObject.transform.SetParent(transform, worldPositionStays: false);
			BoxCollider2D boxCollider2D2 = gameObject.AddComponent<BoxCollider2D>();
			boxCollider2D2.isTrigger = true;
			boxCollider2D2.offset = new Vector2((num + num2 + ((num + num2 < 0f) ? 0.6f : (-0.6f))) / 2f, num3 + 0.35f);
			boxCollider2D2.size = new Vector2(num2 - num + 1.4f, 3.7f);
			gameObject.AddComponent<Sweep>().Blade = this;
			gameObject.SetActive(value: true);
		}
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		Touch(other);
	}

	private void OnTriggerStay2D(Collider2D other)
	{
		Touch(other);
	}

	private void ResolveOwner()
	{
		if (PvpOwner != null)
		{
			return;
		}
		PvpMark? mark = GetComponentInParent<PvpMark>();
		if (mark != null && mark.Owner != null)
		{
			PvpOwner = mark.Owner;
			return;
		}
		Shot? shot = GetComponent<Shot>();
		if (shot != null && shot.By != null && shot.By.PvpOwner != null)
		{
			PvpOwner = shot.By.PvpOwner;
		}
	}

	private void Touch(Collider2D other)
	{
		ResolveOwner();
		if (PvpOwner != null)
		{
			if (other.transform.IsChildOf(PvpOwner.transform))
			{
				return;
			}
			if (PvpManager.Coop)
			{
				if (other.GetComponentInParent<PvpHurtbox>() != null)
				{
					return;
				}
				HeroController hero = other.GetComponentInParent<HeroController>();
				if (hero != null && hero == HeroController.instance)
				{
					return;
				}
				if ((other.gameObject.layer == 11 || (bool)Armour.Plate(other.gameObject)) && !done.Contains(Whole(other)))
				{
					Armour.Add(this, other);
				}
				return;
			}
			HeroController foe = other.GetComponentInParent<HeroController>();
			if (foe != null && foe == HeroController.instance && done.Add(foe.gameObject))
			{
				PvpManager.HitPlayer1(gameObject, Direction, PvpOwner);
				OnHit?.Invoke(foe.gameObject);
			}
			return;
		}
		if (PvpManager.Coop && other.GetComponentInParent<PvpHurtbox>() != null)
		{
			return;
		}
		if ((other.gameObject.layer == 11 || (bool)Armour.Plate(other.gameObject)) && !done.Contains(Whole(other)))
		{
			Armour.Add(this, other);
		}
	}

	private static GameObject Whole(Collider2D c)
	{
		if (!Armour.Plate(c.gameObject))
		{
			HealthManager componentInParent = c.GetComponentInParent<HealthManager>();
			if ((object)componentInParent != null && (bool)componentInParent)
			{
				return componentInParent.gameObject;
			}
		}
		return c.gameObject;
	}

	internal void Land(Collider2D other)
	{
		if (!other)
		{
			return;
		}
		GameObject gameObject = Whole(other);
		if (gameObject == Except || !done.Add(gameObject))
		{
			return;
		}
		HealthManager componentInParent = other.GetComponentInParent<HealthManager>();
		TinkEffect tinkEffect = Armour.Plate(other.gameObject);
		if ((object)tinkEffect != null)
		{
			if ((bool)Except && (bool)componentInParent && componentInParent.gameObject == Except)
			{
				return;
			}
			Armour.Clink(tinkEffect, other, this);
			if (!other.GetComponent<HealthManager>())
			{
				return;
			}
		}
		if ((!componentInParent || !Armour.Spared(componentInParent, base.gameObject)) && (Of == null || Of.May(gameObject)))
		{
			bool p2Hit = PvpOwner != null;
			Strike(other.gameObject, base.gameObject, Power, Direction, 1f, full: true, Fixed, p2Hit ? false : Earns);
			if ((bool)componentInParent)
			{
				if (p2Hit && Earns) PvpOwner!.AddSilk(1);
				OnHit?.Invoke(gameObject);
			}
		}
	}

	public static void Strike(GameObject target, GameObject by, float power, float direction, float stagger, bool full, int of = 0, bool earns = false)
	{
		HitTaker.Hit(target, new HitInstance
		{
			Source = by,
			IsFirstHit = true,
			AttackType = ((of > 0) ? AttackTypes.Generic : AttackTypes.Nail),
			IsNailTag = (of == 0),
			IsHeroDamage = (of == 0),
			IsUsingNeedleDamageMult = (of == 0),
			DamageDealt = Mathf.Max(1, Mathf.RoundToInt(((of > 0) ? ((float)of) : ((float)PlayerData.instance.nailDamage * Gear.Harder(earns))) * power)),
			StunDamage = stagger * Mathf.Min(1f, power / 0.7f),
			Multiplier = 1f,
			MagnitudeMultiplier = (full ? 1f : 0.2f),
			Direction = direction,
			SilkGeneration = ((earns && of == 0) ? HitSilkGeneration.FirstHit : HitSilkGeneration.None),
			HitEffectsType = EnemyHitEffectsProfile.EffectsTypes.Full
		});
	}
}
