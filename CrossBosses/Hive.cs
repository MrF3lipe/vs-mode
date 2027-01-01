using System;
using System.Collections;
using GlobalEnums;
using UnityEngine;

namespace CrossBosses;

internal class Hive : Shell
{
	private int turn;

	protected override string Running => "Stride";

	protected override float Runs => 9.3f;

	internal override float DashTime => 0.18f;

	protected override float Near => 3.4f;

	protected override Manner Ways => new Manner
	{
		Apart = 4.4f,
		Rest = 1.1f,
		Longest = 1.8f,
		Bold = 0.5f,
		Enter = Dive,
		Aside = 2f,
		Out = "Tele Out 2",
		In = "Tele In 2",
		Gone = "TeleOut 1",
		Came = "TeleIn 1"
	};

	protected override void Awake()
	{
		base.Awake();
		Reach("Reach Up", new Vector2(-0.6f, 2.8f), new Vector2(4.4f, 5.6f));
		Reach("Reach Down", new Vector2(-0.6f, -2.4f), new Vector2(3.6f, 4f));
		Reach("Reach Slam", new Vector2(-0.5f, -1.1f), new Vector2(4.8f, 3.8f));
	}

	protected override string Pose(string hers, HeroControllerStates s, Vector2 speed)
	{
		if (s.dead || Defeat.Now)
		{
			return Defeat.Down ? "Death Collapse#3" : "Stun Air";
		}
		string result;
		if (hers == "Roar Lock")
		{
			result = "Stun Land#1";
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
				result = "Tele In 2#0";
			}
			else if (hers.Contains("Bind") || hers.Contains("Needolin"))
			{
				result = "G Stab Antic 2#1";
			}
			else if (hers.Contains("Taunt") || hers.Contains("Challenge"))
			{
				result = "Roar";
			}
			else if (s.wallSliding)
			{
				result = "Stun Air#0";
			}
			else if (s.onGround)
			{
				if (hers.StartsWith("HardLand"))
				{
					result = "Stun Land";
				}
				else if (Mathf.Abs(speed.x) > 1f)
				{
					result = "Stride";
				}
				else
				{
					result = (hers.StartsWith("Land") ? "Recover" : "Idle");
				}
			}
			else
			{
				result = "Air";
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
		case HeroSounds.JUMP:
		case HeroSounds.WALLJUMP:
			return Sound("Jump");
		case HeroSounds.BACKDASH:
		case HeroSounds.DASH:
			return Sound("TeleOut 2");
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
			Show("Stinger Flash");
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
				Do(Pogo("Slash 1", "Tele In 2#1", (Clip: "Air", From: 0, To: 2), (Clip: "Recover", From: 0, To: 1), (Clip: "Air", From: 0, To: 2), 38f));
				return;
			}
			break;
		}
		if (Charging)
		{
			Sound("Dash");
			Petals("Pt Dash", 0.12f);
			Do(Charge("Slash 1", 1f, (Clip: "Tele In 2", From: 3, To: 3), (Clip: "Tele Slash 1", From: 0, To: 0), (Clip: "Tele Slash Recover", From: 0, To: 1), 32f));
		}
		else if (!S.onGround)
		{
			Do(Cut(1 - Aloft(), 0.7f));
		}
		else
		{
			int num = Next();
			Do(Cut(num, (num == 2) ? 1.1f : 0.7f));
		}
	}

	private IEnumerator Cut(int n, float power)
	{
		switch (n)
		{
		case 0:
			Sound("Dash");
			yield return Play("Stab Antic", 0.04f, 8, 9);
			Swing("Stab Hit", power);
			if (S.onGround)
			{
				Speed(Way * 9, Body.linearVelocity.y);
			}
			yield return Play("Stab", 0.1f);
			Rest("Stab Hit");
			yield return Play("Stab End", 0.09f, 3, 4);
			yield break;
		case 1:
		{
			Sound("Slash 1");
			HeroHit.Several one = new HeroHit.Several();
			yield return Play("Tele In 2", 0.03f, 3, 3);
			Swing("Slash 1", power, one);
			yield return Play("Tele Slash 1", 0.07f);
			Rest("Slash 1");
			Swing("Slash 2", power, one);
			yield return Play("Tele Slash 2", 0.05f);
			Rest("Slash 2");
			yield return Play("Tele Slash Recover", 0.07f);
			yield break;
		}
		}
		if (S.onGround)
		{
			Speed(Way * 13, Body.linearVelocity.y);
		}
		yield return Play("G Stab Antic 2", 0.08f, 3, 4);
		Sound("Glob Strike");
		Show("Slam Effect");
		Shake("SmallShake");
		Swing("Reach Slam", power);
		yield return Play("G Stab", 0.12f, 0, 1);
		Rest("Reach Slam");
		yield return Play("G Stab", 0.17f, 2, 4);
	}

	private IEnumerator Up()
	{
		Sound("Slash 1");
		Swing("Reach Up", 0.8f, 90f);
		Show("Stinger Flash");
		yield return Play("G Stab Antic 2", 0.13f, 2, 4);
		Rest("Reach Up");
		yield return Play("G Stab Antic 1", 0.07f, 0, 0);
	}

	protected override void Skills()
	{
		Pick((Cost: 1, Move: Honey), (Cost: 4, Move: Appear), (Cost: 6, Move: Swarm), (Cost: 4, Move: Dive));
	}

	protected override Func<IEnumerator>? Heavy(int way)
	{
		return Stab;
	}

	private void Bee(Vector2 from, Vector2 speed, float power, HeroHit.Several? of, float seconds = 0.6f)
	{
		Transform transform = Part("Bee");
		if ((object)transform == null)
		{
			return;
		}
		Shot shot = Shot.Throw(transform.gameObject, from, speed, Vector2.zero, seconds, this, power, Blow, "Bee Dropper", -90f);
		shot.Stops = true;
		shot.Ends = (Vector2 at) =>
		{
			if ((bool)this)
			{
				Place("Glob/Splat", at, 0.4f);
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

	private void Drop(int number, float apart, float power, HeroHit.Several of)
	{
		Vector2 here = Me.position;
		for (int i = 0; i < number; i++)
		{
			int n = i;
			Shell.Later(0.075f * (float)i, () =>
			{
				if ((bool)this)
				{
					GameObject gameObject = Foe(24f);
					float num = (((object)gameObject != null) ? Shell.Heart(gameObject).x : (here.x + (float)(Way * 6)));
					int num2 = (n + 2) / 3;
					float x = num + ((n % 3 == 0) ? 0f : ((float)(((n % 3 == 1) ? 1 : (-1)) * num2) * apart));
					Vector2 origin = new Vector2(x, here.y + 1f);
					RaycastHit2D raycastHit2D = Physics2D.Raycast(origin, Vector2.up, 10f, 256);
					float y = (((object)raycastHit2D.collider != null) ? (raycastHit2D.point.y - 0.8f) : (origin.y + 10f));
					Bee(new Vector2(x, y), Vector2.down * 36f, power, of, 0.7f);
				}
			});
		}
	}

	private IEnumerator Swarm()
	{
		Hold(!S.onGround);
		Sound("Bee Roar Antic");
		yield return Play("Roar Antic", 0.18f);
		Sound("Roar");
		Shake("BigShake");
		Place("Mouth Swarm", (Vector2)Me.position + new Vector2((float)Way * 0.2f, 0.4f), 1.6f);
		Look.Play("Roar");
		Drop(12, 1.25f, 0.55f, new HeroHit.Several
		{
			Most = 4
		});
		Blast(Me.position, 2.8f, 0.6f);
		for (float t = 0f; t < 0.62f; t += Time.fixedDeltaTime)
		{
			Keep();
			Speed(0f, 0f);
			yield return new WaitForFixedUpdate();
		}
		yield return Play("Roar Recover", 0.16f);
	}

	private IEnumerator Honey()
	{
		float since = Time.time;
		bool air = !S.onGround;
		Hold(air);
		Sound("Glob Antic 2");
		Show("Stinger Flash");
		yield return Play("G Stab Antic 2", 0.13f, 2, 5);
		Sound("Glob Strike");
		if (!air)
		{
			Show("Slam Effect");
		}
		Shake("SmallShake");
		Swing("Reach Slam", 0.3f);
		Play("G Stab", 0.2f, 0, 2);
		Vector2 vector = Me.position;
		GameObject gameObject = Foe(20f);
		Vector2 middle = (((object)gameObject != null) ? Shell.Heart(gameObject) : (vector + new Vector2(Way * 5, 0.5f)));
		Globs(middle, 3.4f, 0.4f, 2.4f);
		yield return new WaitForSeconds(0.1f);
		Rest("Reach Slam");
		yield return new WaitForSeconds(0.08f);
		IEnumerator s = Longer(since);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		if (!Held || !Pay(1))
		{
			yield return Play("G Stab", 0.1f, 3, 4);
			yield break;
		}
		yield return Play("G Stab Antic 2", 0.12f, 3, 5);
		Sound("Glob Strike");
		if (!air)
		{
			Show("Slam Effect");
		}
		Shake("SmallShake");
		GameObject gameObject2 = Foe(20f);
		if ((object)gameObject2 != null)
		{
			middle = Shell.Heart(gameObject2);
		}
		Globs(middle, 2.3f, 2.2f, 0.2f);
		yield return Play("G Stab", 0.26f, 0, 4);
	}

	private void Globs(Vector2 middle, float apart, float low, float high)
	{
		HeroHit.Several of = new HeroHit.Several
		{
			Most = 3
		};
		for (int i = 0; i < 3; i++)
		{
			Glob(middle + new Vector2((float)(i - 1) * apart, (i == 1) ? high : low), 0.07f * (float)i, of);
		}
	}

	private void Glob(Vector2 at, float after, HeroHit.Several of)
	{
		Step(0f, "Glob Up");
		Step(0.13f, "Glob Form 1");
		Step(0.26f, "Glob Form 2");
		Shell.Later(after + 0.4f, () =>
		{
			if ((bool)this)
			{
				Place("Glob", at, 0.1f, "Glob Burst", 1.2f);
				Place("Glob/Splat", at, 0.5f);
				Place("Glob/Pt Burst", at, 1f);
				Sound("Land");
				Blast(at, 1.5f, 0.5f, of);
				Transform transform = Part("Glob/Stingers/Stinger");
				if ((object)transform != null)
				{
					for (int i = 0; i < 8; i++)
					{
						Vector2 vector = Quaternion.Euler(0f, 0f, 45 * i) * Vector2.right;
						HeroHit component = Shot.Throw(transform.gameObject, at + vector * 0.5f, vector * 30f, Vector2.zero, 0.22f, this, 0.25f, Blow, "", 0f).GetComponent<HeroHit>();
						if ((object)component != null)
						{
							component.Of = of;
						}
					}
				}
			}
		});
		void Step(float when, string clip)
		{
			Shell.Later(after + when, () =>
			{
				if ((bool)this)
				{
					Place("Glob", at, 0.15f, clip);
				}
			});
		}
	}

	private IEnumerator White(float seconds, float power, int cuts)
	{
		bool flag = !S.onGround;
		Sound("Dash");
		Petals("Pt Dash", 0.25f);
		Shake("SmallShake");
		IEnumerator s = Rush("Stab Hit", "Stab", 58f, seconds, power, cuts, flag ? Slant(14f, -25f, 45f, 0f) : 0f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		Hold(!S.onGround);
		Speed(Way * 4, 0f);
	}

	private IEnumerator Stab()
	{
		Hold(!S.onGround);
		Meet(Foe(16f));
		Sound("Dash Antic");
		yield return Play("Stab Antic", 0.14f, 5, 9);
		IEnumerator s = White(0.22f, 0.7f, 3);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		yield return Play("Stab End", 0.18f);
	}

	private IEnumerator Appear()
	{
		bool low = S.onGround;
		Hold(floating: true);
		Sound("TeleOut 1");
		yield return Play("Tele Out 2", 0.09f);
		Guard(on: true);
		Hide(on: true);
		yield return new WaitForSeconds(0.1f);
		Vector2 vector = Me.position;
		GameObject foe = Foe(24f);
		if (low)
		{
			Leap(Beside(24f, 1.6f, behind: true, 0f, out foe));
			Meet(foe);
		}
		else if ((bool)foe)
		{
			float num = Mathf.Sign(Shell.Heart(foe).x - vector.x);
			Leap(Shell.Air(vector, Shell.Heart(foe) + new Vector2(num * (Shell.Girth(foe) + 1.6f), 0.9f)));
			Meet(foe);
		}
		else
		{
			Leap(Shell.Air(vector, vector + new Vector2(Way * 6, 0f)));
		}
		Hide(on: false);
		Sound("TeleIn 1");
		yield return Play("Tele In 1", 0.05f);
		Hold(!low);
		yield return Play("Tele In 2", 0.12f, 0, 3);
		Guard(on: false);
		Sound("Slash 1");
		HeroHit.Several one = new HeroHit.Several();
		Swing("Slash 1", 2.1f, one);
		Shake("AverageShake");
		Speed(Way * 6, 0f);
		yield return Play("Tele Slash 1", 0.09f);
		Rest("Slash 1");
		Swing("Slash 2", 2.1f, one);
		yield return Play("Tele Slash 2", 0.09f);
		Rest("Slash 2");
		yield return Play("Tele Slash Recover", 0.12f);
	}

	private IEnumerator Dive()
	{
		bool onGround = S.onGround;
		GameObject foe = Foe(14f);
		Hold(floating: true);
		Meet(foe);
		if (onGround)
		{
			Sound("Jump");
			Petals("Pt Jump", 0.08f);
			Take("Air");
			float up = 42f;
			for (float t = 0f; t < 0.18f * Calm; t += Time.fixedDeltaTime)
			{
				Keep();
				Speed(foe ? Mathf.Clamp((Shell.Heart(foe).x - Me.position.x) * 4f, -11f, 11f) : ((float)(Way * 4)), up);
				up *= 0.88f;
				yield return new WaitForFixedUpdate();
			}
		}
		Speed(-Way * 2, 5f);
		Meet(foe);
		float angle = Slant(14f, 50f, 88f, 74f);
		Sound("Dash Antic");
		Tilt(angle * 0.7f);
		yield return Play("Stab Antic", 0.1f, 8, 9);
		Sound("Dash");
		Petals("Pt Dash", 0.2f);
		IEnumerator s = Fall("Stab Hit", "Stab", angle, 62f, 0.9f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		if (!S.onGround)
		{
			yield return Play("Air", 0.08f);
			yield break;
		}
		Sound("Land");
		Sound("Glob Strike");
		Show("Slam");
		Show("Slam Effect");
		Petals("Pt Land", 0.1f);
		Shake("AverageShake");
		Vector2 at = Feet + Vector2.up * 1.1f;
		Place("Glob", at, 0.1f, "Glob Burst", 1.8f);
		Place("Glob/Splat", at, 0.5f, "", 1.5f);
		Place("Glob/Pt Burst", at, 1f);
		Blast(at, 3.1f, 1.3f);
		yield return Play("G Stab", 0.3f, 0, 4);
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
			return Swarm();
		}
		if (num < 4f)
		{
			if (turn % 2 != 0)
			{
				return All();
			}
			return Honey();
		}
		if (turn % 3 != 0)
		{
			if (turn % 4 != 0)
			{
				if (turn % 2 != 0)
				{
					return Honey();
				}
				return Stab();
			}
			return Appear();
		}
		return Honey();
	}

	private IEnumerator All()
	{
		Speed(0f, 0f);
		for (int i = 0; i < 3; i++)
		{
			IEnumerator s = Cut(i, (i == 2) ? 1.1f : 0.7f);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
		}
	}
}
