using System;
using System.Collections;
using GlobalEnums;
using UnityEngine;

namespace CrossBosses;

internal class Phantom : Shell
{
	private Pin? pin;

	private AudioSource? steps;

	private GameObject? up;

	private GameObject? down;

	private int turn;

	internal override float DashTime => 0.19f;

	internal override bool Binds => true;

	protected override Manner Ways => new Manner
	{
		Apart = 4.6f,
		Rest = 1.2f,
		Longest = 1.8f,
		Bold = 0.45f,
		Enter = Plunge,
		Aside = 1.6f
	};

	protected override void Awake()
	{
		base.Awake();
		steps = Part("Run Loop")?.GetComponent<AudioSource>();
		up = Reach("Reach Up", new Vector2(0f, 1.9f), new Vector2(1.7f, 3.4f));
		down = Reach("Reach Down", new Vector2(0f, -1.5f), new Vector2(1.9f, 2.9f));
		Transform transform = Part("Dash Effect");
		if ((object)transform != null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(transform.gameObject, base.transform);
			gameObject.name = "Down Effect";
			gameObject.SetActive(value: false);
			gameObject.transform.localPosition = new Vector3(0f, 0.9f, 0f);
			gameObject.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
			gameObject.transform.localScale = new Vector3(-0.5f, 0.5f, 1f);
		}
	}

	protected override string Pose(string hers, HeroControllerStates s, Vector2 speed)
	{
		string text;
		if (s.dead || Defeat.Now)
		{
			text = (Defeat.Down ? "Stun Land" : "Stun Air");
		}
		else
		{
			string text2;
			if (hers == "Roar Lock")
			{
				text2 = "Rage Roar";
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
				else if (s.dashing && speed.y < -10f)
				{
					text2 = "Dragoon Dive#1";
				}
				else if (!s.dashing && !s.backDashing)
				{
					if (hers.Contains("Bind"))
					{
						text2 = "Dragoon Antic";
					}
					else if (hers.Contains("Needolin"))
					{
						text2 = "Organ Playing";
					}
					else if (hers.Contains("Taunt") || hers.Contains("Challenge"))
					{
						text2 = "Rage Roar";
					}
					else if (s.wallSliding)
					{
						text2 = "Air Throw Pull";
					}
					else if (s.onGround)
					{
						if (hers.StartsWith("HardLand"))
						{
							text2 = "Dragoon Land";
						}
						else if (Mathf.Abs(speed.x) > 1f)
						{
							text2 = "Run";
						}
						else
						{
							text2 = (hers.StartsWith("Land") ? "Land" : "Idle");
						}
					}
					else
					{
						text2 = ((speed.y > 1.5f) ? "Jump" : "Jump Fall");
					}
				}
				else
				{
					text2 = (s.onGround ? "Throw Dash" : "Air Throw Dash");
				}
			}
			text = text2;
		}
		string text3 = text;
		if ((bool)steps)
		{
			if (text3 == "Run" && !steps.isPlaying)
			{
				steps.Play();
			}
			else if (text3 != "Run" && steps.isPlaying)
			{
				steps.Stop();
			}
		}
		return text3;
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
			return steps;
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
		Show("Dash Effect");
	}

