using System;
using System.Collections;
using GlobalEnums;
using UnityEngine;

namespace CrossBosses;

internal class Khann : Shell
{
	private static readonly float[] Roots = new float[3] { 4.45f, 6.9f, 4.2f };

	private int turn;

	protected override float Steps => 8.8f;

	protected override float Lift
	{
		get
		{
			if (S.onGround && !Moving && Look.CurrentClip?.name == "Run")
			{
				return Look.CurrentFrame switch
				{
					1 => 0.45f, 
					2 => 0.35f, 
					_ => 0f, 
				};
			}
			return 0f;
		}
	}

	internal override float DashTime => 0.19f;

	protected override float Near => 3.4f;

	protected override Manner Ways => new Manner
	{
		Apart = 4.2f,
		Rest = 1.4f,
		Longest = 2.1f,
		Bold = 0.55f,
		Enter = Slam,
		Aside = 1.5f,
		Hop = "Hop B"
	};

	protected override void Awake()
	{
		base.Awake();
		Reach("Reach Up", new Vector2(0.6f, 1.6f), new Vector2(3.6f, 6.2f));
		Reach("Reach Down", new Vector2(0.6f, -3f), new Vector2(4.8f, 4.4f));
		Reach("Reach Jab", new Vector2(2.7f, -1f), new Vector2(5f, 3.4f));
		Reach("Reach Cross", new Vector2(1.4f, 0f), new Vector2(7.4f, 5f));
		Reach("Reach Ground", new Vector2(1.8f, -1f), new Vector2(4f, 4.8f));
	}

	protected override string Pose(string hers, HeroControllerStates s, Vector2 speed)
	{
		if (s.dead || Defeat.Now)
		{
			return Defeat.Down ? "Stun" : "Stun Air";
		}
		string result;
		if (hers == "Roar Lock")
		{
			result = "Antic#3";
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
				result = "Hop F#2";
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
				result = "Hop B#2";
			}
			else if (s.onGround)
			{
				if (hers.StartsWith("HardLand"))
				{
					result = "Land Quick";
				}
				else if (Mathf.Abs(speed.x) > 1f)
				{
					result = "Run";
				}
				else
				{
					result = (hers.StartsWith("Land") ? "Recover" : "Idle");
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
			return Sound("Hop To 1");
		case HeroSounds.SOFT_LANDING:
			return Sound("Land");
		default:
			return false;
		}
	}

	internal override void Dashed()
	{
		Petals("Pt Entry Antic", 0.08f);
	}

	internal override void Healing(bool done)
	{
		if (done)
		{
			Petals("Pt Entry Antic", 0.12f);
			Shake("SmallShake");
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
				Do(Pogo("Air Jab", "Air Jab#5", (Clip: "Air Jab Flip", From: 0, To: 5), (Clip: "Land Quick", From: 1, To: 3), (Clip: "Fall", From: 0, To: 2), 48f));
				return;
			}
			break;
		}
		if (Charging)
		{
			Sound("Jab 1");
			Voice("Jab 1");
			Do(Charge("Jab Hit", 1f, (Clip: "Hop F", From: 2, To: 3), (Clip: "Jab", From: 0, To: 1), (Clip: "Jab", From: 2, To: 2), 30f, 0.14f));
		}
		else if (!S.onGround)
		{
			Do(Blade((Aloft() == 0) ? 2 : 0));
		}
		else
		{
			int num = Next();
			Do(Blade(num, (num == 2) ? 1.1f : 0.7f));
		}
	}

