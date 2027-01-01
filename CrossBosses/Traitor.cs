using System;
using System.Collections;
using GlobalEnums;
using UnityEngine;

namespace CrossBosses;

internal class Traitor : Shell
{
	private int turn;

	protected override float Heft => 1.1f;

	protected override string Running => "Walk";

	protected override float Runs => 9.6f;

	protected override float Steps => 9f;

	internal override float DashTime => 0.2f;

	protected override float Near => 3.6f;

	protected override Manner Ways => new Manner
	{
		Apart = 4.6f,
		Rest = 1f,
		Longest = 1.7f,
		Bold = 0.55f,
		Enter = Drop,
		Aside = 0f,
		Hop = ""
	};

	protected override void Awake()
	{
		base.Awake();
		Reach("Reach Front", new Vector2(1.6f, -1f), new Vector2(5.8f, 4.4f));
		Reach("Reach Slam", new Vector2(1.7f, -0.3f), new Vector2(5.4f, 5.6f));
		Reach("Reach Cut", new Vector2(0.8f, -0.2f), new Vector2(6f, 5f));
		Reach("Reach Up", new Vector2(0.1f, 2.3f), new Vector2(5.4f, 4.6f));
		Reach("Reach Down", new Vector2(0.8f, -2.5f), new Vector2(5.2f, 3.4f));
		Reach("Reach Round", new Vector2(0f, -0.2f), new Vector2(6f, 6.4f));
		Reach("Reach Body", new Vector2(0.7f, -0.6f), new Vector2(5.6f, 4.8f));
	}

