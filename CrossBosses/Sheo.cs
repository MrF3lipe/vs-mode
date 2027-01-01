using System;
using System.Collections;
using GlobalEnums;
using UnityEngine;

namespace CrossBosses;

internal class Sheo : Shell
{
	private int turn;

	protected override float Runs => 9.2f;

	protected override float Steps => 9f;

	protected override float Lift
	{
		get
		{
			if (S.onGround && !Moving && Look.CurrentClip?.name == "Run")
			{
				int currentFrame = Look.CurrentFrame;
				bool flag = (uint)(currentFrame - 1) <= 1u;
				return flag ? (-0.05f) : (-0.1f);
			}
			return 0f;
		}
	}

	internal override float DashTime => 0.2f;

	protected override float Near => 3.6f;

	protected override Manner Ways => new Manner
	{
		Apart = 3.8f,
		Rest = 1.4f,
		Longest = 2f,
		Bold = 0.55f,
		Enter = Splash,
		Aside = 0f
	};

	protected override void Awake()
	{
		base.Awake();
		Reach("Reach Stroke", new Vector2(-4f, 0.4f), new Vector2(8.6f, 7f));
		Reach("Reach Front", new Vector2(-3f, -0.6f), new Vector2(6f, 5f));
		Reach("Reach Up", new Vector2(-0.8f, 3f), new Vector2(5.4f, 6f));
		Reach("Reach Down", new Vector2(0f, -2.6f), new Vector2(4f, 4.4f));
		Reach("Reach Round", new Vector2(0f, -0.8f), new Vector2(8f, 7f));
	}