	private IEnumerator Blade(int n, float power = 0.7f)
	{
		switch (n)
		{
		case 0:
			Sound("Jab 1");
			Voice("Jab 1");
			yield return Play("Jab Antic", 0.03f, 3, 3);
			Swing("Reach Jab", power);
			yield return Play("Jab", 0.1f, 0, 1);
			Rest("Reach Jab");
			yield return Play("Jab", 0.08f, 2, 2);
			break;
		case 1:
			Sound("Ground Hit");
			Voice("Uppercut 1");
			yield return Play("Ground Hit", 0.03f, 4, 4);
			Swing("Reach Ground", power);
			yield return Play("Ground Hit", 0.1f, 5, 6);
			Rest("Reach Ground");
			yield return Play("Ground Hit", 0.08f, 7, 7);
			break;
		default:
			Sound("Cross 1");
			Voice("Cross 1");
			Step(0.8f, 0.1f);
			Swing("Reach Cross", power);
			yield return Play("Cross Chop", 0.11f, 2, 3);
			Rest("Reach Cross");
			yield return Play("Cross Chop", (power > 1f) ? 0.17f : 0.08f, 4, 4);
			break;
		}
	}

	private IEnumerator Up()
	{
		Sound("Uppercut 1");
		Swing("Reach Up", 0.8f, 90f);
		yield return Play("Uppercut", 0.13f, 5, 6);
		Rest("Reach Up");
		yield return Play("Uppercut", 0.07f, 7, 7);
	}

	protected override void Skills()
	{
		Pick((Cost: 1, Move: Spit), (Cost: 4, Move: S.onGround ? new Func<IEnumerator>(Lance) : new Func<IEnumerator>(Hang)), (Cost: 6, Move: S.onGround ? new Func<IEnumerator>(Spire) : new Func<IEnumerator>(Rain)), (Cost: 4, Move: S.onGround ? new Func<IEnumerator>(Muster) : new Func<IEnumerator>(Slam)));
	}

	protected override Func<IEnumerator>? Heavy(int way)
	{
		return Crossed;
	}

	private void Coral(Vector2 floor, int kind, float size, float after, float power, HeroHit.Several of)
	{
		Shell.Later(after, () =>
		{
			if ((bool)this)
			{
				Transform transform = Part("Coral");
				if ((object)transform != null)
				{
					float whole = Mathf.Abs(transform.lossyScale.y) * size;
					GameObject go = Place("Coral", floor + Vector2.up * (Roots[kind] * whole - 0.15f), 1.2f, $"Spear{kind + 1} Up", size);
					Sound("Spear");
					Shake("SmallShake");
					Shell.Later(0.04f, () =>
					{
						if ((bool)this)
						{
							Blast(floor + Vector2.up * ((kind == 1) ? 4.6f : 2.4f) * whole, ((kind == 1) ? 4.2f : 2.5f) * whole, power, of, 0.16f);
						}
					});
					if (kind == 1)
					{
						Shell.Later(0.04f, () =>
						{
							if ((bool)this)
							{
								Blast(floor + Vector2.up * 9f * whole, 2.6f * whole, power, of, 0.16f);
							}
						});
					}
					Shell.Later(0.5f, () =>
					{
						if ((bool)go)
						{
							tk2dSpriteAnimator component = go.GetComponent<tk2dSpriteAnimator>();
							if ((object)component != null && (bool)component)
							{
								component.Play($"Spear{kind + 1} Break");
								UnityEngine.Object.Destroy(go, 0.12f);
							}
						}
					});
				}
			}
		});
	}

	private IEnumerator Muster()
	{
		Hold();
		Speed(0f, 0f);
		GameObject foe = Foe(24f);
		Meet(foe);
		Voice("Jab Antic");
		Sound("Jab Antic");
		yield return Play("Ground Hit", 0.1f, 1, 4);
		Sound("Ground Hit");
		Show("Slam Effect");
		Shake("AverageShake");
		Swing("Reach Ground", 0.3f);
		Play("Ground Hit", 0.14f, 5, 7);
		int way = Way;
		Vector2 from = Feet;
		Vector2 heart = (foe ? Shell.Heart(foe) : (from + new Vector2(way * 6, 1f)));
		bool high = heart.y - from.y > 5f;
		float num = (foe ? Shell.Girth(foe) : 1f);
		Game.Instance.StartCoroutine(Warrior(Shell.Ground(from + Vector2.up, heart.x + (float)way * (num + 4.4f)), -way, foe, high));
		Shell.Later(0.26f, () =>
		{
			if ((bool)this)
			{
				Game.Instance.StartCoroutine(Brute(Shell.Ground(from + Vector2.up, (foe ? Shell.Heart(foe).x : heart.x) - (float)way * 0.5f), way, foe, high));
			}
		});
		yield return new WaitForSeconds(0.2f);
		Rest("Reach Ground");
		yield return Play("Recover", 0.24f);
	}