	internal override void Healing(bool done)
	{
		if (done)
		{
			Sound("Phase In");
			return;
		}
		Voice("Dragoon Antic", always: true);
		Sound("Dragoon Antic");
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
				Busy(0.16f, 0.3f);
				Do(Down());
				return;
			}
			break;
		}
		if (Charging)
		{
			Sound("Stab 3");
			Sound("Swipe Thru");
			Voice("Stab 3");
			Show("Dash Effect");
			Do(Charge("Hit ParryStab", 1f, (Clip: "", From: 0, To: 0), (Clip: "Final Parry Dash", From: 0, To: 3), (Clip: "Parry StabMiss", From: 0, To: 2), 30f));
		}
		else if (!S.onGround)
		{
			Do(High(Aloft()));
		}
		else
		{
			Do(Stab(Next()));
		}
	}

	private IEnumerator High(int n)
	{
		string part = ((n == 0) ? "Catch Hit Stab" : "Hit Stab 2");
		Sound((n == 0) ? "Catch Stab 2" : "Stab 3");
		Voice("Stab 3");
		Swing(part, 0.7f);
		if (n == 0)
		{
			yield return Play("Catch Stab", 0.11f, 2, 3);
		}
		else
		{
			yield return Play("Stab 3", 0.11f);
		}
		Rest(part);
		yield return Play("A Throw Grab", 0.07f);
	}

	private IEnumerator Stab(int number, float power = 0f)
	{
		switch (number)
		{
		case 0:
			Sound("Stab 1");
			Voice("Stab Antic");
			yield return Play("Stab Antic", 0.03f, 5);
			Swing("Hit Stab 1", (power > 0f) ? power : 0.7f);
			yield return Play("Stab 1", 0.1f);
			Rest("Hit Stab 1");
			yield return Play("Stab 2", (power > 0f) ? 0.04f : 0.09f);
			break;
		case 1:
			Sound("Stab 3");
			Voice("Stab 3");
			Swing("Hit Stab 2", (power > 0f) ? power : 0.7f);
			yield return Play("Stab 3", 0.1f);
			Rest("Hit Stab 2");
			yield return Play("Stab Recover", (power > 0f) ? 0.04f : 0.1f, 0, 1);
			break;
		default:
			Sound("Catch Stab 1");
			yield return Play("Catch Stab", 0.045f, 0, 1);
			Sound("Catch Stab 2");
			Voice("Stab Antic", always: true);
			Swing("Catch Hit Stab", (power > 0f) ? power : 1.1f);
			yield return Play("Catch Stab", 0.1f, 2, 3);
			Rest("Catch Hit Stab");
			yield return Play("Catch Stab", 0.15f, 4, 4);
			break;
		}
	}

	private IEnumerator Stabs()
	{
		Stand(!S.onGround);
		GameObject foe = Foe(12f);
		Meet(foe);
		Voice("Stab Antic", always: true);
		Sound("Stab Antic");
		yield return Play("Stab Antic", 0.08f, 3, 5);
		Sound("G Dash");
		Show("Dash Effect");
		Stand(floating: true);
		Guard(on: true);
		Look.Play("Throw Dash");
		for (float t = 0f; t < 0.14f; t += Time.fixedDeltaTime)
		{
			if ((bool)foe)
			{
				Cling(foe, 1.6f, 56f, !S.onGround);
			}
			else
			{
				Keep();
				Speed(Way * 50, 0f);
			}
			yield return new WaitForFixedUpdate();
		}
		Guard(on: false);
		for (int i = 0; i < 4; i++)
		{
			Stand(!S.onGround);
			Meet(foe);
			Speed((float)Way * (foe ? Mathf.Clamp(((Shell.Heart(foe).x - Me.position.x) * (float)Way - Shell.Girth(foe) - 1.7f) / 0.12f, 0f, 15f) : 15f), 0f);
			IEnumerator s = Stab((i == 3) ? 2 : (i % 2), (i == 3) ? 0.8f : 0.4f);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
		}
	}

	private IEnumerator Up()
	{
		Sound("Stab 1");
		Swing("Reach Up", 0.8f, 90f);
		yield return Play("Dragoon Up", 0.13f);
		up.SetActive(value: false);
		yield return Play("Jump", 0.09f, 6);
	}

	private IEnumerator Down()
	{
		Shell.Hero.CancelHeroJump();
		Sound("Stab 3");
		Show("Down Effect", 1f);
		bool bounced = false;
		HeroHit heroHit = Swing("Reach Down", 0.8f, 270f);
		if ((object)heroHit != null)
		{
			heroHit.OnHit = (GameObject _) =>
			{
				Spring();
			};
			heroHit.OnPlate = Spring;
		}
		Still("Dragoon Dive", 1);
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
		down.SetActive(value: false);
		Rest("Down Effect");
		Busy(0f, bounced ? 0.06f : 0.1f);
		if (bounced)
		{
			yield return Play("Air Throw Antic", 0.2f, 0, 3);
		}
		else if (S.onGround)
		{
			Sound("Land");
			yield return Play("Dragoon Land", (Mathf.Abs(Body.linearVelocity.x) > 1f) ? 0.06f : 0.15f, 3, 5);
		}
		else
		{
			yield return Play("Jump Fall", 0.12f, 2, 3);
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
		Pick((Cost: 1, Move: () => Throw(!S.onGround, () => Held)), (Cost: 4, Move: S.onGround ? new Func<IEnumerator>(Parry) : new Func<IEnumerator>(Phase)), (Cost: 6, Move: Fog), (Cost: 4, Move: S.onGround ? new Func<IEnumerator>(Dive) : new Func<IEnumerator>(Plunge)));
	}

	protected override Func<IEnumerator>? Heavy(int way)
	{
		return Stabs;
	}

	private void Stand(bool floating)
	{
		Hold(floating);
		if ((bool)steps)
		{
			steps.Stop();
		}
	}

	protected override IEnumerator? Help(Vector2 to, bool ground, GameObject foe)
	{
		float num = Mathf.Abs(to.x);
		if (!ground)
		{
			if (num < 13f)
			{
				float y = to.y;
				if (y < 1f && y > -7f)
				{
					return Throw(air: true, () => true);
				}
			}
			return null;
		}
		if (num > 16f)
		{
			return null;
		}
		turn++;
		if (num < 4.2f && Mathf.Abs(to.y) < 3f && turn % 2 == 0)
		{
			return All();
		}
		switch (turn % 3)
		{
		case 0:
			if (Mathf.Abs(to.y) < 1.8f)
			{
				return Throw(air: false, () => true);
			}
			break;
		case 1:
			return Fog();
		}
		return Dive();
	}

	private IEnumerator All()
	{
		Speed(0f, 0f);
		for (int i = 0; i < 3; i++)
		{
			IEnumerator s = Stab(i);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
		}
	}

	private IEnumerator Throw(bool air, Func<bool> held)
	{
		float pressed = Time.time;
		float angle = (air ? Aim() : 0f);
		Stand(air);
		Voice(air ? "A Throw Antic" : "G Throw Antic");
		yield return Play(air ? "Air Throw Antic" : "Throw Antic", 0.07f, 4);
		Sound(air ? "A Throw" : "G Throw");
		pin = Pin.Launch(Part("Pin Projectile").gameObject, transform.position, Right, angle, this, Blow);
		Look.Play(air ? "Air Throw" : "Throw");
		float t = 0f;
		while ((bool)pin && !pin.Stuck && t < 0.6f)
		{
			yield return null;
			t += Time.deltaTime;
		}
		if ((bool)pin)
		{
			Sound(air ? "A Thunk" : "G Thunk");
		}
		yield return new WaitForSeconds(0.03f);
		while (held() && Time.time - pressed < 0.24f)
		{
			yield return null;
		}
		if (!pin || !held())
		{
			if ((bool)pin)
			{
				UnityEngine.Object.Destroy(pin.gameObject);
			}
			yield return Play(air ? "Air Throw Pull" : "Throw Pull", 0.09f);
			yield break;
		}
		bool foe = pin.InFoe;
		Guard(on: true);
		Sound(air ? "A Dash" : "G Dash");
		Show("Dash Effect");
		string hit = (air ? "Hit ADash" : "Hit GDash");
		Swing(hit, 0.4f);
		Look.Play(air ? "Air Throw Dash" : "Throw Dash");
		Vector2 middle = transform.position - Me.position;
		Vector2 start = Body.position;
		Vector2 last = start;
		int still = 0;
		float time = 0f;
		string end = "at the pin";
		while ((bool)pin)
		{
			Keep();
			Vector2 vector = (Vector2)pin.transform.position - Body.position - middle;
			if (!air)
			{
				vector.y = 0f;
			}
			if (vector.magnitude < 1.6f)
			{
				break;
			}
			if (time > 0.5f)
			{
				end = "out of time";
				break;
			}
			if (still > 3)
			{
				end = "something in between";
				break;
			}
			Body.linearVelocity = vector.normalized * 50f;
			yield return new WaitForFixedUpdate();
			time += Time.fixedDeltaTime;
			still = ((Vector2.Distance(last, Body.position) < 0.1f) ? (still + 1) : 0);
			last = Body.position;
		}
		Game.Log.LogInfo(string.Format("dash after the pin: {0:F1} in {1:F2}s, {2}{3}{4}", Vector2.Distance(start, Body.position), time, end, pin ? "" : ", pin gone", foe ? ", in an opponent" : ""));
		Rest(hit);
		if ((bool)pin)
		{
			UnityEngine.Object.Destroy(pin.gameObject);
		}
		if (!foe)
		{
			Guard(on: false);
			yield return Play(air ? "Air Throw Pull" : "Throw Pull", 0.07f);
			yield break;
		}
		Speed(0f, 0f);
		Sound("Catch Stab 1");
		yield return Play("Catch Stab", 0.045f, 0, 1);
		Sound("Catch Stab 2");
		Swing("Catch Hit Stab", 0.8f);
		yield return Play("Catch Stab", 0.12f, 2, 3);
		Rest("Catch Hit Stab");
		Guard(on: false);
		yield return Play("Stab Recover", 0.07f, 0, 1);
	}

	private float Aim()
	{
		return Slant(22f, -35f, 50f, (!Alone && Shell.Keys.Down.IsPressed) ? 30 : 0);
	}

	private IEnumerator Fog()
	{
		bool air = !S.onGround;
		Stand(air);
		Vector2 from = Feet;
		float x = from.x + (float)(Way * 6);
		GameObject gameObject = Foe(17f);
		if ((object)gameObject != null)
		{
			x = gameObject.transform.position.x;
			Meet(gameObject);
		}
		Voice("Dragoon Antic", always: true);
		Sound("Dragoon Antic");
		if (air)
		{
			yield return Play("Air Throw Antic", 0.1f, 0, 3);
		}
		else
		{
			yield return Play("Dragoon Antic", 0.1f, 0, 3);
		}
		Sound("Stab 3");
		Shake("SmallShake");
		if (air)
		{
			Play("Air Throw", 0.3f);
		}
		else
		{
			Play("Dragoon Land", 0.5f, 1, 5);
		}
		Vector2 at = Shell.Ground(from + Vector2.up, x);
		Column(at, Alone ? 0.5f : 0.3f);
		yield return new WaitForSeconds(0.3f);
		if (air)
		{
			yield return Play("Air Throw Pull", 0.08f);
		}
		else
		{
			yield return Play("Dragoon Land", 0.1f, 6, 6);
		}
	}

	private void Column(Vector2 at, float warning)
	{
		Sound("FG Antic");
		Sound("BG Fog");
		Shell.Ebb(Place("Steam Antic", at, 2.5f), warning);
		Shell.Ebb(Place("Steam Back", at, 3.5f), warning + 0.5f);
		HeroHit.Several of = new HeroHit.Several
		{
			Most = 4
		};
		Shell.Later(warning, () =>
		{
			GameObject go;
			HeroHit h;
			if ((bool)this)
			{
				Shell.Ebb(Place("Steam", at, 3.5f), 0.75f);
				Sound("FG Column");
				Shake("AverageShake");
				go = new GameObject("Reach Steam")
				{
					layer = 17
				};
				go.SetActive(value: false);
				go.transform.position = at;
				go.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
				BoxCollider2D boxCollider2D = go.AddComponent<BoxCollider2D>();
				boxCollider2D.isTrigger = true;
				boxCollider2D.offset = new Vector2(0f, 8.35f);
				boxCollider2D.size = new Vector2(4.1f, 17.7f);
				h = go.AddComponent<HeroHit>();
			h.PvpOwner = PvpOwner;
			PvpSides.Claim(go, this);
				h.Fixed = Blow;
				go.SetActive(value: true);
				h.Power = 0.8f;
				h.Direction = 90f;
				h.Of = of;
				h.OnHit = (GameObject _) =>
				{
					if ((bool)this)
					{
						Thump(hard: false);
					}
				};
				UnityEngine.Object.Destroy(go, 0.85f);
				Game.Instance.StartCoroutine(Burn());
			}
			IEnumerator Burn()
			{
				while ((bool)go)
				{
					yield return new WaitForSeconds(0.16f);
					if ((bool)go)
					{
						h.Again();
					}
				}
			}
		});
	}

	private IEnumerator Phase()
	{
		Stand(floating: true);
		Voice("Phase Antic", always: true);
		Sound("Phase Antic");
		Puff("Pt Fog Out", Me.position);
		yield return Play("Tele Out", 0.14f, 1, 4);
		Guard(on: true);
		Hide(on: true);
		Vector2 vector = Me.position;
		GameObject foe = Foe(18f);
		Vector2 to = (foe ? (Shell.Heart(foe) + new Vector2((float)Way * (Shell.Girth(foe) + 2f), 0.5f)) : (vector + new Vector2(Way * 5, 0f)));
		to = Shell.Air(vector, to);
		Puff("Pt Fog In", to);
		for (float t = 0f; t < 0.16f; t += Time.deltaTime)
		{
			Speed(0f, 0f);
			yield return null;
		}
		Leap(to);
		Meet(foe);
		Hide(on: false);
		Sound("Phase In");
		yield return Play("Tele In", 0.11f);
		Guard(on: false);
		for (int i = 0; i < 3; i++)
		{
			Stand(floating: true);
			Meet(foe);
			Speed((float)Way * (foe ? Mathf.Clamp(((Shell.Heart(foe).x - Me.position.x) * (float)Way - Shell.Girth(foe) - 1.6f) / 0.12f, 0f, 15f) : 5f), foe ? Mathf.Clamp((Shell.Heart(foe).y - Me.position.y) * 6f, -12f, 12f) : 0f);
			IEnumerator s = Stab((i == 2) ? 2 : (1 - i), (i == 2) ? 1.15f : 0.55f);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
		}
	}

	private IEnumerator Parry()
	{
		Stand(!S.onGround);
		Meet(Foe(14f));
		Voice("Parry Antic");
		yield return Play("Parry Antic", 0.05f);
		Show("Counter Flash");
		Sound("Counter Stance");
		Look.Play("Parry Stance");
		IEnumerator s = Brace(0.2f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		GameObject foe = (Struck ? Attacker(16f) : Foe(12f));
		if ((bool)Struck)
		{
			Slow(0.25f, 0.45f);
			Sound("Parry Block");
			Voice("Parry Block", always: true);
			Show("Parry Clash Effect");
			yield return Play("Parry Hit", 0.2f);
		}
		Hold(floating: true);
		if (!foe)
		{
			Voice("Stab 3", always: true);
			yield return Play("Parry Hit", 0.05f, 3, 4);
			Guard(on: true);
			Sound("Swipe Thru");
			Sound("Catch Stab 2");
			Show("Parry SlashLine");
			Show("Dash Effect");
			GameObject met = null;
			HeroHit heroHit = Swing("Hit ParryStab", 1.3f * Answer);
			if ((object)heroHit != null)
			{
				heroHit.OnHit = (GameObject who) =>
				{
					met = who;
					Thump(hard: false);
				};
			}
			Look.Play("Parry Stab");
			float on = 66f;
			for (float t = 0f; t < 0.2f; t += Time.fixedDeltaTime)
			{
				if (t > 0.05f && Look.CurrentClip?.name == "Parry Stab")
				{
					Look.Play("Parry Stab FollowThru");
				}
				Keep();
				Speed((float)Way * on, 0f);
				on *= 0.95f;
				yield return new WaitForFixedUpdate();
			}
			Speed(Way * 5, 0f);
			Rest("Hit ParryStab");
			if ((bool)met)
			{
				Sound("Stab End");
				Show("Parry SlashLine");
				Hit(met, 0.85f * Answer);
				Thump(hard: true);
			}
			yield return Play("Parry StabMiss", 0.18f);
			Guard(on: false);
			yield break;
		}
		if (!Struck)
		{
			Guard(on: true);
			Sound("Phase Antic");
			yield return Play("Tele Out", 0.06f, 2, 4);
			Hide(on: true);
			Speed(0f, 0f);
			Leap(Beside(14f, 2.6f, behind: false, 0f, out GameObject foe2));
			Meet(foe);
			Sound("Parry Swipe");
			Show("Parry Swipe", 1.2f);
			for (int i = 0; i < 4; i++)
			{
				yield return new WaitForSeconds(0.07f);
				Cut(foe, 0.28f);
				if (i % 2 == 0)
				{
					Thump(hard: false);
				}
			}
			Rest("Parry Swipe");
			Leap(Beside(14f, 2.4f, behind: true, 0f, out foe2));
			Face(foe ? (Me.position.x - foe.transform.position.x) : ((float)Way));
			Hide(on: false);
			Show("Parry SlashLine");
			Sound("Catch Stab 2");
			Play("Parry StabMiss", 0.28f);
			yield return new WaitForSeconds(0.13f);
			Sound("Stab End");
			Lighten(0.25f);
			if ((bool)foe)
			{
				Hit(foe, 1f);
				Thump(hard: true);
			}
			Guard(on: false);
			yield return new WaitForSeconds(0.15f);
			yield break;
		}
		Hide(on: true);
		Look.Play("Parry Absent");
		Vector2 vector = Me.position;
		Vector2 vector2 = foe.transform.position;
		if (Mathf.Abs(vector2.x - vector.x) > 9f || Mathf.Abs(vector2.y - vector.y) > 2.5f)
		{
			Leap(Shell.Air(vector, new Vector2(vector2.x - (float)Way * (Shell.Girth(foe) + 3f), Mathf.Max(vector2.y, vector.y))));
		}
		Sound("Parry Swipe");
		Show("Parry Swipe", 1.6f);
		yield return new WaitForSeconds(0.08f);
		Cut(foe, 0.25f);
		yield return new WaitForSeconds(0.15f);
		Cut(foe, 0.25f);
		yield return new WaitForSeconds(0.05f);
		Rest("Parry Swipe");
		Hide(on: false);
		Show("Parry SlashLine");
		Sound("Catch Stab 2");
		HeroHit heroHit2 = Swing("Hit ParryStab", 1f);
		if ((object)heroHit2 != null)
		{
			heroHit2.Except = foe;
			heroHit2.OnHit = null;
		}
		Look.Play("Parry Stab");
		float speed = 60f;
		float next = 0.05f;
		bool through = false;
		for (float on = 0f; on < 0.3f; on += Time.fixedDeltaTime)
		{
			if (on >= 0.05f)
			{
				if (!through)
				{
					through = true;
					Look.Play("Parry Stab FollowThru");
				}
				speed *= 0.88f;
			}
			if (on >= next)
			{
				next += 0.05f;
				Cut(foe, 0.16f);
			}
			Keep();
			Speed((float)Way * speed, 0f);
			yield return new WaitForFixedUpdate();
		}
		Speed(0f, 0f);
		Rest("Hit ParryStab");
		Lighten(0.33f);
		Sound("Stab End");
		Show("Parry SlashLine");
		if ((bool)foe)
		{
			Hit(foe, 1.1f);
			Thump(hard: true);
		}
		yield return Play("Parry StabMiss", 0.2f);
	}

	private void Cut(GameObject? foe, float power)
	{
		if ((bool)foe)
		{
			Hit(foe, power, 0.25f, full: false);
		}
	}

	private IEnumerator Plunge()
	{
		Stand(floating: true);
		Voice("Dragoon Down", always: true);
		Sound("Dragoon Antic");
		yield return Play("Air Throw Antic", 0.08f, 0, 3);
		Guard(on: true);
		Still("Dragoon Dive", 1);
		Show("Down Effect", 1f);
		Sound("Stab 3");
		Swing("Reach Down", 0.7f, 270f);
		for (float t = 0f; t < 0.7f; t += Time.fixedDeltaTime)
		{
			if (S.onGround)
			{
				break;
			}
			Keep();
			Speed(Way * 6, -60f);
			yield return new WaitForFixedUpdate();
		}
		Rest("Reach Down");
		Rest("Down Effect");
		Speed(0f, 0f);
		Guard(on: false);
		if (!S.onGround)
		{
			yield return Play("Jump Fall", 0.1f, 2, 3);
			yield break;
		}
		Sound("Dragoon Down");
		Show("Dragoon Blast");
		HeroHit heroHit = Swing("Dragoon Blast/hero damager", 1.5f, 90f);
		if ((object)heroHit != null)
		{
			heroHit.Once = true;
		}
		Shake("AverageShake");
		Play("Dragoon Land", 0.3f, 1, 5);
		yield return new WaitForSeconds(0.18f);
		Rest("Dragoon Blast/hero damager");
		yield return new WaitForSeconds(0.1f);
		yield return Play("Recover", 0.1f);
	}

	private IEnumerator Dive()
	{
		Stand(floating: true);
		Voice("Dragoon Antic", always: true);
		Sound("Dragoon Antic");
		Show("Dragoon Focus", 1.6f);
		yield return Play("Dragoon Antic", 0.18f);
		Guard(on: true);
		Sound("Dragoon Launch");
		Look.Play("Dragoon Up");
		Vector2 from = Me.position;
		Speed(0f, 32f);
		yield return new WaitForSeconds(0.07f);
		Speed(0f, 0f);
		Hide(on: true);
		Rest("Dragoon Focus");
		float x = from.x + (float)(Way * 6);
		for (float t = 0f; t < 0.24f; t += Time.deltaTime)
		{
			GameObject gameObject = Foe(40f);
			if ((object)gameObject != null && Mathf.Abs(gameObject.transform.position.x - from.x) < 16f)
			{
				x = gameObject.transform.position.x;
			}
			Speed(0f, 0f);
			yield return null;
		}
		Vector2 vector = Shell.Ground(from, x);
		Leap(new Vector2(vector.x, vector.y + Height + 0.05f));
		yield return new WaitForSeconds(0.04f);
		Voice("Dragoon Down", always: true);
		Sound("Dragoon Down");
		Show("Dragoon Down", 1.6f);
		yield return new WaitForSeconds(0.07f);
		Show("Dragoon Blast");
		HeroHit heroHit = Swing("Dragoon Blast/hero damager", 2.2f, 90f);
		if ((object)heroHit != null)
		{
			heroHit.Once = true;
		}
		Shake("AverageShake");
		Hide(on: false);
		Guard(on: false);
		Play("Dragoon Land", 0.3f);
		yield return new WaitForSeconds(0.08f);
		Rest("Dragoon Down");
		yield return new WaitForSeconds(0.1f);
		Rest("Dragoon Blast/hero damager");
		yield return new WaitForSeconds(0.12f);
		yield return Play("Recover", 0.08f);
	}

	protected override void End()
	{
		base.End();
		if ((bool)pin)
		{
			UnityEngine.Object.Destroy(pin.gameObject);
		}
		Rest("Dragoon Down");
		Rest("Dragoon Focus");
		Rest("Parry Swipe");
	}

	private void OnDisable()
	{
		if ((bool)steps)
		{
			steps.Stop();
		}
		if ((bool)pin)
		{
			UnityEngine.Object.Destroy(pin.gameObject);
		}
	}
}
