using System;
using System.Collections;
using GlobalEnums;
using UnityEngine;

namespace CrossBosses;

internal class Mato : Shell
{
	private int turn;

	protected override float Runs => 9f;

	protected override float Steps => 9.5f;

	protected override float Lift
	{
		get
		{
			if (!S.onGround || Moving || !(Look.CurrentClip?.name == "Run"))
			{
				return 0f;
			}
			if (Look.CurrentFrame != 1)
			{
				if (Look.CurrentFrame != 3)
				{
					return 0f;
				}
				return -0.28f;
			}
			return -0.14f;
		}
	}

	internal override float DashTime => 0.2f;

	protected override float Near => 3.8f;

	protected override Manner Ways => new Manner
	{
		Apart = 3.8f,
		Rest = 1.1f,
		Longest = 1.8f,
		Bold = 0.65f,
		Enter = Stomp,
		Aside = 0f
	};

	protected override void Awake()
	{
		base.Awake();
		Reach("Reach Up", new Vector2(-0.4f, 1.9f), new Vector2(7f, 5.6f));
		Reach("Reach Down", new Vector2(-0.6f, -2f), new Vector2(4.4f, 4.2f));
		Reach("Reach Round", new Vector2(0.3f, -0.8f), new Vector2(12.6f, 4.4f));
		Reach("Reach Low", new Vector2(-3.4f, -1f), new Vector2(7.2f, 4.4f));
		Reach("Reach Body", new Vector2(-0.5f, -0.6f), new Vector2(4.8f, 4.4f));
		Reach("Reach Wheel", new Vector2(0f, -0.4f), new Vector2(6.4f, 6.2f));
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
			result = "Block Stance#1";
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
					result = "Rest";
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
						result = (hers.StartsWith("Land") ? "Land" : "Idle");
					}
				}
				else
				{
					result = "Jump";
				}
			}
			else
			{
				result = (s.onGround ? "Dash" : "Evade");
			}
		}
		return result;
	}

	protected override void Cry()
	{
		Sound("Wake");
	}

	internal override bool Instead(HeroSounds what)
	{
		switch (what)
		{
		case HeroSounds.JUMP:
		case HeroSounds.WALLJUMP:
			return Sound("Jump To");
		case HeroSounds.BACKDASH:
		case HeroSounds.DASH:
			return Sound("Dash");
		case HeroSounds.SOFT_LANDING:
			return Sound("Dash End");
		default:
			return false;
		}
	}

	internal override void Dashed()
	{
		if (S.onGround)
		{
			Petals("Pt Dash", 0.1f);
		}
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
				Do(Pogo("Dstab", "JA Attack1", (Clip: "JA Antic", From: 0, To: 3), (Clip: "Land", From: 0, To: 2), (Clip: "Jump", From: 0, To: 1)));
				return;
			}
			break;
		}
		if (Charging)
		{
			Sound("Combo Slash3");
			Petals("Pt Dash", 0.1f);
			Do(Charge("Reach Low", 1f, (Clip: "Dash", From: 0, To: 1), (Clip: "JA Attack2", From: 0, To: 0), (Clip: "Combo Recover", From: 1, To: 2), 28f, 0.16f));
		}
		else if (!S.onGround)
		{
			Do((Aloft() == 0) ? First(0.7f) : Wheel(0.7f));
		}
		else if (Next(2) == 0)
		{
			Do(First(0.8f));
		}
		else
		{
			Do(Second(1.1f));
		}
	}

	private IEnumerator First(float power)
	{
		Sound("Combo Slash1");
		Step(0.7f, 0.08f);
		HeroHit.Several one = new HeroHit.Several();
		Swing("S1", power, one);
		yield return Play("Combo Slash1", 0.06f);
		Rest("S1");
		Swing("S2", power, one);
		yield return Play("Combo Slash2", 0.07f);
		Rest("S2");
		yield return Play("Combo Antic2", 0.09f, 0, 2);
	}

	private IEnumerator Second(float power)
	{
		yield return Play("Combo Antic3", 0.04f, 3, 4);
		Sound("Combo Slash3");
		Step(1f, 0.1f);
		HeroHit.Several one = new HeroHit.Several();
		Swing("S3", power, one);
		yield return Play("Combo Slash3", 0.05f);
		Rest("S3");
		Swing("S4", power, one);
		yield return Play("Combo Slash4", 0.08f);
		Rest("S4");
		yield return Play("Combo Recover", 0.14f, 0, 2);
	}

	private IEnumerator Wheel(float power)
	{
		Sound("Dstab Antic");
		Swing("Reach Wheel", power);
		Look.Play("Wheel");
		yield return new WaitForSeconds(0.17f * Calm);
		Rest("Reach Wheel");
		yield return Play("JA Antic", 0.09f, 3, 4);
	}

	private IEnumerator Up()
	{
		Sound("Combo Slash3");
		Swing("Reach Up", 0.8f, 90f);
		yield return Play("Combo Recover", 0.15f, 3, 5);
		Rest("Reach Up");
		yield return Play("Idle", 0.05f, 0, 0);
	}

	protected override void Skills()
	{
		Pick((Cost: 1, Move: Dash), (Cost: 4, Move: Pincer), (Cost: 6, Move: Cyclone), (Cost: 4, Move: S.onGround ? new Func<IEnumerator>(Stomps) : new Func<IEnumerator>(Stomp)));
	}

	protected override Func<IEnumerator>? Heavy(int way)
	{
		return Darting;
	}

	private IEnumerator Dash()
	{
		float since = Time.time;
		bool air = !S.onGround;
		Hold(air);
		float lean = (air ? Slant(14f, 0f, 50f, 0f) : 0f);
		Sound("Dash End");
		yield return Play("Dash Antic", 0.07f);
		Sound("Dash");
		Petals("Pt Dash", 0.16f);
		IEnumerator s = Rush("Reach Body", "Dash", 48f, 0.17f, 0.5f, 2, lean);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		yield return Play("Dash End", 0.1f, 0, 1);
		s = Longer(since);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		if (!Held || !Pay(1))
		{
			yield return Play("Dash End", 0.07f, 2, 2);
			yield break;
		}
		air = !S.onGround;
		Hold(air);
		GameObject gameObject = Foe(18f);
		if ((object)gameObject != null)
		{
			Meet(gameObject);
		}
		else
		{
			Face(-Way);
		}
		yield return Play("Dash Combo", 0.1f);
		Sound("Dash");
		Petals("Pt Dash", 0.16f);
		s = Rush("Reach Body", "Dash", 48f, 0.17f, 0.5f, 2, air ? Slant(14f, 0f, 50f, 0f) : 0f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		yield return Play("Dash End", 0.16f);
	}

	private IEnumerator Darting()
	{
		Hold(!S.onGround);
		Rest("NA Charged");
		Meet(Foe(6f));
		Show("Charge Effect", "Charge Effect End");
		Show("Sharp Flash");
		Sound("Dash Forward");
		Petals("Pt Dash", 0.2f);
		Take("D Slash");
		GameObject foe = Foe(18f);
		Guard(on: true);
		for (float t = 0f; t < 0.17f; t += Time.fixedDeltaTime)
		{
			if ((bool)foe && (Shell.Heart(foe).x - Me.position.x) * (float)Way < Shell.Girth(foe) + 3f)
			{
				break;
			}
			Speed(Way * 66, 0f);
			yield return new WaitForFixedUpdate();
		}
		Guard(on: false);
		Sound("D Slash");
		Shake("EnemyKillShake");
		Speed(Way * 20, 0f);
		HeroHit.Several one = new HeroHit.Several();
		Swing("S2", 2.1f, one);
		Swing("Dash Slash", 2.1f, one);
		yield return Play("D Slash Slash", 0.16f);
		Rest("Dash Slash");
		Rest("S2");
		Speed(Way * 5, 0f);
		yield return Play("D Slash Recover", 0.18f);
	}

	private IEnumerator Cyclone()
	{
		Hold(!S.onGround);
		Speed(0f, 0f);
		GameObject foe = Foe(10f);
		Meet(foe);
		Sound("NA Charge");
		Show("Charge Effect", 0.3f);
		Show("NA Charge", 0.3f);
		yield return Play("Charge", 0.3f, 1, 5);
		Rest("NA Charge");
		Sound("NA Charged");
		Show("NA Charged", 0.3f);
		Show("Charge Effect", "Charge Effect End");
		yield return Play("Cyclone Start", 0.1f);
		Hold(floating: true);
		Sound("Cyclone Start");
		Shake("AverageShake");
		Show("Sharp Flash");
		Show("Cyclone Slash", 0.72f);
		Petals("Pt Cyclone", 0.6f);
		Look.Play("Cyclone");
		Look.ClipFps = 26f;
		float since = Time.time;
		bool climbing = false;
		Slip();
		IEnumerator s = Many("Reach Round", 9, 0.31f, 0.078f, () =>
		{
			float num = Time.time - since;
			Keep();
			if (num < 0.2f * Calm)
			{
				if ((bool)foe)
				{
					Cling(foe, 0.8f, 20f, up: false);
				}
				else
				{
					Speed(Way * 14, 0f);
				}
			}
			else
			{
				if (!climbing)
				{
					climbing = true;
					Sound("Cyclone Up");
					Guard(on: true);
				}
				Speed(foe ? Mathf.Clamp((Shell.Heart(foe).x - Me.position.x) * 4f, -8f, 8f) : ((float)(Way * 5)), Mathf.Min(17f, (num / Calm - 0.2f) * 70f));
			}
		}, carries: true);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		Guard(on: false);
		Rest("Cyclone Slash");
		Show("Cyclone Break");
		Speed(0f, 6f);
		yield return Play("JA Antic", 0.1f, 4, 6);
	}

	private IEnumerator Stomp()
	{
		bool onGround = S.onGround;
		Hold(floating: true);
		Sound("Dstab Antic");
		Mato mato = this;
		float x;
		if (onGround)
		{
			GameObject gameObject = Foe(9f);
			if ((object)gameObject != null)
			{
				x = Mathf.Clamp((Shell.Heart(gameObject).x - Me.position.x) * 3f, -9f, 9f);
				goto IL_0093;
			}
		}
		x = 0f;
		goto IL_0093;
		IL_0093:
		mato.Speed(x, onGround ? 26 : 9);
		Petals("Pt Jump", 0.05f);
		yield return Play("JA Antic", 0.2f, 0, 5);
		IEnumerator s = Down(0.9f, 1.5f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
	}

	private IEnumerator Down(float power, float landing)
	{
		Guard(on: true);
		Sound("Dstab");
		Take("JA Attack1");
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
		Shake("AverageShake");
		Petals("Pt Land", 0.05f);
		HeroHit.Several several = new HeroHit.Several();
		Swing("S4", landing, several);
		Blast(Feet + Vector2.up * 0.7f, 2.6f, landing, several);
		yield return Play("Combo Slash4", 0.08f);
		Rest("S4");
		yield return Play("Combo Recover", 0.26f);
	}

	private IEnumerator Pincer()
	{
		bool air = !S.onGround;
		Hold(air);
		Speed(0f, 0f);
		GameObject foe = Foe(20f);
		Meet(foe);
		float x = (foe ? (Shell.Heart(foe).x + (float)Way * (Shell.Girth(foe) + 2.8f)) : (Me.position.x + (float)(Way * 9)));
		Vector2 floor = Shell.Ground(Me.position, x);
		if ((bool)foe && Shell.Heart(foe).y > floor.y + 4.5f)
		{
			floor = Shell.Air(Me.position, new Vector2(floor.x, Shell.Heart(foe).y - 1.5f));
		}
		tk2dSpriteAnimator tk2dSpriteAnimator2 = Come(floor, -Way);
		if ((object)tk2dSpriteAnimator2 != null)
		{
			Game.Instance.StartCoroutine(Cuts(tk2dSpriteAnimator2, -Way, Calm));
		}
		Sound("Combo Antic1");
		Play("Combo Antic1", 0.26f, 1, 5);
		for (float t = 0f; t < Lasts; t += Time.fixedDeltaTime)
		{
			if (air)
			{
				Keep();
				Speed(0f, foe ? Mathf.Clamp((Shell.Heart(foe).y + 0.4f - Me.position.y) * 9f, -34f, 20f) : 0f);
			}
			yield return new WaitForFixedUpdate();
		}
		Speed(0f, 0f);
		int way = Way;
		Sound("Combo Slash1");
		Shake("SmallShake");
		Near(0.12f * Calm);
		HeroHit.Several one = new HeroHit.Several();
		Swing("S1", 0.55f, one);
		yield return Play("Combo Slash1", 0.06f);
		Rest("S1");
		Swing("S2", 0.55f, one);
		yield return Play("Combo Slash2", 0.06f);
		Rest("S2");
		Speed(0f, 0f);
		yield return Play("Combo Antic3", 0.14f);
		Sound("Combo Slash3");
		Near(0.1f * Calm);
		HeroHit.Several two = new HeroHit.Several();
		Swing("S3", 0.6f, two);
		yield return Play("Combo Slash3", 0.05f);
		Rest("S3");
		Shake("AverageShake");
		Swing("S4", 0.6f, two);
		yield return Play("Combo Slash4", 0.08f);
		Rest("S4");
		Speed(0f, 0f);
		yield return Play("Combo Recover", 0.24f, 0, 5);
		void Near(float seconds)
		{
			float num = (foe ? ((Shell.Heart(foe).x - Me.position.x) * (float)way - Shell.Girth(foe) - 2.6f) : 2.5f);
			Speed((float)way * Mathf.Clamp(num / seconds, 0f, 60f), 0f);
		}
	}

	private IEnumerator Stomps()
	{
		GameObject foe = Foe(20f);
		Meet(foe);
		int way = Way;
		Hold();
		Sound("Jump Antic");
		Vector2 from = Me.position;
		Vector2 middle = (foe ? Shell.Heart(foe) : (from + new Vector2(way * 6, 0f)));
		float apart = (foe ? Shell.Girth(foe) : 1f) + 1.4f;
		float high = Mathf.Max(from.y + 6.5f, middle.y + 4f);
		Vector2 floor = Shell.Ground(from, middle.x + (float)way * apart);
		tk2dSpriteAnimator tk2dSpriteAnimator2 = Come(floor, -way);
		if ((object)tk2dSpriteAnimator2 != null)
		{
			Game.Instance.StartCoroutine(Chop(tk2dSpriteAnimator2, -way, high - from.y, Calm));
		}
		yield return Play("Jump Antic", 0.1f);
		Sound("Jump");
		Petals("Pt Jump", 0.08f);
		Take("Jump");
		Vector2 to = Shell.Air(from, new Vector2(middle.x - (float)way * apart, high));
		for (float t = 0f; t < 1f; t += Time.fixedDeltaTime / (0.24f * Calm))
		{
			Keep();
			Speed(0f, 0f);
			Me.position = Vector2.Lerp(from, to, 1f - (1f - t) * (1f - t));
			yield return new WaitForFixedUpdate();
		}
		Hold(floating: true);
		Meet(foe);
		Sound("Dstab Antic");
		yield return Play("JA Antic", 0.18f, 0, 5);
		IEnumerator s = Down(0.6f, 0.7f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
	}

	private tk2dSpriteAnimator? Come(Vector2 floor, int way)
	{
		Transform transform = Part("Oro");
		if ((object)transform == null)
		{
			return null;
		}
		Vector3 lossyScale = transform.lossyScale;
		GameObject gameObject = UnityEngine.Object.Instantiate(transform.gameObject, new Vector3(floor.x, floor.y - (Alone ? From.Whole : From.Feet) + 14f, transform.position.z + 0.003f), Quaternion.identity);
		gameObject.name = "Cross Bosses Oro";
		gameObject.transform.localScale = new Vector3((float)(-way) * Mathf.Abs(lossyScale.x), Mathf.Abs(lossyScale.y), 1f);
		HeroHit[] componentsInChildren = gameObject.GetComponentsInChildren<HeroHit>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].gameObject.SetActive(value: false);
		}
		MeshRenderer component = gameObject.GetComponent<MeshRenderer>();
		if ((object)component != null)
		{
			component.enabled = true;
		}
		gameObject.SetActive(value: true);
		UnityEngine.Object.Destroy(gameObject, 5f);
		tk2dSpriteAnimator component2 = gameObject.GetComponent<tk2dSpriteAnimator>();
		component2.Play("JA Attack1");
		return component2;
	}

	private void Shout(string step)
	{
		if ((bool)this)
		{
			Sound("Oro:" + step);
		}
	}

	private static IEnumerator Drop(tk2dSpriteAnimator look, float far, float seconds)
	{
		for (float t = 0f; t < seconds; t += Time.deltaTime)
		{
			if (!look)
			{
				break;
			}
			look.transform.position += Vector3.down * Mathf.Min(far, far * Time.deltaTime / seconds);
			yield return null;
		}
	}

	private static void Land(tk2dSpriteAnimator look, float height)
	{
		if ((bool)look)
		{
			Vector3 position = look.transform.position;
			look.transform.position = new Vector3(position.x, height, position.z);
			ParticleSystem particleSystem = look.transform.Find("Pt Land")?.GetComponent<ParticleSystem>();
			if ((object)particleSystem != null && (bool)particleSystem)
			{
				particleSystem.Play();
			}
		}
	}

	private static IEnumerator Go(tk2dSpriteAnimator look)
	{
		yield return Shell.Act(look, "Jump Antic", 0.1f);
		if (!look)
		{
			yield break;
		}
		look.Play("Jump");
		float up = 58f;
		for (float t = 0f; t < 0.4f; t += Time.deltaTime)
		{
			if (!look)
			{
				break;
			}
			look.transform.position += Vector3.up * up * Time.deltaTime;
			look.Sprite.color = new Color(1f, 1f, 1f, 1f - Mathf.Clamp01((t - 0.22f) / 0.16f));
			yield return null;
		}
		if ((bool)look)
		{
			UnityEngine.Object.Destroy(look.gameObject);
		}
	}

	private IEnumerator Cuts(tk2dSpriteAnimator he, int way, float calm)
	{
		float ground = he.transform.position.y - 14f;
		Shout("Entry Fall");
		IEnumerator s = Drop(he, 14f, 0.15f * calm);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		Land(he, ground);
		Shout("Land");
		yield return Shell.Act(he, "Combo Antic1", 0.11f * calm, 3, 5);
		if (!he)
		{
			yield break;
		}
		Shout("Combo Slash1");
		HeroHit.Several one = new HeroHit.Several();
		Cut(he, "S1", 0.5f, way, one, 0.06f);
		yield return Shell.Act(he, "Combo Slash1", 0.06f * calm);
		Cut(he, "S2", 0.5f, way, one, 0.06f);
		yield return Shell.Act(he, "Combo Slash2", 0.06f * calm);
		yield return Shell.Act(he, "Combo Antic3", 0.14f * calm);
		if ((bool)he)
		{
			Shout("Combo Slash3");
			HeroHit.Several two = new HeroHit.Several();
			Cut(he, "S3", 0.55f, way, two, 0.05f);
			yield return Shell.Act(he, "Combo Slash3", 0.05f * calm);
			Cut(he, "S4", 0.55f, way, two, 0.08f);
			yield return Shell.Act(he, "Combo Slash4", 0.08f * calm);
			yield return Shell.Act(he, "Combo Recover", 0.24f, 0, 3);
			s = Go(he);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
		}
	}

	private IEnumerator Chop(tk2dSpriteAnimator he, int way, float high, float calm)
	{
		float ground = he.transform.position.y - 14f;
		Vector3 p = he.transform.position;
		he.transform.position = new Vector3(p.x, ground + high + 8f, p.z);
		Shell.Act(he, "JA Antic", 0.36f * calm, 0, 2);
		IEnumerator s = Drop(he, 8f, 0.36f * calm);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		Shout("Dstab Antic");
		yield return Shell.Act(he, "JA Antic", 0.13f * calm, 3, 5);
		if (!he)
		{
			yield break;
		}
		Shout("Dstab");
		he.Play("JA Attack1");
		s = Drop(he, he.transform.position.y - ground, 0.13f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		Land(he, ground);
		if ((bool)he)
		{
			Shout("Dstab Land");
			he.transform.Find("Slam Effect")?.gameObject.SetActive(value: true);
			HeroHit.Several of = new HeroHit.Several();
			Cut(he, "S4", 0.95f, way, of, 0.08f);
			if ((bool)this)
			{
				Blast(new Vector2(p.x, ground - 1.4f), 2.6f, 0.95f, of);
			}
			yield return Shell.Act(he, "Combo Slash4", 0.08f * calm);
			yield return Shell.Act(he, "Combo Recover", 0.24f, 0, 3);
			s = Go(he);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
		}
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
			return Cyclone();
		}
		if (num < 5f)
		{
			if (turn % 2 != 0)
			{
				return Stomp();
			}
			return Combo();
		}
		if (turn % 3 != 0)
		{
			if (!(num < 11f))
			{
				return null;
			}
			return Dash();
		}
		return Darting();
	}

	private IEnumerator Combo()
	{
		Speed(0f, 0f);
		IEnumerator s = First(0.8f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		s = Second(1.1f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
	}
}