	private IEnumerator Warrior(Vector2 floor, int way, GameObject? foe, bool high)
	{
		tk2dSpriteAnimator he = Enlist("Warrior", floor, way, left: true, "Idle");
		if ((object)he == null)
		{
			yield break;
		}
		Vector2 home = he.transform.position;
		if (high && (bool)foe)
		{
			home = Shell.Heart(foe) + new Vector2((float)(-way) * (Shell.Girth(foe) + 2f), 0.3f);
		}
		he.transform.position += new Vector3(home.x - (float)(way * 6), home.y + 8f, 0f) - (Vector3)(Vector2)he.transform.position;
		HeroHit.Several of = new HeroHit.Several();
		Heard("Warrior", "Jump In");
		he.Play("Jump In");
		yield return Shell.Carry(he, home, 0.28f, 1f, 0.5f);
		if (!he)
		{
			yield break;
		}
		if (high)
		{
			Heard("Warrior", "Jump Slash 1");
			Shell.Act(he, "Jump Slash", 0.16f);
			Cut(he, "F Slash 1", 0.64f, way, of, 0.1f);
			Shell.Later(0.08f, () =>
			{
				if ((bool)he)
				{
					Cut(he, "F Slash 2", 0.64f, way, of, 0.08f);
				}
			});
			yield return Shell.Carry(he, home + new Vector2(way * 2, -1f), 0.16f);
			if ((bool)he)
			{
				he.Play("Fall");
				yield return Shell.Off(he, new Vector2(way * 8, -22f), 0.35f);
			}
			yield break;
		}
		Heard("Warrior", "Land");
		Heard("Warrior", "Dash To Antic");
		yield return Shell.Act(he, "Dash Antic", 0.13f);
		if (!he)
		{
			yield break;
		}
		Heard("Warrior", "Dash");
		Shell.Kick(he, "Pt Dash", 0.15f);
		Shell.Flare(he, "Dash Burst");
		he.Play("Dash");
		float num = Mathf.Clamp(((foe ? Shell.Heart(foe).x : (home.x + (float)way * 5.4f)) - home.x) * (float)way - (foe ? Shell.Girth(foe) : 0f) - 1.9f, 0f, 9f);
		yield return Shell.Carry(he, home + Vector2.right * way * num, num / 36f);
		if (!he)
		{
			yield break;
		}
		Heard("Warrior", "F Slash 1");
		yield return Shell.Act(he, "Forward Slash 1", 0.05f, 8, 8);
		if (!he)
		{
			yield break;
		}
		Heard("Warrior", "F Slash 2");
		Shell.Act(he, "Forward Slash 2", 0.16f);
		Cut(he, "F Slash 1", 0.64f, way, of, 0.08f);
		Shell.Later(0.06f, () =>
		{
			if ((bool)he)
			{
				Cut(he, "F Slash 2", 0.64f, way, of, 0.08f);
			}
		});
		yield return Shell.Carry(he, (Vector2)he.transform.position + Vector2.right * way * 1.6f, 0.16f, 0.6f);
		if ((bool)he)
		{
			yield return Shell.Act(he, "Forward Slash 3", 0.2f, 0, 2);
			if ((bool)he)
			{
				Heard("Warrior", "Jump Away Launch");
				he.Play("Jump");
				yield return Shell.Off(he, new Vector2(-way * 12, 34f), 0.38f);
			}
		}
	}

