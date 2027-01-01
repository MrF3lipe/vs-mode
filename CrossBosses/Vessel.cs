using System;
using System.Collections;
using GlobalEnums;
using UnityEngine;

namespace CrossBosses;

internal class Vessel : Shell
{
	private float raise;

	private int turn;

	protected override float Lift => raise;

	internal override float DashTime => 0.19f;

	protected override Manner Ways => new Manner
	{
		Apart = 5f,
		Rest = 1.2f,
		Longest = 1.9f,
		Bold = 0.45f,
		Enter = Plunge,
		Aside = 0f,
		Out = "Tele Out",
		In = "Tele In",
		Gone = "Tele Out",
		Flare = () =>
		{
			Burst("Tele Wave", 0.26f, "", fade: true);
		}
	};

	protected override void Awake()
	{
		base.Awake();
		Reach("Reach Up", new Vector2(0f, 1.7f), new Vector2(5f, 5f));
		Reach("Reach Down", new Vector2(0.6f, -3.4f), new Vector2(3.6f, 4.6f));
	}

	protected override string Pose(string hers, HeroControllerStates s, Vector2 speed)
	{
		if (s.dead || Defeat.Now)
		{
			return Defeat.Down ? "Stun Land#5" : "Stun Air";
		}
		string result;
		if (hers == "Roar Lock")
		{
			result = "Counter Ready";
		}
		else
		{
			bool flag = s.recoilFrozen || s.recoiling;
			if (!flag)
			{
				bool flag2;
				switch (hers)
				{
				case "Recoil":
				case "Stun":
				case "Wound":
				case "Grab Escape":
					flag2 = true;
					break;
				default:
					flag2 = false;
					break;
				}
				flag = flag2;
			}
			if (flag)
			{
				result = "Stun Air";
			}
			else if (s.dashing || s.backDashing)
			{
				result = "Dash";
			}
			else if (hers.Contains("Bind") || hers.Contains("Needolin"))
			{
				result = "Focus Antic";
			}
			else if (hers.Contains("Taunt") || hers.Contains("Challenge"))
			{
				result = "Roar";
			}
			else if (s.wallSliding)
			{
				result = "Evade";
			}
			else if (s.onGround)
			{
				if (hers.StartsWith("HardLand"))
				{
					result = "DStab Land";
				}
				else if (Mathf.Abs(speed.x) > 1f)
				{
					result = "Run";
				}
				else
				{
					result = (hers.StartsWith("Land") ? "Antic#3" : "Idle");
				}
			}
			else
			{
				result = "Jump";
			}
		}
		return result;
	}

	protected override void Cry()
	{
		Sound("Stun Start");
	}

	internal override bool Instead(HeroSounds what)
	{
		switch (what)
		{
		case HeroSounds.FOOTSTEPS_RUN:
		case HeroSounds.FOOTSTEPS_WALK:
		case HeroSounds.FOOTSTEPS_SPRINT:
			return true;
		case HeroSounds.JUMP:
		case HeroSounds.WALLJUMP:
			return Sound("Jump");
		case HeroSounds.BACKDASH:
		case HeroSounds.DASH:
			return Sound("Evade");
		case HeroSounds.SOFT_LANDING:
			return Sound("Land");
		default:
			return false;
		}
	}

	internal override void Dashed()
	{
	}

	internal override void Healing(bool done)
	{
		if (done)
		{
			Show("Focus Effects/Heal Anim");
			Sound("Focus Burst");
		}
		else
		{
			Sound("Focus Charge");
		}
	}