	protected override string Pose(string hers, HeroControllerStates s, Vector2 speed)
	{
		if (s.dead || Defeat.Now)
		{
			return Defeat.Down ? "Death Land" : "Death Air";
		}
		string result;
		if (hers == "Roar Lock")
		{
			result = "Roar Antic";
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
				result = "Evade";
			}
			else if (hers.Contains("Bind") || hers.Contains("Needolin"))
			{
				result = "Painting";
			}
			else if (hers.Contains("Taunt") || hers.Contains("Challenge"))
			{
				result = "Roar";
			}
			else if (s.wallSliding)
			{
				result = "Jump#2";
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
					result = (hers.StartsWith("Land") ? "Evade Recover" : "Idle");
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
		Petals("Pt Jump", 0.08f);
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
				Do(Pogo("Dstab", "Stomp", (Clip: "JumpSlash1", From: 0, To: 3), (Clip: "Land", From: 0, To: 2), (Clip: "Jump", From: 0, To: 1)));
				return;
			}
			break;
		}
		if (Charging)
		{
			Sound("Dash");
			Sound("S 2");
			Petals("Pt SlashBlue", 0.08f);
			Do(Charge("S1", 1f, (Clip: "S1", From: 0, To: 0), (Clip: "S2", From: 0, To: 0), (Clip: "S3", From: 0, To: 0), 30f));
		}
		else if (!S.onGround)
		{
			Do((Aloft() == 0) ? Stroke(0, 0.7f) : Turn(0.7f));
		}
		else
		{
			int num = Next();
			Do(Stroke(num, (num == 2) ? 1.1f : 0.7f));
		}
	}

	private IEnumerator Stroke(int n, float power)
	{
		switch (n)
		{
		case 0:
			Sound("S 1");
			yield return Play("S1", 0.04f);
			Sound("S 2");
			Petals("Pt SlashBlue", 0.06f);
			Swing("S1", power);
			yield return Play("S2", 0.08f);
			yield return Play("S3", 0.04f);
			Rest("S1");
			yield return Play("Slash Recover", 0.07f, 0, 1);
			break;
		case 1:
			Sound("Stab1");
			yield return Play("Stab1", 0.05f);
			Swing("Reach Front", power);
			if (S.onGround)
			{
				Speed(Way * 8, Body.linearVelocity.y);
			}
			yield return Play("Stab2", 0.1f, 0, 0);
			Rest("Reach Front");
			yield return Play("Stab2", 0.08f, 1, 2);
			break;
		default:
			Sound("Gslash1");
			yield return Play("GreatSlash1", 0.05f);
			Sound("GSlash 2");
			Swing("Reach Stroke", power);
			yield return Play("GreatSlash2", 0.08f);
			yield return Play("GreatSlash3", 0.05f);
			Rest("Reach Stroke");
			yield return Play("GreatSlashRecover", 0.16f, 0, 2);
			break;
		}
	}

	private IEnumerator Turn(float power)
	{
		Sound("JumpSlash1");
		Petals("Pt SlashRed", 0.06f);
		Swing("Reach Round", power);
		yield return Play("JumpSlash2", 0.07f);
		yield return Play("JumpSlash3", 0.07f);
		Rest("Reach Round");
		yield return Play("StompAntic", 0.07f, 0, 1);
	}

	private IEnumerator Up()
	{
		Sound("S 2");
		Petals("Pt SlashBlue", 0.06f);
		Swing("Reach Up", 0.8f, 90f);
		yield return Play("Charge", 0.13f, 1, 3);
		Rest("Reach Up");
		yield return Play("Roar", 0.07f, 0, 0);
	}

	protected override void Skills()
	{
		Pick((Cost: 1, Move: Flick), (Cost: 4, Move: Yellow), (Cost: 6, Move: Red), (Cost: 4, Move: S.onGround ? new Func<IEnumerator>(Pillar) : new Func<IEnumerator>(Splash)));
	}

	protected override Func<IEnumerator>? Heavy(int way)
	{
		return Great;
	}

	private static void Ink(GameObject? what, Color ink)
	{
		if (!what)
		{
			return;
		}
		ink.a = 1f;
		ParticleSystem[] componentsInChildren = what.GetComponentsInChildren<ParticleSystem>(includeInactive: true);
		foreach (ParticleSystem particleSystem in componentsInChildren)
		{
			ParticleSystem.MainModule main = particleSystem.main;
			main.startColor = ink;
			ParticleSystem.ColorOverLifetimeModule colorOverLifetime = particleSystem.colorOverLifetime;
			colorOverLifetime.enabled = false;
			if (particleSystem.particleCount > 0)
			{
				particleSystem.Clear();
				particleSystem.Play();
			}
		}
		tk2dBaseSprite[] componentsInChildren2 = what.GetComponentsInChildren<tk2dBaseSprite>(includeInactive: true);
		for (int i = 0; i < componentsInChildren2.Length; i++)
		{
			componentsInChildren2[i].color = ink;
		}
		SpriteRenderer[] componentsInChildren3 = what.GetComponentsInChildren<SpriteRenderer>(includeInactive: true);
		for (int i = 0; i < componentsInChildren3.Length; i++)
		{
			componentsInChildren3[i].color = ink;
		}
	}

	private void Drop(string colour, Vector2 from, Vector2 speed, float power, HeroHit.Several? of, float seconds = 0.9f)
	{
		Transform transform = Part(colour);
		if ((object)transform == null)
		{
			return;
		}
		Shot shot = Shot.Throw(transform.gameObject, from, speed, Vector2.down * 46f, seconds, this, power, Blow);
		shot.Stops = true;
		Color ink = ((colour == "Red") ? new Color(0.735f, 0.265f, 0.17f) : new Color(0.3f, 0.47f, 0.93f));
		shot.Drop = Mathf.Abs(transform.lossyScale.y) * UnityEngine.Random.Range(1.25f, 1.6f);
		shot.Ends = (Vector2 at) =>
		{
			if ((bool)this)
			{
				Ink(Place(colour + "/Splat Effect", at, 0.6f, "", 1.4f, UnityEngine.Random.Range(0, 360)), ink);
				Ink(Place(colour + "/Pt Impact", at, 1.2f, "", 1.2f), ink);
			}
		};
		if (colour == "Red")
		{
			ParticleSystem[] componentsInChildren = shot.GetComponentsInChildren<ParticleSystem>(includeInactive: true);
			for (int num = 0; num < componentsInChildren.Length; num++)
			{
				ParticleSystem.MainModule main = componentsInChildren[num].main;
				main.startColor = ink;
			}
		}
		if (of != null)
		{
			HeroHit component = shot.GetComponent<HeroHit>();
			if ((object)component != null)
			{
				component.Of = of;
			}
		}
	}

	private IEnumerator Flick()
	{
		float since = Time.time;
		bool air = !S.onGround;
		Hold(air);
		Sound("Slash Antic");
		yield return Play("Slash Antic", 0.12f, 1, 4);
		Sound("S 1");
		yield return Play("S1", 0.04f);
		Sound("S 3");
		Petals("Pt SlashBlue", 0.08f);
		Vector2 tip = (Vector2)Me.position + new Vector2((float)Way * 1.7f, 0.4f);
		HeroHit.Several of = new HeroHit.Several
		{
			Most = 3
		};
		float lean = (air ? Slant(20f, -20f, 60f, 20f) : 0f);
		for (int i = 0; i < 4; i++)
		{
			Drop("Blue", tip, Towards(lean - 4f - (float)(i * (air ? 6 : 10))) * (23 + 4 * i), 0.38f, of);
		}
		yield return Play("S2", 0.07f);
		yield return Play("S3", 0.07f);
		IEnumerator s = Longer(since);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		if (!Held || !Pay(1))
		{
			yield return Play("Slash Recover", 0.12f, 0, 2);
			yield break;
		}
		yield return Play("Slash Antic", 0.13f, 2, 4);
		Sound("S 1");
		yield return Play("S1", 0.04f);
		Sound("S 3");
		Shake("SmallShake");
		Petals("Pt SlashBlue", 0.12f);
		HeroHit.Several of2 = new HeroHit.Several
		{
			Most = 3
		};
		for (int j = 0; j < 7; j++)
		{
			Drop("Blue", tip, Towards(lean + 4f - (float)(j * (air ? 6 : 8))) * (24 + 4 * j), 0.4f, of2);
		}
		yield return Play("S2", 0.07f);
		yield return Play("S3", 0.07f);
		yield return Play("Slash Recover", 0.16f);
	}

	private IEnumerator Yellow()
	{
		Hold(!S.onGround);
		Speed(0f, 0f);
		Meet(Foe(18f));
		Sound("Stab Antic");
		Petals("Pt StabCharge", 0.2f);
		yield return Play("Stab Antic", 0.24f);
		float num = (S.onGround ? 0f : Slant(12f, 0f, 52f, 0f));
		Tilt(num);
		Sound("Stab1");
		Body.linearVelocity = Towards(num) * ((num > 0f) ? 26 : 14);
		yield return Play("Stab1", 0.05f);
		Speed(0f, 0f);
		Sound("Stab2");
		Shake("EnemyKillShake");
		Show("Stab Effect", 0.34f);
		Show("Stab Lines");
		Petals("Pt StabDrip", 0.15f);
		Swing("Stab Effect/Hit2", 2f);
		Look.Play("Stab2");
		yield return new WaitForSeconds(0.14f);
		Rest("Stab Effect/Hit2");
		yield return new WaitForSeconds(0.2f);
		Tilt(0f);
	}

	private IEnumerator Red()
	{
		bool low = S.onGround;
		Hold(floating: true);
		GameObject foe = Foe(9f);
		GameObject mark = Foe(14f);
		Meet(foe);
		if (low)
		{
			Sound("Jump Antic");
			yield return Play("Jump Antic", 0.1f, 1, 2);
			Petals("Pt Jump", 0.08f);
		}
		Sound("Jump");
		Sound("JumpSlash1");
		Slip();
		Petals("Pt SlashRed", 0.5f);
		Swing("Reach Round", 0.6f, 90f);
		Play("JumpSlash1", 0.15f, 1, 4);
		float up = (low ? 34 : 20);
		for (float t = 0f; t < 0.15f * Calm; t += Time.fixedDeltaTime)
		{
			Keep();
			Speed(foe ? Mathf.Clamp((Shell.Heart(foe).x - Me.position.x) * 5f, -9f, 9f) : ((float)(Way * 4)), up);
			up *= 0.9f;
			yield return new WaitForFixedUpdate();
		}
		Rest("Reach Round");
		Hold(floating: true);
		HeroHit.Several of = new HeroHit.Several
		{
			Most = 3
		};
		for (int i = 0; i < 4; i++)
		{
			Sound((i % 2 == 0) ? "RedShot L" : "RedShot R");
			Sound("JumpSlash3");
			Swing("Reach Round", 0.32f);
			Play((i % 2 == 0) ? "JumpSlash2" : "JumpSlash3", 0.095f);
			for (int j = -1; j < 2; j += 2)
			{
				Vector2 vector = (Vector2)Me.position + new Vector2((float)j * 1.6f, 0.2f);
				Vector2 speed = new Vector2(j * (5 + 6 * i), 12 - 3 * i);
				if ((bool)mark && ((Shell.Heart(mark).x > Me.position.x) ? 1 : (-1)) == j)
				{
					float num = 0.36f + 0.04f * (float)i;
					speed = (Shell.Heart(mark) - vector) / num + Vector2.up * 23f * num;
				}
				Drop("Red", vector, speed, 0.6f, of);
			}
			for (float t = 0f; t < 0.095f * Calm; t += Time.fixedDeltaTime)
			{
				Keep();
				Speed(0f, 1f);
				yield return new WaitForFixedUpdate();
			}
		}
		Rest("Reach Round");
		Speed(0f, 4f);
		yield return Play("StompAntic", 0.1f, 1, 3);
	}

	private IEnumerator Great()
	{
		Hold(!S.onGround);
		Speed(0f, 0f);
		Meet(Foe(12f));
		Sound("GSlash Charge");
		Show("Charge Effect", 0.2f);
		Show("NA Charge", 0.16f);
		yield return Play("Charge", 0.16f, 1, 3);
		Rest("NA Charge");
		Rest("Charge Effect");
		Sound("GSlash Charged");
		Show("NA Charged", 0.2f);
		Show("Sharp Flash");
		Speed(Way * 26, 0f);
		Sound("Gslash1");
		Swing("GS1", 0.3f);
		yield return Play("GreatSlash1", 0.07f);
		Rest("GS1");
		Speed(Way * 4, 0f);
		Sound("GSlash 2");
		Shake("EnemyKillShake");
		Petals("Pt Great Impact", 0.12f);
		Swing("GS2", 1.6f);
		yield return Play("GreatSlash2", 0.09f);
		Rest("GS2");
		Swing("GS3", 0.3f);
		yield return Play("GreatSlash3", 0.08f);
		Rest("GS3");
		Speed(0f, 0f);
		yield return Play("GreatSlashRecover", 0.24f);
	}

	private IEnumerator Pillar()
	{
		Hold(!S.onGround);
		Sound("Jump Antic");
		yield return Play("Jump Antic", 0.13f);
		Sound("Jump");
		Petals("Pt Jump", 0.08f);
		Look.Play("Jump");
		Vector2 from = Me.position;
		Vector2 to = Shell.Air(from, from + new Vector2(Way * 5, 6.6f));
		GameObject gameObject = Foe(20f);
		if ((object)gameObject != null)
		{
			to = Shell.Air(from, new Vector2(Shell.Heart(gameObject).x, Mathf.Clamp(Shell.Heart(gameObject).y + 4f, from.y + 5.5f, from.y + 7.5f)));
		}
		for (float t = 0f; t < 1f; t += Time.fixedDeltaTime / 0.25f)
		{
			Keep();
			Speed(0f, 0f);
			Me.position = Vector2.Lerp(from, to, 1f - (1f - t) * (1f - t));
			yield return new WaitForFixedUpdate();
		}
		Hold(floating: true);
		Sound("Dstab Antic");
		yield return Play("StompAntic", 0.18f, 0, 5);
		IEnumerator s = Down(0.7f, 1.45f, pillar: true);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
	}

	private IEnumerator Splash()
	{
		Hold(floating: true);
		Sound("Dstab Antic");
		Speed(0f, 8f);
		yield return Play("StompAntic", 0.13f, 2, 5);
		IEnumerator s = Down(0.7f, 1.45f, pillar: false);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
	}

	private IEnumerator Down(float power, float landing, bool pillar)
	{
		Guard(on: true);
		Sound("Dstab");
		Take("Stomp");
		Swing("Reach Down", power, 270f);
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
			yield return Play("Jump", 0.08f);
			yield break;
		}
		Sound("Dstab Land");
		Show("Slam Effect");
		Shake("EnemyKillShake");
		Petals("Pt Stomp Splash", 0.1f);
		Show("Stomp Effects/Splash L");
		Show("Stomp Effects/Splash R");
		if (pillar)
		{
			Show("Stomp Effects/Pillar");
			Petals("Pt Stomp Pillar", 0.12f);
		}
		HeroHit.Several of = new HeroHit.Several();
		HeroHit heroHit = Swing("Stomp Effects/Damager", landing, 90f);
		if ((object)heroHit != null)
		{
			heroHit.Of = of;
		}
		Blast(Feet + Vector2.up * 0.8f, 3.8f, landing, of);
		Look.Play("Land");
		yield return new WaitForSeconds(0.16f);
		Rest("Stomp Effects/Damager");
		yield return new WaitForSeconds(0.14f);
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
			if (turn % 2 != 0)
			{
				return Red();
			}
			return Pillar();
		}
		if (num < 4.5f)
		{
			if (turn % 2 != 0)
			{
				return All();
			}
			return Great();
		}
		if (turn % 3 != 0)
		{
			if (!(num < 11f))
			{
				return null;
			}
			return Yellow();
		}
		return Flick();
	}

	private IEnumerator All()
	{
		Speed(0f, 0f);
		for (int i = 0; i < 3; i++)
		{
			IEnumerator s = Stroke(i, (i == 2) ? 1.1f : 0.7f);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
		}
	}
}