	private IEnumerator Brute(Vector2 floor, int way, GameObject? foe, bool high)
	{
		tk2dSpriteAnimator he = Enlist("Brute", floor, way, left: true, "Idle");
		if ((object)he == null)
		{
			yield break;
		}
		Vector2 to = he.transform.position;
		he.transform.position += Vector3.up * 13f;
		Heard("Brute", "Jump Start");
		he.Play("Fall");
		if (high && (bool)foe)
		{
			Shell.Later(0.16f, () =>
			{
				if ((bool)this && (bool)foe)
				{
					Blast(Shell.Heart(foe), 2f, 0.6f);
				}
			});
		}
		yield return Shell.Carry(he, to, 0.3f, 1.5f);
		if (!he)
		{
			yield break;
		}
		Heard("Brute", "Land");
		Heard("Brute", "Stomp Effect");
		Shell.Flare(he, "Slam Effect");
		Shell.Kick(he, "Pt Stomp", 0.1f);
		if ((bool)this)
		{
			Shake("BigShake");
			if (!high)
			{
				Blast(floor + Vector2.up * 1.3f, new Vector2(5f, 3.4f), 0.6f);
			}
		}
		HeroHit.Several of = new HeroHit.Several();
		if ((bool)this)
		{
			for (int num = -1; num < 2; num += 2)
			{
				Spire(floor, num, of);
			}
		}
		yield return Shell.Act(he, "Attack Leap End", 0.3f, 0, 1);
		if ((bool)he)
		{
			Heard("Brute", "Jump Antic");
			yield return Shell.Act(he, "Jump Antic", 0.14f, 3, 7);
			if ((bool)he)
			{
				he.Play("Jump");
				yield return Shell.Off(he, new Vector2(-way * 4, 36f), 0.4f);
			}
		}
	}

	private void Spire(Vector2 floor, int side, HeroHit.Several of)
	{
		Vector2? vector = Shell.Floor(floor, floor.x + (float)side * 3.2f);
		if (!vector.HasValue)
		{
			return;
		}
		Vector2 at = vector.GetValueOrDefault();
		Transform transform = Part("Brute/Stomp Spire R");
		if ((object)transform == null)
		{
			return;
		}
		float num = Mathf.Abs(transform.lossyScale.y) * 0.8f;
		GameObject go = Place("Brute/Stomp Spire R", at + new Vector2((float)side * 0.4f, 5f * num - 0.2f), 1.1f, "TripleSpire Up", 0.8f);
		if ((object)go == null)
		{
			return;
		}
		go.transform.localScale = new Vector3((side < 0) ? num : (0f - num), num, 1f);
		Sound("Spear");
		Shell.Later(0.06f, () =>
		{
			if ((bool)this)
			{
				Blast(at + new Vector2((float)side * 0.6f, 1.9f), new Vector2(4.2f, 3.8f), 0.3f, of, 0.16f);
			}
		});
		Shell.Later(0.55f, () =>
		{
			if ((bool)go)
			{
				tk2dSpriteAnimator component = go.GetComponent<tk2dSpriteAnimator>();
				if ((object)component != null && (bool)component)
				{
					component.Play("TripleSpire Break");
					UnityEngine.Object.Destroy(go, 0.12f);
				}
			}
		});
	}