	protected override void Attack(AttackDirection where)
	{
		switch (where)
		{
		case AttackDirection.upward:
			Busy(0.26f, 0.38f);
			Do(Up());
			return;
		case AttackDirection.downward:
			if (!S.onGround)
			{
				Busy(0.2f, 0.3f);
				Do(Down());
				return;
			}
			break;
		}
		if (Charging)
		{
			Sound("Slash 2");
			Do(Charge("Slashes/Slash2", 1f, (Clip: "", From: 0, To: 0), (Clip: "Slash2", From: 0, To: -1), (Clip: "Slash2 Recover", From: 0, To: -1), 32f));
		}
		else if (!S.onGround)
		{
			Do(Slash(2 - Aloft(), 0.7f));
		}
		else
		{
			int num = Next();
			Do(Slash(num, (num == 2) ? 1.1f : 0.7f));
		}
	}

	private IEnumerator Slash(int number, float power)
	{
		string clip = "Slash" + (number + 1);
		string part = "Slashes/" + clip;
		Sound((number == 0) ? "Slash1" : ("Slash " + (number + 1)));
		if (number == 0)
		{
			yield return Play(clip, 0.03f, 0, 0);
		}
		Swing(part, power);
		yield return Play(clip, 0.09f, (number == 0) ? 1 : 0);
		Rest(part);
		yield return Play(clip + " Recover", (number == 2) ? 0.17f : 0.09f);
	}

	private IEnumerator Up()
	{
		Sound("Slash 2");
		bool ground = S.onGround;
		Play("DStab Antic", 0.05f, 0, 0);
		for (float t = 0f; t < 0.05f; t += Time.deltaTime)
		{
			raise = (ground ? (t / 0.05f * 0.45f) : 0f);
			yield return null;
		}
		Swing("Reach Up", 0.8f, 90f);
		Play("DStab Antic", 0.19f, 1, 3);
		for (float t = 0f; t < 0.19f; t += Time.deltaTime)
		{
			raise = (ground ? (0.45f + 0.35f * Mathf.Sin(t / 0.19f * MathF.PI)) : 0f);
			if (t > 0.11f)
			{
				Rest("Reach Up");
			}
			yield return null;
		}
		for (float t = 0f; t < 0.05f; t += Time.deltaTime)
		{
			raise = (ground ? (0.45f * (1f - t / 0.05f)) : 0f);
			yield return null;
		}
		raise = 0f;
	}

	protected override void End()
	{
		base.End();
		raise = 0f;
	}

	private IEnumerator Down()
	{
		Shell.Hero.CancelHeroJump();
		Sound("Stomp Down");
		bool bounced = false;
		HeroHit heroHit = Swing("Reach Down", 0.8f, 270f);
		if ((object)heroHit != null)
		{
			heroHit.OnHit = (GameObject _) =>
			{
				Spring();
			};
			heroHit.OnPlate = Spring;
		}
		Look.Play("DStab Stomp");
		for (float t = 0f; t < 0.34f; t += Time.fixedDeltaTime)
		{
			if (bounced)
			{
				break;
			}
			if (S.onGround)
			{
				break;
			}
			Speed(Body.linearVelocity.x, -26f);
			yield return new WaitForFixedUpdate();
		}
		Rest("Reach Down");
		Busy(0f, bounced ? 0.06f : 0.1f);
		if (bounced)
		{
			yield return Play("DStab Antic", 0.2f, 0, 3);
		}
		else if (S.onGround)
		{
			Sound("Land");
			yield return Play("DStab Land", (Mathf.Abs(Shell.Hero.move_input) > 0.1f) ? 0.06f : 0.16f);
		}
		else
		{
			yield return Play("Jump", 0.08f);
		}
		void Spring()
		{
			if (!bounced && !S.onGround)
			{
				bounced = true;
				Thump(hard: false);
				Shell.Hero.Bounce(resetAirMoves: true);
			}
		}
	}

	protected override void Skills()
	{
		Pick((Cost: 1, Move: () => Daggers(!S.onGround, () => Held)), (Cost: 4, Move: S.onGround ? new Func<IEnumerator>(Tendrils) : new Func<IEnumerator>(Chest)), (Cost: 6, Move: Gleam), (Cost: 4, Move: Plunge));
	}

