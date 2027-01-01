using System;
using System.Collections;
using GlobalEnums;
using UnityEngine;

namespace CrossBosses;

internal class Trobbio : Shell
{
	private int turn;

	protected override string Running => "Fly";

	internal override string Glide => "Fly";

	internal override float DashTime => 0.19f;

	protected override float Near => 4f;

	protected override Manner Ways => new Manner
	{
		Apart = 5f,
		Rest = 1.4f,
		Longest = 2.1f,
		Bold = 0.4f,
		Enter = Trapdoor,
		Aside = 2.5f,
		Leave = Curtain
	};

	protected override void Awake()
	{
		base.Awake();
		Reach("Reach Front", new Vector2(1.1f, -1.2f), new Vector2(4.2f, 4f));
		Reach("Reach Up", new Vector2(0f, 1.1f), new Vector2(4.4f, 5.8f));
		Reach("Reach Round", new Vector2(0f, -1.4f), new Vector2(5.2f, 4f));
		Reach("Reach Down", new Vector2(0f, -2.8f), new Vector2(3.6f, 4f));
	}

	protected override string Pose(string hers, HeroControllerStates s, Vector2 speed)
	{
		if (s.dead || Defeat.Now)
		{
			return Defeat.Down ? "Stun Land" : "Stun Air";
		}
		string result;
		if (hers == "Roar Lock")
		{
			result = "Evade#3";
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
				result = "Tornado Evade#3";
			}
			else if (hers.Contains("Bind") || hers.Contains("Needolin"))
			{
				result = "Pose 2#2";
			}
			else if (hers.Contains("Taunt") || hers.Contains("Challenge"))
			{
				result = "Pose Victory";
			}
			else if (s.wallSliding)
			{
				result = "Fly Antic#2";
			}
			else if (s.onGround)
			{
				if (hers.StartsWith("HardLand"))
				{
					result = "Land";
				}
				else if (Mathf.Abs(speed.x) > 1f)
				{
					result = "Fly";
				}
				else
				{
					result = (hers.StartsWith("Land") ? "Land Quick" : "Idle");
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
		Voice("Stun Start", always: true);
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
			return Sound("Spin");
		case HeroSounds.SOFT_LANDING:
			return Sound("Land");
		default:
			return false;
		}
	}

	internal override void Dashed()
	{
		Petals("Pt SpinDust", 0.12f);
	}

	internal override void Healing(bool done)
	{
		if (done)
		{
			Petals("Pt Exit", 0.1f);
			Voice("Flash Rise", always: true);
		}
	}

	protected override void Attack(AttackDirection where)
	{
		switch (where)
		{
		case AttackDirection.upward:
			Busy(0.22f, 0.34f);
			Do(Up());
			return;
		case AttackDirection.downward:
			if (!S.onGround)
			{
				Busy(0.2f, 0.3f);
				Do(Pogo("Spin", "Somersault", (Clip: "Attack Throw Air", From: 3, To: 6), (Clip: "Land Quick", From: 0, To: 1), (Clip: "Fall", From: 0, To: 1)));
				return;
			}
			break;
		}
		if (Charging)
		{
			Sound("Tornado Evade");
			Voice("Spin");
			Petals("Pt SpinDust", 0.2f);
			Do(Charge("Reach Round", 1f, (Clip: "Tornado Evade", From: 1, To: 1), (Clip: "Tornado Evade", From: 2, To: 4), (Clip: "Tornado Evade", From: 5, To: 7), 30f, 0.2f));
		}
		else if (!S.onGround)
		{
			Do((Aloft() == 0) ? High() : Slap(1));
		}
		else
		{
			Do(Slap(Next()));
		}
	}

	private IEnumerator High()
	{
		Sound("Spin");
		Swing("Reach Round", 0.7f);
		yield return Play("Evade", 0.13f, 0, 3);
		Rest("Reach Round");
		yield return Play("Fall", 0.06f, 0, 0);
	}

	private IEnumerator Slap(int n)
	{
		Step((n == 2) ? 1.6f : 1.1f, 0.1f);
		switch (n)
		{
		case 1:
			Sound("Fly Antic");
			Swing("Reach Front", 0.7f);
			yield return Play("Fly Antic", 0.12f);
			Rest("Reach Front");
			yield return Play("Fly", 0.07f, 0, 0);
			break;
		case 0:
			Sound("Spin");
			Petals("Pt SpinDust", 0.08f);
			Swing("Reach Round", 0.7f);
			yield return Play("Idle Spin", 0.11f, 0, 2);
			Rest("Reach Round");
			yield return Play("Idle Spin", 0.08f, 3, 3);
			break;
		default:
			Voice("Spin", always: true);
			Sound("Throw");
			Petals("Pt Exit", 0.07f);
			Swing("Reach Front", 1.1f);
			yield return Play("Pose 2", 0.12f, 0, 1);
			Rest("Reach Front");
			yield return Play("Pose 2", 0.2f, 2, 2);
			break;
		}
	}

	private IEnumerator Up()
	{
		Sound("Flash Rise");
		Swing("Reach Up", 0.8f, 90f);
		yield return Play("Flash Attack", 0.05f, 4, 4);
		yield return Play("Flash Attack", 0.09f, 8, 8);
		Rest("Reach Up");
		yield return Play("Flash Attack", 0.09f, 9, 9);
	}

	protected override void Skills()
	{
		Pick((Cost: 1, Move: Bombs), (Cost: 4, Move: Carpet), (Cost: 6, Move: Dazzle), (Cost: 4, Move: Trapdoor));
	}

	protected override Func<IEnumerator>? Heavy(int way)
	{
		return Twist;
	}

	private void Lob(Vector2 to, float seconds, float power, float size = 1.9f, HeroHit.Several? of = null)
	{
		Transform transform = Part("Bomb");
		if ((object)transform == null)
		{
			return;
		}
		Vector2 vector = (Vector2)Me.position + new Vector2((float)Way * 0.5f, 0.1f);
		Vector2 vector2 = to - vector;
		Shot shot = Shot.Throw(transform.gameObject, vector, new Vector2(vector2.x / seconds, vector2.y / seconds + 46f * seconds / 2f), Vector2.down * 46f, seconds + 0.25f, this, power * 0.3f, Blow);
		shot.Stops = true;
		shot.Break = "Bomb Blast";
		if (of != null)
		{
			HeroHit component = shot.GetComponent<HeroHit>();
			if ((object)component != null)
			{
				component.Of = of;
			}
		}
		shot.Ends = (Vector2 at) =>
		{
			if ((bool)this)
			{
				Blast(at, size, power, of);
				Petals("Pt Bomb Throw", 0.05f);
				Sound("Flash Burst");
				Shake("SmallShake");
			}
		};
	}

	private Vector2 Goal(float otherwise)
	{
		GameObject gameObject = Foe(20f);
		if ((object)gameObject != null && (gameObject.transform.position.x - Me.position.x) * (float)Way > 0.5f)
		{
			return Shell.Heart(gameObject);
		}
		return new Vector2(Me.position.x + (float)Way * otherwise, Feet.y + 0.4f);
	}

	private IEnumerator Bombs()
	{
		float since = Time.time;
		bool flag = !S.onGround;
		Hold(flag);
		Sound("Throw Antic");
		Voice("Throw Antic");
		string clip = (flag ? "Attack Throw Air" : "Throw");
		yield return Play(clip, 0.08f, 2, 5);
		Sound("Throw");
		Lob(Goal(8f), 0.34f, 1f);
		yield return Play(clip, 0.1f, 6, 9);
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
			Vector2 to = Goal(8f);
			Voice("Throw Antic", always: true);
			for (int i = 0; i < 3; i++)
			{
				yield return Play("Idle Spin", 0.07f, 0, 3);
				Sound("Throw");
				Lob(to + new Vector2((float)(Way * (i - 1)) * 2.2f, 0.3f), 0.32f + 0.06f * (float)i, 0.45f, 1.9f, of);
			}
			yield return Play(clip, 0.12f, 7, 9);
		}
	}