	private IEnumerator Row()
	{
		Hold();
		Meet(Foe(12f));
		Voice("Jab Antic");
		Sound("Jab Antic");
		yield return Play("Ground Hit", 0.1f, 1, 4);
		Sound("Ground Hit");
		Show("Slam Effect");
		Shake("SmallShake");
		Vector2 from = Feet;
		int way = Way;
		Swing("Reach Ground", 0.3f);
		Play("Ground Hit", 0.14f, 5, 7);
		HeroHit.Several of = new HeroHit.Several();
		for (int i = 0; i < 4; i++)
		{
			Vector2? vector = Shell.Floor(from, from.x + (float)way * (2.4f + (float)(2 * i)));
			if (!vector.HasValue)
			{
				break;
			}
			Vector2 valueOrDefault = vector.GetValueOrDefault();
			Coral(valueOrDefault, 2, 0.8f, 0.06f * (float)i, 0.7f, of);
		}
		yield return new WaitForSeconds(0.2f);
		Rest("Reach Ground");
		Voice("Uppercut 1", always: true);
		yield return Play("Uppercut", 0.1f, 2, 4);
		Sound("Uppercut 1");
		Swing("Uppercut Hit", 0.3f, 90f);
		Shake("AverageShake");
		Play("Uppercut", 0.2f, 5, 7);
		HeroHit.Several of2 = new HeroHit.Several
		{
			Most = 2
		};
		for (int j = 0; j < 4; j++)
		{
			Vector2? vector = Shell.Floor(from, from.x + (float)way * (3f + 2.6f * (float)j));
			if (!vector.HasValue)
			{
				break;
			}
			Vector2 valueOrDefault2 = vector.GetValueOrDefault();
			Coral(valueOrDefault2, 0, 1f, 0.07f * (float)j, 0.45f, of2);
		}
		yield return new WaitForSeconds(0.2f);
		Rest("Uppercut Hit");
		yield return Play("Recover", 0.12f);
	}

	private void Shard(Vector2 from, Vector2 speed, float power, HeroHit.Several of)
	{
		Transform transform = Part("Coral");
		if ((object)transform != null)
		{
			Shot shot = Shot.Throw(transform.gameObject, from, speed, Vector2.zero, 0.9f, this, power, Blow, "Shot Air", -90f);
			shot.Stops = true;
			HeroHit component = shot.GetComponent<HeroHit>();
			if ((object)component != null)
			{
				component.Of = of;
			}
		}
	}

	private IEnumerator Spit()
	{
		float since = Time.time;
		bool low = S.onGround;
		Hold(!low);
		float angle = Slant(22f, -45f, low ? 3 : 80, (!low) ? 40 : 0);
		Voice("Shoot Antic", always: true);
		if (low)
		{
			yield return Play("Shoot Roar", 0.09f, 0, 1);
		}
		else
		{
			yield return Play("Air Roar", 0.08f);
		}
		for (int round = 0; round < 2; round++)
		{
			HeroHit.Several of = new HeroHit.Several
			{
				Most = 3
			};
			if (low)
			{
				Play("Shoot Roar", 0.13f, 2, 4);
			}
			else
			{
				Take("Air Roar");
				Speed(-Way * 4, 4f);
			}
			Sound("Shoot Antic");
			for (int i = -1; i <= 1; i++)
			{
				Shard((Vector2)Me.position + Towards(angle) * 0.8f + Vector2.up * (low ? 0.4f : 0f), Towards(angle + (float)(i * (low ? (5 + round * 3) : (9 + round * 4)))) * 40f, (round == 0) ? 0.33f : 0.36f, of);
			}
			yield return new WaitForSeconds(0.13f);
			if (round > 0)
			{
				break;
			}
			IEnumerator s = Longer(since);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
			if (!Held || !Pay(1))
			{
				break;
			}
		}
		if (low)
		{
			yield return Play("Shoot Roar", 0.1f, 6, 7);
		}
		else
		{
			yield return Play("Fall", 0.08f, 0, 1);
		}
	}

