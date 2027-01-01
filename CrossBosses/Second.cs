using System;
using System.Collections;
using GlobalEnums;
using UnityEngine;

namespace CrossBosses;

internal class Second : Shell
{
	private int turn;

	internal override float DashTime => 0.19f;

	protected override float Near => 3.6f;

	protected override Manner Ways => new Manner
	{
		Apart = 4f,
		Rest = 1.1f,
		Longest = 1.7f,
		Bold = 0.6f,
		Enter = Dive
	};

	protected override void Awake()
	{
		base.Awake();
		Reach("Reach Up", new Vector2(-0.6f, 2f), new Vector2(5.4f, 4.4f));
		Reach("Reach Down", new Vector2(0f, -3f), new Vector2(3.4f, 5.2f));
	}

	protected override string Pose(string hers, HeroControllerStates s, Vector2 speed)
	{
		if (s.dead || Defeat.Now)
		{
			return Defeat.Down ? "Stun Land#3" : "Stun Air";
		}
		string result;
		if (hers == "Roar Lock")
		{
			result = "TurnTo Parry Stance#3";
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
			else if (!s.dashing && !s.backDashing)
			{
				if (hers.Contains("Bind") || hers.Contains("Needolin"))
				{
					result = "Pray";
				}
				else if (hers.Contains("Taunt") || hers.Contains("Challenge"))
				{
					result = "Bow";
				}
				else if (s.wallSliding)
				{
					result = "Evade#0";
				}
				else if (s.onGround)
				{
					if (hers.StartsWith("HardLand"))
					{
						result = "Recover#0";
					}
					else if (Mathf.Abs(speed.x) > 1f)
					{
						result = "Run";
					}
					else
					{
						result = (hers.StartsWith("Land") ? "Recover#1" : "Battle Idle");
					}
				}
				else
				{
					result = ((speed.y > 1.5f) ? "Jump" : "Fall");
				}
			}
			else
			{
				result = (s.onGround ? "Dash Forward#3" : "DashStab Dash");
			}
		}
		return result;
	}

	protected override void Cry()
	{
		if (!Sound("Stun Start"))
		{
			Voice("Jump Antic", always: true);
		}
	}

	internal override bool Instead(HeroSounds what)
	{
		switch (what)
		{
		case HeroSounds.JUMP:
		case HeroSounds.WALLJUMP:
			return Sound("Jump Antic");
		case HeroSounds.BACKDASH:
		case HeroSounds.DASH:
			return Sound("Forward Dash");
		case HeroSounds.SOFT_LANDING:
			return Sound("Land");
		default:
			return false;
		}
	}

	internal override void Dashed()
	{
		Petals("Pt Dash", 0.1f);
	}

