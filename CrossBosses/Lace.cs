using System;
using System.Collections;
using GlobalEnums;
using UnityEngine;

namespace CrossBosses;

internal class Lace : Shell
{
	private GameObject? cross;

	private int turn;

	protected override string Running => "Skip";

	protected override float Lift
	{
		get
		{
			if (!(Round >= 0f) || !S.onGround)
			{
				return 0f;
			}
			return 0.45f * Mathf.Sin(MathF.PI * Mathf.Clamp01((Round - 0.15f) / 0.75f));
		}
	}

	internal override float DashTime => 0.19f;

	internal override bool Binds => true;

	protected override Manner Ways => new Manner
	{
		Apart = 4f,
		Rest = 0.9f,
		Longest = 1.5f,
		Bold = 0.55f,
		Enter = Falling
	};

	protected override void Awake()
	{
		base.Awake();
		Reach("Reach Up", new Vector2(0f, 1.8f), new Vector2(3.4f, 3.2f));
		Reach("Reach Down", new Vector2(0.5f, -1.4f), new Vector2(2.4f, 2.8f));
	}

	protected override string Pose(string hers, HeroControllerStates s, Vector2 speed)
	{
		if (s.dead || Defeat.Now)
		{
			return Defeat.Down ? "Stun" : "Death Air";
		}
		string result;
		if (hers == "Roar Lock")
		{
			result = "Counter Stance";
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
				result = "Forward Hop#3";
			}
			else if (hers.Contains("Bind"))
			{
				result = "Conduct";
			}
			else if (hers.Contains("Needolin"))
			{
				result = "Sing";
			}
			else if (hers.Contains("Taunt") || hers.Contains("Challenge"))
			{
				result = "Engarde";
			}
			else if (s.wallSliding)
			{
				result = "Wall Bounce#0";
			}
			else if (s.onGround)
			{
				if (hers.StartsWith("HardLand"))
				{
					result = "Downstab End";
				}
				else if (Mathf.Abs(speed.x) > 1f)
				{
					result = "Skip*0.3";
				}
				else
				{
					result = (hers.StartsWith("Land") ? "Land" : "Idle");
				}
			}
			else
			{
				result = ((speed.y > 1.5f) ? "Evade#1" : "Fall");
			}
		}
		return result;
	}

	protected override void Again()
	{
		Sound("Hop");
	}

	protected override void Cry()
	{
		Voice("Stun Damage", always: true);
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
			return Sound("Evade");
		case HeroSounds.BACKDASH:
		case HeroSounds.DASH:
			return Sound("Hop");
		case HeroSounds.SOFT_LANDING:
			return Sound("Land");
		default:
			return false;
		}
	}

	internal override void Dashed()
	{
		Show("Dash Burst");
		Petals("Pt DashPetal", 0.15f);
	}

	internal override void Healing(bool done)
	{
		if (done)
		{
			Petals("Pt RisingPetal", 0.25f);
			Sound("Counter Stance");
		}
		else
		{
			Voice("Counter Antic", always: true);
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
				Do(Down());
				return;
			}
			break;
		}
		if (Charging)
		{
			Sound("Quick Slash 1");
			Voice("Quick Slash 1");
			Petals("Pt SkidPetal", 0.12f);
			Do(Charge("Combo Slash 2", 1f, (Clip: "", From: 0, To: 0), (Clip: "Quick Slash", From: 2, To: 3), (Clip: "Quick Slash", From: 4, To: 9), 26f, 0.14f));
		}
		else if (!S.onGround)
		{
			Do(High(Aloft()));
		}
		else
		{
			Do(Slash(Next(4)));
		}
	}

	private IEnumerator High(int n)
	{
		Petals("Pt MovePetal", 0.1f);
		if (n == 0)
		{
			Sound("Quick Slash 1");
			Voice("Quick Slash 1");
			Swing("Combo Slash 1", 0.7f);
			yield return Play("Quick Slash", 0.12f, 2, 4);
			Rest("Combo Slash 1");
			yield return Play("Quick Slash", 0.07f, 5, 6);
		}
		else
		{
			Sound("ComboSlash 4");
			Voice("ComboSlash 4");
			Swing("Combo Slash 2", 0.7f);
			yield return Play("MultiHit Slash", 0.12f, 0, 1);
			Rest("Combo Slash 2");
			yield return Play("MultiHit Slash", 0.07f, 2, 2);
		}
	}

	private IEnumerator Slash(int number)
	{
		switch (number)
		{
		case 2:
			Sound("Pose Swish");
			Voice("ComboSlash 2");
			Swing("Combo Slash 2", 0.7f, 90f);
			yield return Play("Swish Block", 0.11f, 0, 1);
			Rest("Combo Slash 2");
			yield return Play("Swish Block", 0.09f, 2, 3);
			break;
		case 3:
			Sound("Charge");
			Voice("ComboSlash 6");
			Show("Dash Burst");
			Petals("Pt MovePetal", 0.1f);
			Swing("Charge Hit", 1.1f);
			yield return Play("Charge Strike", 0.1f, 0, 1);
			Rest("Charge Hit");
			yield return Play("Charge Strike", 0.16f, 2, 3);
			break;
		default:
			var (first, part, step) = number switch
			{
				0 => (13, "Combo Slash 1", "ComboSlash 2"), 
				1 => (19, "Combo Slash 2", "ComboSlash 4"), 
				_ => (25, "Combo Slash 1", "ComboSlash 6"), 
			};
			yield return Play("Combo Slash Triple", 0.03f, first, first);
			Sound(step);
			Voice(step);
			Petals("Pt MovePetal", 0.1f);
			Swing(part, (number == 2) ? 1.1f : 0.7f);
			yield return Play("Combo Slash Triple", 0.09f, first + 1, first + 2);
			Rest(part);
			yield return Play("Combo Slash Triple", (number == 2) ? 0.17f : 0.1f, first + 3, first + ((number == 1) ? 4 : 6));
			break;
		}
	}

	private IEnumerator Up()
	{
		Sound("ComboSlash 2");
		Voice("ComboSlash 2");
		Swing("Reach Up", 0.8f, 90f);
		yield return Play("Rising Slash", 0.13f, 1, 3);
		Rest("Reach Up");
		yield return Play("Rising Slash", 0.07f, 4, 4);
	}

	private IEnumerator Down()
	{
		Shell.Hero.CancelHeroJump();
		Sound("Downstab");
		Voice("Downstab");
		bool bounced = false;
		int way = Way;
		string[] array = new string[2] { "Reach Down", "Downstab Hit" };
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
					Rest((part == "Reach Down") ? "Downstab Hit" : "Reach Down");
					Spring();
				}
			};
			heroHit.OnPlate = Spring;
		}
		Look.Play("Downstab");
		Petals("Pt MovePetal", 0.2f);
		for (float t = 0f; t < 0.32f; t += Time.fixedDeltaTime)
		{
			if (bounced)
			{
				break;
			}
			if (S.onGround)
			{
				break;
			}
			Speed((!(Shell.Hero.move_input * (float)way < 0f)) ? (way * 13) : 0, -26f);
			yield return new WaitForFixedUpdate();
		}
		Rest("Reach Down");
		Rest("Downstab Hit");
		Busy(0f, bounced ? 0.06f : 0.1f);
		if (bounced)
		{
			yield return Play("Downstab Strike", 0.05f, 0, 0);
			yield return Play("RapidSlashAir End", 0.24f, 2, 7);
		}
		else if (S.onGround)
		{
			Sound("Land");
			Petals("Pt SkidPetal", 0.1f);
			yield return Play("Downstab End", (Mathf.Abs(Shell.Hero.move_input) > 0.1f) ? 0.06f : 0.16f, 1, 3);
		}
		else
		{
			yield return Play("Fall", 0.1f);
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
		Pick((Cost: 1, Move: () => Lunge(() => Held)), (Cost: 4, Move: S.onGround ? new Func<IEnumerator>(Storm) : new Func<IEnumerator>(Falling)), (Cost: 6, Move: Cross), (Cost: 4, Move: Stab));
	}

	protected override Func<IEnumerator>? Heavy(int way)
	{
		return Somersault;
	}

	private IEnumerator Lunge(Func<bool> held)
	{
		float lean = (S.onGround ? 0f : Slant(16f, -25f, 45f, 0f));
		Hold(floating: true);
		Sound("Charge Antic");
		Voice("Charge Antic");
		yield return Play("Charge Antic", 0.08f, 2, 3);
		Guard(on: true);
		Sound("Charge");
		Show("Dash Burst");
		Petals("Pt DashPetal", 0.25f);
		bool met = false;
		HeroHit heroHit = Swing("Charge Hit", 0.9f);
		if ((object)heroHit != null)
		{
			heroHit.OnHit = (GameObject _) =>
			{
				met = true;
				Thump(hard: false);
			};
		}
		Look.Play("Charge");
		float speed = 66f;
		Tilt(lean);
		Vector2 way = Towards(lean);
		for (float t = 0f; t < 0.2f; t += Time.fixedDeltaTime)
		{
			Keep();
			Body.linearVelocity = way * speed;
			speed *= 0.95f;
			yield return new WaitForFixedUpdate();
		}
		Rest("Charge Hit");
		Speed(Way * 8, 0f);
		Tilt(0f);
		Guard(on: false);
		if (!held() || !Pay(1))
		{
			if (met)
			{
				yield return Play("Charge Strike", 0.14f);
			}
			else
			{
				yield return Play("Charge Recover", 0.09f);
			}
			yield break;
		}
		for (int i = 0; i < 2; i++)
		{
			Hold(!S.onGround);
			Speed(Way * 9, 0f);
			Voice("Crossup Antic");
			Petals("Pt SkidPetal", 0.1f);
			yield return Play("Charge Crossup", 0.16f);
			GameObject foe = Foe(20f);
			if ((bool)foe)
			{
				Meet(foe);
			}
			else
			{
				Face(-Way);
			}
			Hold(floating: true);
			Guard(on: true);
			lean = (S.onGround ? 0f : Slant(18f, -35f, 45f, 0f));
			way = Towards(lean);
			Tilt(lean);
			Sound("Charge");
			Show("Dash Burst");
			Petals("Pt DashPetal", 0.2f);
			Swing("Charge Hit", (i == 0) ? 0.5f : 0.65f);
			Look.Play("Charge");
			speed = 64f;
			for (float t = 0f; t < 0.24f; t += Time.fixedDeltaTime)
			{
				Keep();
				Body.linearVelocity = way * speed;
				speed *= 0.95f;
				yield return new WaitForFixedUpdate();
				if ((bool)foe && (Me.position.x - foe.transform.position.x) * (float)Way > Shell.Girth(foe) + 2.8f)
				{
					break;
				}
			}
			Rest("Charge Hit");
			Tilt(0f);
			Guard(on: false);
		}
		Hold(!S.onGround);
		Speed(Way * 4, 0f);
		yield return Play("Charge Strike", 0.14f, 1, 3);
	}

	private IEnumerator Stab()
	{
		bool onGround = S.onGround;
		Hold(floating: true);
		Meet(Foe(14f));
		Voice("J Slash Antic", always: true);
		Sound("Evade");
		Petals("Pt MovePetal", 0.25f);
		if (onGround)
		{
			float up = 38f;
			Play("Bomb Slash Antic", 0.18f, 2, 6);
			for (float t = 0f; t < 0.18f; t += Time.fixedDeltaTime)
			{
				Keep();
				Speed(-Way * 3, up);
				up *= 0.88f;
				yield return new WaitForFixedUpdate();
			}
		}
		else
		{
			Speed(0f, 7f);
			yield return Play("Downstab Antic Q", 0.09f, 2, 4);
		}
		Meet(Foe(14f));
		Sound("Downstab");
		Voice("Downstab", always: true);
		IEnumerator s = Fall("Downstab Hit", "Downstab", Slant(16f, 38f, 86f, 60f), 64f, 1f, 63f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		if (!S.onGround)
		{
			yield return Play("Fall", 0.08f, 0, 1);
			yield break;
		}
		Sound("Slash Slam");
		Shake("AverageShake");
		Petals("Pt SkidPetal", 0.2f);
		Vector2 at = Feet + Vector2.up * 1.7f;
		HeroHit.Several both = new HeroHit.Several
		{
			Most = 2
		};
		GameObject gameObject = Foe(8f);
		float aside = (((object)gameObject != null) ? Mathf.Clamp(Shell.Heart(gameObject).x - at.x, -4f, 4f) : ((float)(Way * 3)));
		for (int i = 0; i < 2; i++)
		{
			Plant("Ring", at + new Vector2(aside * (float)i, 0.6f * (float)i), 0.78f, 1.5f, 0.43f, 0.12f, 0.62f, Vector2.zero, new Vector2(10.5f, 6.4f), 1.4f, 90f, both, () =>
			{
				if ((bool)this)
				{
					Sound("Quick Slash 1");
					Shake("SmallShake");
				}
			});
			if (i == 0)
			{
				yield return Play("Downstab End", 0.1f, 0, 1);
			}
		}
		yield return Play("Downstab End", 0.14f, 2, 3);
	}

	private IEnumerator Flurry(int times, float power)
	{
		Hold(!S.onGround);
		Sound("RapidSlash Charge");
		Voice("RapidSlash Charge");
		yield return Play("RapidSlash Charge", 0.09f);
		Sound("RapidSlash Loop");
		Lean("RapidSlash Effect", 3.55f, 0.17f, 0f);
		Show("RapidSlash Effect", 1.5f);
		Petals("Pt RapidSlash", (float)times * 0.06f);
		Look.Play("RapidSlash Loop");
		Speed(Way * 4, Body.linearVelocity.y);
		IEnumerator s = Many("MultiHit", times, power);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		Rest("RapidSlash Effect");
		Speed(0f, Body.linearVelocity.y);
		Sound("RapidSlash End");
		yield return Play("RapidSlash End", 0.13f);
	}

	private void Lean(string part, float x, float y, float angle)
	{
		Transform transform = Part(part);
		if ((object)transform != null)
		{
			Quaternion quaternion = (transform.localRotation = Quaternion.Euler(0f, 0f, angle));
			Vector3 vector = quaternion * new Vector3(x, y);
			transform.localPosition = new Vector3(vector.x, vector.y, transform.localPosition.z);
		}
	}

	private IEnumerator Falling()
	{
		Hold(floating: true);
		Sound("RapidSlashAir Antic");
		Voice("RapidSlash Charge");
		yield return Play("RapidSlashAir TeleIn", 0.09f, 7, 9);
		Sound("RapidSlash Air");
		Look.Play("RapidSlashAir");
		Petals("Pt RapidSlash Air", 0.4f);
		float speed = 1f;
		Lean("RapidSlash Effect", 3.3f, 0.1f, -30f);
		Lean("MultiHit Air", 0.33f, -0.31f, -30f);
		Show("RapidSlash Effect", 1.5f);
		IEnumerator s = Many("MultiHit Air", 8, 0.34f, 0.055f, () =>
		{
			Keep();
			Speed((float)(Way * 26) * speed, -17f * speed);
			speed *= 0.9f;
		});
		while (s.MoveNext())
		{
			yield return s.Current;
			if (S.onGround)
			{
				break;
			}
		}
		Rest("MultiHit Air");
		Rest("RapidSlash Effect");
		if (S.onGround)
		{
			yield return Play("Land", 0.1f);
			yield break;
		}
		Speed(-Way * 5, 12f);
		Sound("Bounce Back");
		yield return Play("RapidSlashAir End", 0.2f, 2, 7);
	}

	private IEnumerator Somersault()
	{
		bool low = S.onGround;
		Hold(floating: true);
		Meet(Foe(13f));
		Sound("J Slash Multi");
		Voice("J Slash M Antic", always: true);
		Petals("Pt MovePetal", 0.35f);
		if (low)
		{
			Speed(Way * 4, 24f);
			yield return Play("Jump AnticQ", 0.09f, 2, 3);
		}
		else
		{
			yield return Play("RapidSlashAir TeleIn", 0.06f, 7, 9);
		}
		Guard(on: true);
		Look.Play("Rising Slash Multi");
		Vector2 way = Towards(Slant(13f, -50f, 80f, (!low) ? 30 : 0));
		GameObject foe = Foe(13f);
		float speed = 38f;
		bool there = false;
		IEnumerator s = Many("Circle Slash Mutli", 6, 0.34f, 0.062f, () =>
		{
			Keep();
			there |= (bool)foe && Vector2.Distance(Shell.Heart(foe), Me.position) < 1.8f;
			Body.linearVelocity = (there ? Vector2.zero : (way * speed));
			speed *= 0.93f;
			if (!Look.Playing)
			{
				Look.Play("Rising Slash Multi");
			}
		});
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		Guard(on: false);
		Speed(-Way * 5, 13f);
		Sound("Bounce Back");
		yield return Play("RapidSlashAir End", 0.2f, 2, 7);
	}

	private IEnumerator Cross()
	{
		Hold(floating: true);
		Vector2 from = Me.position;
		GameObject foe = Foe(18f);
		if ((bool)foe)
		{
			Face(foe.transform.position.x - from.x);
		}
		Vector2 at = (foe ? ((Vector2)foe.transform.position) : Shell.Air(from, from + new Vector2(Way * 6, 1f)));
		Show("Eye Flash");
		Sound("CrossSlash Antic");
		Voice("CrossSlash Antic", always: true);
		Animator sign = null;
		Transform transform = Part("Cross Slash");
		if ((object)transform != null)
		{
			cross = UnityEngine.Object.Instantiate(transform.gameObject, new Vector3(at.x, at.y, transform.position.z), Quaternion.identity);
			cross.transform.localScale = new Vector3(Way, 1f, 1f);
			cross.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
			cross.SetActive(value: true);
			sign = cross.GetComponent<Animator>();
			if ((bool)sign)
			{
				sign.Play("Lace_Cross_Slash_Fast", 0, 0f);
				sign.speed = 2.6f;
			}
			UnityEngine.Object.Destroy(cross, 2.6f);
		}
		Play("CrossSlash Antic", 0.19f);
		for (float t = 0f; t < 0.32f; t += Time.deltaTime)
		{
			if ((bool)foe && (bool)cross)
			{
				cross.transform.position = Vector3.Lerp(cross.transform.position, new Vector3(foe.transform.position.x, foe.transform.position.y, cross.transform.position.z), 0.4f);
			}
			yield return null;
		}
		if (!cross)
		{
			yield break;
		}
		Guard(on: true);
		Hide(on: true);
		Sound("CrossSlash");
		Voice("CrossSlash", always: true);
		at = cross.transform.position;
		if ((bool)sign)
		{
			sign.Play("Lace_Cross_Slash_Fast", 0, 0.53f);
			sign.speed = 1f;
		}
		Transform burn = cross.transform.Find("hero damager");
		if ((bool)burn)
		{
			HeroHit h = burn.GetComponent<HeroHit>();
			if ((object)h != null)
			{
				for (int i = 0; i < 9; i++)
				{
					Speed(0f, 0f);
					burn.gameObject.SetActive(value: false);
					h.Power = 0.14f;
					h.Fixed = Blow;
					h.Direction = ((i % 2 != 0) ? 180 : 0);
					int n = i;
					h.OnHit = (GameObject _) =>
					{
						if (n % 3 == 0)
						{
							Thump(hard: false);
						}
					};
					burn.gameObject.SetActive(value: true);
					yield return new WaitForSeconds(0.068f);
				}
			}
		}
		if ((bool)burn)
		{
			burn.gameObject.SetActive(value: false);
		}
		yield return new WaitForSeconds(0.09f);
		if ((bool)cross)
		{
			Transform transform2 = cross.transform.Find("lace");
			if ((object)transform2 != null)
			{
				UnityEngine.Object.Destroy(transform2.gameObject);
			}
		}
		Vector2 vector = Shell.Ground(from, at.x + (float)Way * (foe ? (Shell.Girth(foe) + 2f) : 2f));
		if (Mathf.Abs(vector.y - (from.y - Height)) < 12f && vector != from)
		{
			Leap(new Vector2(vector.x, vector.y + Height + 0.05f));
		}
		else
		{
			Leap(Shell.Air(from, at));
		}
		if ((bool)foe)
		{
			Face(foe.transform.position.x - Me.position.x);
		}
		Hide(on: false);
		Look.Play("Downstab End");
		Sound("Slash Slam");
		Place("Slam Effect", at + Vector2.down * 1.5f, 0.6f);
		Petals("Pt SkidPetal", 0.2f);
		Blast(at, 4.9f, 1.7f);
		Lighten(0.4f);
		Shake("BigShake");
		yield return Play("Downstab End", 0.3f);
		Guard(on: false);
	}

	private IEnumerator Storm()
	{
		Hold();
		Meet(Foe(14f));
		Voice("Counter Antic");
		yield return Play("Counter Antic Fast", 0.05f);
		Show("Counter Flash");
		Sound("Counter Stance");
		Look.Play("Counter Stance");
		IEnumerator s = Brace(0.18f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		GameObject foe = (Struck ? Attacker(16f) : Foe(10f));
		if ((bool)Struck)
		{
			Sound("Counter Hit");
			Voice("Counter Hit", always: true);
			Show("Parry Clash Effect");
			Slow(0.25f, 0.45f);
			yield return Play("Counter Hit", 0.16f);
			if ((bool)foe)
			{
				Vector2 here = Me.position;
				Vector2 there = foe.transform.position;
				float away = Shell.Girth(foe) + 3f;
				if (Mathf.Abs(there.x - here.x) > away + 1.5f || Mathf.Abs(there.y - here.y) > 2.5f)
				{
					Hold(floating: true);
					Sound("Counter TeleOut");
					yield return Play("Tele Out", 0.07f, 0, 2);
					Hide(on: true);
					yield return new WaitForSeconds(0.05f);
					Leap(Shell.Air(here, new Vector2(there.x - (float)Way * away, Mathf.Max(there.y, here.y))));
					Face(there.x - Me.position.x);
					Hide(on: false);
					yield return Play("Tele In", 0.08f, 0, 3);
				}
			}
		}
		else
		{
			Petals("Pt SkidPetal", 0.1f);
			float away = 0f;
			while ((bool)foe && away < 0.12f)
			{
				if (away < 0.01f)
				{
					Play("RapidSlash Charge", 0.12f);
				}
				Cling(foe, 2f, 44f, up: false);
				yield return new WaitForFixedUpdate();
				away += Time.fixedDeltaTime;
			}
		}
		s = Flurry(10, 0.22f * Answer);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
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
					return Falling();
				}
			}
			return null;
		}
		if (num > 16f)
		{
			return null;
		}
		turn++;
		if (turn % 5 == 0 || (to.y > 4f && turn % 2 == 0))
		{
			return Cross();
		}
		if (num < 4f && to.y < 3.5f)
		{
			if (turn % 2 != 0)
			{
				return All();
			}
			return Storm();
		}
		if (!(Mathf.Abs(to.y) < 2.5f) || !(num < 13f))
		{
			return null;
		}
		if (turn % 3 != 0)
		{
			return Lunge(() => true);
		}
		return Somersault();
	}

	private IEnumerator All()
	{
		Speed(0f, 0f);
		for (int i = 0; i < 4; i++)
		{
			IEnumerator s = Slash(i);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
		}
	}

	protected override void End()
	{
		base.End();
		Rest("RapidSlash Effect");
		if ((bool)cross)
		{
			cross.transform.Find("hero damager")?.gameObject.SetActive(value: false);
		}
	}
}