	private void Great(Vector2 at, float angle, float size, float power, HeroHit.Several of)
	{
		Transform transform = Part("Great Spear");
		if ((object)transform == null)
		{
			return;
		}
		float num = Mathf.Abs(transform.lossyScale.x) * size;
		float direction = ((Way <= 0) ? 180 : 0);
		GameObject gameObject = Place("Great Spear", at - Towards(angle) * 37.6f * num, 1.7f, "", size, (float)(-Way) * angle, play: false);
		if ((object)gameObject == null)
		{
			return;
		}
		Animator[] componentsInChildren = gameObject.GetComponentsInChildren<Animator>(includeInactive: true);
		foreach (Animator a in componentsInChildren)
		{
			a.speed = 2.3f;
			a.Play(0, 0, 0.26470587f);
			Shell.Later(0.13f, () =>
			{
				if ((bool)a)
				{
					a.speed = 0.9f;
				}
			});
		}
		Sound("Spear");
		Shake("AverageShake");
		GameObject harm = new GameObject("Reach Spear")
		{
			layer = 17
		};
		harm.SetActive(value: false);
		harm.transform.SetParent(gameObject.transform, worldPositionStays: false);
		harm.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
		BoxCollider2D boxCollider2D = harm.AddComponent<BoxCollider2D>();
		boxCollider2D.isTrigger = true;
		boxCollider2D.offset = new Vector2(38.9f, 0.45f);
		boxCollider2D.size = new Vector2(40f, 4.6f);
		HeroHit heroHit = harm.AddComponent<HeroHit>();
		heroHit.Power = power;
		heroHit.Direction = direction;
		heroHit.Fixed = Blow;
		heroHit.Of = of;
		heroHit.OnHit = (GameObject _) =>
		{
			if ((bool)this)
			{
				Thump(hard: false);
			}
		};
		Shell.Later(0.11f, () =>
		{
			if ((bool)harm)
			{
				harm.SetActive(value: true);
			}
		});
		Shell.Later(0.28f, () =>
		{
			if ((bool)harm)
			{
				UnityEngine.Object.Destroy(harm);
			}
		});
	}

	private IEnumerator Crossed()
	{
		Hold();
		Meet(Foe(12f));
		Voice("Cross Antic", always: true);
		Sound("Cross Antic");
		GameObject foe = Foe(9f);
		float t = 0f;
		while ((bool)foe && t < 0.1f)
		{
			if (t < 0.01f)
			{
				Play("Hop F", 0.1f, 1, 3);
			}
			Cling(foe, 1f, 60f, up: false);
			yield return new WaitForFixedUpdate();
			t += Time.fixedDeltaTime;
		}
		Hold(!S.onGround);
		yield return Play("Cross Chop", 0.1f, 0, 1);
		Sound("Cross 1");
		Voice("Cross 1", always: true);
		Shake("AverageShake");
		if (S.onGround)
		{
			Show("Slam Effect");
		}
		HeroHit.Several of = new HeroHit.Several();
		HeroHit.Several two = new HeroHit.Several();
		Vector2 there = (Vector2)Me.position + new Vector2((float)Way * 2.8f, 0.2f);
		HeroHit heroHit = Swing("Reach Cross", 0.9f);
		if ((object)heroHit != null)
		{
			heroHit.Of = of;
		}
		Great(there, -42f, 0.36f, 0.9f, of);
		Great(there, 222f, 0.36f, 0.9f, of);
		Play("Cross Chop", 0.2f, 2, 4);
		yield return new WaitForSeconds(0.12f);
		Rest("Reach Cross");
		yield return new WaitForSeconds(0.12f);
		yield return Play("Cross Chop Followup", 0.05f, 1, 1);
		Sound("Cross Followup 2");
		Voice("Jab 1", always: true);
		HeroHit heroHit2 = Swing("Reach Cross", 1.2f);
		if ((object)heroHit2 != null)
		{
			heroHit2.Of = two;
		}
		Great(there, 43f, 0.36f, 1.2f, two);
		Great(there, 137f, 0.36f, 1.2f, two);
		Shake("EnemyKillShake");
		yield return Play("Cross Chop Followup", 0.13f, 2, 3);
		Rest("Reach Cross");
		yield return Play("Cross Chop Followup", 0.16f, 4, 5);
	}