	private IEnumerator Carpet()
	{
		bool onGround = S.onGround;
		Hold(floating: true);
		Meet(Foe(16f));
		Voice("Flash Rise", always: true);
		if (onGround)
		{
			Sound("Jump");
			Petals("Pt JumpDust", 0.1f);
			float up = 28f;
			Take("Jump");
			for (float t = 0f; t < 0.12f; t += Time.fixedDeltaTime)
			{
				Keep();
				Speed(Way * 5, up);
				up *= 0.9f;
				yield return new WaitForFixedUpdate();
			}
		}
		Sound("Fly Antic");
		yield return Play("Fly Antic", 0.08f);
		Take("Fly");
		Guard(on: true);
		HeroHit.Several of = new HeroHit.Several
		{
			Most = 4
		};
		float next = 0f;
		int thrown = 0;
		for (float up = 0f; up < 0.62f; up += Time.fixedDeltaTime)
		{
			Keep();
			Speed(Way * 21, 1.5f - up * 4f);
			if (up >= next && thrown < 6)
			{
				next += 0.1f;
				thrown++;
				Sound("Throw");
				Lob((Vector2)Me.position + new Vector2((float)Way * 1.2f, -9f), 0.42f, 0.75f, 2.1f, of);
			}
			yield return new WaitForFixedUpdate();
		}
		Guard(on: false);
		yield return Play("Fall", 0.08f, 0, 1);
	}

