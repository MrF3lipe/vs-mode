using System;
using System.Collections;
using System.Collections.Generic;
using GlobalEnums;
using UnityEngine;

namespace CrossBosses;

internal class Seth : Shell
{
	private Shot? shield;

	private int turn;

	protected override string Running => "Hop";

	protected override float Lift
	{
		get
		{
			if (!(Round >= 0f) || !S.onGround)
			{
				return 0f;
			}
			return 0.4f * Mathf.Sin(MathF.PI * Round);
		}
	}

	internal override float DashTime => 0.19f;

	protected override Manner Ways => new Manner
	{
		Apart = 3.6f,
		Rest = 1.2f,
		Longest = 1.8f,
		Bold = 0.6f,
		Enter = Dive
	};

	protected override void Awake()
	{
		base.Awake();
		Reach("Reach Up", new Vector2(0f, 1.8f), new Vector2(5f, 3f));
		Reach("Reach Down", new Vector2(0f, -1.7f), new Vector2(2.4f, 3f));
		Reach("Reach Whirl", new Vector2(0f, 0.2f), new Vector2(6.8f, 4.6f));
	}

	protected override string Pose(string hers, HeroControllerStates s, Vector2 speed)
	{
		if (s.dead || Defeat.Now)
		{
			return Defeat.Down ? "Death#3" : "Death Air";
		}
		string result;
		if (hers == "Roar Lock")
		{
			result = "Block Stance#2";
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
				result = "Slash Dash";
			}
			else if (hers.Contains("Bind") || hers.Contains("Needolin"))
			{
				result = "Sing";
			}
			else if (hers.Contains("Taunt") || hers.Contains("Challenge"))
			{
				result = "Roar";
			}
			else if (s.wallSliding)
			{
				result = "Evade#2";
			}
			else if (s.onGround)
			{
				if (hers.StartsWith("HardLand"))
				{
					result = "Shield Dive Land#4";
				}
				else if (Mathf.Abs(speed.x) > 1f)
				{
					result = "Hop*0.27";
				}
				else
				{
					result = (hers.StartsWith("Land") ? "Land" : "Idle");
				}
			}
			else
			{
				result = ((speed.y > 1.5f) ? "Jump" : "Fall");
			}
		}
		return result;
	}

	protected override void Again()
	{
		Sound("Hop");
	}

	protected override void Cry()
	{
		Voice("Stun Damage", always: true);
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
			return Sound("Jump Launch");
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
		Petals("Pt Dust", 0.12f);
	}

	internal override void Healing(bool done)
	{
		if (done)
		{
			Petals("Pt Leaf", 0.25f);
			Sound("Catch Ground");
		}
		else
		{
			Voice("Roar Antic", always: true);
		}
	}

	protected override void Attack(AttackDirection where)
	{
		switch (where)
		{
		case AttackDirection.upward:
			Busy(0.2f, 0.33f);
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
			Sound("Slash Combo 3");
			Voice("Slash Combo 9");
			Petals("Pt Dust", 0.2f);
			Do(Charge("Slash Hit 1", 1f, (Clip: "Slash Dash", From: 0, To: 0), (Clip: "Slash Combo 2", From: 0, To: 1), (Clip: "Slash Combo 3", From: 0, To: 1), 32f));
		}
		else if (!S.onGround)
		{
			Do(Slash(1 - Aloft(), quick: true));
		}
		else
		{
			Do(Slash(Next()));
		}
	}

	private IEnumerator Slash(int number, bool quick = false)
	{
		var (clip, one, two, step, after) = number switch
		{
			0 => ("Slash Combo 2", "Slash Hit 1", "Slash Hit 2", "Slash Combo 3", "Slash Combo 3"), 
			1 => ("Slash Combo 4", "Slash Hit 3", "Slash Hit 4", "Slash Combo 5", "Slash Combo 5"), 
			_ => ("Slash Combo 6", "Slash Hit 5", "Slash Hit 6", "Slash Combo 9", "Slash Combo 7"), 
		};
		if (number == 2)
		{
			Voice(step);
		}
		Sound(step);
		Petals("Pt Dust", 0.08f);
		Swing(one, two, (number == 2) ? 1.1f : 0.7f);
		yield return Play(clip, 0.12f, 0, 1);
		Rest(one);
		Rest(two);
		Seth seth = this;
		string clip2 = after;
		float seconds;
		if (number == 2)
		{
			seconds = 0.17f;
		}
		else
		{
			seconds = (quick ? 0.07f : 0.09f);
		}
		yield return seth.Play(clip2, seconds);
	}

	private IEnumerator Up()
	{
		Sound("Fade Slash 4");
		HeroHit.Several of = new HeroHit.Several();
		string[] array = new string[2] { "Reach Up", "FadeSlash Hit 4" };
		foreach (string path in array)
		{
			HeroHit heroHit = Swing(path, 0.8f, 90f);
			if ((object)heroHit != null)
			{
				heroHit.Of = of;
				heroHit.OnHit = (GameObject _) =>
				{
					Thump(hard: false);
				};
			}
		}
		yield return Play("FadeSlash", 0.13f, 5, 6);
		Rest("Reach Up");
		Rest("FadeSlash Hit 4");
		yield return Play("FadeSlash", 0.07f, 8, 8);
	}

	private IEnumerator Down()
	{
		Shell.Hero.CancelHeroJump();
		Sound("Jump Dive");
		Show("ADash Effect");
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
		Still("Shield Dive", 7);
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
			Sound("Block Hit U");
			yield return Play("Catch", 0.2f);
		}
		else if (S.onGround)
		{
			Sound("Land");
			Petals("Pt Land", 0.1f);
			yield return Play("Shield Dive Land", (Mathf.Abs(Shell.Hero.move_input) > 0.1f) ? 0.06f : 0.16f, 3, 4);
		}
		else
		{
			yield return Play("Fall", 0.1f);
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
		if ((bool)shield && Shell.Asked(Shell.Keys.SuperDash))
		{
			return;
		}
		Pick((Cost: 1, Move: () => Throw(!S.onGround, () => Held)), (Cost: 4, Move: Fade), (Cost: 6, Move: Rising), (Cost: 4, Move: Dive));
	}

	protected override Func<IEnumerator>? Heavy(int way)
	{
		return Stab;
	}

	private IEnumerator Throw(bool air, Func<bool> held)
	{
		float pressed = Time.time;
		float angle = (air ? Slant(20f, -30f, 55f, (!Alone && Shell.Keys.Down.IsPressed) ? 35 : 0) : 0f);
		Hold(air);
		Voice("Throw Antic");
		Sound("Throw Antic");
		yield return Play("Shield Throw Antic", 0.08f, 3, 5);
		Sound("Throw Shield");
		Transform transform = Part("Shield Projectile");
		if ((object)transform != null)
		{
			shield = Shot.Throw(transform.gameObject, (Vector2)Me.position + new Vector2((float)Way * 1.4f, 0f), Towards(angle) * 42f, Vector2.zero, 0.27f, this, 0.55f, Blow, "Shield");
			shield.Caught = Caught;
		}
		Play(air ? "Shield Throw A" : "Shield Throw G", 0.16f);
		yield return new WaitForSeconds(0.13f);
		while (held() && Time.time - pressed < 0.24f)
		{
			yield return null;
		}
		if (held() && (bool)shield && Pay(1))
		{
			Vector2 from = Me.position;
			Sound("Tele Out");
			Guard(on: true);
			yield return Play("Tele Out NoShield", 0.06f);
			Hide(on: true);
			yield return new WaitForSeconds(0.04f);
			Vector2 vector = (shield ? ((Vector2)shield.transform.position) : (from + new Vector2(Way * 8, 0f)));
			GameObject gameObject = Foe(12f);
			if ((object)gameObject != null)
			{
				vector = new Vector2(gameObject.transform.position.x + (float)Way * (Shell.Girth(gameObject) + 2.4f), gameObject.transform.position.y);
			}
			Leap(Shell.Air(from, air ? vector : new Vector2(vector.x, from.y)));
			Hide(on: false);
			Sound("Tele In");
			GameObject gameObject2 = Foe(12f);
			if ((object)gameObject2 != null)
			{
				Face(gameObject2.transform.position.x - Me.position.x);
			}
			yield return Play("Tele In NoShield", 0.07f);
			if ((bool)shield)
			{
				UnityEngine.Object.Destroy(shield.gameObject);
				shield = null;
			}
			Sound("Catch Air");
			Sound("Catch Ground");
			yield return Play("Stab Attack Catch", 0.06f, 3, 4);
			Hold(air);
			Sound("Stab");
			Petals("Pt Dust", 0.15f);
			Swing("Stab Hit 2", 0.9f);
			Play("Stab Attack Catch", 0.26f, 5, 11);
			float speed = 36f;
			for (float t = 0f; t < 0.14f; t += Time.fixedDeltaTime)
			{
				Keep();
				Speed((float)Way * speed, 0f);
				speed *= 0.84f;
				yield return new WaitForFixedUpdate();
			}
			Rest("Stab Hit 2");
			Speed(0f, 0f);
			Guard(on: false);
			yield return Play("Stab Attack Catch", 0.12f, 14, 17);
		}
	}

	private void Caught()
	{
		Sound("Catch Ground");
		if (!Moving && !S.dead)
		{
			Do(Catch());
		}
	}

	private IEnumerator Catch()
	{
		yield return Play("Catch Quick", 0.09f);
	}

	private IEnumerator Stab()
	{
		bool air = !S.onGround;
		Hold(air);
		Meet(Foe(14f));
		Voice("Stab Antic");
		Sound("Stab Antic");
		yield return Play("Stab Antic", 0.1f, 2, 5);
		Sound("Stab Launch");
		Sound("Stab");
		Petals("Pt Dust", 0.3f);
		IEnumerator s = Rush("Stab Hit 1", "Stab Attack", 60f, 0.2f, 0.7f, 3, air ? Slant(14f, -25f, 50f, 0f) : 0f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		Hold(!S.onGround);
		Speed(Way * 4, 0f);
		yield return Play("Stab Attack", 0.18f, 13, 16);
	}

	private IEnumerator Fade()
	{
		bool air = !S.onGround;
		Hold(air);
		Meet(Foe(14f));
		Voice("Fade Slash Antic", always: true);
		Sound("Fade Slash Antic");
		yield return Play("FadeSlash Antic", 0.11f, 0, 3);
		Guard(on: true);
		Petals("Pt Dust", 0.3f);
		Show("ADash Effect");
		Sound("Fade Slash 1");
		Vector2 way = Towards(air ? Slant(14f, -40f, 65f, 8f) : 0f);
		bool met = false;
		float speed = 62f;
		Dictionary<GameObject, int> cut = new Dictionary<GameObject, int>();
		int i = 0;
		int value;
		while (i < 3)
		{
			string part = "FadeSlash Hit " + (i + 1);
			HeroHit heroHit = Swing(part, 0.72f);
			if ((object)heroHit != null)
			{
				bool quiet = i == 1;
				heroHit.OnHit = (GameObject key2) =>
				{
					cut.TryGetValue(key2, out var value2);
					cut[key2] = value2 + 1;
					met = true;
					if (!quiet)
					{
						Thump(hard: false);
					}
				};
			}
			Play("FadeSlash", 0.075f, i, i);
			if (i == 2)
			{
				Sound("Fade Slash 4");
			}
			for (float t = 0f; t < 0.075f * Calm; t += Time.fixedDeltaTime)
			{
				Keep();
				Body.linearVelocity = way * (met ? Mathf.Min(speed, 34f) : speed);
				speed *= 0.97f;
				yield return new WaitForFixedUpdate();
			}
			Rest(part);
			value = i++;
		}
		foreach (KeyValuePair<GameObject, int> item in cut)
		{
			item.Deconstruct(out var key, out value);
			GameObject who = key;
			int num = value;
			if (num < 3)
			{
				StartCoroutine(After(who, 3 - num, 0.72f, (Way <= 0) ? 180 : 0));
			}
		}
		Guard(on: false);
		Hold(!S.onGround);
		Speed(Way * 6, 0f);
		yield return Play("FadeSlash Recover", 0.13f);
	}

	private IEnumerator Rising()
	{
		Hold(floating: true);
		Meet(Foe(9f));
		Voice("Slash Combo 9", always: true);
		yield return Play("FadeSlash", 0.09f, 3, 4);
		Slip();
		Petals("Pt Dust", 0.2f);
		Sound("Fade Slash 4");
		Look.Play("FadeSlash Cyclone");
		GameObject foe = Foe(9f);
		float since = Time.time;
		IEnumerator s = Many("Reach Whirl", 7, 0.41f, 0.062f, () =>
		{
			if (!Look.Playing)
			{
				Look.Play("FadeSlash Cyclone");
			}
			Keep();
			float num = Time.time - since;
			float x = (foe ? Mathf.Clamp((Shell.Heart(foe).x - Me.position.x) * 7f, -14f, 14f) : ((float)(Way * 5)));
			Speed(x, (num < 0.2f) ? 6 : 19);
		}, carries: true);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		Speed(Way * 3, 5f);
		yield return Play("FadeSlash Recover", 0.12f);
	}

	private IEnumerator Whirl(int times, float power)
	{
		Hold(floating: true);
		Voice("Fade Slash Antic");
		Guard(on: true);
		Play("FadeSlash", 0.1f, 2, 4);
		Vector2 way = Towards(Slant(9f, -30f, 60f, 10f));
		GameObject foe = Foe(9f);
		for (float t = 0f; t < 0.18f && (t < 0.07f || ((bool)foe && Vector2.Distance(foe.transform.position, Me.position) > Shell.Girth(foe) + 2.2f)); t += Time.fixedDeltaTime)
		{
			Go(1f);
			yield return new WaitForFixedUpdate();
		}
		Sound("Fade Slash 4");
		Look.Play("FadeSlash Cyclone");
		float left = 1f;
		IEnumerator s = Many("Reach Whirl", times, power, 0.066f, () =>
		{
			left *= 0.94f;
			if (!Look.Playing)
			{
				Look.Play("FadeSlash Cyclone");
			}
			Go(left);
		});
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		Guard(on: false);
		Speed(way.x * 5f, 6f);
		yield return Play("FadeSlash Recover", 0.12f);
		void Go(float part)
		{
			if ((bool)foe)
			{
				Cling(foe, 0.8f, 30f, up: true);
			}
			else
			{
				Keep();
				Body.linearVelocity = way * 26f * part;
			}
		}
	}

	private IEnumerator Sweep()
	{
		Hold();
		Voice("Fade Slash Antic", always: true);
		Sound("Fade Slash Antic");
		yield return Play("FadeSlash Antic", 0.1f, 0, 3);
		Guard(on: true);
		Petals("Pt Dust", 0.3f);
		GameObject caught = null;
		float speed = 46f;
		for (int i = 0; i < 6; i++)
		{
			if (i == 0)
			{
				Sound("Fade Slash 1");
			}
			if (i == 3)
			{
				Sound("Fade Slash 4");
				Speed(0f, 0f);
				yield return Play("FadeSlash", 0.05f, 3, 4);
				speed = 16f;
			}
			string part = "FadeSlash Hit " + (i + 1);
			HeroHit heroHit = Swing(part, (i < 3) ? 0.35f : 0.42f);
			if ((object)heroHit != null)
			{
				bool quiet = i != 0 && i != 5;
				heroHit.OnHit = (GameObject who) =>
				{
					caught = who;
					if (!quiet)
					{
						Thump(hard: false);
					}
				};
			}
			if (i < 3)
			{
				Play("FadeSlash", 0.055f, i, i);
			}
			else
			{
				Play("FadeSlash", 0.075f, i * 2 - 1, i * 2);
			}
			float t = 0f;
			for (float whole = ((i < 3) ? 0.055f : 0.075f) * Calm; t < whole; t += Time.fixedDeltaTime)
			{
				if ((bool)caught)
				{
					Cling(caught, 0.9f, 34f, up: false);
				}
				else
				{
					Keep();
					Speed((float)Way * speed, 0f);
					speed *= 0.95f;
				}
				yield return new WaitForFixedUpdate();
			}
			Rest(part);
		}
		Guard(on: false);
		Speed(0f, 0f);
		yield return Play("FadeSlash Recover", 0.13f);
	}

	private IEnumerator Dive()
	{
		bool onGround = S.onGround;
		Hold(floating: true);
		Meet(Foe(14f));
		Voice("Throw Antic", always: true);
		if (onGround)
		{
			Sound("Jump Launch");
			Petals("Pt Land", 0.05f);
			float up = 40f;
			Play("Shield Dive", 0.17f, 0, 5);
			for (float t = 0f; t < 0.17f; t += Time.fixedDeltaTime)
			{
				Keep();
				Speed(-Way * 2, up);
				up *= 0.87f;
				yield return new WaitForFixedUpdate();
			}
			Meet(Foe(14f));
		}
		else
		{
			yield return Play("Shield Dive", 0.09f, 3, 5);
		}
		Sound("Jump Dive");
		Show("ADash Effect");
		Guard(on: true);
		Still("Shield Dive", 7);
		Swing("Reach Down", 0.7f, 270f);
		Vector2 way = Towards(Slant(16f, 40f, 88f, 60f));
		for (float up = 0f; up < 0.6f; up += Time.fixedDeltaTime)
		{
			if (S.onGround)
			{
				break;
			}
			Keep();
			Body.linearVelocity = way * Dives(60f);
			yield return new WaitForFixedUpdate();
		}
		Rest("Reach Down");
		Speed(0f, 0f);
		Guard(on: false);
		if (!S.onGround)
		{
			yield return Play("Fall", 0.1f);
			yield break;
		}
		Sound("Dive Land");
		Shake("AverageShake");
		Blast(1.5f);
		Petals("Pt Land", 0.12f);
		yield return Play("Shield Dive Land", 0.18f, 0, 2);
		yield return Play("Shield Dive Land", 0.1f, 3, 4);
	}

	private IEnumerator Slam()
	{
		Hold(floating: true);
		Voice("Throw Antic", always: true);
		Sound("Tele Out");
		Vector2 from = Me.position;
		yield return Play("Tele Out", 0.07f);
		Guard(on: true);
		Hide(on: true);
		float x = from.x + (float)(Way * 6);
		for (float t = 0f; t < 0.2f; t += Time.deltaTime)
		{
			GameObject gameObject = Foe(40f);
			if ((object)gameObject != null && Mathf.Abs(gameObject.transform.position.x - from.x) < 18f)
			{
				x = gameObject.transform.position.x;
			}
			Speed(0f, 0f);
			yield return null;
		}
		Vector2 spot = Shell.Ground(from, x);
		float floor = spot.y + Height + 0.05f;
		Leap(new Vector2(spot.x, floor));
		Leap(Shell.Air(Me.position, new Vector2(spot.x, floor + 6f)));
		Hide(on: false);
		Sound("Tele In");
		yield return Play("Tele In", 0.08f);
		Still("Shield Dive", 7);
		Sound("Jump Dive");
		Show("ADash Effect");
		Swing("Reach Down", 0.7f, 270f);
		for (float t = 0f; t < 0.4f; t += Time.fixedDeltaTime)
		{
			if (!(Me.position.y > floor + 0.3f))
			{
				break;
			}
			Keep();
			Speed(0f, -60f);
			yield return new WaitForFixedUpdate();
		}
		Rest("Reach Down");
		Leap(new Vector2(spot.x, floor));
		Sound("Dive Land");
		Shake("AverageShake");
		Blast(2.3f);
		Petals("Pt Land", 0.12f);
		yield return Play("Shield Dive Land", 0.2f, 0, 2);
		Guard(on: false);
		yield return Play("Shield Dive Land", 0.14f, 3, 4);
	}

	private void Blast(float power)
	{
		Transform transform = Part("Stomp Blast");
		if ((object)transform == null)
		{
			return;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(transform.gameObject, transform.position, Quaternion.identity);
		Vector3 lossyScale = transform.lossyScale;
		gameObject.transform.localScale = new Vector3(Mathf.Abs(lossyScale.x) * 0.85f, lossyScale.y * 0.85f, 1f);
		Transform transform2 = gameObject.transform.Find("damager");
		if ((bool)transform2)
		{
			transform2.SetParent(null, worldPositionStays: true);
		}
		gameObject.SetActive(value: true);
		UnityEngine.Object.Destroy(gameObject, 2.5f);
		if (!transform2)
		{
			return;
		}
		HeroHit component = transform2.GetComponent<HeroHit>();
		if ((object)component != null)
		{
			transform2.gameObject.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
			component.Power = power;
			component.Direction = 90f;
			component.Fixed = Blow;
			component.OnHit = (GameObject _) =>
			{
				Thump(hard: true);
			};
			transform2.gameObject.SetActive(value: true);
			UnityEngine.Object.Destroy(transform2.gameObject, 0.18f);
		}
	}

	protected override IEnumerator? Help(Vector2 to, bool ground, GameObject foe)
	{
		float num = Mathf.Abs(to.x);
		if (!ground)
		{
			if (!(num < 5f) || !(Mathf.Abs(to.y) < 5f))
			{
				return null;
			}
			return Whirl(6, 0.35f);
		}
		if (num > 17f)
		{
			return null;
		}
		turn++;
		if (to.y > 4f || turn % 5 == 0)
		{
			return Slam();
		}
		if (num < 5f)
		{
			if (turn % 2 != 0)
			{
				return Sweep();
			}
			return All();
		}
		if (!shield && (turn % 2 != 0 || !(num < 12f) || !(to.y < 3f)))
		{
			return Throw(air: false, () => true);
		}
		if (turn % 4 != 0)
		{
			return Stab();
		}
		return Fade();
	}

	private IEnumerator All()
	{
		Speed(0f, 0f);
		for (int i = 0; i < 3; i++)
		{
			IEnumerator s = Slash(i);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
		}
	}

	private void OnDisable()
	{
		if ((bool)shield)
		{
			UnityEngine.Object.Destroy(shield.gameObject);
		}
	}
}