	private IEnumerator Lance()
	{
		Hold();
		Meet(Foe(16f));
		Voice("Jab Antic", always: true);
		Sound("Jab Antic");
		yield return Play("Jab Antic", 0.17f);
		Sound("Jab 1");
		Voice("Jab 1", always: true);
		Swing("Reach Jab", 0.6f);
		Speed(Way * 14, Body.linearVelocity.y);
		Play("Jab", 0.26f, 0, 1);
		yield return new WaitForSeconds(0.03f);
		Speed(Way * 3, Body.linearVelocity.y);
		Great(new Vector2(Me.position.x + (float)Way * 2.2f, Feet.y + 1.3f), Slant(18f, -14f, 0f, 0f), 0.5f, 1.55f, new HeroHit.Several());
		yield return new WaitForSeconds(0.1f);
		Rest("Reach Jab");
		yield return new WaitForSeconds(0.13f);
		yield return Play("Jab", 0.12f, 2, 2);
	}

	private IEnumerator Hang()
	{
		Hold(floating: true);
		Voice("Air Jab Antic");
		Sound("Air Jab Antic");
		Speed(-Way * 4, 5f);
		yield return Play("Air Jab", 0.13f, 0, 4);
		Hold(floating: true);
		float num = Slant(18f, 0f, 80f, 38f);
		Sound("Air Jab");
		Take("Air Jab#5");
		Tilt(num - 36f);
		Swing("AirJab Hit", 0.6f);
		Great((Vector2)Me.position + Towards(num) * 1.8f, num, 0.5f, 1.55f, new HeroHit.Several());
		float also = num + (float)((num > 58f) ? (-26) : 26);
		Shell.Later(0.09f, () =>
		{
			if ((bool)this)
			{
				Great((Vector2)Me.position + Towards(also) * 1.8f, also, 0.36f, 0.7f, new HeroHit.Several());
			}
		});
		for (float t = 0f; t < 0.16f; t += Time.fixedDeltaTime)
		{
			Keep();
			Speed(0f, 0f);
			if (t > 0.1f)
			{
				Rest("AirJab Hit");
			}
			yield return new WaitForFixedUpdate();
		}
		Tilt(0f);
		Sound("Flip Back");
		Play("Air Jab Flip", 0.34f, 0, 5);
		Hold();
		Speed(-Way * 13, 14f);
		Guard(on: true);
		yield return new WaitForSeconds(0.12f);
		Guard(on: false);
		for (float t = 0f; t < 0.2f; t += Time.fixedDeltaTime)
		{
			Speed(-Way * 10, Body.linearVelocity.y);
			yield return new WaitForFixedUpdate();
		}
	}

	private IEnumerator Rain()
	{
		Hold(!S.onGround);
		Voice("Roar Antic", always: true);
		Sound("Roar Antic");
		yield return Play("Shoot Roar", 0.13f, 0, 1);
		Voice("Roar", always: true);
		Sound("Shoot Antic");
		Sound("Roar");
		Shake("AverageShake");
		Take("Roar");
		HeroHit.Several of = new HeroHit.Several
		{
			Most = 4
		};
		float middle = Foe(24f)?.transform.position.x ?? (Me.position.x + (float)(Way * 6));
		float high = Feet.y;
		for (int i = 0; i < 12; i++)
		{
			GameObject gameObject = Foe(24f);
			if ((object)gameObject != null)
			{
				middle = Mathf.Lerp(middle, gameObject.transform.position.x, 0.3f);
			}
			float x = middle + ((i % 3 == 0) ? 0f : ((float)(i * 41 % 90 - 45) / 45f * 4.4f));
			Vector2 vector = Shell.Air(Me.position, new Vector2(x, high + 1f));
			float a = high + 11f;
			RaycastHit2D raycastHit2D = Physics2D.Raycast(new Vector2(x, high + 2f), Vector2.up, 11f, 256);
			vector.y = Mathf.Min(a, ((object)raycastHit2D.collider != null) ? (raycastHit2D.point.y - 0.8f) : 99f);
			Shard(new Vector2(x, vector.y), Vector2.down * 38f, 0.62f, of);
			if (i % 3 == 0)
			{
				Shake("SmallShake");
			}
			Speed(0f, S.onGround ? Body.linearVelocity.y : 0f);
			yield return new WaitForSeconds(0.055f);
		}
		yield return Play("Shoot Roar", 0.18f, 5, 7);
	}

