using System;
using System.Collections;
using GlobalEnums;
using UnityEngine;

namespace CrossBosses;

internal class Mapper : Shell
{
	protected override string Running => "Stride";

	protected override float Runs => 9.2f;

	internal override float DashTime => 0.18f;

	protected override void Awake()
	{
		base.Awake();
		Reach("Reach Front", new Vector2(1.5f, 0f), new Vector2(3.3f, 3.4f));
		Reach("Reach Up", new Vector2(0.3f, 1.8f), new Vector2(3.8f, 3.2f));
		Reach("Reach Down", new Vector2(0f, -2.4f), new Vector2(3f, 3.8f));
	}

	protected override string Pose(string hers, HeroControllerStates s, Vector2 speed)
	{
		if (s.dead || Defeat.Now)
		{
			return Defeat.Down ? "Stun Land#3" : "Stun Stagger";
		}
		string result;
		if (hers == "Roar Lock")
		{
			result = "Block 1";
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
				result = "Stun Stagger";
			}
			else if (s.dashing || s.backDashing)
			{
				result = "Tele Out#0";
			}
			else if (hers.Contains("Bind") || hers.Contains("Needolin"))
			{
				result = "Guard Sing";
			}
			else if (hers.Contains("Taunt") || hers.Contains("Challenge"))
			{
				result = "Ring Shout";
			}
			else if (s.wallSliding)
			{
				result = "Air Idle 1#2";
			}
			else if (s.onGround)
			{
				if (hers.StartsWith("HardLand"))
				{
					result = "Tele Land";
				}
				else if (Mathf.Abs(speed.x) > 1f)
				{
					result = "Stride";
				}
				else
				{
					result = (hers.StartsWith("Land") ? "Land" : "Guard Idle");
				}
			}
			else
			{
				result = ((speed.y > 1.5f) ? "Air Idle 2" : "Air Idle 1");
			}
		}
		return result;
	}

	protected override void Cry()
	{
		Voice("Stun Damage", always: true);
	}

	internal override bool Instead(HeroSounds what)
	{
		switch (what)
		{
		case HeroSounds.BACKDASH:
		case HeroSounds.DASH:
			return Sound("Tele In");
		case HeroSounds.SOFT_LANDING:
			return Sound("Land Home");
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
			Show("Ring Flash");
			Sound("Battle Cry 2");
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
				Do(Pogo("Stomp", "Stomp", (Clip: "Air Idle 2", From: 0, To: 3), (Clip: "Stomp Land", From: 0, To: 2), (Clip: "Air Idle 1", From: 0, To: 2)));
				return;
			}
			break;
		}
		if (Charging)
		{
			Sound("Back Throw");
			Voice("Charge");
			Do(Charge("Reach Front", 1f, (Clip: "Block Hit 2", From: 0, To: 0), (Clip: "Block Hit 2", From: 1, To: 2), (Clip: "Block Hit 2", From: 3, To: 5), 30f));
		}
		else if (!S.onGround)
		{
			Do(Swinging(1 - Aloft(), 0.7f));
		}
		else
		{
			int num = Next();
			Do((num < 2) ? Swinging(num, 0.7f) : Shove());
		}
	}

	private IEnumerator Swinging(int n, float power)
	{
		string clip = ((n == 0) ? "Throw" : "Throw Alt");
		Sound("Throw");
		Voice("Hero Throw Antic");
		yield return Play(clip, 0.03f, 1, 1);
		Swing("Reach Front", power);
		yield return Play(clip, 0.1f, 2, 3);
		Rest("Reach Front");
		yield return Play(clip, 0.07f, 4, 4);
	}

	private IEnumerator Shove()
	{
		Sound("Back Throw");
		Voice("Charge", always: true);
		yield return Play("Block Hit 1", 0.04f, 0, 1);
		Swing("Reach Front", 1.1f);
		Speed(Way * 9, Body.linearVelocity.y);
		yield return Play("Block Hit 1", 0.12f, 2, 4);
		Rest("Reach Front");
		yield return Play("Block 1", 0.16f, 1, 3);
	}

	private IEnumerator Up()
	{
		Sound("Throw");
		HeroHit.Several both = new HeroHit.Several();
		HeroHit heroHit = Swing("Reach Up", 0.8f, 90f);
		if ((object)heroHit != null)
		{
			heroHit.Of = both;
		}
		Play("Stand Ring Hit", 0.13f, 1, 4);
		yield return new WaitForSeconds(0.03f);
		Ring(-86f, 0.8f, 28f, 0.11f, both);
		yield return new WaitForSeconds(0.1f);
		Rest("Reach Up");
		yield return Play("Block 1", 0.07f, 0, 1);
	}

	protected override void Skills()
	{
		Pick((Cost: 1, Move: Rings), (Cost: 4, Move: Shout), (Cost: 6, Move: Around), (Cost: 4, Move: S.onGround ? new Func<IEnumerator>(Above) : new Func<IEnumerator>(Dive)));
	}

	protected override Func<IEnumerator>? Heavy(int way)
	{
		return Fist;
	}

	private void Ring(float angle, float power, float speed = 40f, float seconds = 0.26f, HeroHit.Several? of = null)
	{
		Transform transform = Part("Ring");
		if ((object)transform == null)
		{
			return;
		}
		Shot shot = Shot.Throw(transform.gameObject, (Vector2)Me.position + Towards(angle) * 0.9f, Towards(angle) * speed, Vector2.zero, seconds, this, power, Blow, "Ring Projectile");
		shot.Caught = () =>
		{
			if ((bool)this)
			{
				Show("Ring Flash", 0.12f);
			}
		};
		if (of != null)
		{
			HeroHit component = shot.GetComponent<HeroHit>();
			if ((object)component != null)
			{
				component.Of = of;
			}
		}
	}

	private IEnumerator Rings()
	{
		float since = Time.time;
		bool air = !S.onGround;
		Hold(air);
		float angle = Slant(24f, -45f, air ? 70 : 10, (air && !Alone && Shell.Keys.Down.IsPressed) ? 45 : 0);
		Voice("Hero Throw Antic", always: true);
		yield return Play("Throw", 0.07f, 0, 1);
		Sound("Throw 2");
		Ring(angle, 0.55f);
		yield return Play("Throw", 0.13f, 2, 4);
		IEnumerator s = Longer(since);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		if (Held && Pay(1))
		{
			HeroHit.Several of = new HeroHit.Several
			{
				Most = 3
			};
			yield return Play("Throw Alt", 0.08f, 0, 1);
			Sound("Throw 2");
			Voice("Hero Throw Antic", always: true);
			for (int i = -1; i <= 1; i++)
			{
				Ring(angle + (float)(i * 15) - (float)((!air) ? 13 : 0), 0.42f, 44f, 0.3f, of);
			}
			if (air)
			{
				Speed(-Way * 5, 4f);
			}
			yield return Play("Throw Alt", 0.2f, 2, 4);
		}
	}

	private IEnumerator Around()
	{
		Hold(floating: true);
		GameObject foe = Foe(20f);
		HeroHit.Several of = new HeroHit.Several
		{
			Most = 6
		};
		Vector2 last = (Vector2)Me.position + new Vector2(Way * 5, 0.5f);
		for (int i = 0; i < 3; i++)
		{
			string clip = ((i % 2 == 0) ? "Throw" : "Throw Alt");
			Sound("Tele Out Antic");
			yield return Play("Tele Out", 0.05f);
			Guard(on: true);
			Hide(on: true);
			Vector2 middle = (foe ? Shell.Heart(foe) : last);
			yield return new WaitForSeconds(0.05f);
			Vector2 vector = i switch
			{
				0 => new Vector2((float)(-Way) * 3.4f, 4.4f), 
				1 => new Vector2((float)(-Way) * 5.4f, 2f), 
				_ => new Vector2((float)(-Way) * 4.6f, 3.4f), 
			};
			if (i == 1)
			{
				vector.x = 0f - vector.x;
			}
			Leap(Shell.Air(middle, middle + vector));
			Face(middle.x - Me.position.x);
			Hide(on: false);
			Hold(floating: true);
			Sound("Tele In");
			yield return Play(clip, 0.08f, 0, 1);
			Guard(on: false);
			Vector2 vector2 = middle - (Vector2)Me.position;
			float num = Mathf.Atan2(0f - vector2.y, Mathf.Abs(vector2.x)) * 57.29578f;
			Sound("Throw 2");
			Voice("Hero Throw Antic");
			for (int j = 0; j < 2; j++)
			{
				Ring(num + (float)((j == 0) ? (-6) : 6), 0.45f, 48f, 0.2f, of);
			}
			yield return Play(clip, 0.12f, 2, 4);
		}
		yield return Play("Air Idle 1", 0.05f, 0, 1);
	}

	private IEnumerator Fist()
	{
		Hold(!S.onGround);
		Meet(Foe(16f));
		Voice("Charge Antic", always: true);
		Sound("Charge Antic");
		yield return Play("Charge Antic", 0.13f, 3, 5);
		Sound("Charge");
		Voice("Charge", always: true);
		Guard(on: true);
		Take("Charge");
		GameObject caught = null;
		HeroHit heroHit = Swing("Reach Front", 0.6f);
		if ((object)heroHit != null)
		{
			heroHit.OnHit = (GameObject who) =>
			{
				caught = who;
				Thump(hard: false);
			};
		}
		for (float t = 0f; t < 0.24f; t += Time.fixedDeltaTime)
		{
			if ((bool)caught)
			{
				break;
			}
			Keep();
			Speed(Way * 46, 0f);
			yield return new WaitForFixedUpdate();
		}
		Rest("Reach Front");
		Hold(!S.onGround);
		Speed(Way * 6, 0f);
		Sound("Charge Punch");
		Shake("AverageShake");
		if ((bool)caught)
		{
			Thump(hard: true);
		}
		Show("Punch Blast", 1.2f);
		HeroHit.Several of = new HeroHit.Several();
		HeroHit heroHit2 = Swing("ChargePunch Collider/Body Damager", 1.5f);
		if ((object)heroHit2 != null)
		{
			heroHit2.Of = of;
		}
		Blast((Vector2)Me.position + new Vector2((float)Way * 2.4f, 0.1f), 2.2f, 1.5f, of);
		yield return Play("Charge Punch", 0.12f, 0, 2);
		Rest("ChargePunch Collider/Body Damager");
		Speed(0f, 0f);
		Guard(on: false);
		yield return Play("Charge Punch", 0.14f, 3, 7);
		yield return Play("Charge Punch", 0.1f, 8, 9);
	}

	private IEnumerator Shout()
	{
		Hold(!S.onGround);
		Voice("Battle Cry 1", always: true);
		yield return Play("Ring Shout", 0.13f, 0, 2);
		Slip();
		Play("Ring Shout", 0.5f, 3, 5);
		HeroHit.Several of = new HeroHit.Several
		{
			Most = 3
		};
		bool air = !S.onGround;
		float to = (air ? Slant(16f, -60f, 90f, 45f) : 0f);
		for (int i = 0; i < 3; i++)
		{
			Show("Ring Flash", 0.14f);
			Sound("Battle Cry 2");
			Sound("Throw 2");
			Shake((i == 0) ? "AverageShake" : "SmallShake");
			Blast((Vector2)Me.position + Vector2.up * 0.5f, 3.4f, 0.4f);
			if (air)
			{
				for (int j = 0; j < 6; j++)
				{
					Ring(to + (float)(j * 60) + (float)((i == 1) ? 12 : 0), 0.36f, 44f, 0.24f, of);
				}
			}
			else
			{
				for (int k = 0; k < 4; k++)
				{
					Ring(-((i == 1) ? 10 : 30) - k * ((i == 1) ? 53 : 40), 0.36f, 44f, 0.24f, of);
				}
			}
			for (float t = 0f; t < 0.17f; t += Time.fixedDeltaTime)
			{
				Keep();
				Speed(0f, S.onGround ? 0f : 1.5f);
				yield return new WaitForFixedUpdate();
			}
		}
		yield return Play("Ring Shout EndToGuard", 0.14f);
	}

	private IEnumerator Above()
	{
		for (int i = 0; i < 2; i++)
		{
			Hold(floating: true);
			Voice("Stomp Antic", i == 0);
			Sound("Tele Out Antic");
			if (i == 0)
			{
				yield return Play("Tele Antic", 0.08f);
			}
			yield return Play("Tele Out", 0.06f);
			Guard(on: true);
			Hide(on: true);
			yield return new WaitForSeconds(0.11f);
			Leap(Beside(24f, 0f, behind: false, 7f, out GameObject foe));
			if ((bool)foe)
			{
				Leap(new Vector2(Shell.Heart(foe).x, Me.position.y));
			}
			Hide(on: false);
			Hold(floating: true);
			Sound("Tele In");
			yield return Play("Stomp LongAntic", (i == 0) ? 0.14f : 0.1f);
			IEnumerator s = Drop(90f, 0.4f, 0.8f, (i == 0) ? 0.13f : 0.3f);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
		}
	}

	private IEnumerator Dive()
	{
		Hold(floating: true);
		Voice("Stomp Antic", always: true);
		Speed(0f, 9f);
		yield return Play("Stomp Antic", 0.12f);
		IEnumerator s = Drop(Slant(14f, 55f, 90f, 82f), 0.8f, 1.45f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
	}

	private IEnumerator Drop(float angle, float power, float landing, float after = 0.3f)
	{
		Guard(on: true);
		Sound("Stomp");
		Voice("Stomp", always: true);
		Take("Stomp");
		Swing("Reach Down", power, 270f);
		Vector2 way = Towards(angle);
		for (float t = 0f; t < 0.7f; t += Time.fixedDeltaTime)
		{
			if (S.onGround)
			{
				break;
			}
			Keep();
			Body.linearVelocity = way * 68f;
			yield return new WaitForFixedUpdate();
		}
		Rest("Reach Down");
		Speed(0f, 0f);
		Guard(on: false);
		if (S.onGround)
		{
			Sound("Stomp Land");
			Show("Stomp Blast", 1.2f);
			Shake("AverageShake");
			Blast(Feet + Vector2.up * 0.6f, 3.3f, landing);
			yield return Play("Stomp Land", after, 0, 5);
		}
	}

	protected override IEnumerator? Help(Vector2 to, bool ground, GameObject foe)
	{
		return null;
	}
}
