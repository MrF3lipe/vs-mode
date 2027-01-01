using System;
using System.Collections;
using GlobalEnums;
using UnityEngine;

namespace CrossBosses;

internal class Karmelita : Shell
{
	private float still;

	private GameObject? caught;

	private float rose;

	private int turn;

	protected override string Running => "Dash Grind";

	internal override float DashTime => 0.19f;

	protected override Manner Ways => new Manner
	{
		Apart = 4.4f,
		Rest = 1f,
		Longest = 1.7f,
		Bold = 0.5f,
		Enter = Slam,
		Aside = 1.5f,
		Hop = "Jump Back"
	};

	protected override void Awake()
	{
		base.Awake();
		Reach("Reach Up", new Vector2(0f, 1.8f), new Vector2(4.4f, 3.8f));
		Reach("Reach Down", new Vector2(0f, -2.4f), new Vector2(3.4f, 3.6f));
		Reach("Reach Grind", new Vector2(-1.7f, -0.9f), new Vector2(4.4f, 4.4f));
	}

	protected override string Pose(string hers, HeroControllerStates s, Vector2 speed)
	{
		string text;
		if (s.dead || Defeat.Now)
		{
			text = (Defeat.Down ? "Stun Land" : "Death Air");
		}
		else
		{
			string text2;
			if (hers == "Roar Lock")
			{
				text2 = "Block 1#2";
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
					text2 = "Stun Air";
				}
				else if (s.dashing || s.backDashing)
				{
					text2 = "Dash#1";
				}
				else if (hers.Contains("Bind") || hers.Contains("Needolin"))
				{
					text2 = "Sing Loop";
				}
				else if (hers.Contains("Taunt") || hers.Contains("Challenge"))
				{
					text2 = "Roar";
				}
				else if (s.wallSliding)
				{
					text2 = "Wall Land#2";
				}
				else if (s.onGround)
				{
					if (hers.StartsWith("HardLand"))
					{
						text2 = "Jump Attack Land";
					}
					else if (Mathf.Abs(speed.x) > 1f)
					{
						text2 = "Dash Grind";
					}
					else
					{
						text2 = (hers.StartsWith("Land") ? "Jump Attack Land#4" : "");
					}
				}
				else
				{
					text2 = Air(speed.y);
				}
			}
			text = text2;
		}
		string text3 = text;
		if (text3 != "")
		{
			still = Time.time;
			return text3;
		}
		if (!(Time.time - still > 4f))
		{
			return "Movement 1*";
		}
		return "Movement";
	}

	private string Air(float up)
	{
		if (up > 9f)
		{
			rose = Time.time;
			return "Launch#0";
		}
		if (!(Time.time - rose < 0.33f))
		{
			return "Air Throw Fall";
		}
		return "Flip*0.33";
	}

	protected override void Cry()
	{
		Voice("Stun Damage", always: true);
	}

	internal override bool Instead(HeroSounds what)
	{
		switch (what)
		{
		case HeroSounds.JUMP:
		case HeroSounds.WALLJUMP:
			return Sound("Jump Launch");
		case HeroSounds.BACKDASH:
		case HeroSounds.DASH:
			return Sound("Dash");
		case HeroSounds.SOFT_LANDING:
			return Sound("Soft Land");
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
			Sound("Roar");
		}
		else
		{
			Voice("P2 Roar Antic", always: true);
		}
	}

	protected override void Attack(AttackDirection where)
	{
		switch (where)
		{
		case AttackDirection.upward:
			Busy(0.22f, 0.36f);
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
			Sound("Dash Grind Spin 1");
			Voice("Dash Grind Spin 3");
			Petals("Pt Grind", 0.12f);
			Do(Charge("Reach Grind", 1f, (Clip: "", From: 0, To: 0), (Clip: "Dash Grind Spin", From: 0, To: 4), (Clip: "Dash Grind Spin", From: 5, To: 6), 24f, 0.2f));
		}
		else if (!S.onGround)
		{
			Do(High(Aloft()));
		}
		else
		{
			Do(Slash(Next()));
		}
	}

	private IEnumerator High(int n)
	{
		if (n == 0)
		{
			Sound("Slash 4");
			Voice("Slash 4");
			Swing("Slash 2", 0.7f);
			yield return Play("Slash 2", 0.11f, 1, 2);
			Rest("Slash 2");
			yield return Play("Slash 2", 0.08f, 3, 3);
		}
		else
		{
			Sound("Throw 1");
			Voice("Slash 7");
			Swing("Throw Slash", 0.7f);
			yield return Play("Throw", 0.13f, 0, 1);
			Rest("Throw Slash");
			yield return Play("Slash 2", 0.06f, 3, 3);
		}
	}

	private IEnumerator Slash(int number)
	{
		string text;
		switch (number)
		{
		case 2:
			Sound("Throw 1");
			Voice("Slash 7");
			Swing("Throw Slash", 1.1f);
			yield return Play("Throw", 0.11f);
			Rest("Throw Slash");
			yield return Play("Slash End", 0.17f);
			yield break;
		default:
			text = "Slash 2";
			break;
		case 0:
			text = "Slash 1";
			break;
		}
		string clip = text;
		string step = ((number == 0) ? "Slash 1" : "Slash 4");
		Sound(step);
		Voice(step);
		yield return Play(clip, 0.03f, 0, 0);
		Swing(clip, 0.7f);
		yield return Play(clip, 0.09f, 1, 2);
		Rest(clip);
		yield return Play(clip, 0.09f, 3, 3);
	}

	private IEnumerator Up()
	{
		Sound("Launch Up");
		Voice("Launch Antic");
		if (S.onGround)
		{
			Speed(Body.linearVelocity.x, 13f);
		}
		HeroHit.Several of = new HeroHit.Several();
		string[] array = new string[2] { "Reach Up", "BallSlash Launch" };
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
		yield return Play("Launch", 0.16f, 2, 4);
		Rest("Reach Up");
		Rest("BallSlash Launch");
		yield return Play("JumpSpin Recoil", 0.07f, 0, 1);
	}

	private IEnumerator Down()
	{
		Shell.Hero.CancelHeroJump();
		Sound("Spin Attack");
		bool bounced = false;
		string[] array = new string[2] { "Reach Down", "BallSlash" };
		foreach (string part in array)
		{
			HeroHit heroHit = Swing(part, 0.8f, 270f);
			if ((object)heroHit == null)
			{
				continue;
			}
			heroHit.OnHit = (GameObject _) =>
			{
				if (!bounced)
				{
					Rest((part == "Reach Down") ? "BallSlash" : "Reach Down");
					Spring();
				}
			};
			heroHit.OnPlate = Spring;
		}
		Look.Play("JumpSpin");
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
		Rest("BallSlash");
		Busy(0f, bounced ? 0.06f : 0.1f);
		if (bounced)
		{
			yield return Play("JumpSpin Recoil", 0.24f, 0, 4);
		}
		else if (S.onGround)
		{
			Sound("Soft Land");
			yield return Play("Jump Attack Land", (Mathf.Abs(Shell.Hero.move_input) > 0.1f) ? 0.06f : 0.16f, 2, 4);
		}
		else
		{
			yield return Play("Air Throw Fall", 0.12f, 2, 4);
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
		Pick((Cost: 1, Move: () => (!S.onGround) ? AirSickles(() => Held) : Sickles(() => Held)), (Cost: 4, Move: S.onGround ? new Func<IEnumerator>(Grind) : new Func<IEnumerator>(Drill)), (Cost: 6, Move: S.onGround ? new Func<IEnumerator>(Choir) : new Func<IEnumerator>(Rain)), (Cost: 4, Move: Slam));
	}

	protected override Func<IEnumerator>? Heavy(int way)
	{
		return Cyclone;
	}

	private IEnumerator Cyclone()
	{
		bool air = !S.onGround;
		Hold(air);
		GameObject foe = Foe(10f);
		Meet(foe);
		Voice("Slash 7", always: true);
		yield return Play("Spin Attack Antic", 0.09f, 4, 7);
		Sound("Cyclone 1");
		Petals("Pt Grind", 0.3f);
		Slip();
		Look.Play("Spin Attack Loop");
		for (int i = 0; i < 5; i++)
		{
			string part = ((i % 2 == 0) ? "SpinSlash 1" : "SpinSlash 2");
			HeroHit heroHit = Swing(part, (i == 4) ? 0.6f : 0.4f);
			if ((object)heroHit != null && i != 0 && i != 4)
			{
				heroHit.OnHit = null;
			}
			for (float t = 0f; t < 0.078f; t += Time.fixedDeltaTime)
			{
				if ((bool)foe)
				{
					Cling(foe, 0.9f, 22f, air);
				}
				else
				{
					Keep();
					Speed(Way * 15, 0f);
				}
				yield return new WaitForFixedUpdate();
			}
			Rest(part);
		}
		Hold(!S.onGround);
		Speed(0f, 0f);
		Sound("Cyclone Recoil");
		yield return Play("Spin Attack Recoil", 0.18f, 0, 3);
	}

	private void Sickle(Vector2 from, Vector2 speed, Vector2 pull, float seconds, float power, Func<bool>? held = null)
	{
		Transform transform = Part("Sickle");
		if ((object)transform != null)
		{
			Shot shot = Shot.Throw(transform.gameObject, from, speed, pull, seconds, this, power, Blow, "Projectile Spin");
			shot.Break = "Projectile Break";
			shot.Stays = held;
			shot.Little = 0.12f;
		}
	}

	private void Pair(Func<bool> held)
	{
		Vector2 vector = (Vector2)Me.position + new Vector2((float)Way * 1.6f, 0.1f);
		Sickle(vector + Vector2.down * 0.5f, Towards(10f) * 33f, new Vector2(0f, 32f), 0.6f, 0.45f, held);
		Sickle(vector + Vector2.up * 0.5f, Towards(-5f) * 27f, new Vector2(0f, 14f), 0.62f, 0.45f, held);
	}

	private IEnumerator Sickles(Func<bool> held)
	{
		Hold();
		Voice("Throw Antic");
		Sound("Throw Antic");
		yield return Play("Throw Antic", 0.08f, 0, 2);
		Sound("Throw 1");
		Voice("Throw 1");
		Swing("Throw Slash", 0.3f);
		Pair(held);
		yield return Play("Throw", 0.12f);
		Rest("Throw Slash");
	}

	private void Fan(float angle, int many, float apart, float power, Func<bool>? held = null)
	{
		for (int i = 0; i < many; i++)
		{
			Sickle((Vector2)Me.position + Vector2.down * 0.6f, Towards(angle + ((float)i - (float)(many - 1) / 2f) * apart) * 36f, Vector2.zero, 0.7f, power, held);
		}
	}

	private IEnumerator AirSickles(Func<bool> held)
	{
		Hold(floating: true);
		Voice("Air Throw Antic");
		Sound("Air Throw Antic");
		yield return Play("Air Throw", 0.07f, 4, 5);
		Sound("Air Throw Slash");
		Fan(Slant(20f, 0f, 80f, 40f), 2, 8f, 0.5f, held);
		yield return Play("Air Throw", 0.12f, 6, 8);
	}

	private void Hunt(string part, float power)
	{
		caught = null;
		HeroHit heroHit = Swing(part, power);
		if ((object)heroHit == null)
		{
			return;
		}
		heroHit.OnHit = (GameObject who) =>
		{
			if (!caught)
			{
				caught = who;
				Thump(hard: false);
			}
		};
	}

	private IEnumerator Grind()
	{
		Hold();
		Voice("Slash Antic");
		Sound("Wall Land");
		yield return Play("Dash Grind", 0.07f, 0, 1);
		Guard(on: true);
		Sound("Dash Grind");
		Show("Dash Grind Effect", 1f);
		Petals("Pt Grind", 0.4f);
		Look.Play("Dash Grind");
		Hunt("Reach Grind", 0.4f);
		float speed = 26f;
		float floor = Me.position.y - Height;
		float spear = Me.position.x;
		Vector2 last = Body.position;
		int stuck = 0;
		int spears = 0;
		HeroHit.Several row = new HeroHit.Several
		{
			Most = 2
		};
		for (float t = 0f; t < 0.34f; t += Time.fixedDeltaTime)
		{
			if ((bool)caught)
			{
				break;
			}
			if (stuck >= 3)
			{
				break;
			}
			Keep();
			Speed((float)Way * speed, 0f);
			speed = Mathf.Min(speed * 1.05f, 42f);
			yield return new WaitForFixedUpdate();
			stuck = ((Vector2.Distance(last, Body.position) < 0.1f) ? (stuck + 1) : 0);
			last = Body.position;
			if (Mathf.Abs(last.x - spear) > 1.7f)
			{
				spear = last.x;
				spears++;
				Spear(spear - (float)Way * 1.2f, floor, 0.75f, 0f, 0.35f, row);
			}
		}
		int num = 0;
		for (; spears < 3; spears++)
		{
			Spear(last.x - (float)Way * (1.3f + 1.5f * (float)num), floor, 0.75f, 0.05f * (float)num, 0.35f, row);
			num++;
		}
		Rest("Reach Grind");
		Rest("Dash Grind Effect");
		IEnumerator s = Whirl(6, 0.29f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
	}

	private IEnumerator Whirl(int times, float power)
	{
		Guard(on: false);
		Speed((!caught) ? (Way * 9) : 0, 0f);
		Sound("Dash Grind Spin 1");
		Voice("Dash Grind Spin 3");
		int num = (caught ? times : 3);
		Play("Dash Grind Spin", (float)num * 0.064f, 0, 5);
		IEnumerator s = Many("BallSlash", num, power, 0.062f, () =>
		{
			if ((bool)caught)
			{
				Cling(caught, 0.7f, 32f, up: false);
			}
		});
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		Speed(0f, 0f);
		yield return Play("Dash Grind Spin", 0.12f, 6, 6);
	}

	private IEnumerator Drill()
	{
		Hold(floating: true);
		Voice("Jump Launch");
		yield return Play("JumpSpin Antic", 0.08f);
		Guard(on: true);
		Sound("Spin Attack");
		Look.Play("JumpSpin");
		Hunt("BallSlash", 0.35f);
		Vector2 way = Towards(Slant(14f, 0f, 85f, 45f));
		for (float t = 0f; t < 0.36f; t += Time.fixedDeltaTime)
		{
			if ((bool)caught)
			{
				break;
			}
			if (S.onGround)
			{
				break;
			}
			Keep();
			Body.linearVelocity = way * 42f;
			yield return new WaitForFixedUpdate();
		}
		Rest("BallSlash");
		Guard(on: false);
		if ((bool)caught)
		{
			Speed(0f, 0f);
			IEnumerator s = Many("BallSlash", 6, 0.29f, 0.062f, () =>
			{
				Cling(caught, 0.4f, 24f, up: true);
			});
			while (s.MoveNext())
			{
				yield return s.Current;
			}
			Speed(-Way * 6, 15f);
			Sound("Spin Recoil");
			yield return Play("JumpSpin Recoil", 0.22f, 0, 5);
		}
		else if (S.onGround)
		{
			Sound("Spear Slam");
			Show("Kick Slam");
			Petals("Pt Kick Slam", 0.1f);
			Shake("AverageShake");
			yield return Play("Jump Attack Land", 0.18f, 1, 4);
		}
		else
		{
			Speed(way.x * 12f, -10f);
			yield return Play("Air Throw Fall", 0.1f, 2, 5);
		}
	}

	private IEnumerator Rain()
	{
		Hold(floating: true);
		Voice("Launch Antic", always: true);
		Sound("Launch Antic");
		yield return Play("Launch Antic", 0.09f, 1, 3);
		Guard(on: true);
		Sound("Launch Up");
		Look.Play("Launch");
		Swing("BallSlash Launch", 0.7f, 90f);
		float speed = (S.onGround ? 46 : 32);
		for (float t = 0f; t < 0.2f; t += Time.fixedDeltaTime)
		{
			Keep();
			Speed(Way * 3, speed);
			speed *= 0.88f;
			yield return new WaitForFixedUpdate();
		}
		Rest("BallSlash Launch");
		Speed(0f, 0f);
		Guard(on: false);
		for (int i = 0; i < 2; i++)
		{
			GameObject gameObject = Foe(24f);
			if ((object)gameObject != null)
			{
				Face(gameObject.transform.position.x - Me.position.x);
			}
			float t = Slant(24f, 25f, 90f, 60f);
			if (i == 0)
			{
				Sound("Air Throw Antic");
				Voice("Air Throw Antic");
				yield return Play("Air Throw", 0.13f, 1, 5);
				Sound("Air Throw Slash");
				Fan(t, 4, 9f, 0.5f);
				yield return Play("Air Throw", 0.1f, 6, 8);
			}
			else
			{
				yield return Play("Air Rethrow", 0.13f, 2, 8);
				Sound("Air Throw Slash 2");
				Voice("Air Throw", always: true);
				Fan(t, 5, 8f, 0.5f);
				yield return Play("Air Rethrow", 0.12f, 10, 13);
			}
		}
		Speed(0f, -6f);
		yield return Play("Air Rethrow", 0.08f, 14, 16);
	}

	private IEnumerator Choir()
	{
		Hold();
		Speed(0f, 0f);
		GameObject foe = Foe(24f);
		Meet(foe);
		Vector2 from = Feet;
		Vector2 heart = (foe ? Shell.Heart(foe) : (from + new Vector2(Way * 6, 1f)));
		float apart = (foe ? Shell.Girth(foe) : 1f) + 4.8f;
		bool high = heart.y - from.y > 5f;
		int way = Way;
		Voice("P2 Roar Antic", always: true);
		Sound("Roar");
		Shake("SmallShake");
		Look.Play("Sing Loop");
		for (int i = -1; i < 2; i += 2)
		{
			int s = i;
			Shell.Later((i == way) ? 0.08f : 0.2f, () =>
			{
				if ((bool)this)
				{
					Game.Instance.StartCoroutine(Hunter(Shell.Ground(from + Vector2.up, heart.x + (float)s * apart), -s, foe, high));
				}
			});
		}
		Shell.Later(0.22f, () =>
		{
			if ((bool)this)
			{
				Game.Instance.StartCoroutine(Javelin(foe, heart, way));
			}
		});
		for (float t = 0f; t < 0.62f; t += Time.fixedDeltaTime)
		{
			Speed(0f, Body.linearVelocity.y);
			yield return new WaitForFixedUpdate();
		}
	}

	private IEnumerator Hunter(Vector2 floor, int way, GameObject? foe, bool high)
	{
		tk2dSpriteAnimator he = Enlist("Hunter", floor, way, left: true, "Idle");
		if ((object)he == null)
		{
			yield break;
		}
		Heard("Hunter", "Dig Out");
		Shell.Kick(he, "Pt AmbushDust", 0.15f);
		Shell.Kick(he, "Pt AmbushRock", 0.1f);
		yield return Shell.Act(he, "Dig Out", 0.3f, 1, 8);
		if (!he)
		{
			yield break;
		}
		Vector2 at = he.transform.position;
		Vector2 goal = (foe ? Shell.Heart(foe) : (at + Vector2.right * way * 5.8f));
		HeroHit.Several of = new HeroHit.Several();
		if (high)
		{
			Heard("Hunter", "Jump Launch");
			Shell.Act(he, "Jump Up", 0.24f);
			yield return Shell.Carry(he, new Vector2(at.x, goal.y + 0.4f), 0.26f, 0.6f);
			if (!he)
			{
				yield break;
			}
			yield return Shell.Act(he, "ADash Antic", 0.12f, 4, 6);
			if ((bool)he)
			{
				if ((bool)foe)
				{
					goal = Shell.Heart(foe);
				}
				Heard("Hunter", "ADash");
				Shell.Flare(he, "ADash Effect");
				he.Play("ADash");
				Cut(he, "AirDash Stab Hit", 0.65f, way, of, 0.22f);
				yield return Shell.Carry(he, new Vector2(goal.x + (float)way * 3.4f, goal.y), 0.22f);
				if ((bool)he)
				{
					he.Play("ADash Fall");
					yield return Shell.Off(he, new Vector2(way * 12, -14f), 0.3f);
				}
			}
			yield break;
		}
		yield return Shell.Act(he, "GDash Antic", 0.14f, 4, 7);
		if (!he)
		{
			yield break;
		}
		if ((bool)foe)
		{
			goal = Shell.Heart(foe);
		}
		Heard("Hunter", "GDash");
		Shell.Kick(he, "Pt DashDust", 0.15f);
		Shell.Flare(he, "Dash Effect");
		he.Play("Dash");
		float num = Mathf.Clamp((goal.x - at.x) * (float)way - (foe ? Shell.Girth(foe) : 0f) - 1.7f, 0f, 10f);
		yield return Shell.Carry(he, at + Vector2.right * way * num, num / 38f);
		if (!he)
		{
			yield break;
		}
		Heard("Hunter", "GDash Slash");
		Shell.Act(he, "DashSlash1", 0.08f);
		Cut(he, "DashSlashHit", 0.65f, way, of, 0.12f);
		yield return Shell.Carry(he, (Vector2)he.transform.position + Vector2.right * way * 3f, 0.12f, 0.7f);
		if ((bool)he)
		{
			yield return Shell.Act(he, "DashSlash Recover", 0.14f);
			Heard("Hunter", "Dig In 2");
			yield return Shell.Act(he, "Dig In", 0.28f, 1, 6);
			if ((bool)he)
			{
				UnityEngine.Object.Destroy(he.gameObject);
			}
		}
	}

	private IEnumerator Javelin(GameObject? foe, Vector2 goal, int way)
	{
		Vector2 vector = Shell.Air(goal, goal + new Vector2((float)(-way) * 1.6f, 6f));
		tk2dSpriteAnimator he = Enlist("Flyer", vector + new Vector2(-way * 4, 5f), way);
		if ((object)he == null)
		{
			yield break;
		}
		he.Play("Fly In");
		yield return Shell.Carry(he, vector, 0.32f, 0.6f);
		if (!he)
		{
			yield break;
		}
		Heard("Flyer", "Dthrust Antic");
		yield return Shell.Act(he, "Downthrust Antic", 0.2f, 4, 8);
		if (!he)
		{
			yield break;
		}
		if ((bool)foe)
		{
			goal = Shell.Heart(foe);
		}
		Vector2 a = he.transform.position;
		Vector2 vector2 = Shell.Ground(goal, goal.x);
		bool lands = goal.y - vector2.y < 6f;
		Vector2 vector3 = new Vector2(goal.x + (float)way * 0.4f, lands ? (vector2.y + 1.7f * Mathf.Abs(he.transform.localScale.y)) : (goal.y - 4f));
		Heard("Flyer", "Dthrust");
		he.Play("Downthrust");
		float num = Vector2.Distance(a, vector3) / 52f;
		Cut(he, "Downthrust Collider", 1f, way, new HeroHit.Several(), num + 0.06f);
		yield return Shell.Carry(he, vector3, num, 1.2f);
		if (!he)
		{
			yield break;
		}
		if (lands)
		{
			Heard("Flyer", "Dthrust Land");
			Shell.Flare(he, "Slam Effect");
			Shell.Kick(he, "Pt Land", 0.1f);
			if ((bool)this)
			{
				Shake("SmallShake");
			}
			yield return Shell.Act(he, "Downthrust Land", 0.2f);
			if (!he)
			{
				yield break;
			}
		}
		he.Play("TurnToFly");
		yield return Shell.Off(he, new Vector2(way * 7, 24f), 0.45f);
	}

	private void Spear(float x, float floor, float size, float after, float power, HeroHit.Several row)
	{
		Shell.Later(after, () =>
		{
			if ((bool)this)
			{
				Vector2 at = Shell.Ground(new Vector2(Me.position.x, floor + 1f), x);
				if (Mathf.Abs(at.y - floor) < 2.5f && Mathf.Abs(at.x - x) < 0.4f)
				{
					Plant("Spears", at, size, 1.15f, 0.05f, 0.25f, power, new Vector2(0f, 1.2f), new Vector2(1.7f, 5.4f), 1.6f, 90f, row);
				}
			}
		});
	}

	private IEnumerator Slam()
	{
		bool leaps = S.onGround;
		Hold(floating: true);
		Voice("Launch Antic", always: true);
		if (leaps)
		{
			Sound("Jump Launch");
			Look.Play("Launch");
			float up = 34f;
			for (float t = 0f; t < 0.16f; t += Time.fixedDeltaTime)
			{
				Keep();
				Speed(Way * 4, up);
				up *= 0.88f;
				yield return new WaitForFixedUpdate();
			}
			Speed(0f, 0f);
		}
		yield return Play("JumpSpin Antic", 0.08f);
		Guard(on: true);
		Sound("Spin Attack");
		Look.Play("JumpSpin");
		Swing("BallSlash", leaps ? 0.6f : 0.75f, 270f);
		for (float up = 0f; up < 0.7f; up += Time.fixedDeltaTime)
		{
			if (S.onGround)
			{
				break;
			}
			Keep();
			Speed(Way * 5, -58f);
			yield return new WaitForFixedUpdate();
		}
		Rest("BallSlash");
		Speed(0f, 0f);
		Guard(on: false);
		if (!S.onGround)
		{
			yield return Play("Air Throw Fall", 0.1f, 2, 5);
			yield break;
		}
		Sound("Spear Slam");
		Show("Kick Slam");
		Petals("Pt Kick Slam", 0.1f);
		Shake("AverageShake");
		float x = Me.position.x;
		float num = Me.position.y - Height;
		HeroHit.Several row = new HeroHit.Several
		{
			Most = 2
		};
		for (int i = 0; i < (leaps ? 6 : 8); i++)
		{
			for (int j = -1; j < 2; j += 2)
			{
				Spear(x + (float)j * (1.5f + 1.55f * (float)i), num - 0.25f * (float)Mathf.Min(i, 5), 1.1f, 0.02f + 0.045f * (float)i, leaps ? 0.8f : 0.9f, row);
			}
		}
		yield return Play("Jump Attack Land", 0.26f, 1, 4);
	}

	protected override IEnumerator? Help(Vector2 to, bool ground, GameObject foe)
	{
		float num = Mathf.Abs(to.x);
		if (!ground)
		{
			if (num < 9f)
			{
				float y = to.y;
				if (y < -1f && y > -9f)
				{
					if (turn % 2 != 0)
					{
						return Slam();
					}
					return Drill();
				}
			}
			return null;
		}
		if (num > 16f)
		{
			return null;
		}
		turn++;
		if (to.y > 4f)
		{
			return Rain();
		}
		if (num < 5f)
		{
			return (turn % 3) switch
			{
				0 => Slam(), 
				1 => Cyclone(), 
				_ => Grind(), 
			};
		}
		if (!(num < 11f) || !(to.y < 3f) || turn % 2 != 0)
		{
			return Sickles(() => true);
		}
		return Grind();
	}

	protected override void End()
	{
		base.End();
		Rest("Dash Grind Effect");
	}
}