	private IEnumerator Spire()
	{
		Hold();
		Voice("UC Antic", always: true);
		Sound("UC Antic");
		Vector2 from = Feet;
		float x = from.x + (float)(Way * 4);
		GameObject gameObject = Foe(16f);
		if ((object)gameObject != null)
		{
			x = gameObject.transform.position.x;
			Meet(gameObject);
		}
		yield return Play("Uppercut", 0.17f, 0, 4);
		Sound("Uppercut 1");
		Voice("Uppercut 1", always: true);
		Swing("Uppercut Hit", 0.5f, 90f);
		Shake("AverageShake");
		Play("Uppercut", 0.32f, 5, 7);
		HeroHit.Several of = new HeroHit.Several
		{
			Most = 1
		};
		Coral(Shell.Ground(from + Vector2.up, x), 1, 1.05f, 0.1f, 2.1f, of);
		for (int i = -1; i < 2; i += 2)
		{
			Vector2? vector = Shell.Floor(from, x + (float)i * 2.6f, 4f);
			if (vector.HasValue)
			{
				Vector2 valueOrDefault = vector.GetValueOrDefault();
				Coral(valueOrDefault, 2, 0.9f, 0.16f, 0.6f, new HeroHit.Several());
			}
		}
		yield return new WaitForSeconds(0.12f);
		Rest("Uppercut Hit");
		yield return new WaitForSeconds(0.2f);
		yield return Play("Recover", 0.12f);
	}

	private IEnumerator Slam()
	{
		Hold(floating: true);
		Voice("Jab Antic", always: true);
		Speed(0f, 7f);
		yield return Play("Ground Hit", 0.13f, 1, 4);
		Guard(on: true);
		Take("Ground Hit#5");
		Swing("Reach Ground", 0.6f, 270f);
		for (float t = 0f; t < 0.7f; t += Time.fixedDeltaTime)
		{
			if (S.onGround)
			{
				break;
			}
			Keep();
			Speed(Way * 5, -60f);
			yield return new WaitForFixedUpdate();
		}
		Rest("Reach Ground");
		Speed(0f, 0f);
		if (!S.onGround)
		{
			Guard(on: false);
			yield return Play("Fall", 0.08f, 0, 1);
			yield break;
		}
		Sound("Ground Hit");
		Show("Slam Effect");
		Shake("AverageShake");
		Vector2 feet = Feet;
		HeroHit.Several of = new HeroHit.Several
		{
			Most = 2
		};
		for (int i = -1; i < 2; i += 2)
		{
			for (int j = 0; j < 3; j++)
			{
				Vector2? vector = Shell.Floor(feet, feet.x + (float)i * (1.6f + 2.1f * (float)j));
				if (vector.HasValue)
				{
					Vector2 valueOrDefault = vector.GetValueOrDefault();
					Coral(valueOrDefault, (j != 0) ? 2 : 0, 1f - 0.1f * (float)j, 0.05f * (float)j, 0.8f, of);
				}
			}
		}
		yield return Play("Ground Hit", 0.2f, 5, 7);
		Guard(on: false);
		yield return Play("Land Quick", 0.12f, 1, 3);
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
			return Rain();
		}
		if (num < 4.5f)
		{
			if (turn % 2 != 0)
			{
				return All();
			}
			return Crossed();
		}
		if (turn % 3 != 0)
		{
			if (!(num < 10f))
			{
				return Spit();
			}
			if (turn % 2 != 0)
			{
				return Row();
			}
			return Lance();
		}
		return Spire();
	}

	private IEnumerator All()
	{
		Speed(0f, 0f);
		for (int i = 0; i < 3; i++)
		{
			IEnumerator s = Blade(i, (i == 2) ? 1.1f : 0.7f);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
		}
	}
}