	private void Twister(int way, float power)
	{
		Sound("Tornado Shoot");
		Transform transform = Part("Twister");
		if ((object)transform != null)
		{
			Shot.Throw(transform.gameObject, (Vector2)Me.position + new Vector2((float)way * 1.2f, 0f), new Vector2(way * 17, 0f), Vector2.zero, 0.85f, this, power, Blow, "Tornado Projectile").Break = "Tornado Projectile End";
		}
	}

	private IEnumerator Twist()
	{
		Hold();
		Meet(Foe(16f));
		Sound("Tornado Antic");
		Voice("Tornado Antic 2");
		yield return Play("Tornado Antic", 0.13f);
		Sound("Tornado Start");
		Petals("Pt Tornado Dust", 0.4f);
		yield return Play("Tornado", 0.09f, 0, 3);
		IEnumerator s = Rush("Tornado Damager", "Tornado Whirl", 56f, 0.24f, 0.53f, 4);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		Hold();
		Voice("Tornado Shoot", always: true);
		Show("Tornado Disperse");
		if (Alone)
		{
			Twister(1, 0.3f);
			Twister(-1, 0.3f);
		}
		yield return Play("Tornado End", 0.18f);
	}

	private void Flash(Vector2 at, float power)
	{
		Sound("Flash Burst");
		Place("Trobbio_dazzle_flash", at, 1.2f, "", 0.55f);
		Lighten(0.3f);
		Shake("AverageShake");
		Blast(at, 4.2f, power, null, 0.16f);
	}

	private IEnumerator Dazzle()
	{
		bool low = S.onGround;
		Hold(!low);
		Sound("Flash Antic");
		yield return Play("Flash Attack", 0.2f, 0, 3);
		Voice("Flash Rise", always: true);
		Sound("Flash Rise");
		Petals("Pt JumpDust", 0.1f);
		Play("Flash Attack", 0.5f, 4, 9);
		Hold(floating: true);
		for (float t = 0f; t < 0.14f; t += Time.fixedDeltaTime)
		{
			Keep();
			Speed(0f, low ? 27 : 14);
			yield return new WaitForFixedUpdate();
		}
		Speed(0f, 0f);
		Flash((Vector2)Me.position + Vector2.up * 0.4f, 1f);
		GameObject gameObject = Foe(16f);
		Vector2 vector = (gameObject ? Shell.Heart(gameObject) : ((Vector2)Me.position + new Vector2(Way * 4, 0.5f)));
		HeroHit.Several of = new HeroHit.Several
		{
			Most = 3
		};
		float num = UnityEngine.Random.Range(0, 360);
		for (int i = 0; i < 4; i++)
		{
			Light(vector + (Vector2)(Quaternion.Euler(0f, 0f, num + (float)(i * 97)) * Vector2.right) * ((i == 0) ? 0.4f : 1.9f), 0.22f + (float)i * 0.09f, 0.75f, of);
		}
		yield return new WaitForSeconds(0.34f);
	}

	private void Light(Vector2 at, float wait, float power, HeroHit.Several of)
	{
		GameObject go = Place("Stage Light", at, wait + 1.5f, "", 0.85f);
		Shell.Later(wait, () =>
		{
			if ((bool)this)
			{
				if ((bool)go)
				{
					Transform[] componentsInChildren = go.GetComponentsInChildren<Transform>(includeInactive: true);
					foreach (Transform transform in componentsInChildren)
					{
						if (transform.name == "Explosion")
						{
							transform.gameObject.SetActive(value: true);
						}
					}
				}
				Sound("Flash Burst");
				Blast(at, 1.9f, power, of);
			}
		});
	}