	protected override Func<IEnumerator>? Heavy(int way)
	{
		return Thrust;
	}

	private IEnumerator Thrust()
	{
		bool air = !S.onGround;
		Hold(air);
		Meet(Foe(16f));
		Sound("Dash Antic");
		yield return Play("Dash Antic", 0.11f, 1, 3);
		Sound("Dash");
		Show("Dash Burst");
		IEnumerator s = Rush("Slashes/Dash Stab", "Dash", 64f, 0.21f, 0.7f, 3, air ? Slant(14f, -25f, 45f, 0f) : 0f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		Hold(!S.onGround);
		Speed(Way * 5, 0f);
		yield return Play("Dash Recover", 0.17f);
	}

	private IEnumerator Daggers(bool air, Func<bool> held)
	{
		float pressed = Time.time;
		Hold(air);
		Sound("SmallShot Antic");
		yield return Play("SmallShot Antic", 0.09f);
		Look.Play("SmallShot");
		Show("Burst SmallShot");
		Sound("SmallShot LowHigh");
		Shake("SmallShake");
		Speed(-Way * 7, air ? 2f : Body.linearVelocity.y);
		float angle = (air ? Slant(20f, -30f, 60f, (!Alone && Shell.Keys.Down.IsPressed) ? 35 : 0) : Slant(20f, -30f, 5f, 0f));
		for (int i = 0; i < 5; i++)
		{
			Dagger(angle + (float)((i % 2 == 0) ? (-i) : (i + 1)) * 3.5f, 0.3f);
			yield return new WaitForSeconds(0.022f);
		}
		Speed(0f, air ? 0f : Body.linearVelocity.y);
		while (held() && Time.time - pressed < 0.24f)
		{
			yield return null;
		}
		if (!held() || !Pay(1))
		{
			yield return Play("SmallShot Recover", 0.07f, 1, 3);
			yield break;
		}
		Sound("SmallShot Antic");
		yield return Play("DartShoot Antic", 0.2f, 1, 5);
		Look.Play("DartShoot");
		Show("Burst SmallShot");
		Sound("SmallShot HighLow");
		Shake("EnemyKillShake");
		Speed(-Way * 9, air ? 3f : Body.linearVelocity.y);
		for (int i = 0; i < 9; i++)
		{
			Dagger(angle + 14f - (float)(i * 6), 0.2f);
			yield return new WaitForSeconds(0.018f);
		}
		yield return new WaitForSeconds(0.08f);
		yield return Play("SmallShot Recover", 0.08f, 1, 3);
	}

	private void Dagger(float angle, float power, HeroHit.Several? of = null)
	{
		Transform transform = Part("Dagger");
		if ((object)transform != null)
		{
			Vector2 vector = Towards(angle);
			HeroHit component = Shot.Throw(transform.gameObject, (Vector2)Me.position + ((of == null) ? new Vector2((float)Way * 0.8f, 0.2f) : (vector * 0.6f)), vector * 44f, Vector2.zero, 0.42f, this, power, Blow, "Dart", 90f).GetComponent<HeroHit>();
			if ((object)component != null)
			{
				component.Of = of;
			}
		}
	}

	private IEnumerator Chest()
	{
		Hold(floating: true);
		Meet(Foe(12f));
		Sound("SmallShot Antic");
		yield return Play("ChestShot Antic", 0.14f);
		Take("ChestShot");
		HeroHit.Several of = new HeroHit.Several
		{
			Most = 4
		};
		GameObject gameObject = Foe(12f);
		float aim = (((object)gameObject != null) ? (Mathf.Atan2(Me.position.y - Shell.Heart(gameObject).y, Mathf.Abs(Shell.Heart(gameObject).x - Me.position.x)) * 57.29578f) : 0f);
		for (int i = 0; i < 3; i++)
		{
			Place("Burst SmallShot", (Vector2)Me.position + new Vector2((float)(-Way) * 0.2f, -0.3f), 0.35f, "ChestShot Burst", 1f + 0.35f * (float)i);
			Sound((i % 2 == 0) ? "SmallShot LowHigh" : "SmallShot HighLow");
			Shake("SmallShake");
			for (int j = 0; j < 12; j++)
			{
				Dagger(aim + (float)(j * 30) + (float)((i - 1) * 4), 0.68f, of);
			}
			for (float t = 0f; t < 0.15f; t += Time.fixedDeltaTime)
			{
				Keep();
				Speed(0f, 1.5f);
				yield return new WaitForFixedUpdate();
			}
		}
		yield return Play("Jump", 0.1f);
	}

	private IEnumerator Tendrils()
	{
		Hold();
		Meet(Foe(12f));
		Sound("Tendril Antic");
		yield return Play("SmallShot Antic", 0.11f);
		Look.Play("SmallShot");
		Show("Burst SmallShot");
		Show("Tendrils/ST1");
		Show("Tendrils/ST2");
		Sound("Tendril Burst");
		Shake("SmallShake");
		yield return new WaitForSeconds(0.13f);
		Sound("Tendril Start");
		Shake("AverageShake");
		for (int i = 1; i < 4; i++)
		{
			Show("Tendrils/T" + i);
			IEnumerator s = Many("Tendrils/T Hit", (i == 3) ? 3 : 2, 0.31f, 0.065f);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
		}
		yield return Play("SmallShot Recover", 0.14f);
	}

	private IEnumerator Gleam()
	{
		bool air = !S.onGround;
		Hold(air);
		Sound("Focus Charge");
		Show("Focus Effects/Lines Anim", 0.9f);
		Play("Focus Antic", 0.22f);
		Vector2 at = (Vector2)Me.position + new Vector2((float)Way * 0.2f, -0.7f);
		GameObject gameObject = Place("Focus Blast", at, 1.7f);
		if ((object)gameObject != null)
		{
			Animator[] componentsInChildren = gameObject.GetComponentsInChildren<Animator>(includeInactive: true);
			foreach (Animator animator in componentsInChildren)
			{
				animator.speed = 1.6f;
			}
		}
		Sound("Ball Up");
		for (float t = 0f; t < 0.5f; t += Time.fixedDeltaTime)
		{
			Keep();
			Speed(0f, 0f);
			yield return new WaitForFixedUpdate();
		}
		Sound("Focus Burst");
		Shake("BigShake");
		Lighten(0.45f);
		Look.Play("Focus Burst");
		Show("Focus Effects/Heal Anim");
		Rest("Focus Effects/Lines Anim");
		Blast(at, 4.8f, 2.9f, null, 0.2f);
		yield return new WaitForSeconds(0.24f);
		if (air)
		{
			yield return Play("Jump", 0.08f);
		}
		else
		{
			yield return Play("Recover", 0.14f);
		}
	}

	private IEnumerator Plunge()
	{
		Hold(floating: true);
		Vector2 from = Me.position;
		Vector2 spot;
		float floor;
		if (S.onGround)
		{
			Sound("Tele Out");
			yield return Play("Tele Out", 0.1f);
			Guard(on: true);
			Hide(on: true);
			float x = from.x + (float)(Way * 6);
			for (float t = 0f; t < 0.18f; t += Time.deltaTime)
			{
				GameObject gameObject = Foe(40f);
				if ((object)gameObject != null && Mathf.Abs(gameObject.transform.position.x - from.x) < 18f)
				{
					x = gameObject.transform.position.x;
				}
				Speed(0f, 0f);
				yield return null;
			}
			spot = Shell.Ground(from, x);
			floor = spot.y + Height + 0.05f;
			Leap(new Vector2(spot.x, floor));
			Leap(Shell.Air(Me.position, new Vector2(spot.x, floor + 6.5f)));
			Hide(on: false);
			Burst("Tele Wave", 0.26f, "", fade: true);
			yield return Play("Tele In", 0.09f);
		}
		else
		{
			Speed(0f, 6f);
			yield return Play("DStab Antic", 0.12f);
			Guard(on: true);
			spot = Shell.Ground(from, Me.position.x);
			floor = spot.y + Height + 0.05f;
		}
		Sound("Stomp Down");
		Look.Play("DStab Stomp");
		Swing("Reach Down", 1.1f, 270f);
		for (float x = 0f; x < 0.5f; x += Time.fixedDeltaTime)
		{
			if (!(Me.position.y > floor + 0.3f))
			{
				break;
			}
			Keep();
			Speed(0f, -64f);
			yield return new WaitForFixedUpdate();
		}
		Rest("Reach Down");
		if (Me.position.y > floor + 1.5f)
		{
			Guard(on: false);
			Speed(0f, -10f);
			yield return Play("Jump", 0.08f);
			yield break;
		}
		Leap(new Vector2(spot.x, floor));
		Guard(on: false);
		Sound("Stomp Land");
		Show("Stomp Plumes/Slam Effect");
		Shake("AverageShake");
		Petals("Pt Land Dust", 0.1f);
		Look.Play("DStab Land");
		Sound("Plume Gen");
		HeroHit.Several of = new HeroHit.Several
		{
			Most = 2
		};
		for (int i = 0; i < 7; i++)
		{
			Vector2 at = Shell.Ground(spot + Vector2.up, spot.x + (float)(i - 3) * 1.9f);
			if (i == 3 || (Mathf.Abs(at.y - spot.y) < 2.5f && Mathf.Abs(at.x - spot.x) > 1f))
			{
				Pillar(at, (i == 3) ? 1f : 0.6f, of);
			}
		}
		yield return new WaitForSeconds(0.16f);
		Sound("Plume Up");
		Shake("AverageShake");
		yield return new WaitForSeconds(0.14f);
		yield return Play("Recover", 0.14f);
	}

	private void Pillar(Vector2 at, float power, HeroHit.Several of)
	{
		Transform transform = Part("Plume");
		GameObject go;
		BoxCollider2D box;
		if ((object)transform != null)
		{
			go = UnityEngine.Object.Instantiate(transform.gameObject, new Vector3(at.x, at.y, transform.position.z), Quaternion.identity);
			go.transform.localScale = new Vector3(0.8f, 0.8f, 1f);
			CircleCollider2D[] components = go.GetComponents<CircleCollider2D>();
			for (int i = 0; i < components.Length; i++)
			{
				UnityEngine.Object.DestroyImmediate(components[i]);
			}
			Rigidbody2D component = go.GetComponent<Rigidbody2D>();
			if ((object)component != null)
			{
				component.bodyType = RigidbodyType2D.Kinematic;
				component.linearVelocity = Vector2.zero;
			}
			box = go.AddComponent<BoxCollider2D>();
			box.isTrigger = true;
			box.enabled = false;
			box.offset = new Vector2(0f, 4f);
			box.size = new Vector2(2f, 8f);
			HeroHit component2 = go.GetComponent<HeroHit>();
			component2.Power = power;
			component2.Direction = 90f;
			component2.Fixed = Blow;
			component2.Of = of;
			component2.OnHit = (GameObject _) =>
			{
				Thump(hard: false);
			};
			go.SetActive(value: true);
			Game.Instance.StartCoroutine(Rise());
		}
		IEnumerator Rise()
		{
			tk2dSpriteAnimator look = go.GetComponent<tk2dSpriteAnimator>();
			if ((bool)look)
			{
				look.Play("Plume Antic");
			}
			yield return new WaitForSeconds(0.16f);
			if ((bool)go)
			{
				if ((bool)look)
				{
					look.Play("Plume Burst");
				}
				box.enabled = true;
				yield return new WaitForSeconds(0.25f);
				if ((bool)go)
				{
					box.enabled = false;
				}
				UnityEngine.Object.Destroy(go, 0.5f);
			}
		}
	}

	internal IEnumerator Counter()
	{
		Hold(!S.onGround);
		Sound("Counter Antic");
		yield return Play("Counter Antic", 0.05f);
		Show("Counter Flash");
		Sound("Counter Stance");
		IEnumerator s = Await("Counter Ready", (float num) => num < 0.5f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		if (!Struck)
		{
			yield return Play("Counter End", 0.14f);
			yield break;
		}
		Slow(0.2f, 0.5f);
		Shake("EnemyKillShake");
		Sound("CS Antic");
		yield return Play("Counter Block", 0.12f, 0, 2);
		GameObject foe = Attacker(16f);
		if (!foe)
		{
			Speed(Way * 12, 0f);
			s = Slash(0, 1.6f);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
			yield break;
		}
		Hold(floating: true);
		float side = Mathf.Sign(foe.transform.position.x - Me.position.x);
		for (int i = 0; i < 3; i++)
		{
			if (!foe)
			{
				break;
			}
			Sound("Tele Out");
			Burst("Tele Wave", 0.26f, "", fade: true);
			yield return Play("Tele Out", 0.045f, 2, 4);
			Hide(on: true);
			yield return new WaitForSeconds(0.03f);
			if (!foe)
			{
				break;
			}
			Vector2 vector = Shell.Heart(foe);
			Vector2 to = i switch
			{
				0 => new Vector2(vector.x - side * (Shell.Girth(foe) + 2f), Mathf.Max(vector.y, Me.position.y)), 
				1 => new Vector2(vector.x + side * (Shell.Girth(foe) + 2f), Mathf.Max(vector.y, Me.position.y)), 
				_ => vector + new Vector2((0f - side) * 1.2f, 3.4f), 
			};
			Leap(Shell.Air(vector, to));
			Meet(foe);
			Hide(on: false);
			yield return Play("Tele In", 0.035f, 1, 3);
			Hold(floating: true);
			if (i < 2)
			{
				s = Slash(i, 0.55f);
				while (s.MoveNext())
				{
					Keep();
					Speed(Way * 7, 0f);
					yield return s.Current;
				}
				continue;
			}
			Sound("Stomp Down");
			Look.Play("DStab Stomp");
			Swing("Reach Down", 1f, 270f);
			for (float t = 0f; t < 0.3f; t += Time.fixedDeltaTime)
			{
				if (S.onGround)
				{
					break;
				}
				Keep();
				Speed(0f, -56f);
				yield return new WaitForFixedUpdate();
			}
			Rest("Reach Down");
			Speed(0f, 0f);
			Hold();
			Sound("Stomp Land");
			Show("Stomp Plumes/Slam Effect");
			Shake("AverageShake");
			Lighten(0.25f);
			Petals("Pt Land Dust", 0.1f);
			yield return Play("DStab Land", 0.12f);
			yield return Play("Recover", 0.12f);
		}
		Hide(on: false);
	}

	protected override IEnumerator? Help(Vector2 to, bool ground, GameObject foe)
	{
		float num = Mathf.Abs(to.x);
		if (!ground)
		{
			return null;
		}
		if (num > 17f)
		{
			return null;
		}
		turn++;
		if (to.y > 4f || turn % 5 == 0)
		{
			return Plunge();
		}
		if (num < 4f)
		{
			return All();
		}
		if (!(num < 7f) || !(to.y < 2.5f))
		{
			if (!(num < 13f) || !(to.y < 2.5f) || turn % 2 != 0)
			{
				return Daggers(air: false, () => true);
			}
			return Thrust();
		}
		return Tendrils();
	}

	private IEnumerator All()
	{
		Speed(0f, 0f);
		for (int i = 0; i < 3; i++)
		{
			IEnumerator s = Slash(i, (i == 2) ? 1.1f : 0.7f);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
		}
	}
}