	protected override string Pose(string hers, HeroControllerStates s, Vector2 speed)
	{
		if (s.dead || Defeat.Now)
		{
			return Defeat.Down ? "Death" : "Jump Antic#1";
		}
		string result;
		if (hers == "Roar Lock")
		{
			result = "Attack Antic#2";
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
				result = "Jump Antic#1";
			}
			else if (s.dashing || s.backDashing)
			{
				result = "Attack Antic#3";
			}
			else if (hers.Contains("Bind") || hers.Contains("Needolin"))
			{
				result = "Antic#2";
			}
			else if (hers.Contains("Taunt") || hers.Contains("Challenge"))
			{
				result = "Roar";
			}
			else if (s.wallSliding)
			{
				result = "Jump Antic#3";
			}
			else if (s.onGround)
			{
				if (hers.StartsWith("HardLand"))
				{
					result = "Land";
				}
				else if (Mathf.Abs(speed.x) > 1f)
				{
					result = "Walk";
				}
				else
				{
					result = (hers.StartsWith("Land") ? "Shockwave Recover" : "Idle");
				}
			}
			else
			{
				result = ((speed.y > 1.5f) ? "Jump Antic#2" : "Jump Antic#4");
			}
		}
		return result;
	}

	protected override void Cry()
	{
		Sound("Attack Antic");
	}

	internal override bool Instead(HeroSounds what)
	{
		switch (what)
		{
		case HeroSounds.BACKDASH:
		case HeroSounds.DASH:
			return Sound("Attack 1");
		case HeroSounds.HARD_LANDING:
			return Sound("Land");
		default:
			return false;
		}
	}

	internal override void Dashed()
	{
		if (S.onGround)
		{
			Petals("Dash Dust", 0.12f);
		}
	}

	internal override void Healing(bool done)
	{
		if (done)
		{
			Petals("Burst Dust", 0.05f);
		}
	}

	protected override void Attack(AttackDirection where)
	{
		switch (where)
		{
		case AttackDirection.upward:
			Busy(0.21f, 0.34f);
			Do(Up());
			return;
		case AttackDirection.downward:
			if (!S.onGround)
			{
				Busy(0.2f, 0.3f);
				Do(Pogo("Sickle Throw", "DSlash#1", (Clip: "Jump Antic", From: 1, To: 3), (Clip: "DSlash Land", From: 0, To: 2), (Clip: "Jump Antic", From: 4, To: 4)));
				return;
			}
			break;
		}
		if (Charging)
		{
			Sound("Sickle Throw");
			Petals("Dash Dust", 0.1f);
			Do(Charge("Reach Cut", 1f, (Clip: "Jump Antic", From: 4, To: 4), (Clip: "Jump", From: 0, To: 0), (Clip: "Attack Recover", From: 1, To: 3), 28f, 0.16f));
		}
		else if (!S.onGround)
		{
			Do(High(Aloft()));
		}
		else
		{
			Do(Swings(Next()));
		}
	}

	private IEnumerator Swings(int n)
	{
		switch (n)
		{
		case 0:
			yield return Play("Attack 1", 0.03f, 0, 0);
			Sound("Sickle Throw");
			Step(0.8f, 0.08f);
			Swing("Slash Forward", "Reach Front", 0.7f);
			yield return Play("Attack 1", 0.11f, 1, 1);
			Rest("Slash Forward");
			Rest("Reach Front");
			yield return Play("Attack Recover", 0.06f, 0, 0);
			break;
		case 1:
			Sound("Sickle Throw");
			Step(0.8f, 0.08f);
			Swing("Reach Front", 0.7f);
			yield return Play("Attack 2", 0.13f);
			Rest("Reach Front");
			yield return Play("Sickle Throw Antic", 0.06f, 2, 2);
			break;
		default:
			yield return Play("Sickle Throw Antic", 0.05f, 4, 5);
			Sound("Attack 1");
			Step(1f, 0.1f);
			Swing("Reach Slam", 1.1f);
			Shake("SmallShake");
			yield return Play("DSlash", 0.13f, 0, 0);
			Rest("Reach Slam");
			yield return Play("DSlash Land", 0.16f, 0, 2);
			break;
		}
	}

	private IEnumerator High(int n)
	{
		Sound("Sickle Throw");
		Swing((n == 0) ? "Reach Slam" : "Reach Front", 0.7f);
		yield return (n == 0) ? Play("Jump", 0.13f, 1, 2) : Play("DSlash", 0.13f, 2, 2);
		Rest("Reach Slam");
		Rest("Reach Front");
		yield return Play("Jump Antic", 0.06f, 4, 4);
	}

	private IEnumerator Up()
	{
		Sound("Sickle Throw");
		Swing("Reach Up", 0.8f, 90f);
		yield return Play("Shockwave Attack", 0.15f, 0, 1);
		Rest("Reach Up");
		yield return Play("Shockwave Recover", 0.06f, 1, 1);
	}

	protected override void Skills()
	{
		Pick((Cost: 1, Move: Sickles), (Cost: 4, Move: S.onGround ? new Func<IEnumerator>(Call) : new Func<IEnumerator>(Dive)), (Cost: 6, Move: Rise), (Cost: 4, Move: S.onGround ? new Func<IEnumerator>(Tear) : new Func<IEnumerator>(Drop)));
	}

	protected override Func<IEnumerator>? Heavy(int way)
	{
		return Lunge;
	}

	private IEnumerator Lunge()
	{
		Hold(!S.onGround);
		GameObject foe = Foe(18f);
		Meet(Foe(6f));
		Sound("Attack 1");
		Show("Dash Effect G", 0.3f);
		Petals("Dash Dust", 0.2f);
		Look.Play("Attack 1");
		Look.Stop();
		Look.SetFrame(0);
		Guard(on: true);
		for (float t = 0f; t < 0.16f; t += Time.fixedDeltaTime)
		{
			if ((bool)foe && (Shell.Heart(foe).x - Me.position.x) * (float)Way < Shell.Girth(foe) + 3f)
			{
				break;
			}
			Speed(Way * 62, 0f);
			yield return new WaitForFixedUpdate();
		}
		Sound("Sickle Throw");
		Speed(Way * 30, 0f);
		Swing("Slash Forward", "Reach Front", 1f);
		yield return Play("Attack 1", 0.09f, 1, 1);
		Rest("Slash Forward");
		Rest("Reach Front");
		Shake("EnemyKillShake");
		Speed(Way * 34, 0f);
		Swing("Reach Round", 1.15f);
		yield return Play("Attack 2", 0.13f);
		Rest("Reach Round");
		Guard(on: false);
		Speed(Way * 6, 0f);
		yield return Play("Attack Recover", 0.18f);
	}

	private IEnumerator Pair(float power)
	{
		Shake("SmallShake");
		Sound("Sickle Throw");
		Play("Sickle Throw Attack", 0.14f);
		Transform model = Part("Sickle");
		if ((object)model == null)
		{
			yield break;
		}
		GameObject foe = Foe(24f);
		Petals("Pt Throw", 0.1f);
		Vector2 low = (S.onGround ? Feet : ((Vector2)Me.position + Vector2.down * 1.4f)) + new Vector2((float)Way * 1.6f, 1.15f);
		for (int i = 0; i < 2; i++)
		{
			float num = ((i == 0) ? 30 : 17);
			float num2 = 5f;
			float beat = 0.34f;
			if ((bool)foe && (Shell.Heart(foe).x - low.x) * (float)Way > 0f)
			{
				float num3 = (Shell.Heart(foe).x - low.x) * (float)Way / num;
				float num4 = Shell.Heart(foe).y - low.y;
				float num5 = 99f;
				num2 = ((num4 < -1f) ? Mathf.Clamp(num4 - 0.6f, -10f, -2f) : Mathf.Clamp(num4 + 1.5f, 4f, 9f));
				for (float num6 = 0.24f; num6 < 0.5f; num6 += 0.02f)
				{
					float num7 = Mathf.Abs(num2 * (1f - Mathf.Cos(MathF.PI * num3 / num6)) / 2f - num4);
					if (num7 < num5)
					{
						num5 = num7;
						beat = num6;
					}
				}
			}
			Shot shot = Shot.Throw(model.gameObject, low, new Vector2((float)Way * num, 0f), Vector2.zero, 1.5f, this, power, Blow, "Shot");
			shot.Wave = num2;
			shot.Beat = beat;
			shot.Break = "Shot End";
			ParticleSystem[] componentsInChildren = shot.GetComponentsInChildren<ParticleSystem>();
			for (int j = 0; j < componentsInChildren.Length; j++)
			{
				componentsInChildren[j].Play();
			}
			if (i == 0)
			{
				yield return new WaitForSeconds(0.07f * Calm);
			}
		}
	}

	private IEnumerator Sickles()
	{
		float since = Time.time;
		bool floating = !S.onGround;
		Hold(floating);
		Meet(Foe(20f));
		Sound("Sickle Antic");
		yield return Play("Sickle Throw Antic", 0.2f, 1, 5);
		IEnumerator s = Pair(0.45f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		yield return new WaitForSeconds(0.07f);
		s = Longer(since);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		if (!Held || !Pay(1))
		{
			yield return Play("Attack Recover", 0.1f, 0, 1);
			yield break;
		}
		yield return Play("Sickle Throw Antic", 0.14f, 3, 5);
		s = Pair(0.4f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		yield return new WaitForSeconds(0.07f);
		yield return Play("Attack Recover", 0.14f, 0, 2);
	}

	private IEnumerator Dive()
	{
		Hold(floating: true);
		Meet(Foe(16f));
		Sound("Jump Antic");
		Speed(0f, 9f);
		yield return Play("DSlash Antic", 0.11f);
		float num = Slant(16f, 28f, 74f, 46f);
		Sound("DSlash");
		Show("Dash Effect A", 0.25f);
		IEnumerator s = Fall("Reach Body", "DSlash", num, Alone ? 40 : 60, 0.95f, num - 10f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		if (!S.onGround)
		{
			yield return Play("Jump Antic", 0.08f, 4, 4);
			yield break;
		}
		Hold();
		Sound("Land");
		Show("Slam Effect");
		Petals("Burst Dust", 0.05f);
		Shake("EnemyKillShake");
		Blast(Feet + Vector2.up * 0.9f, 3.1f, 1.25f);
		yield return Play("DSlash Land", 0.3f);
	}

	private IEnumerator Rise()
	{
		bool floating = !S.onGround;
		Hold(floating);
		GameObject foe = Foe(9f);
		Meet(foe);
		Sound("Jump Antic");
		yield return Play("Jump Antic", 0.12f, 3, 4);
		Hold(floating: true);
		Sound("Jump");
		Sound("Sickle Throw");
		Petals("Burst Dust", 0.05f);
		Shake("AverageShake");
		Guard(on: true);
		Play("Jump", 0.36f);
		float top = Shell.Air(Me.position, (Vector2)Me.position + Vector2.up * 6.5f).y;
		float up = 30f;
		IEnumerator s = Many("Reach Cut", 5, 0.3f, 0.068f, () =>
		{
			Keep();
			float num = (foe ? (Shell.Heart(foe).x - (float)Way * (Shell.Girth(foe) + 0.8f) - Me.position.x) : 0f);
			Speed(Mathf.Clamp(num * 10f, -16f, 16f), (Me.position.y < top) ? up : 0f);
			up *= 0.95f;
		}, carries: true);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		Guard(on: false);
		Meet(foe);
		Speed(0f, 3f);
		yield return Play("DSlash Antic", 0.09f);
		Sound("Attack 1");
		Shake("EnemyKillShake");
		Swing("Reach Slam", 1.15f, 270f);
		Play("DSlash", 0.16f, 0, 1);
		for (float t = 0f; t < 0.16f * Calm; t += Time.fixedDeltaTime)
		{
			if (S.onGround)
			{
				break;
			}
			Keep();
			Speed(Way * 6, -38f);
			yield return new WaitForFixedUpdate();
		}
		Speed(0f, -4f);
		Rest("Reach Slam");
		yield return Play("Jump Antic", 0.08f, 4, 4);
	}

	private void Pillars(float power)
	{
		Sound("Waves");
		Transform transform = Part("Wave");
		if ((object)transform == null)
		{
			return;
		}
		HeroHit.Several of = new HeroHit.Several();
		for (int i = -1; i < 2; i += 2)
		{
			Shot shot = Shot.Throw(transform.gameObject, Feet + new Vector2((float)i * 0.8f, -0.2f), new Vector2(i * 19, 0f), Vector2.zero, 0.75f, this, power, Blow);
			if (!Alone)
			{
				shot.transform.localScale *= 0.72f;
			}
			HeroHit component = shot.GetComponent<HeroHit>();
			if ((object)component != null)
			{
				component.Of = of;
			}
			ParticleSystem[] componentsInChildren = shot.GetComponentsInChildren<ParticleSystem>();
			for (int j = 0; j < componentsInChildren.Length; j++)
			{
				componentsInChildren[j].Play();
			}
		}
	}

	private IEnumerator Tear()
	{
		Hold();
		GameObject foe = Foe(12f);
		Meet(foe);
		Sound("Slam Antic");
		yield return Play("Shockwave Antic", 0.18f, 2, 5);
		Sound("Slamming");
		Shake("AverageShake");
		Petals("Burst Dust", 0.2f);
		Look.Play("Shockwave Attack");
		Look.ClipFps = 30f;
		IEnumerator s = Many("Reach Round", 3, 0.32f, 0.09f, () =>
		{
			Speed(((bool)foe && (Shell.Heart(foe).x - Me.position.x) * (float)Way > Shell.Girth(foe) + 1.8f) ? (Way * 15) : 0, Body.linearVelocity.y);
		});
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		Speed(0f, 0f);
		Shake("BigShake");
		Pillars(1.15f);
		yield return Play("Shockwave Recover", 0.24f);
	}

	private IEnumerator Drop()
	{
		Hold(floating: true);
		Sound("Jump Antic");
		Speed(0f, 8f);
		yield return Play("Jump Antic", 0.1f, 4, 4);
		Sound("Fall");
		IEnumerator s = Fall("Reach Down", "Enter", 90f, Alone ? 42 : 62, 0.6f, 90f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		if (!S.onGround)
		{
			yield return Play("Jump Antic", 0.08f, 4, 4);
			yield break;
		}
		Hold();
		Sound("Intro Land");
		Show("Slam Effect");
		Petals("Burst Dust", 0.1f);
		Shake("BigShake");
		Blast(Feet + Vector2.up, 3.2f, 0.85f);
		Pillars(0.8f);
		yield return Play("Attack Recover", 0.32f);
	}

	private IEnumerator Call()
	{
		Hold();
		GameObject gameObject = Foe(24f);
		Meet(gameObject);
		Vector2 vector = Me.position;
		float num = (gameObject ? Shell.Heart(gameObject).x : (vector.x + (float)(Way * 6)));
		bool flag = (bool)gameObject && Shell.Heart(gameObject).y - Feet.y > 5.5f;
		float num2;
		if (flag)
		{
			num2 = 3f;
		}
		else
		{
			num2 = (gameObject ? (Shell.Girth(gameObject) + 4.6f) : 4f);
		}
		float calm = Calm;
		for (int i = -1; i < 2; i += 2)
		{
			Game.Instance.StartCoroutine(Guards(Shell.Ground(vector, num + (float)i * num2), -i, gameObject, flag, calm, i > 0));
		}
		yield return Play("Antic", 0.08f, 1, 2);
		Sound("Roar");
		Shake("AverageShake");
		yield return Play("Roar", 0.3f, 0, 3);
		yield return Play("Antic", 0.08f, 0, 1);
	}

	private void Shout(string step)
	{
		if ((bool)this)
		{
			Sound("Guard:" + step);
		}
	}

	private IEnumerator Guards(Vector2 floor, int way, GameObject? foe, bool high, float calm, bool heard)
	{
		Transform transform = Part("Guard");
		if ((object)transform == null)
		{
			yield break;
		}
		Vector3 lossyScale = transform.lossyScale;
		float num = Mathf.Abs(lossyScale.y);
		GameObject gameObject = UnityEngine.Object.Instantiate(transform.gameObject, new Vector3(floor.x, floor.y + 2.44f * num, transform.position.z + 0.003f), Quaternion.identity);
		gameObject.name = "Cross Bosses Guard";
		gameObject.transform.localScale = new Vector3((float)way * Mathf.Abs(lossyScale.x), num, 1f);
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
		tk2dSpriteAnimator he = gameObject.GetComponent<tk2dSpriteAnimator>();
		if (heard)
		{
			Shout("Spawn Dust");
			Shout("Do Spawn");
		}
		Dust("Emerge Dust", 0.25f);
		yield return Shell.Act(he, "Spawn", 0.34f * calm);
		Dust("Burst Dust", 0.05f);
		if (!he)
		{
			yield break;
		}
		if (high)
		{
			yield return Shell.Act(he, "Up Attack Antic", 0.13f * calm, 3, 5);
			if (!he)
			{
				yield break;
			}
			Vector2 to = (foe ? Shell.Heart(foe) : ((Vector2)he.transform.position + Vector2.up * 6f));
			if (heard)
			{
				Shout("Up Slash");
			}
			Shell.Act(he, "Up Attack Slash", 0.12f * calm);
			HeroHit.Several of = new HeroHit.Several
			{
				Most = 2
			};
			Cut(he, "Slash Up", 0.5f, way, of, 0.1f);
			Cut(he, "Slash Forward", 0.5f, way, of, 0.2f);
			Vector2 at = he.transform.position;
			for (float t = 0f; t < 1f; t += Time.deltaTime / (0.2f * calm))
			{
				if (!he)
				{
					break;
				}
				Vector2 vector = Vector2.Lerp(at, to + Vector2.down * 1.2f, t);
				he.transform.position = new Vector3(vector.x, vector.y, he.transform.position.z);
				yield return null;
			}
		}
		else
		{
			yield return Shell.Act(he, "Attack Antic", 0.13f * calm, 2, 5);
			if (!he)
			{
				yield break;
			}
			if (heard)
			{
				Shout("Attack 1");
			}
			he.transform.Find("Dash Effect G")?.gameObject.SetActive(value: true);
			Dust("Dash Dust", 0.2f);
			Shell.Act(he, "Attack 1", 0.14f * calm);
			Cut(he, "Slash Forward", 0.5f, way, new HeroHit.Several(), 0.14f * calm);
			float t = 0f;
			for (float last = 0.24f * calm; t < last; t += Time.deltaTime)
			{
				if (!he)
				{
					break;
				}
				if (t < 0.14f * calm && t + Time.deltaTime >= 0.14f * calm)
				{
					Shell.Act(he, "Attack 2", 0.1f * calm);
					Cut(he, "Slash Forward", 0.55f, way, new HeroHit.Several(), 0.1f * calm);
				}
				float num2 = (float)(way * 42) / calm * Time.deltaTime * (1f - 0.4f * t / last);
				if (!Physics2D.Raycast(he.transform.position, new Vector2(way, 0f), 1.2f, 256))
				{
					he.transform.position += Vector3.right * num2;
				}
				yield return null;
			}
			yield return Shell.Act(he, "Attack Recover", 0.16f, 0, 3);
		}
		if (!he)
		{
			yield break;
		}
		yield return Shell.Act(he, high ? "Jump" : "Jump Antic", 0.1f, (!high) ? 1 : 0, (!high) ? 4 : 0);
		if (!he)
		{
			yield break;
		}
		he.Play("Jump");
		for (float last = 0f; last < 0.4f; last += Time.deltaTime)
		{
			if (!he)
			{
				break;
			}
			he.transform.position += Vector3.up * 58f * Time.deltaTime;
			he.Sprite.color = new Color(1f, 1f, 1f, 1f - Mathf.Clamp01((last - 0.22f) / 0.16f));
			yield return null;
		}
		if ((bool)he)
		{
			UnityEngine.Object.Destroy(he.gameObject);
		}
		void Dust(string part, float seconds)
		{
			if ((bool)he)
			{
				Transform transform2 = he.transform.Find(part);
				if ((object)transform2 != null)
				{
					Game.Instance.StartCoroutine(Shell.Scatter(transform2.GetComponentsInChildren<ParticleSystem>(includeInactive: true), seconds));
				}
			}
		}
	}

	protected override IEnumerator? Help(Vector2 to, bool ground, GameObject foe)
	{
		float num = Mathf.Abs(to.x);
		if (!ground || num > 20f)
		{
			return null;
		}
		turn++;
		if (to.y > 4f || turn % 6 == 0)
		{
			return Rise();
		}
		if (num < 5f)
		{
			if (turn % 3 != 0)
			{
				return All();
			}
			return Tear();
		}
		return (turn % 4) switch
		{
			0 => Leaps(), 
			1 => Sickles(), 
			2 => (num < 13f) ? Lunge() : Leaps(), 
			_ => (num < 9f) ? Tear() : Sickles(), 
		};
	}

	private IEnumerator All()
	{
		Speed(0f, 0f);
		for (int i = 0; i < 3; i++)
		{
			IEnumerator s = Swings(i);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
		}
	}

	private IEnumerator Leaps()
	{
		Hold(floating: true);
		Sound("Jump Antic");
		yield return Play("Jump Antic", 0.16f, 1, 4);
		Sound("Jump");
		Take("Jump");
		float up = 30f;
		for (float t = 0f; t < 0.28f; t += Time.fixedDeltaTime)
		{
			Keep();
			Speed(0f, up);
			up *= 0.94f;
			yield return new WaitForFixedUpdate();
		}
		IEnumerator s = Dive();
		while (s.MoveNext())
		{
			yield return s.Current;
		}
	}
}