	internal override void Healing(bool done)
	{
		if (done)
		{
			Show("Parry Flash");
			Voice("Parry Hit", always: true);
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
				Do(Pogo("Dive", "Dive Attack", (Clip: "Air Evade", From: 0, To: 2), (Clip: "Recover", From: 0, To: 1), (Clip: "Fall", From: 0, To: 1), 52f));
				return;
			}
			break;
		}
		if (Charging)
		{
			Sound("Dive Land");
			Voice("Dive Antic");
			Petals("Pt Dash", 0.15f);
			Do(Charge("ComboSlash 1", 1f, (Clip: "", From: 0, To: 0), (Clip: "Dive Skid", From: 0, To: 1), (Clip: "Dive Skid", From: 2, To: 4), 28f, 0.15f));
		}
		else if (!S.onGround)
		{
			Do(Slash(Aloft(), 0.7f));
		}
		else
		{
			int num = Next();
			Do(Slash(num, (num == 2) ? 1.1f : 0.7f));
		}
	}

	private IEnumerator Slash(int n, float power)
	{
		if (n == 1)
		{
			Sound("Stab 1");
			Swing("DashStab Hit 1", power);
			yield return Play("DashStab Stab", 0.09f, 0, 1);
			Rest("DashStab Hit 1");
			yield return Play("DashStab Stab", 0.09f, 3, 4);
			yield break;
		}
		Sound((n == 0) ? "Dash Slash 1" : "Dash Slash 3");
		if (S.onGround)
		{
			Petals("Pt Dash", 0.05f);
		}
		if (n == 2)
		{
			yield return Play("Combo Slash 1", 0.04f);
		}
		Swing("ComboSlash 1", power);
		yield return Play("Combo Slash 2", 0.1f);
		Rest("ComboSlash 1");
		yield return Play("Combo Slash 3", (n == 2) ? 0.17f : 0.09f, 0, 2);
	}

	private IEnumerator Up()
	{
		Sound("Dash Slash 1");
		Swing("Reach Up", 0.8f, 90f);
		Place("Rising Slash Over", (Vector2)Me.position + new Vector2((float)(-Way) * 0.2f, 1.5f), 0.1f, "Rising Slash Over#0", 0.75f, Way * 90)?.transform.SetParent(transform, worldPositionStays: true);
		yield return Play("CrossSlash", 0.13f, 1, 3);
		Rest("Reach Up");
		yield return Play("Recover", 0.07f, 0, 0);
	}

	protected override void Skills()
	{
		Pick((Cost: 1, Move: Waves), (Cost: 4, Move: S.onGround ? new Func<IEnumerator>(Thrusts) : new Func<IEnumerator>(Cross)), (Cost: 6, Move: Whirl), (Cost: 4, Move: Dive));
	}

	protected override Func<IEnumerator>? Heavy(int way)
	{
		return Dart;
	}

	private IEnumerator Waves()
	{
		float since = Time.time;
		bool air = !S.onGround;
		Hold(air);
		float angle = Slant(22f, -35f, air ? 60 : 6, (air && !Alone && Shell.Keys.Down.IsPressed) ? 35 : 0);
		Voice("WindSlash Antic");
		Sound("WindSlash Antic");
		yield return Play("Wind Slash Antic Q", 0.08f, 2, 4);
		Wave(angle, 0.95f);
		yield return Play("Wind Slash", 0.1f);
		IEnumerator s = Longer(since);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		if (!Held || !Pay(1))
		{
			yield return Play("Slash End", 0.07f, 3, 3);
			yield break;
		}
		yield return Play("Wind Slash Antic Q", 0.12f, 1, 4);
		Wave(angle - 13f, 0.55f);
		Wave(angle + 13f, 0.55f);
		if (air)
		{
			Speed(-Way * 7, 5f);
		}
		yield return Play("Wind Slash", 0.13f);
		yield return Play("Slash End", 0.07f, 3, 3);
	}

	private void Wave(float angle, float power)
	{
		Sound("WindSlash");
		Show("WindSlash Effect");
		Transform transform = Part("Wave");
		if ((object)transform != null)
		{
			Shot shot = Shot.Throw(transform.gameObject, (Vector2)Me.position + new Vector2((float)Way * 0.8f, -0.1f), Towards(angle) * 34f, Vector2.zero, 0.55f, this, power, Blow, "Wind Slash Projectile");
			shot.Break = "Wind Slash ProjectileEnd";
			shot.Along();
		}
	}

	private IEnumerator Dart()
	{
		Hold(!S.onGround);
		Voice("DashStab Antic");
		Sound("DashStab Antic");
		yield return Play("DashStab Antic", 0.08f, 2, 5);
		Sound("DashStab Dash");
		Petals("Pt Dash", 0.2f);
		IEnumerator s = Rush("DashStab Hit 2", "DashStab Dash", 58f, 0.15f, 0.35f, 2);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		Hold(!S.onGround);
		GameObject foe = Foe(9f);
		Meet(foe);
		for (int i = 0; i < 2; i++)
		{
			Speed((float)Way * (foe ? Mathf.Clamp((Mathf.Abs(Shell.Heart(foe).x - Me.position.x) - Shell.Girth(foe) - 1.2f) / 0.09f, 4f, 48f) : 16f), 0f);
			Sound((i == 0) ? "Stab 1" : "Stab 3");
			Swing("DashStab Hit 1", 0.4f);
			yield return Play("DashStab Stab", 0.09f, 0, 2);
			Rest("DashStab Hit 1");
			Speed(Way * 3, 0f);
			yield return Play("TurnToStab", 0.05f, 2, 3);
		}
		Speed(Way * 14, 0f);
		s = Slash(2, 0.6f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
	}

	private IEnumerator Dive()
	{
		bool onGround = S.onGround;
		Hold(floating: true);
		if (onGround)
		{
			Sound("Jump Antic");
			Petals("Pt Dash", 0.05f);
		}
		Voice("Dive Antic");
		Sound("Dive Antic");
		Speed(-Way * 4, onGround ? 33 : 5);
		yield return Play("Dive Antic", 0.12f, 0, 4);
		Sound("Dive");
		Show("Dive Burst");
		IEnumerator s = Fall("Dive Hit", "Dive Attack", Slant(16f, 22f, 78f, 36f), 62f, 1.3f, 33f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		if (!S.onGround)
		{
			yield return Play("Fall", 0.08f, 0, 1);
			yield break;
		}
		Sound("Dive Land");
		Show("Slam Effect DiveLand");
		Shake("AverageShake");
		Petals("Pt Dash", 0.25f);
		Swing("ComboSlash 1", 0.6f);
		Speed(Way * 18, 0f);
		yield return Play("Dive Skid", 0.1f, 0, 1);
		Rest("ComboSlash 1");
		Speed(Way * 6, 0f);
		yield return Play("Dive Skid", 0.13f, 2, 4);
	}

	private IEnumerator Whirl()
	{
		Hold(floating: true);
		Voice("Rising Slash Antic");
		Sound("Rising Slash Antic");
		Speed(-Way * 5, 0f);
		yield return Play("Rising Slash Antic", 0.13f, 6, 8);
		Guard(on: true);
		Meet(Foe(9f));
		Sound("Rising Slash");
		Petals("Pt CycloneJump", 0.1f);
		Petals("Pt Trail", 0.4f);
		Show("Rising Slash Over", 0.44f);
		Take("Rising Slash");
		float up = 30f;
		float on = 20f;
		float run = 0f;
		float low = 0.13f;
		GameObject foe = Foe(13f);
		if ((bool)foe)
		{
			float num = Mathf.Abs(Shell.Heart(foe).x - Me.position.x) - Shell.Girth(foe) - 1.2f;
			if (num > 0f)
			{
				run = 0.1f;
				on = num / run;
			}
		}
		IEnumerator s = Many("Rising Slash", 5, 0.56f, 0.084f, () =>
		{
			Keep();
			if (run > 0f)
			{
				run -= Time.fixedDeltaTime;
				Speed((float)Way * on, 6f);
				if (run <= 0f)
				{
					on = 9f;
				}
			}
			else
			{
				low -= Time.fixedDeltaTime;
				Speed(foe ? Mathf.Clamp((Shell.Heart(foe).x - Me.position.x) * 9f, -12f, 12f) : ((float)Way * on), (low > 0f) ? 8f : up);
				if (!(low > 0f))
				{
					up *= 0.93f;
					on *= 0.93f;
				}
			}
		}, carries: true);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		Guard(on: false);
		Speed(Way * 3, 0f);
		yield return Play("Fall", 0.1f, 0, 1);
	}

	private IEnumerator Thrusts()
	{
		Hold();
		Meet(Foe(14f));
		Sound("Parry Antic");
		yield return Play("TurnTo Parry Stance", 0.05f, 0, 1);
		Show("Parry Flash");
		Sound("Parry Stance");
		Look.Play("Parry Stance");
		IEnumerator s = Brace(0.24f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		GameObject foe = (Struck ? Attacker(16f) : Foe(12f));
		bool caught = Struck;
		if (caught)
		{
			Sound("Parry Hit");
			Voice("Parry Hit", always: true);
			Show("Parry Clash Effect");
			yield return Play("Parry Block", 0.14f, 0, 1);
		}
		else
		{
			Voice("DashStab Antic");
		}
		Hold(floating: true);
		Sound("Rapid Slash Dash");
		Petals("Pt RapidSlash", 0.4f);
		Take("Rapid Slash");
		int n = 0;
		float on = 34f;
		s = Many("RapidSlash Collider", 7, 0.24f * Answer, 0.055f, () =>
		{
			if ((bool)foe)
			{
				Cling(foe, 2.2f, caught ? 62 : 44, caught);
			}
			else
			{
				Keep();
				Speed((float)Way * on, 0f);
				on *= 0.93f;
			}
			if (n++ % 14 == 13)
			{
				Play("Rapid Slash", 0.3f, 1, 7);
			}
		});
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		Meet(foe);
		Speed(Way * 8, 0f);
		s = Slash(2, 0.6f * Answer);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
	}

	private IEnumerator Cross()
	{
		bool low = S.onGround;
		float up = (low ? 17 : 4);
		Hold(floating: true);
		Voice("CS Antic", always: true);
		Sound("CS Antic");
		Show("CrossSlash Antic", 0.3f);
		if (low)
		{
			Petals("Pt Dash", 0.05f);
		}
		Take("CrossSlash Antic");
		for (float t = 0f; t < 0.3f * Calm; t += Time.fixedDeltaTime)
		{
			Keep();
			Speed(0f, up - t * (float)(low ? 56 : 14));
			yield return new WaitForFixedUpdate();
		}
		Meet(Foe(20f));
		float angle = Slant(9f, -30f, 60f, low ? 12 : 18);
		float back = 24f;
		Sound("CrossSlash 1");
		Shake("AverageShake");
		Take("CrossSlash");
		CrossCut((Vector2)Me.position + Towards(angle) * 1.2f, angle, 1f, 1.3f);
		for (float t = 0f; t < 0.3f; t += Time.fixedDeltaTime)
		{
			Keep();
			Speed((float)(-Way) * back, 1.5f - t * 10f);
			back *= 0.8f;
			yield return new WaitForFixedUpdate();
		}
	}

	protected override IEnumerator? Help(Vector2 to, bool ground, GameObject foe)
	{
		float num = Mathf.Abs(to.x);
		if (!ground || num > 17f)
		{
			return null;
		}
		turn++;
		if (to.y > 3.5f || turn % 5 == 0)
		{
			if (!(num < 8f))
			{
				return null;
			}
			return Whirl();
		}
		if (num < 4f)
		{
			if (turn % 2 != 0)
			{
				return All();
			}
			return Dart();
		}
		if (!(num < 9f) || !(to.y < 2.5f) || turn % 2 != 0)
		{
			if (turn % 3 != 0)
			{
				return Waves();
			}
			return Cross();
		}
		return Dart();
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