	private IEnumerator Curtain()
	{
		Hold();
		Voice("Exit 1", always: true);
		Sound("Exit 1");
		Doors(Feet);
		Petals("Pt Exit", 0.12f);
		yield return Play("Exit", 0.2f);
		Sound("Exit 2");
		Hide(on: true);
		yield return new WaitForSeconds(0.3f);
	}

	private void Doors(Vector2 floor)
	{
		string[] array = new string[2] { "Trapdoor L", "Trapdoor R" };
		foreach (string path in array)
		{
			Transform transform = Part(path);
			if ((object)transform != null)
			{
				Place(path, floor + new Vector2(transform.localPosition.x * 0.8f, 0.35f), 0.7f);
			}
		}
	}

	private void Fire(Vector2 at, float wait, float power, HeroHit.Several of)
	{
		Plant("Stage Fire", at + Vector2.up * 0.1f, 0.8f, 1f, wait, 0.25f, power, new Vector2(0f, 3f), new Vector2(2.6f, 7f), 2.4f, 90f, of, () =>
		{
			Sound("Flash Burst");
			Shake("SmallShake");
		});
	}

	private IEnumerator Trapdoor()
	{
		if (!S.onGround)
		{
			Hold(floating: true);
			Sound("Spin");
			Take("Fall");
			for (float t = 0f; t < 0.6f; t += Time.fixedDeltaTime)
			{
				if (S.onGround)
				{
					break;
				}
				Keep();
				Speed(0f, -52f);
				yield return new WaitForFixedUpdate();
			}
			if (!S.onGround)
			{
				yield break;
			}
		}
		Hold();
		Vector2 from = Me.position;
		Voice("Exit 1", always: true);
		Sound("Exit 1");
		Doors(Feet);
		Petals("Pt Exit", 0.12f);
		yield return Play("Exit", 0.2f);
		Sound("Exit 2");
		Guard(on: true);
		Hide(on: true);
		Hold(floating: true);
		GameObject foe = Foe(20f);
		float x = (foe ? foe.transform.position.x : (from.x + (float)(Way * 6)));
		HeroHit.Several of = new HeroHit.Several
		{
			Most = 2
		};
		int doors = Mathf.Clamp(Mathf.RoundToInt(Mathf.Abs(x - from.x) / 3.2f), 1, 4);
		for (int i = 1; i <= doors; i++)
		{
			Vector2? vector = Shell.Floor(from + Vector2.down * Height, Mathf.Lerp(from.x, x, (float)i / (float)doors), 4f);
			if (vector.HasValue)
			{
				Vector2 valueOrDefault = vector.GetValueOrDefault();
				Fire(valueOrDefault, 0.3f + (float)i * 0.09f, 0.6f, of);
			}
		}
		for (float t = 0f; t < 0.36f + (float)doors * 0.09f; t += Time.deltaTime)
		{
			Speed(0f, 0f);
			yield return null;
		}
		if ((bool)foe)
		{
			x = foe.transform.position.x;
		}
		Vector2 floor = Shell.Ground(from, x);
		Leap(new Vector2(floor.x, floor.y + Height + 0.05f));
		Doors(floor);
		Meet(Foe(12f));
		Sound("Enter 1");
		Voice("Enter 1", always: true);
		yield return new WaitForSeconds(0.06f);
		Hide(on: false);
		Swing("Reach Up", 1.1f, 90f);
		Play("Enter", 0.16f);
		for (float t = 0f; t < 0.16f; t += Time.fixedDeltaTime)
		{
			Keep();
			Speed(0f, 24f);
			yield return new WaitForFixedUpdate();
		}
		Rest("Reach Up");
		Speed(0f, 4f);
		Sound("Throw");
		Petals("Pt Exit", 0.08f);
		yield return Play("Evade", 0.16f, 0, 4);
		Guard(on: false);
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
			return Trapdoor();
		}
		if (num < 4.5f)
		{
			if (turn % 2 != 0)
			{
				return All();
			}
			return Dazzle();
		}
		if (!(num < 9f) || !(to.y < 2.5f) || turn % 2 != 0)
		{
			return Bombs();
		}
		return Twist();
	}

	private IEnumerator All()
	{
		Speed(0f, 0f);
		for (int i = 0; i < 3; i++)
		{
			IEnumerator s = Slap(i);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
		}
	}
}
