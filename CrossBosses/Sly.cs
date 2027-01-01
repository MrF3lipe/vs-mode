using System;
using System.Collections;
using GlobalEnums;
using UnityEngine;

namespace CrossBosses;

internal class Sly : Shell
{
	private int turn;

	protected override float Runs => 10.2f;

	internal override float DashTime => 0.19f;

	protected override float Near => 3f;

	protected override Manner Ways => new Manner
	{
		Apart = 3f,
		Rest = 0.8f,
		Longest = 1.4f,
		Bold = 0.7f,
		Enter = Stomp,
		Aside = 0f
	};

	protected override void Awake()
	{
		base.Awake();
		Reach("Reach Up", new Vector2(0f, 1.8f), new Vector2(5f, 3.8f));
		Reach("Reach Down", new Vector2(0f, -1f), new Vector2(2f, 2.4f));
		Reach("Reach Round", new Vector2(0f, -0.2f), new Vector2(7.6f, 2.4f));
	}

	protected override string Pose(string hers, HeroControllerStates s, Vector2 speed)
	{
		if (s.dead || Defeat.Now)
		{
			return Defeat.Down ? "Stun#3" : "Stun Air";
		}
		string result;
		if (hers == "Roar Lock")
		{
			result = "Charge Ground#2";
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
				result = "Charge Ground";
			}
			else if (hers.Contains("Taunt") || hers.Contains("Challenge"))
			{
				result = "Bow";
			}
			else if (s.wallSliding)
			{
				result = "Wall Charge";
			}
			else if (s.onGround)
			{
				if (hers.StartsWith("HardLand"))
				{
					result = "Land";
				}
				else if (Mathf.Abs(speed.x) > 1f)
				{
					result = "Run";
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

	protected override void Cry()
	{
		Sound("Stun Reset");
	}

	internal override bool Instead(HeroSounds what)
	{
		switch (what)
		{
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
		Petals("Pt Dash", 0.12f);
	}

	internal override void Healing(bool done)
	{
		if (done)
		{
			Show("Sharp Flash");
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
				Do(Pogo("Stomp", "Stomp", (Clip: "Jump", From: 0, To: 3), (Clip: "Land", From: 0, To: 2), (Clip: "Fall", From: 0, To: 1)));
				return;
			}
			break;
		}
		if (Charging)
		{
			Sound("D Slash S1");
			Show("DSlash Effect");
			Petals("Pt Dash", 0.1f);
			Do(Charge("DS1", 1f, (Clip: "Attack1 S1", From: 0, To: 0), (Clip: "Attack1 S2", From: 0, To: 0), (Clip: "Attack1 S3", From: 0, To: 1), 32f, 0.16f));
			return;
		}
		if (!S.onGround)
		{
			Do((Aloft() == 0) ? First(0.7f) : Second(0.7f));
			return;
		}
		switch (Next())
		{
		case 0:
			Do(First(0.7f));
			break;
		case 1:
			Do(Second(0.7f));
			break;
		default:
			Do(Around(1.1f));
			break;
		}
	}

	private IEnumerator First(float power)
	{
		Sound("Slash S1");
		HeroHit.Several one = new HeroHit.Several();
		HeroHit heroHit = Swing("S1", power);
		if ((object)heroHit != null)
		{
			heroHit.Of = one;
		}
		yield return Play("Attack1 S1", 0.05f);
		Rest("S1");
		HeroHit heroHit2 = Swing("S2", power);
		if ((object)heroHit2 != null)
		{
			heroHit2.Of = one;
		}
		yield return Play("Attack1 S2", 0.07f);
		Rest("S2");
		yield return Play("Attack1 S3", 0.08f);
	}

	private IEnumerator Second(float power)
	{
		Sound("BSlash S1");
		yield return Play("Attack2 S1", 0.03f);
		HeroHit.Several one = new HeroHit.Several();
		HeroHit heroHit = Swing("S3", power);
		if ((object)heroHit != null)
		{
			heroHit.Of = one;
		}
		yield return Play("Attack2 S2", 0.07f);
		Rest("S3");
		HeroHit heroHit2 = Swing("S4", power);
		if ((object)heroHit2 != null)
		{
			heroHit2.Of = one;
		}
		yield return Play("Attack2 S3", 0.05f);
		Rest("S4");
		yield return Play("Attack2 S4", 0.07f, 0, 1);
	}

	private IEnumerator Around(float power)
	{
		Sound("Slash S1");
		Petals("Pt Spinslash", 0.1f);
		if (S.onGround)
		{
			Speed(Way * 9, Body.linearVelocity.y);
		}
		Swing("Reach Round", power);
		yield return Play("Cyclone", 0.15f);
		Rest("Reach Round");
		yield return Play("Spin Slash Recover", 0.14f, 1, 3);
	}

	private IEnumerator Up()
	{
		Sound("BSlash S1");
		Swing("Reach Up", 0.8f, 90f);
		yield return Play("Attack2 S2", 0.12f);
		Rest("Reach Up");
		yield return Play("Slash Recover", 0.08f, 1, 2);
	}

	protected override void Skills()
	{
		Pick((Cost: 1, Move: Throw), (Cost: 4, Move: Leap), (Cost: 6, Move: Rage), (Cost: 4, Move: Stomp));
	}

	protected override Func<IEnumerator>? Heavy(int way)
	{
		if (way == 0)
		{
			if (!Charging)
			{
				return () => Great(ready: true);
			}
			return Darting;
		}
		return () => Cyclone(ready: true);
	}

	private IEnumerator Throw()
	{
		bool air = !S.onGround;
		Hold(air);
		float angle = Slant(20f, -45f, air ? 65 : 8, 0f);
		Sound("Slash Antic");
		yield return Play("Attack2 Antic", 0.12f, 2, 3);
		Sound("BSlash S1");
		yield return Play("Attack2 S1", 0.03f);
		Transform transform = Part("Thrown");
		if ((object)transform == null)
		{
			yield break;
		}
		bool caught = false;
		Shot nail = Shot.Throw(transform.gameObject, (Vector2)Me.position + Towards(angle) * 1.6f, Towards(angle) * 42f, Vector2.zero, 0.24f, this, 0.6f, Blow, "Nail Spin");
		nail.Caught = () =>
		{
			caught = true;
		};
		tk2dSpriteAnimator component = nail.GetComponent<tk2dSpriteAnimator>();
		if ((object)component != null && (bool)component)
		{
			component.ClipFps = 26f;
		}
		if (!Alone)
		{
			bool paid = false;
			bool tried = false;
			nail.Stays = () =>
			{
				if (!Held)
				{
					return false;
				}
				if (!tried)
				{
					tried = true;
					paid = Pay(1);
				}
				return paid;
			};
			nail.Little = 0.24f;
		}
		if (S.onGround)
		{
			Look.Play("Nail Call");
		}
		else
		{
			Take("Stun Air");
		}
		for (float t = 0f; t < 2.6f; t += Time.deltaTime)
		{
			if (caught)
			{
				break;
			}
			if (!nail)
			{
				break;
			}
			if (air)
			{
				Speed((float)Way * 1.5f, Mathf.Max(-3f, Body.linearVelocity.y));
			}
			yield return null;
		}
		Sound("Grabbing");
		Petals("Pt Catch", 0.06f);
		yield return Play(S.onGround ? "Land" : "Fall", 0.09f, 0, 1);
	}

	private IEnumerator Gather(float seconds)
	{
		Sound("GSlash Charge");
		Show("NA Charge", seconds);
		yield return Play("Charge Ground", seconds, 0, 5);
		Rest("NA Charge");
		Sound("GSlash Charged");
		Show("NA Charged", 0.35f);
	}

	private IEnumerator Great(bool ready = false)
	{
		Hold();
		Meet(Foe(14f));
		if (!ready)
		{
			IEnumerator s = Gather(0.26f);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
		}
		Rest("NA Charged");
		Sound("GSlash 1");
		Show("Sharp Flash");
		Show("GSlash Effect");
		Speed(Way * 16, 0f);
		yield return Play("Attack2 S1", 0.05f);
		Shake("EnemyKillShake");
		Swing("GS1", ready ? 1.65f : 1.5f);
		Vector2 feet = Feet;
		if (!ready && S.onGround)
		{
			Transform transform = Part("Shockwave");
			if ((object)transform != null)
			{
				Shot.Throw(transform.gameObject, feet + new Vector2((float)Way * 2.4f, 0f), new Vector2(Way * 36, 0f), Vector2.zero, 0.42f, this, 0.55f, Blow, "Shockwave").gameObject.name = "Wave";
			}
		}
		yield return Play("Attack2 S2", 0.09f);
		Rest("GS1");
		Speed(Way * 5, 0f);
		Swing("GS2", ready ? 0.45f : 0.5f);
		yield return Play("GSlash End", 0.12f);
		Rest("GS2");
		yield return Play("Slash Recover", 0.18f);
	}

	private IEnumerator Darting()
	{
		Hold();
		Rest("NA Charged");
		Meet(Foe(6f));
		Show("Sharp Flash");
		Sound("Dash Forward");
		Petals("Pt Dash", 0.2f);
		Take("Dash");
		GameObject foe = Foe(16f);
		Guard(on: true);
		for (float t = 0f; t < 0.15f; t += Time.fixedDeltaTime)
		{
			if ((bool)foe && (Shell.Heart(foe).x - Me.position.x) * (float)Way < Shell.Girth(foe) + 1.6f)
			{
				break;
			}
			Speed(Way * 66, 0f);
			yield return new WaitForFixedUpdate();
		}
		Guard(on: false);
		Sound("D Slash S1");
		Show("DSlash Effect");
		Shake("EnemyKillShake");
		Speed(Way * 20, 0f);
		Swing("DS1", 2.1f);
		yield return Play("Attack1 S1", 0.05f);
		yield return Play("Attack1 S2", 0.07f);
		Rest("DS1");
		Speed(Way * 6, 0f);
		yield return Play("Attack1 S3", 0.14f);
		yield return Play("Slash Recover", 0.1f, 1, 2);
	}

	private IEnumerator Cyclone(bool ready = false)
	{
		Hold(!S.onGround);
		IEnumerator s;
		if (!ready)
		{
			s = Gather(0.2f);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
		}
		Slip();
		Rest("NA Charged");
		Sound("Cyclone Start");
		Sound("Cycloning");
		Shake("AverageShake");
		Show("Sharp Flash");
		Petals("Pt Cyclone", 0.55f);
		Look.Play("Cyclone");
		Look.ClipFps = 28f;
		GameObject foe = Foe(8f);
		s = Many("Reach Round", 7, ready ? 0.3f : 0.33f, 0.08f, () =>
		{
			if ((bool)foe)
			{
				Cling(foe, ready ? 1.5f : 0.6f, 13f, up: false);
			}
			else
			{
				Keep();
				Speed(Way * 11, 0f);
			}
		});
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		Hold();
		yield return Play("Spin Slash Recover", 0.14f, 1, 3);
	}

	private IEnumerator Leap()
	{
		bool low = S.onGround;
		Hold(floating: true);
		Sound("Stomp Antic");
		if (low)
		{
			Sound("Jump");
			Speed(Way * 3, 14f);
		}
		yield return Play("SpinStomp Antic", 0.13f);
		Guard(on: true);
		Sound("Spin Slash Launch");
		Petals("Pt Spinslash", 0.3f);
		Look.Play("Spin Slash");
		Look.ClipFps = 28f;
		Foe(14f);
		Vector2 way = Towards(Slant(14f, -40f, 60f, low ? 5 : 15));
		GameObject caught = null;
		float next = 0f;
		int blows = 0;
		for (float t = 0f; t < 0.46f; t += Time.fixedDeltaTime)
		{
			if (blows >= 5)
			{
				break;
			}
			if (t >= next)
			{
				next += 0.08f;
				HeroHit heroHit = Swing("Spin Tink", 0.42f);
				if ((object)heroHit != null)
				{
					_ = blows;
					heroHit.OnHit = (GameObject who) =>
					{
						if (!caught)
						{
							caught = who;
							Thump(hard: false);
						}
						blows++;
					};
				}
			}
			Keep();
			if ((bool)caught)
			{
				Cling(caught, 0.2f, 14f, up: true);
			}
			else
			{
				Body.linearVelocity = way * 36f;
			}
			yield return new WaitForFixedUpdate();
		}
		Rest("Spin Tink");
		Guard(on: false);
		Speed(Way * 4, 7f);
		yield return Play("Spin Slash Recover", 0.12f);
	}

	private IEnumerator Stomp()
	{
		bool onGround = S.onGround;
		Hold(floating: true);
		Sound("Stomp Antic");
		if (onGround)
		{
			Sound("Jump");
		}
		Speed(0f, onGround ? 32 : 8);
		yield return Play("Stomp Antic", 0.14f, 0, 4);
		Guard(on: true);
		Sound("Stomp");
		Take("Stomp");
		Swing("Reach Down", 1f, 270f);
		for (float t = 0f; t < 0.7f; t += Time.fixedDeltaTime)
		{
			if (S.onGround)
			{
				break;
			}
			Keep();
			Speed(0f, -64f);
			yield return new WaitForFixedUpdate();
		}
		Rest("Reach Down");
		Speed(0f, 0f);
		Guard(on: false);
		if (!S.onGround)
		{
			yield return Play("Fall", 0.08f);
			yield break;
		}
		Sound("Dstab Land");
		Show("Slam Effect");
		Petals("Pt Land", 0.06f);
		Shake("AverageShake");
		Swing("S2", 0.7f);
		Blast(Feet + Vector2.up * 0.6f, 2.4f, 0.7f);
		yield return Play("Attack1 S2", 0.08f);
		Rest("S2");
		yield return Play("Attack1 S3", 0.08f);
		Meet(Foe(6f));
		Sound("BSlash S1");
		Swing("S3", 0.7f);
		yield return Play("Attack2 S2", 0.08f);
		Rest("S3");
		yield return Play("Attack2 S4", 0.12f, 0, 3);
	}

	private IEnumerator Rage()
	{
		Hold(floating: true);
		Sound("Air Roar");
		Petals("Pt Rage", 0.9f);
		Shake("AverageShake");
		yield return Play("Air Roar 1", 0.18f, 2, 4);
		Guard(on: true);
		GameObject gameObject = Foe(24f);
		Vector2 middle = (((object)gameObject != null) ? Shell.Heart(gameObject) : ((Vector2)Me.position + new Vector2(Way * 5, 1.5f)));
		HeroHit.Several of = new HeroHit.Several
		{
			Most = 4
		};
		Vector2[] array = new Vector2[4]
		{
			new Vector2(5.4f, 3.4f),
			new Vector2(-5.4f, 4.4f),
			new Vector2(5.4f, 0.4f),
			new Vector2(-4.6f, 2.8f)
		};
		int side = Way;
		Vector2[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			Vector2 vector = array2[i];
			GameObject gameObject2 = Foe(24f);
			if ((object)gameObject2 != null)
			{
				middle = Shell.Heart(gameObject2);
			}
			Vector2 from = Me.position;
			Vector2 to = Shell.Air(middle, middle + new Vector2(vector.x * (float)side, vector.y));
			Face(to.x - from.x);
			Sound("Flipping");
			Take("Dash");
			Vector2 vector2 = to - from;
			Tilt(Mathf.Clamp(Mathf.Atan2(0f - vector2.y, Mathf.Abs(vector2.x)) * 57.29578f, -60f, 60f));
			HeroHit heroHit = Swing("Spin Tink", 0.38f);
			if ((object)heroHit != null)
			{
				heroHit.Of = of;
				heroHit.OnHit = (GameObject _) =>
				{
					Thump(hard: false);
				};
			}
			float whole = Mathf.Max(0.07f, vector2.magnitude / 88f) * Calm;
			for (float t = 0f; t < whole; t += Time.fixedDeltaTime)
			{
				Keep();
				Speed(0f, 0f);
				Body.position = Vector2.Lerp(from, to, t / whole);
				yield return new WaitForFixedUpdate();
			}
			Leap(to);
			Tilt(0f);
			Rest("Spin Tink");
			Face(middle.x - to.x);
			Sound("Bounce L");
			Shake("SmallShake");
			yield return Play("Wall Land", 0.04f, 0, 0);
		}
		Vector2 last = Me.position;
		Vector2 end = Shell.Air(middle, middle + new Vector2(0f, 0.4f));
		Sound("Rage Slash Antic");
		Take("Dash");
		for (float whole = 0f; whole < 0.08f; whole += Time.fixedDeltaTime)
		{
			Keep();
			Speed(0f, 0f);
			Body.position = Vector2.Lerp(last, end, whole / 0.08f);
			yield return new WaitForFixedUpdate();
		}
		Sound("Rage Slash");
		Look.Play("Spin Slash");
		Look.ClipFps = 30f;
		Shake("EnemyKillShake");
		IEnumerator s = Many("Spin Tink", 4, 0.34f, 0.07f, () =>
		{
			Keep();
			Speed(0f, 0f);
		});
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		Guard(on: false);
		Hold();
		Speed(-Way * 6, 12f);
		yield return Play("Spin Slash Recover", 0.16f);
	}

	protected override IEnumerator? Help(Vector2 to, bool ground, GameObject foe)
	{
		float num = Mathf.Abs(to.x);
		if (!ground || num > 18f)
		{
			return null;
		}
		turn++;
		if (to.y > 4f || turn % 5 == 0)
		{
			return Rage();
		}
		if (num < 4f)
		{
			if (turn % 2 != 0)
			{
				return All();
			}
			return Cyclone();
		}
		if (turn % 3 != 0)
		{
			if (!(num < 10f))
			{
				return null;
			}
			return Throw();
		}
		return Great();
	}

	private IEnumerator All()
	{
		Speed(0f, 0f);
		IEnumerator s = First(0.7f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		s = Second(0.7f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		s = Around(1.1f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
	}
}
