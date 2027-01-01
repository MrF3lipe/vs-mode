using System;
using System.Collections;
using System.Linq;
using GlobalEnums;
using UnityEngine;

namespace CrossBosses;

internal class Master : Shell
{
	private Action? let;

	private int turn;

	protected override float Heft => 1.1f;

	protected override string Running => "Drift";

	protected override float Runs => 9.2f;

	internal override string Glide => "Summon";

	internal override float DashTime => 0.2f;

	private Vector2 Above => (Vector2)Me.position + Vector2.up * 2.6f * From.Size;

	protected override float Near => 5f;

	protected override float Pace => 6.5f;

	protected override Manner Ways => new Manner
	{
		Apart = 6.6f,
		Rest = 1.3f,
		Longest = 2f,
		Bold = 0.2f,
		Enter = Quake,
		Aside = 0f,
		Hop = "",
		Out = "Tele Out Quick",
		In = "Tele In Quick",
		Gone = "Teleport",
		Came = "Teleport In"
	};

	protected override void Awake()
	{
		base.Awake();
		Reach("Reach Front", new Vector2(1.7f, -0.2f), new Vector2(4.8f, 5f));
		Reach("Reach Round", new Vector2(0f, 0f), new Vector2(6.8f, 5.8f));
		Reach("Reach Up", new Vector2(0f, 2.5f), new Vector2(5.4f, 4.4f));
		Reach("Reach Down", new Vector2(0f, -2.1f), new Vector2(3.6f, 3.6f));
		Reach("Reach Body", new Vector2(0.4f, -0.3f), new Vector2(4.6f, 4.2f));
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
			result = "Dash Antic#3";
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
				result = "Stun Start 2#1";
			}
			else if (s.dashing || s.backDashing || (Sprinting && s.onGround))
			{
				result = "Dash";
			}
			else if (hers.Contains("Bind") || hers.Contains("Needolin"))
			{
				result = "Quake Antic#3";
			}
			else if (hers.Contains("Taunt") || hers.Contains("Challenge"))
			{
				result = "Roar";
			}
			else if (s.wallSliding)
			{
				result = "Dash Antic#4";
			}
			else if (s.onGround)
			{
				result = ((Mathf.Abs(speed.x) > 1f) ? "Drift" : "Idle");
			}
			else
			{
				result = ((speed.y > 1.5f) ? "Dash Antic#4" : "Summon");
			}
		}
		return result;
	}

	protected override void Cry()
	{
		Sound("Stun Start 2");
	}

	internal override bool Instead(HeroSounds what)
	{
		if ((uint)(what - 6) <= 1u)
		{
			return Sound("Charge Dir");
		}
		return false;
	}

	internal override void Dashed()
	{
	}

	internal override void Healing(bool done)
	{
		if (done)
		{
			Petals("Arrive Particles", 0.08f);
		}
	}

	private Vector2 At(float angle, float far)
	{
		return (Vector2)Me.position + new Vector2((float)Way * Mathf.Cos(angle * (MathF.PI / 180f)), Mathf.Sin(angle * (MathF.PI / 180f))) * far * From.Size;
	}

	private void Orbit(float from, float to, float far, float seconds)
	{
		GameObject orb = Place("Orb", At(from, far), seconds + 0.07f, "Orb Idle", 1.35f);
		if ((object)orb != null)
		{
			Game.Instance.StartCoroutine(Go());
		}
		IEnumerator Go()
		{
			float t = 0f;
			while ((bool)orb && (bool)this)
			{
				Vector2 vector = At(Mathf.LerpUnclamped(from, to, t / seconds), far);
				orb.transform.position = new Vector3(vector.x, vector.y, orb.transform.position.z);
				yield return null;
				t += Time.deltaTime;
			}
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
				Do(Pogo("Charge Dir", "Quake", (Clip: "Quake Antic", From: 1, To: 4), (Clip: "Quake Antic", From: 0, To: 0), (Clip: "Quake Antic", From: 0, To: 0)));
				return;
			}
			break;
		}
		if (Charging)
		{
			Sound("Charge Dir");
			Do(Charge("Reach Body", 1f, (Clip: "Dash", From: 0, To: 0), (Clip: "Dash", From: 1, To: 3), (Clip: "Dash Antic", From: 3, To: 4), 32f));
		}
		else if (!S.onGround)
		{
			Do((Aloft() == 0) ? Ram() : Swings(0));
		}
		else
		{
			Do(Swings(Next()));
		}
	}

	private IEnumerator Swings(int n)
	{
		Sound("Shot");
		switch (n)
		{
		case 0:
			Swing("Reach Front", 0.7f);
			Orbit(110f, -35f, 2.9f, 0.13f * Calm);
			yield return Play("Cast", 0.13f, 2, 4);
			Rest("Reach Front");
			yield return Play("Cast", 0.05f, 5, 5);
			break;
		case 1:
			Swing("Reach Front", 0.7f);
			Orbit(-60f, 95f, 2.9f, 0.13f * Calm);
			yield return Play("Dash Antic", 0.13f, 2, 4);
			Rest("Reach Front");
			yield return Play("Dash Antic", 0.05f, 1, 1);
			break;
		default:
			yield return Play("Quake Antic", 0.05f, 0, 0);
			Swing("Reach Round", 1.1f);
			Shake("SmallShake");
			Orbit(30f, -330f, 3.1f, 0.2f * Calm);
			Orbit(210f, -150f, 3.1f, 0.2f * Calm);
			yield return Play("Quake Antic", 0.18f, 1, 4);
			Rest("Reach Round");
			yield return Play("Quake Antic", 0.1f, 0, 0);
			break;
		}
	}

	private IEnumerator Ram()
	{
		Sound("Charge Dir");
		Swing("Reach Body", 0.7f);
		Speed(Body.linearVelocity.x + (float)(Way * 5), Body.linearVelocity.y);
		yield return Play("Dash", 0.14f, 0, 3);
		Rest("Reach Body");
		yield return Play("Dash Antic", 0.05f, 4, 4);
	}

	private IEnumerator Up()
	{
		Sound("Shot");
		Swing("Reach Up", 0.8f, 90f);
		Orbit(-10f, 190f, 3.2f, 0.14f * Calm);
		yield return Play("Summon", 0.14f, 3, 5);
		Rest("Reach Up");
		yield return Play("Summon", 0.05f, 6, 6);
	}

	protected override void Skills()
	{
		Pick((Cost: 1, Move: Orbs), (Cost: 4, Move: S.onGround ? new Func<IEnumerator>(Pupils) : new Func<IEnumerator>(Circle)), (Cost: 6, Move: Gather), (Cost: 4, Move: Quake));
	}

	protected override Func<IEnumerator>? Heavy(int way)
	{
		return Flight;
	}

	private IEnumerator Flight()
	{
		Hold(floating: true);
		Meet(Foe(18f));
		Sound("Charge Antic");
		Speed(-Way * 5, S.onGround ? 3 : 0);
		yield return Play("Dash Antic", 0.1f, 2, 4);
		Sound("Charge Dir");
		Shake("AverageShake");
		float lean = (S.onGround ? 0f : Slant(18f, -40f, 55f, 0f));
		IEnumerator s = Rush("Reach Body", "Dash", 54f, 0.27f, 0.7f, 3, lean);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		Hold(!S.onGround);
		Speed(Way * 8, 0f);
		yield return Play("Dash Antic", 0.16f, 3, 4);
	}

	private void Orb(Vector2 at, Vector2 speed, float power, GameObject? foe, float turn, float seconds = 1.3f, HeroHit.Several? of = null)
	{
		Transform transform = Part("Orb");
		if ((object)transform == null)
		{
			return;
		}
		Shot shot = Shot.Throw(transform.gameObject, at, speed, Vector2.zero, seconds, this, power, Blow);
		shot.Stops = true;
		shot.Girth = 0.3f;
		if ((bool)foe)
		{
			shot.Turn = turn;
			shot.Goal = () => (!foe || !foe.activeInHierarchy) ? ((Vector2?)null) : new Vector2?(Shell.Heart(foe));
		}
		if (of != null)
		{
			HeroHit component = shot.GetComponent<HeroHit>();
			if ((object)component != null)
			{
				component.Of = of;
			}
		}
		tk2dSpriteAnimator component2 = shot.GetComponent<tk2dSpriteAnimator>();
		if ((object)component2 != null && (bool)component2)
		{
			component2.Play("Orb Idle");
		}
		ParticleSystem[] componentsInChildren = shot.GetComponentsInChildren<ParticleSystem>();
		foreach (ParticleSystem particleSystem in componentsInChildren)
		{
			if (particleSystem.name != "Impact Particles")
			{
				particleSystem.Play();
			}
		}
		shot.Ends = (Vector2 where) =>
		{
			if ((bool)this)
			{
				Sound("Orb:Impact");
				Place("Orb/Impact", where, 0.4f, "", 1f, 0f, play: false);
				Place("Orb/Impact Particles", where, 1f);
			}
		};
	}

	private IEnumerator Cast(float power)
	{
		bool air = !S.onGround;
		Sound("Shot Antic");
		if ((object)Part("Shot Charge") != null)
		{
			Petals("Shot Charge", 0.14f);
		}
		yield return Play("Summon", 0.17f, 0, 4);
		if (air)
		{
			Keep();
		}
		GameObject gameObject = Foe(26f);
		Vector2 vector = (gameObject ? (Shell.Heart(gameObject) - Above) : new Vector2(Way, 0f));
		if ((bool)gameObject && vector.x * (float)Way < 0f)
		{
			Meet(gameObject);
		}
		Sound("Shot");
		Show("Fire Effect");
		Shake("SmallShake");
		Orb(Above, vector.normalized * 23f, power, gameObject, 130f);
		yield return Play("Cast", 0.12f, 4, 6);
	}

	private IEnumerator Orbs()
	{
		float since = Time.time;
		bool air = !S.onGround;
		Hold(air);
		Meet(Foe(20f));
		IEnumerator s = Cast(0.95f);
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
			Sound("Teleport");
			yield return Play("Tele Out Quick", 0.08f, 0, 3);
			Hide(on: true);
			Guard(on: true);
			Vector2 from = Me.position;
			yield return new WaitForSeconds(0.06f);
			if (air)
			{
				GameObject gameObject = Foe(24f);
				float x = (((object)gameObject != null) ? (Shell.Heart(gameObject).x + (float)Way * (Shell.Girth(gameObject) + 5.5f)) : (from.x + (float)(Way * 8)));
				Leap(Shell.Air(from, new Vector2(x, from.y + 1f)));
			}
			else
			{
				Leap(Beside(24f, 5f, behind: true, 0f, out GameObject _));
			}
			Meet(Foe(24f));
			Hide(on: false);
			Guard(on: false);
			Hold(air);
			yield return Play("Tele In Quick", 0.08f);
			s = Cast(0.85f);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
		}
	}

	private IEnumerator Pupils()
	{
		Hold();
		Speed(0f, 0f);
		GameObject foe = Foe(26f);
		Meet(foe);
		Sound("HS Summon");
		yield return Play("Summon", 0.16f, 0, 4);
		Shake("SmallShake");
		Lighten(0.15f);
		int way = Way;
		Vector2 heart = (foe ? Shell.Heart(foe) : ((Vector2)Me.position + new Vector2(way * 7, 0f)));
		float apart = (foe ? Shell.Girth(foe) : 1f) + 5f;
		for (int i = -1; i < 2; i += 2)
		{
			int s = i;
			Shell.Later((i == way) ? 0f : 0.16f, () =>
			{
				if ((bool)this)
				{
					Game.Instance.StartCoroutine(Twister(Shell.Air(heart + Vector2.up, heart + new Vector2((float)s * apart, 2.2f)), -s, foe, heart));
				}
			});
		}
		Shell.Later(0.2f, () =>
		{
			if ((bool)this)
			{
				if ((bool)foe)
				{
					heart = Shell.Heart(foe);
				}
				Vector2 at = Shell.Air(heart, heart + Vector2.up * 5.6f);
				Heard("Folly", "Spawn");
				Place("Folly", at, 0.45f, "Spawn");
				Shell.Later(0.42f, () =>
				{
					Dive(at, foe);
				});
			}
		});
		yield return new WaitForSeconds(0.34f);
		yield return Play("SummonToIdle", 0.14f, 0, 2);
	}

	private IEnumerator Twister(Vector2 at, int way, GameObject? foe, Vector2 heart)
	{
		tk2dSpriteAnimator he = Enlist("Twister", at, way);
		if ((object)he == null)
		{
			yield break;
		}
		Heard("Twister", "Teleport");
		yield return Shell.Act(he, "Teleport In", 0.2f);
		if (!he)
		{
			yield break;
		}
		Heard("Twister", "Summon Start");
		yield return Shell.Act(he, "Fire Start", 0.28f);
		if (!he)
		{
			yield break;
		}
		if ((bool)this)
		{
			if ((bool)foe)
			{
				heart = Shell.Heart(foe);
			}
			Vector2 vector = at + new Vector2((float)way * 0.7f, 0.6f);
			Heard("Twister", "Fire");
			Orb(vector, (heart - vector).normalized * 23f, 0.5f, foe, 130f);
		}
		yield return Shell.Act(he, "Fire", 0.24f);
		if ((bool)he)
		{
			Heard("Twister", "Teleport");
			yield return Shell.Act(he, "Teleport Out", 0.22f);
			if ((bool)he)
			{
				UnityEngine.Object.Destroy(he.gameObject);
			}
		}
	}

	private void Dive(Vector2 at, GameObject? foe)
	{
		if (!this)
		{
			return;
		}
		Transform transform = Part("Folly");
		if ((object)transform != null)
		{
			Vector2 vector = (foe ? (Shell.Heart(foe) - at) : Vector2.down);
			Shot shot = Shot.Throw(transform.gameObject, at, vector.normalized * 21f, Vector2.zero, 1.6f, this, 0.85f, Blow, "Chase");
			shot.Stops = true;
			shot.Break = "Death";
			shot.Goal = () => (!foe || !foe.activeInHierarchy) ? ((Vector2?)null) : new Vector2?(Shell.Heart(foe));
			shot.Turn = 240f;
		}
	}

	protected override void End()
	{
		base.End();
		let?.Invoke();
		let = null;
	}

	private IEnumerator Circle()
	{
		bool onGround = S.onGround;
		Hold(floating: true);
		GameObject foe = Foe(18f);
		Meet(foe);
		float beside = (foe ? (Mathf.Sign(Me.position.x - Shell.Heart(foe).x) * (Shell.Girth(foe) + 2.7f)) : 0f);
		Sound("HS Summon");
		Speed(0f, (!onGround) ? 1 : 7);
		yield return Play("Summon", 0.18f, 0, 4);
		Sound("HS Ret Left");
		Shake("AverageShake");
		Around();
		int way = Way;
		_ = Time.time;
		Look.Play("Summon");
		float along = way * 6;
		for (float t = 0f; t < 0.85f * Calm; t += Time.fixedDeltaTime)
		{
			Keep();
			float num;
			if (Alone)
			{
				num = (foe ? Mathf.Clamp((Shell.Heart(foe).x + beside - Me.position.x) * 3f, -9f, 9f) : ((float)(way * 9)));
			}
			else if (Shell.Keys.Left.IsPressed)
			{
				num = -15f;
			}
			else if (Shell.Keys.Right.IsPressed)
			{
				num = 15f;
			}
			else
			{
				num = (foe ? Mathf.Clamp((Shell.Heart(foe).x + beside - Me.position.x) * 5f, -13f, 13f) : ((float)(way * 12)));
			}
			along = Mathf.MoveTowards(along, num, 90f * Time.fixedDeltaTime);
			float y;
			if (!Alone && Shell.Keys.Up.IsPressed)
			{
				y = 7f;
			}
			else if (!Alone && Shell.Keys.Down.IsPressed)
			{
				y = ((!S.onGround) ? (-9) : 0);
			}
			else
			{
				y = (foe ? Mathf.Clamp((Shell.Heart(foe).y - Me.position.y) * 2f, (!S.onGround) ? (-6) : 0, 6f) : 0f);
			}
			Speed(along, y);
			yield return new WaitForFixedUpdate();
		}
		let?.Invoke();
		let = null;
		Speed(0f, 0f);
		yield return Play("SummonToIdle", 0.12f, 0, 2);
	}

	private void Around()
	{
		Transform model = Part("Orb");
		if ((object)model == null)
		{
			return;
		}
		HeroHit.Several of = new HeroHit.Several
		{
			Most = 5
		};
		float size = Mathf.Abs(model.lossyScale.y);
		int blow = Blow;
		float side = Way;
		bool free = false;
		let = () =>
		{
			free = true;
			side = ((Mathf.Abs(Body.linearVelocity.x) > 1f) ? Mathf.Sign(Body.linearVelocity.x) : ((float)Way));
		};
		GameObject[] orbs = Enumerable.Range(0, 4).Select((int _) =>
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(model.gameObject, Me.position, Quaternion.identity);
			gameObject.transform.localScale = new Vector3(size, size, 1f) * 1.15f;
			Rigidbody2D component = gameObject.GetComponent<Rigidbody2D>();
			if ((object)component != null && (bool)component)
			{
				component.bodyType = RigidbodyType2D.Kinematic;
				component.linearVelocity = Vector2.zero;
			}
			HeroHit component2 = gameObject.GetComponent<HeroHit>();
			component2.Power = 0.43f;
			component2.Fixed = blow;
			gameObject.SetActive(value: true);
			component2.Of = of;
			component2.OnHit = (GameObject gameObject2) =>
			{
				if ((bool)this)
				{
					Thump(hard: false);
				}
			};
			tk2dSpriteAnimator component3 = gameObject.GetComponent<tk2dSpriteAnimator>();
			if ((object)component3 != null && (bool)component3)
			{
				component3.Play(component3.GetClipByName("Orb Appear"), 0.12f, 18f);
			}
			ParticleSystem[] componentsInChildren = gameObject.GetComponentsInChildren<ParticleSystem>();
			foreach (ParticleSystem particleSystem in componentsInChildren)
			{
				if (particleSystem.name != "Impact Particles")
				{
					particleSystem.Play();
				}
			}
			return gameObject;
		}).ToArray();
		Game.Instance.StartCoroutine(Go());
		IEnumerator Go()
		{
			Vector2 middle = Me.position;
			float along = 6f;
			float again = 0f;
			float alone = 0f;
			GameObject[] array;
			for (float t = 0f; t < 4f; t += Time.fixedDeltaTime)
			{
				if (!(alone < 0.55f))
				{
					break;
				}
				if (free || !this)
				{
					alone += Time.fixedDeltaTime;
					along += 70f * Time.fixedDeltaTime;
					middle += Vector2.right * side * along * Time.fixedDeltaTime;
				}
				else
				{
					middle = Me.position;
				}
				float num = 3.5f * Mathf.Clamp01(t / 0.18f);
				if (t >= again)
				{
					again += 0.2f;
					array = orbs;
					foreach (GameObject gameObject in array)
					{
						if ((bool)gameObject)
						{
							gameObject.GetComponent<HeroHit>().Again();
						}
					}
				}
				for (int j = 0; j < 4; j++)
				{
					if ((bool)orbs[j])
					{
						float f = ((float)(90 * j) - side * 420f * t) * (MathF.PI / 180f);
						orbs[j].transform.position = new Vector3(middle.x + Mathf.Cos(f) * num, middle.y + Mathf.Sin(f) * num, orbs[j].transform.position.z);
						orbs[j].GetComponent<HeroHit>().Direction = ((!(Mathf.Cos(f) > 0f)) ? 180 : 0);
					}
				}
				yield return new WaitForFixedUpdate();
			}
			array = orbs;
			foreach (GameObject gameObject2 in array)
			{
				if ((bool)gameObject2)
				{
					Vector2 at = gameObject2.transform.position;
					if ((bool)this)
					{
						Place("Orb/Impact Particles", at, 1f);
					}
					UnityEngine.Object.Destroy(gameObject2);
				}
			}
		}
	}

	private IEnumerator Gather()
	{
		bool air = !S.onGround;
		Hold(air);
		GameObject foe = Foe(26f);
		Meet(foe);
		Sound("HS Summon");
		yield return Play("Summon", 0.13f, 0, 2);
		Sound("Teleport In");
		Shake("BigShake");
		Lighten(0.2f);
		Look.Play("Roar");
		Petals("Arrive Particles", 0.15f);
		HeroHit.Several of = new HeroHit.Several
		{
			Most = 5
		};
		Vector2 last = (foe ? Shell.Heart(foe) : ((Vector2)Me.position + new Vector2(Way * 7, 0f)));
		for (int i = 0; i < 7; i++)
		{
			int n = i;
			Shell.Later((0.05f + 0.085f * (float)i) * Calm, () =>
			{
				if ((bool)this)
				{
					if ((bool)foe)
					{
						last = Shell.Heart(foe);
					}
					float f = (float)(90 + ((n % 2 == 0) ? 1 : (-1)) * (12 + 11 * n)) * (MathF.PI / 180f);
					Vector2 at = Shell.Air(last, last + new Vector2(Mathf.Cos(f) * 6.4f, Mathf.Sin(f) * 5.6f));
					tk2dSpriteAnimator tk2dSpriteAnimator2 = Place("Orb", at, 0.25f)?.GetComponent<tk2dSpriteAnimator>();
					if ((object)tk2dSpriteAnimator2 != null && (bool)tk2dSpriteAnimator2)
					{
						tk2dSpriteAnimator2.Play(tk2dSpriteAnimator2.GetClipByName("Orb Appear"), 0f, 27f);
					}
					if (n % 3 == 0)
					{
						Place("Shot Charge", at, 0.5f);
					}
					Shell.Later(0.24f, () =>
					{
						if ((bool)this)
						{
							Vector2 vector = (((bool)foe && foe.activeInHierarchy) ? Shell.Heart(foe) : last);
							Sound("Shot");
							Orb(at, (vector - at).normalized * 36f, 0.52f, foe, 90f, 0.6f, of);
						}
					});
				}
			});
		}
		for (float t = 0f; t < 0.62f * Calm; t += Time.fixedDeltaTime)
		{
			if (air)
			{
				Keep();
			}
			Speed(0f, air ? 0f : Body.linearVelocity.y);
			yield return new WaitForFixedUpdate();
		}
		yield return Play("SummonToIdle", 0.14f, 0, 2);
	}

	private IEnumerator Quake()
	{
		bool low = S.onGround;
		Hold(floating: true);
		if (low)
		{
			Sound("Teleport");
			yield return Play("Tele Out Quick", 0.08f, 0, 3);
			Hide(on: true);
			Guard(on: true);
			yield return new WaitForSeconds(0.06f);
			Leap(Beside(24f, 0f, behind: false, 6.5f, out GameObject foe));
			if ((bool)foe)
			{
				Leap(new Vector2(Shell.Heart(foe).x, Me.position.y));
			}
			Hide(on: false);
			Guard(on: false);
			Hold(floating: true);
			yield return Play("Tele In Quick", 0.07f);
		}
		else
		{
			Speed(0f, 7f);
		}
		Sound("Quake Antic");
		yield return Play("Quake Antic Quicker", 0.17f);
		IEnumerator s = Fall("Reach Down", "Quake", 90f, Alone ? 46 : 64, low ? 0.7f : 0.8f, 90f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		if (!S.onGround)
		{
			yield return Play("Quake Antic", 0.08f, 0, 0);
			yield break;
		}
		Hold();
		Sound("Quake Land");
		Shake("BigShake");
		Show("Quake Blast");
		Show("Quake Pillar");
		Petals("Quake Particles", 0.12f);
		Petals("Quake Rocks", 0.08f);
		Hide(on: true);
		Swing("Quake Hit", low ? 0.95f : 1.15f, 90f);
		HeroHit.Several of = new HeroHit.Several();
		for (int i = -1; i < 2; i += 2)
		{
			Transform transform = Part("Wave");
			if ((object)transform != null)
			{
				Shot shot = Shot.Throw(transform.gameObject, Feet + new Vector2((float)i * 1.5f, 0.1f), new Vector2(i * 25, 0f), Vector2.zero, 0.6f, this, low ? 0.45f : 0.55f, Blow);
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
				Game.Instance.StartCoroutine(Spikes(shot, i, Feet.y));
			}
		}
		yield return new WaitForSeconds(0.13f);
		Rest("Quake Hit");
		Hide(on: false);
		yield return Play("Tele In Quick", 0.12f);
	}

	private IEnumerator Spikes(Shot wave, int side, float floor)
	{
		float x = wave.transform.position.x;
		while ((bool)wave && (bool)this)
		{
			if ((wave.transform.position.x - x) * (float)side < 0f)
			{
				yield return null;
				continue;
			}
			GameObject gameObject = Place("Spurt", new Vector2(x, floor), 0.3f, "Shockwave Spurt", UnityEngine.Random.Range(1.05f, 1.35f));
			if ((object)gameObject == null)
			{
				break;
			}
			x += (float)side * 1.1f;
			Vector3 localScale = gameObject.transform.localScale;
			gameObject.transform.localScale = new Vector3((float)side * Mathf.Abs(localScale.x), localScale.y, 1f);
			tk2dBaseSprite component = gameObject.GetComponent<tk2dBaseSprite>();
			if ((object)component != null && (bool)component)
			{
				gameObject.transform.position = new Vector3(gameObject.transform.position.x, floor - component.GetBounds().min.y * localScale.y - 0.05f, gameObject.transform.position.z);
			}
		}
	}

	protected override IEnumerator? Help(Vector2 to, bool ground, GameObject foe)
	{
		float num = Mathf.Abs(to.x);
		if (!ground || num > 22f)
		{
			return null;
		}
		turn++;
		if (turn % 7 == 0)
		{
			return Gather();
		}
		if (to.y > 4f)
		{
			if (turn % 2 != 0)
			{
				return Orbs();
			}
			return Circle();
		}
		if (num < 4f)
		{
			if (turn % 2 != 0)
			{
				return Orbs();
			}
			return Quake();
		}
		return (turn % 4) switch
		{
			0 => Circle(), 
			1 => Orbs(), 
			2 => (num < 14f) ? Flight() : Orbs(), 
			_ => Quake(), 
		};
	}
}
