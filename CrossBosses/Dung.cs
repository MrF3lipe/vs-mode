using System;
using System.Collections;
using GlobalEnums;
using UnityEngine;

namespace CrossBosses;

internal class Dung : Shell
{
	private int turn;

	protected override string Running => "Stride";

	protected override float Runs => 9.1f;

	protected override float Lift
	{
		get
		{
			if (!S.onGround || Moving || !(Look.CurrentClip?.name == "Evade Ball"))
			{
				return 0f;
			}
			return -0.55f;
		}
	}

	internal override float DashTime => 0.22f;

	private float Deep => 2.84f * From.Size;

	protected override float Near => 3f;

	protected override Manner Ways => new Manner
	{
		Apart = 4.6f,
		Rest = 1.2f,
		Longest = 1.9f,
		Bold = 0.4f,
		Enter = Dig,
		Aside = 0f,
		Hop = "Evade Ball",
		Vault = "Evade Ball"
	};

	protected override void Awake()
	{
		base.Awake();
		Reach("Reach Front", new Vector2(2.2f, -0.4f), new Vector2(4.4f, 4.6f));
		Reach("Reach Up", new Vector2(0f, 2.2f), new Vector2(4.6f, 4.2f));
		Reach("Reach Rise", new Vector2(0f, 0.9f), new Vector2(4.6f, 6.8f));
		Reach("Reach Down", new Vector2(0f, -1.8f), new Vector2(3.6f, 3.6f));
		Reach("Reach Round", new Vector2(0f, -0.6f), new Vector2(7.4f, 4.4f));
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
			result = "Antic#2";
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
			else if (s.dashing || s.backDashing || (Sprinting && s.onGround))
			{
				result = "Evade Ball";
			}
			else if (hers.Contains("Bind") || hers.Contains("Needolin"))
			{
				result = "Dolphin Antic#4";
			}
			else if (hers.Contains("Taunt") || hers.Contains("Challenge"))
			{
				result = "Roar";
			}
			else if (s.wallSliding)
			{
				result = "Erupt Down#3";
			}
			else if (s.onGround)
			{
				if (hers.StartsWith("HardLand"))
				{
					result = "Roll End";
				}
				else if (Mathf.Abs(speed.x) > 1f)
				{
					result = "Stride";
				}
				else
				{
					result = (hers.StartsWith("Land") ? "Antic R" : "Idle");
				}
			}
			else
			{
				result = ((speed.y > 1.5f) ? "Roll#1" : "Erupt Down#1");
			}
		}
		return result;
	}

	protected override void Cry()
	{
		Sound("Stun Set");
	}

	internal override bool Instead(HeroSounds what)
	{
		switch (what)
		{
		case HeroSounds.BACKDASH:
		case HeroSounds.DASH:
			return Sound("Evade Start");
		case HeroSounds.SOFT_LANDING:
			return Sound("Erupt Land");
		default:
			return false;
		}
	}

	internal override void Dashed()
	{
		Petals("Dolphin Chunks", 0.08f);
	}

	internal override void Healing(bool done)
	{
		if (done)
		{
			Petals("Slam Chunks", 0.05f);
			Shake("SmallShake");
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
				Do(Pogo("RJ Launch", "Evade Ball", (Clip: "Roll", From: 2, To: 5), (Clip: "Roll End", From: 0, To: 2), (Clip: "Evade Ball", From: 0, To: 2)));
				return;
			}
			break;
		}
		if (Charging)
		{
			Sound("RJ Launch");
			Petals("Slam Chunks", 0.05f);
			Do(Charge("Reach Round", 1f, (Clip: "Evade", From: 1, To: 1), (Clip: "Evade Ball", From: 0, To: 2), (Clip: "Roll End", From: 0, To: 2), 30f, 0.24f));
		}
		else if (!S.onGround)
		{
			Do(Swat((Aloft() == 0) ? 3 : 0, 0.7f));
		}
		else
		{
			int num = Next();
			Do(Swat(num, (num == 2) ? 1.1f : 0.7f));
		}
	}

	private IEnumerator Swat(int n, float power)
	{
		switch (n)
		{
		case 0:
		{
			Sound("Throw 1");
			yield return Play("Throw Antic 3", 0.03f, 4, 4);
			HeroHit.Several of2 = new HeroHit.Several();
			string[] array = new string[2] { "Throw Swipe", "Reach Front" };
			foreach (string path in array)
			{
				HeroHit heroHit3 = Swing(path, power);
				if ((object)heroHit3 != null)
				{
					heroHit3.Of = of2;
				}
			}
			yield return Play("Throw 1", 0.12f);
			Rest("Throw Swipe");
			Rest("Reach Front");
			yield return Play("Throw 2", 0.06f, 0, 0);
			break;
		}
		case 1:
			Sound("Throw 1");
			Swing("Reach Front", power);
			yield return Play("Throw 2", 0.12f, 1, 2);
			Rest("Reach Front");
			yield return Play("Throw Antic 1", 0.07f, 1, 1);
			break;
		case 2:
		{
			Sound("Dolph Antic");
			yield return Play("Dive Attack", 0.06f, 2, 3);
			if (S.onGround)
			{
				Speed(Way * 10, Body.linearVelocity.y);
			}
			Sound("RJ Bounce");
			Show("Slam Effect");
			Petals("Slam Chunks", 0.05f);
			Shake("SmallShake");
			HeroHit.Several of = new HeroHit.Several();
			HeroHit heroHit = Swing("Reach Round", power);
			if ((object)heroHit != null)
			{
				heroHit.Of = of;
			}
			HeroHit heroHit2 = Swing("Reach Front", power);
			if ((object)heroHit2 != null)
			{
				heroHit2.Of = of;
			}
			yield return Play("Dive In 1", 0.14f, 3, 3);
			Rest("Reach Round");
			Rest("Reach Front");
			yield return Play("Roll End", 0.17f, 1, 3);
			break;
		}
		default:
			Sound("Throw 1");
			Swing("Reach Front", power);
			yield return Play("Roll", 0.12f, 1, 2);
			Rest("Reach Front");
			yield return Play("Roll", 0.07f, 0, 0);
			break;
		}
	}

	private IEnumerator Up()
	{
		Sound("Throw 1");
		Swing("Reach Up", 0.8f, 90f);
		yield return Play("Erupt Up", 0.13f);
		Rest("Reach Up");
		yield return Play("Roar", 0.07f, 0, 0);
	}

	protected override void Skills()
	{
		Pick((Cost: 1, Move: Pitch), (Cost: 4, Move: S.onGround ? new Func<IEnumerator>(Dolphins) : new Func<IEnumerator>(Cannonball)), (Cost: 6, Move: Burrow), (Cost: 4, Move: S.onGround ? new Func<IEnumerator>(Pillars) : new Func<IEnumerator>(Dig)));
	}

	protected override Func<IEnumerator>? Heavy(int way)
	{
		return Bounces;
	}

	private void Ball(Vector2 from, Vector2 speed, float power, float size = 0.85f, float pull = 26f, HeroHit.Several? of = null, int bounces = 1, bool small = false)
	{
		string what = (small ? "Small Ball" : "Ball");
		Transform transform = Part(what);
		if ((object)transform == null)
		{
			return;
		}
		Shot shot = Shot.Throw(transform.gameObject, from, speed, Vector2.down * pull, 1.7f, this, power, Blow, "Ball Idle");
		shot.transform.localScale *= size;
		shot.Break = "Ball Burst";
		shot.Stops = true;
		shot.Bounces = bounces;
		shot.Spring = 17f;
		shot.Girth = 0.8f * size;
		shot.Spin = speed.x * -16f;
		if (of != null)
		{
			HeroHit component = shot.GetComponent<HeroHit>();
			if ((object)component != null)
			{
				component.Of = of;
			}
		}
		ParticleSystem[] componentsInChildren = shot.GetComponentsInChildren<ParticleSystem>();
		foreach (ParticleSystem particleSystem in componentsInChildren)
		{
			if (particleSystem.name != "Break Chunks")
			{
				particleSystem.Play();
			}
		}
		shot.Bounced = () =>
		{
			if ((bool)this)
			{
				Sound(what + ":Bounce");
			}
		};
		shot.Ends = (Vector2 at) =>
		{
			if ((bool)this)
			{
				Sound(what + ":Break");
				Place(what + "/Break Chunks", at, 1.2f);
			}
		};
	}

	private IEnumerator Toss(float angle, int balls, float power, float size)
	{
		Sound("Throw 1");
		Swing("Throw Swipe", 0.3f);
		Vector2 vector = (Vector2)Me.position + new Vector2((float)Way * 1.4f, 0.3f);
		GameObject gameObject = Foe(22f);
		Vector2 vector2 = (((object)gameObject != null && (Shell.Heart(gameObject).x - vector.x) * (float)Way > 0f) ? Shell.Heart(gameObject) : (vector + new Vector2(Way * 8, -1f)));
		for (int i = 0; i < balls; i++)
		{
			if (i == 0)
			{
				Ball(vector, Towards(angle - 4f) * 34f, power, size, 22f);
				continue;
			}
			float num = 0.5f + 0.14f * (float)i;
			Ball(vector, new Vector2((vector2.x - vector.x) / num + (float)(Way * 2 * (i - 1)), (vector2.y - vector.y) / num + 30f * num), power, size, 60f, null, 2);
		}
		yield return Play("Throw 1", 0.09f);
		Rest("Throw Swipe");
		yield return Play("Throw 2", 0.12f);
	}

	private IEnumerator Pitch()
	{
		float since = Time.time;
		bool air = !S.onGround;
		Hold(air);
		if (!air)
		{
			Sound("Throw Antic 1");
			Petals("Build Chunks", 0.12f);
		}
		yield return Play("Throw Antic 2", 0.12f, 1, 4);
		float angle = Slant(24f, -40f, air ? 65 : 5, (air && !Alone && Shell.Keys.Down.IsPressed) ? 45 : (-3));
		yield return Play("Throw Antic 3", 0.12f, 1, 4);
		IEnumerator s = Toss(angle, 2, 0.55f, 0.85f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		s = Longer(since);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		if (Held && Pay(1))
		{
			Sound("Throw Antic 1");
			Petals("Build Chunks", 0.2f);
			yield return Play("Throw Antic 2", 0.14f, 2, 5);
			yield return Play("Throw Antic 3", 0.1f, 2, 4);
			Shake("SmallShake");
			s = Toss(angle, 3, 0.42f, 1.05f);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
		}
	}

	private IEnumerator Bounces()
	{
		bool air = !S.onGround;
		Hold();
		Meet(Foe(16f));
		if (!air)
		{
			Sound("RJ Set");
			yield return Play("Antic", 0.1f);
		}
		Sound("RJ Launch");
		yield return Play("Roll", 0.09f, 1, 4);
		IEnumerator s = Rolling(Way * 15, air ? 6 : 24, 5, 0);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
	}

	private IEnumerator Rolling(float along, float up, int bounces, int met)
	{
		Look.Play("Evade Ball");
		Look.ClipFps = 24f;
		bool struck = false;
		float again = 0f;
		int side = ((!(along < 0f)) ? 1 : (-1));
		if (met == 0)
		{
			Arm();
		}
		else
		{
			again = 0.2f;
		}
		for (float t = 0f; t < 3.6f; t += Time.fixedDeltaTime)
		{
			if (bounces <= 0)
			{
				break;
			}
			Keep();
			bool flag = !Alone && Shell.Keys.Jump.IsPressed;
			float num;
			if (!Alone)
			{
				num = (Shell.Keys.Left.IsPressed ? (-1) : (Shell.Keys.Right.IsPressed ? 1 : 0));
			}
			else
			{
				GameObject gameObject = Foe(18f);
				num = (((object)gameObject != null) ? Mathf.Sign(Shell.Heart(gameObject).x - Me.position.x) : ((float)side));
			}
			float num2 = num;
			if (struck)
			{
				struck = false;
				again = t + 0.22f;
				Slip();
				Rest("Reach Round");
				Sound("RJ Bounce");
				Dust();
				Shake("SmallShake");
				up = 21f;
				GameObject gameObject2 = Foe(8f);
				float num3 = (((object)gameObject2 != null) ? Mathf.Sign(Me.position.x - Shell.Heart(gameObject2).x) : ((float)(-side)));
				along = num3 * 9f;
			}
			else if (again > 0f && t >= again)
			{
				again = 0f;
				Arm();
			}
			if (t > 0.1f && up < 0f && S.onGround)
			{
				int num4 = bounces - 1;
				bounces = num4;
				if (num4 <= 0)
				{
					break;
				}
				up = (flag ? 34 : 25);
				Sound("RJ Bounce");
				Dust();
				Shake("AverageShake");
				if (again <= 0f)
				{
					Arm();
				}
			}
			if (num2 != 0f && (again <= 0f || t > again - 0.1f))
			{
				along = Mathf.MoveTowards(along, num2 * 18f, 85f * Time.fixedDeltaTime);
			}
			if (along != 0f)
			{
				side = ((!(along < 0f)) ? 1 : (-1));
			}
			Face(side);
			if ((bool)Physics2D.Raycast(Me.position, new Vector2(side, 0f), 1.5f, 256))
			{
				along = 0f - along;
				Sound("RJ Wall");
				Shake("SmallShake");
			}
			if (up > 0f && (bool)Physics2D.Raycast(Me.position, Vector2.up, 1.5f, 256))
			{
				up = 0f;
			}
			if (!Alone && t > 0.25f && (Shell.Keys.Attack.IsPressed || Shell.Keys.Dash.IsPressed))
			{
				break;
			}
			Speed(along, up);
			up -= 100f * Time.fixedDeltaTime;
			yield return new WaitForFixedUpdate();
		}
		Rest("Reach Round");
		Hold(!S.onGround);
		Speed(Way * 4, 0f);
		Hold();
		Sound("RJ Unroll");
		if (S.onGround)
		{
			Dust();
		}
		yield return Play("Roll End", 0.2f);
		void Arm()
		{
			HeroHit heroHit = Swing("Reach Round", (met < 3) ? 0.68f : 0.25f);
			if ((object)heroHit != null)
			{
				heroHit.OnHit = (GameObject _) =>
				{
					if (!struck)
					{
						struck = true;
						met++;
						Thump(met <= 3);
					}
				};
			}
		}
		void Dust()
		{
			Show("Slam Effect");
			Petals("Slam Chunks", 0.04f);
		}
	}

	private IEnumerator Dolphins()
	{
		Hold();
		Meet(Foe(18f));
		Sound("Dolph Antic");
		yield return Play("Dolphin Antic", 0.16f, 2, 6);
		Guard(on: true);
		Petals("Dolphin Chunks", 1f);
		for (int i = 0; i < 3; i++)
		{
			GameObject gameObject = Foe(18f);
			if ((object)gameObject != null)
			{
				Meet(gameObject);
				if (i > 0 && Mathf.Abs(Shell.Heart(gameObject).x - Me.position.x) < 1f)
				{
					Face(-Way);
				}
			}
			Sound("Dive In 2");
			Place("Splash Out", Feet, 0.5f);
			Shake("SmallShake");
			Play("Dolphin Dive", 0.34f);
			GameObject gameObject2 = Foe(18f);
			float on = (((object)gameObject2 != null) ? Mathf.Clamp((Mathf.Abs(Shell.Heart(gameObject2).x - Me.position.x) + 2.5f) / 0.34f, 15f, 34f) : 26f);
			float t = 0f;
			for (float whole = Lasts; t < whole; t += Time.fixedDeltaTime)
			{
				if (t < whole * 0.25f && t + Time.fixedDeltaTime >= whole * 0.25f)
				{
					Swing("Reach Round", 0.7f);
				}
				Keep();
				Speed((float)Way * on * 0.34f / whole, (!S.onGround) ? (-20) : 0);
				yield return new WaitForFixedUpdate();
			}
			Rest("Reach Round");
		}
		Speed(0f, 0f);
		Guard(on: false);
		Sound("Erupt Land");
		yield return Play("Antic R", 0.18f);
	}

	private IEnumerator Cannonball()
	{
		Hold(floating: true);
		Meet(Foe(16f));
		Sound("RJ Launch");
		yield return Play("Evade", 0.12f);
		Guard(on: true);
		Look.Play("Evade Ball");
		Look.ClipFps = 26f;
		bool met = false;
		HeroHit heroHit = Swing("Reach Round", 1.5f);
		if ((object)heroHit != null)
		{
			heroHit.OnHit = (GameObject _) =>
			{
				met = true;
				Thump(hard: true);
			};
		}
		Vector2 way = Towards(Slant(16f, -35f, 60f, 20f));
		for (float t = 0f; t < 0.42f; t += Time.fixedDeltaTime)
		{
			if (met)
			{
				break;
			}
			if (t > 0.05f && S.onGround)
			{
				break;
			}
			Keep();
			Body.linearVelocity = way * 42f;
			yield return new WaitForFixedUpdate();
		}
		Guard(on: false);
		Rest("Reach Round");
		Sound("RJ Bounce");
		Show("Slam Effect");
		Petals("Slam Chunks", 0.05f);
		Shake("AverageShake");
		IEnumerator s = Rolling(met ? (-Way * 9) : (Way * 14), 21f, 3, met ? 1 : 0);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
	}

	private IEnumerator Burrow()
	{
		_ = (Vector2)Me.position;
		if (!S.onGround)
		{
			Hold(floating: true);
			Take("Dive Attack#4");
			Guard(on: true);
			for (float t = 0f; t < 0.6f; t += Time.fixedDeltaTime)
			{
				if (S.onGround)
				{
					break;
				}
				Keep();
				Speed(0f, -56f);
				yield return new WaitForFixedUpdate();
			}
		}
		Hold();
		Sound("Dive In 1");
		yield return Play("Dive In 1", 0.17f);
		Guard(on: true);
		Sound("Dive In 2");
		Shake("AverageShake");
		Petals("Slam Chunks", 0.08f);
		yield return Play("Dive In 2", 0.08f);
		Hide(on: true);
		Vector2 from = Feet;
		GameObject heap = Place("Burrow Effect", from + Vector2.up * Deep, 2f, "Burrow Effect");
		float x = from.x;
		for (float t = 0f; t < 0.42f; t += Time.fixedDeltaTime)
		{
			Keep();
			Speed(0f, 0f);
			GameObject gameObject = Foe(26f);
			float num = (((object)gameObject != null) ? Shell.Heart(gameObject).x : (from.x + (float)(Way * 6)));
			x = Mathf.MoveTowards(x, num, 42f * Time.fixedDeltaTime);
			if ((bool)heap)
			{
				heap.transform.position = new Vector3(x, from.y + Deep, heap.transform.position.z);
			}
			yield return new WaitForFixedUpdate();
		}
		if ((bool)heap)
		{
			UnityEngine.Object.Destroy(heap);
		}
		Vector2 vector = Shell.Ground(from + Vector2.up, x);
		Leap(vector + Vector2.up * (Height + 0.05f));
		GameObject gameObject2 = Foe(20f);
		if ((object)gameObject2 != null)
		{
			Meet(gameObject2);
		}
		Hide(on: false);
		Sound("Erupt Out");
		Shake("EnemyKillShake");
		Place("Splash Out", vector, 0.6f);
		Petals("Erupt Chunks", 0.08f);
		Take("Erupt Up");
		Swing("Reach Rise", 1.9f, 90f);
		HeroHit.Several of = new HeroHit.Several
		{
			Most = 3
		};
		for (int i = 0; i < 4; i++)
		{
			Ball(vector + Vector2.up * 1.6f, new Vector2(((i % 2 == 0) ? 1 : (-1)) * (6 + 6 * (i / 2)), 30 - 2 * (i / 2)), 0.35f, 0.95f, 66f, of, 1, small: true);
		}
		float top = Shell.Air(Me.position, (Vector2)Me.position + Vector2.up * 5.4f).y;
		for (float t = 0f; t < 0.22f; t += Time.fixedDeltaTime)
		{
			if (!(Me.position.y < top))
			{
				break;
			}
			Keep();
			Speed(0f, 34f - t * 60f);
			yield return new WaitForFixedUpdate();
		}
		Rest("Reach Rise");
		Guard(on: false);
		Speed(0f, 4f);
		Hold();
		yield return Play("Erupt Down", 0.18f);
	}

	private void Pillar(Vector2 floor, float after, float size, float power, HeroHit.Several of)
	{
		Shell.Later(after, () =>
		{
			GameObject go;
			if ((bool)this)
			{
				Transform transform = Part("Pillar");
				if ((object)transform != null)
				{
					float num = Mathf.Abs(transform.lossyScale.y) * size;
					go = Place("Pillar", floor + Vector2.up * 4.8f * num, 0.75f, "Dung Pillar Up", size);
					Sound("Dive In 2");
					Shake("SmallShake");
					for (int i = 0; i < 2; i++)
					{
						Blast(floor + Vector2.up * (1.8f + 3.6f * (float)i) * num, 1.9f * num, power, of, 0.16f);
					}
					Turn(0.1f, "Dung Pillar Idle");
					Turn(0.42f, "Dung Pillar Break");
					Shell.Later(0.55f, () =>
					{
						if ((bool)go)
						{
							MeshRenderer component = go.GetComponent<MeshRenderer>();
							if ((object)component != null && (bool)component)
							{
								component.enabled = false;
							}
						}
					});
				}
			}
			void Turn(float when, string clip)
			{
				Shell.Later(when, () =>
				{
					if ((bool)go)
					{
						tk2dSpriteAnimator component = go.GetComponent<tk2dSpriteAnimator>();
						if ((object)component != null && (bool)component)
						{
							component.Play(clip);
						}
					}
				});
			}
		});
	}

	private IEnumerator Pillars()
	{
		Hold();
		Sound("Rage Roar");
		yield return Play("Roar", 0.17f, 0, 2);
		Speed(0f, 15f);
		yield return Play("Erupt Up", 0.16f);
		Speed(0f, -40f);
		for (float t = 0f; t < 0.3f; t += Time.fixedDeltaTime)
		{
			if (S.onGround)
			{
				break;
			}
			yield return new WaitForFixedUpdate();
		}
		Speed(0f, 0f);
		Sound("Erupt Land");
		Show("Slam Effect");
		Petals("Slam Chunks", 0.08f);
		Shake("BigShake");
		Vector2 feet = Feet;
		Blast(feet + Vector2.up, 2.4f, 0.6f);
		HeroHit.Several of = new HeroHit.Several
		{
			Most = 2
		};
		for (int i = -1; i < 2; i += 2)
		{
			for (int j = 0; j < 3; j++)
			{
				Vector2? vector = Shell.Floor(feet, feet.x + (float)i * (2.4f + 2.6f * (float)j));
				if (vector.HasValue)
				{
					Vector2 valueOrDefault = vector.GetValueOrDefault();
					Pillar(valueOrDefault, 0.07f * (float)j, 0.95f - 0.12f * (float)j, 0.8f, of);
				}
			}
		}
		yield return Play("Roll End", 0.34f);
	}

	private IEnumerator Dig()
	{
		Hold(floating: true);
		Sound("Dolph Antic");
		Speed(0f, 8f);
		yield return Play("Dive Attack", 0.12f, 1, 3);
		IEnumerator s = Fall("Reach Down", "Dive Attack#4", 90f, 58f, 0.5f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		if (!S.onGround)
		{
			yield return Play("Erupt Down", 0.08f, 0, 1);
			yield break;
		}
		Guard(on: true);
		Sound("Dive In 2");
		Shake("AverageShake");
		Vector2 at = Feet;
		Place("Splash Out", at, 0.6f);
		Petals("Slam Chunks", 0.08f);
		yield return Play("Dive In 2", 0.09f);
		Blast(at + Vector2.up * 0.8f, 3.1f, 0.55f);
		HeroHit.Several of = new HeroHit.Several
		{
			Most = 2
		};
		for (int i = -1; i < 2; i += 2)
		{
			for (int j = 0; j < 4; j++)
			{
				Vector2? vector = Shell.Floor(at, at.x + (float)i * (2.4f + 2.6f * (float)j));
				if (vector.HasValue)
				{
					Vector2 valueOrDefault = vector.GetValueOrDefault();
					Pillar(valueOrDefault, 0.07f * (float)j, 1.05f - 0.1f * (float)j, 0.62f, of);
				}
			}
		}
		yield return Play("Dolphin Antic", 0.16f, 4, 5);
		Guard(on: false);
		yield return Play("Antic R", 0.12f);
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
			return Burrow();
		}
		if (num < 4f)
		{
			if (turn % 2 != 0)
			{
				return All();
			}
			return Pillars();
		}
		if (turn % 4 != 0)
		{
			if (turn % 3 != 0)
			{
				return Pitch();
			}
			return Bounces();
		}
		return Dolphins();
	}

	private IEnumerator All()
	{
		Speed(0f, 0f);
		for (int i = 0; i < 3; i++)
		{
			IEnumerator s = Swat(i, (i == 2) ? 1.1f : 0.7f);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
		}
	}
}
