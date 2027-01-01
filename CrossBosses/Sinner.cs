using System;
using System.Collections;
using GlobalEnums;
using UnityEngine;

namespace CrossBosses;

internal class Sinner : Shell
{
	private int pattern = -1;

	private int turn;

	protected override string Running => "Scuttle";

	internal override float DashTime => 0.19f;

	internal override bool Binds => true;

	protected override float Near => 4f;

	protected override Manner Ways => new Manner
	{
		Apart = 5.4f,
		Rest = 1.1f,
		Longest = 1.8f,
		Bold = 0.4f,
		Enter = Spear,
		Aside = 1.5f,
		Out = "Tele Out",
		In = "Tele In",
		Gone = "Tele Out",
		Came = "Tele In Slash"
	};

	protected override void Awake()
	{
		base.Awake();
		Reach("Reach Up", new Vector2(0f, 2.4f), new Vector2(4.4f, 5.6f));
		Reach("Reach Down", new Vector2(0f, -3f), new Vector2(4.6f, 5f));
		Reach("Reach Round", new Vector2(0f, -0.8f), new Vector2(7f, 4.6f));
	}

	protected override string Pose(string hers, HeroControllerStates s, Vector2 speed)
	{
		if (s.dead || Defeat.Now)
		{
			return Defeat.Down ? "Stun Land" : "Stun Fall";
		}
		string result;
		if (hers == "Roar Lock")
		{
			result = "Bind Antic";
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
				result = "Stun Fall#0";
			}
			else if (s.dashing || s.backDashing)
			{
				result = "Scuttle#2";
			}
			else if (hers.Contains("Bind") || hers.Contains("Needolin"))
			{
				result = "Bind Antic";
			}
			else if (hers.Contains("Taunt") || hers.Contains("Challenge"))
			{
				result = "Roar";
			}
			else if (s.wallSliding)
			{
				result = "Slash#6";
			}
			else if (s.onGround)
			{
				if (hers.StartsWith("HardLand"))
				{
					result = "Antic#2";
				}
				else if (Mathf.Abs(speed.x) > 1f)
				{
					result = "Scuttle";
				}
				else
				{
					result = (hers.StartsWith("Land") ? "Antic#1" : "Idle");
				}
			}
			else
			{
				result = ((speed.y > 1.5f) ? "Twirl" : "Fall");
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
		case HeroSounds.JUMP:
		case HeroSounds.WALLJUMP:
			return Sound("Evade Antic");
		case HeroSounds.BACKDASH:
		case HeroSounds.DASH:
			return Sound("Evade");
		case HeroSounds.SOFT_LANDING:
			return Sound("Soft Land");
		default:
			return false;
		}
	}

	internal override void Dashed()
	{
		Petals("Pt Charge", 0.1f);
	}

	internal override void Healing(bool done)
	{
		if (done)
		{
			Show("Bind Heal Anim");
			Petals("Pt Heal", 0.15f);
			Sound("Bind Heal");
		}
		else
		{
			Show("Bind Antic Silk", 0.9f);
			Petals("Pt HealAntic", 0.4f);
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
				Do(Pogo("Slash 1", "Slash#3", (Clip: "Twirl", From: 0, To: 3), (Clip: "Antic", From: 1, To: 2), (Clip: "Fall", From: 0, To: 1), 35f));
				return;
			}
			break;
		}
		if (Charging)
		{
			Sound("Charge");
			Voice("Charge");
			Petals("Pt Charge", 0.15f);
			Show("Slice Effect", 0.2f);
			Do(Charge("Slice Effect", 1f, (Clip: "", From: 0, To: 0), (Clip: "Charge", From: 1, To: 5), (Clip: "Charge End", From: 0, To: 1), 28f, 0.2f));
		}
		else if (!S.onGround)
		{
			Do(Cut(Aloft(), 0.7f));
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
			Sound("Slash 1");
			Voice("Slash 1");
			Swing("Slash Hit 1", "Slash Hit 2", power);
			yield return Play("Slash", 0.11f, 0, 3);
			Rest("Slash Hit 1");
			Rest("Slash Hit 2");
			yield return Play("Slash", 0.08f, 4, 6);
			break;
		case 1:
			Sound("Slash 4");
			Voice("Slash 4");
			yield return Play("Slash", 0.03f, 7, 8);
			Swing("Slash Hit 3", "Slash Hit 4", power);
			yield return Play("Slash", 0.09f, 9, 11);
			Rest("Slash Hit 3");
			Rest("Slash Hit 4");
			yield return Play("Slash", 0.08f, 12, 14);
			break;
		default:
			Sound("Slash 1");
			Voice("Intro Flourish", always: true);
			Show("Cast Silk Round");
			Petals("Pt SilkDust", 0.1f);
			Swing("Reach Round", power);
			yield return Play("Intro Flourish", 0.16f, 1, 5);
			Rest("Reach Round");
			yield return Play("Intro Flourish", 0.15f, 6, 7);
			break;
		}
	}

	private IEnumerator Up()
	{
		Sound("Slash 4");
		Swing("Reach Up", 0.8f, 90f);
		Place("Pin", (Vector2)Me.position + Vector2.up * 2.6f, 0.1f, "Pin Fire", 1f, 90f)?.transform.SetParent(transform, worldPositionStays: true);
		yield return Play("Slash Antic", 0.13f, 1, 3);
		Rest("Reach Up");
		yield return Play("Twirl", 0.07f, 0, 0);
	}

	protected override void Skills()
	{
		Pick((Cost: 1, Move: Pins), (Cost: 4, Move: S.onGround ? new Func<IEnumerator>(Weave) : new Func<IEnumerator>(Vanish)), (Cost: 6, Move: Knots), (Cost: 4, Move: Spear));
	}

	protected override Func<IEnumerator>? Heavy(int way)
	{
		return Storm;
	}

	private void Pin(Vector2 at, float way, float wait, float power, HeroHit.Several of)
	{
		GameObject gameObject = Place("Pin", at, wait + 0.02f, "Pin Antic", 1f, way);
		if ((bool)gameObject)
		{
			tk2dSpriteAnimator component = gameObject.GetComponent<tk2dSpriteAnimator>();
			if ((object)component != null)
			{
				component.ClipFps = 11f / Mathf.Max(wait, 0.05f);
				Vector3 localScale = gameObject.transform.localScale;
				gameObject.transform.localScale = new Vector3(Mathf.Abs(localScale.x), localScale.y, 1f);
			}
		}
		Shell.Later(wait, () =>
		{
			if ((bool)this)
			{
				Transform transform = Part("Pin");
				if ((object)transform != null)
				{
					Vector2 vector = Quaternion.Euler(0f, 0f, way) * Vector2.right;
					Shot shot = Shot.Throw(transform.gameObject, at, vector * 58f, Vector2.zero, 0.34f, this, power, Blow, "Pin Fire", 0f);
					shot.Break = "Pin Hit";
					HeroHit component2 = shot.GetComponent<HeroHit>();
					if ((object)component2 != null)
					{
						component2.Of = of;
					}
					Sound("Pin Cast");
				}
			}
		});
	}

	private IEnumerator Pins()
	{
		float since = Time.time;
		bool air = !S.onGround;
		Hold(air);
		float angle = Slant(24f, -40f, air ? 60 : 8, (air && !Alone && Shell.Keys.Down.IsPressed) ? 35 : 0);
		Voice("Pin Cast");
		Show("Cast Silk Flat");
		HeroHit.Several of = new HeroHit.Several
		{
			Most = 3
		};
		for (int i = 0; i < 3; i++)
		{
			Aimed(new Vector2(0.4f + 0.5f * (float)i, 2.1f - 1.55f * (float)i), angle, 0.1f + 0.05f * (float)i, of);
		}
		yield return Play("Cast", 0.2f, 0, 3);
		IEnumerator s = Longer(since);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		if (!Held || !Pay(1))
		{
			yield return Play("Recover", 0.08f);
			yield break;
		}
		Voice("Bomb Cast Antic", always: true);
		Show("Cast Silk Round");
		HeroHit.Several of2 = new HeroHit.Several
		{
			Most = 3
		};
		angle = Slant(24f, -40f, air ? 60 : 8, 0f);
		for (int j = 0; j < 5; j++)
		{
			float f = (float)(150 - 34 * j) * (MathF.PI / 180f);
			Aimed(new Vector2(Mathf.Cos(f) * 3.2f, 0.9f + Mathf.Sin(f) * 3.2f), angle, 0.14f + 0.045f * (float)j, of2);
		}
		yield return Play("Cast", 0.34f, 1, 5);
		yield return Play("Recover", 0.12f);
	}

	private void Aimed(Vector2 from, float angle, float wait, HeroHit.Several of)
	{
		GameObject gameObject = Foe(24f);
		float num = (gameObject ? Mathf.Clamp(Vector2.Distance(Shell.Heart(gameObject), Me.position), 5f, 14f) : 11f);
		Vector2 vector = (Vector2)Me.position + new Vector2((float)Way * from.x, from.y);
		Vector2 vector2 = (Vector2)Me.position + Towards(angle) * num - vector;
		Pin(vector, Mathf.Atan2(vector2.y, vector2.x) * 57.29578f, wait, 0.36f, of);
	}

	private IEnumerator Weave()
	{
		Hold();
		Speed(0f, 0f);
		Meet(Foe(24f));
		Voice("Bomb Cast Antic", always: true);
		yield return Play("Cast", 0.12f, 0, 2);
		for (int i = 0; i < 2; i++)
		{
			Show("Cast Silk Round");
			Show("Cast Silk Flat");
			if (i == 1)
			{
				Voice("Pin Cast");
			}
			pattern = (pattern + 1) % 4;
			Pattern(pattern);
			yield return Play("Cast", 0.36f, 3, 5);
		}
		yield return Play("Recover", 0.14f);
	}

	private void Pattern(int which)
	{
		GameObject gameObject = Foe(24f);
		Vector2 middle = (gameObject ? Shell.Heart(gameObject) : ((Vector2)Me.position + new Vector2(Way * 7, 0.5f)));
		HeroHit.Several all = new HeroHit.Several
		{
			Most = 3
		};
		switch (which)
		{
		case 0:
		{
			for (int l = 0; l < 5; l++)
			{
				From((float)(-Way) * (1.6f + 1.5f * (float)l), 7.2f - 1.2f * (float)l, 0.24f + 0.045f * (float)l);
			}
			break;
		}
		case 1:
		{
			for (int j = 0; j < 2; j++)
			{
				From(-5.4f, 3f + 2.6f * (float)j, 0.26f + 0.08f * (float)j);
				From(5.4f, 3f + 2.6f * (float)j, 0.26f + 0.08f * (float)j);
			}
			break;
		}
		case 2:
		{
			for (int k = 0; k < 7; k++)
			{
				From((float)(k - 3) * 1.4f, 6.6f, 0.22f + 0.035f * (float)k, down: true);
			}
			break;
		}
		default:
		{
			for (int i = 0; i < 3; i++)
			{
				From(-Way * 7, -0.5f + 1.1f * (float)i, 0.24f + 0.05f * (float)i);
				From(Way * 7, 0.1f + 1.1f * (float)i, 0.3f + 0.05f * (float)i);
			}
			break;
		}
		}
		void From(float x, float y, float after, bool down = false)
		{
			Vector2 vector = Shell.Air(middle, middle + new Vector2(x, y));
			if (Vector2.Distance(vector, middle) < 1f)
			{
				vector = middle + new Vector2(x, y);
			}
			Vector2 vector2 = (down ? Vector2.down : (middle - vector));
			float way = Mathf.Atan2(vector2.y, vector2.x) * 57.29578f;
			Thread(vector, way, after + 0.04f);
			Pin(vector, way, after, 0.4f, all);
		}
	}

	private void Thread(Vector2 at, float way, float seconds)
	{
		GameObject gameObject = Place("Thread", at + (Vector2)(Quaternion.Euler(0f, 0f, way) * Vector2.right) * 7f, seconds, "", 1f, way);
		if ((object)gameObject == null)
		{
			return;
		}
		Vector3 localScale = gameObject.transform.localScale;
		gameObject.transform.localScale = new Vector3(Mathf.Abs(localScale.x) * 0.45f, localScale.y, 1f);
		MeshRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<MeshRenderer>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].enabled = true;
		}
		tk2dSpriteAnimator[] componentsInChildren2 = gameObject.GetComponentsInChildren<tk2dSpriteAnimator>(includeInactive: true);
		foreach (tk2dSpriteAnimator tk2dSpriteAnimator2 in componentsInChildren2)
		{
			if (tk2dSpriteAnimator2.GetClipByName("Pin Thread") != null)
			{
				tk2dSpriteAnimator2.Play("Pin Thread");
			}
		}
	}

	private void Silk(Vector2 at, float after, float power)
	{
		GameObject gameObject = Place("Silk Burst", at + Vector2.up * 0.7f, after + 1.2f, "", 1f, 0f, play: false);
		if ((object)gameObject != null)
		{
			Animator[] componentsInChildren = gameObject.GetComponentsInChildren<Animator>(includeInactive: true);
			foreach (Animator obj in componentsInChildren)
			{
				obj.speed = 1.25f;
				obj.Play(0, 0, Mathf.Max(0f, 1.08f - after * 1.25f) / 2.8f);
			}
		}
		Shell.Later(after, () =>
		{
			if ((bool)this)
			{
				Blast(at, 3f, power, null, 0.16f);
				Sound("Multislash");
				Shake("AverageShake");
			}
		});
	}

	private IEnumerator Knots()
	{
		Hold(floating: true);
		Voice("Bomb Cast Antic", always: true);
		Sound("Bomb Cast Antic");
		yield return Play("Cast", 0.07f, 0, 1);
		Take("Shoot Up");
		Petals("Pt Charge", 0.1f);
		float up = 40f;
		for (float t = 0f; t < 0.16f; t += Time.fixedDeltaTime)
		{
			Keep();
			Speed(0f, up);
			up *= 0.86f;
			yield return new WaitForFixedUpdate();
		}
		Hold(floating: true);
		Show("Bomb Cast Effect");
		Show("Cast Silk Round");
		Sound("Bomb Cast");
		Play("Cast", 0.45f, 3, 5);
		HeroHit.Several of = new HeroHit.Several
		{
			Most = 3
		};
		for (int i = 0; i < 3; i++)
		{
			GameObject gameObject = Foe(20f);
			Vector2 vector = (gameObject ? Shell.Heart(gameObject) : ((Vector2)Me.position + new Vector2(Way * 6, 0.4f)));
			Vector2 at = vector + (Vector2)(Quaternion.Euler(0f, 0f, i * 120 + 60) * Vector2.up) * 1.9f;
			if (i == 0)
			{
				Silk(vector, 0.72f, 1.2f);
			}
			Place("Bomb", at, 2f, "", 0.6f);
			Shell.Later(0.42f, () =>
			{
				if ((bool)this)
				{
					Blast(at, 2.4f, 0.52f, of);
					Sound("Multislash");
					Shake("SmallShake");
				}
			});
			yield return new WaitForSeconds(0.13f);
		}
		yield return Play("Recover", 0.14f);
	}

	private IEnumerator Storm()
	{
		Hold(!S.onGround);
		Meet(Foe(14f));
		Voice("Slice Charge Antic", always: true);
		Sound("Slice Charge Antic");
		Show("Charge Slash Antic Flash");
		yield return Play("Slice Charge Antic", 0.17f, 1, 8);
		Sound("Slice Charge");
		Guard(on: true);
		Petals("Pt Charge", 0.35f);
		Show("Slice Effect", 0.6f);
		Look.Play("Charge");
		float speed = 38f;
		GameObject caught = null;
		Sound("Multislash");
		for (int i = 0; i < 7; i++)
		{
			if (i == 3)
			{
				Guard(on: false);
			}
			HeroHit heroHit = Swing("Slice Effect", 0.28f);
			if ((object)heroHit != null)
			{
				int n = i;
				heroHit.OnHit = (GameObject who) =>
				{
					caught = who;
					if (n % 3 == 0)
					{
						Thump(hard: false);
					}
				};
			}
			Part("Slice Effect")?.GetComponent<tk2dSpriteAnimator>()?.Play("Slice Effect");
			for (float t = 0f; t < 0.062f * Calm; t += Time.fixedDeltaTime)
			{
				if ((bool)caught)
				{
					Cling(caught, (i < 3) ? 0.4f : 1.2f, 30f, up: false);
				}
				else
				{
					Keep();
					Speed((float)Way * speed, 0f);
				}
				yield return new WaitForFixedUpdate();
			}
			if (!caught && i > 4)
			{
				break;
			}
		}
		Rest("Slice Effect");
		Guard(on: false);
		Speed(Way * 5, 0f);
		Sound("Slice Charge End");
		yield return Play("Charge End", 0.2f);
	}

	private IEnumerator Vanish()
	{
		for (int i = 0; i < 2; i++)
		{
			Hold(floating: true);
			Voice("Tele Out", i == 0);
			Sound("Tele Out");
			yield return Play("Tele Out", (i == 0) ? 0.13f : 0.08f);
			Guard(on: true);
			Hide(on: true);
			yield return new WaitForSeconds((i == 0) ? 0.1f : 0.06f);
			Leap(Beside(24f, 2.6f, i == 1, 1.2f, out GameObject foe));
			Meet(foe);
			Hide(on: false);
			Sound("Tele In Slash");
			yield return Play("TeleToSlash", 0.08f);
			Sound((i == 0) ? "Slash 1" : "Slash 4");
			Voice((i == 0) ? "Slash 1" : "Slash 4", always: true);
			string part = ((i == 0) ? "Slash Hit 2" : "Slash Hit 4");
			Swing(part, (i == 0) ? 1f : 1.2f);
			Shake((i == 0) ? "SmallShake" : "AverageShake");
			Play("Slash", 0.17f, i * 8, i * 8 + 5);
			for (float t = 0f; t < 0.17f; t += Time.fixedDeltaTime)
			{
				Keep();
				Speed((float)Way * (16f - t * 80f), 0f);
				if (t > 0.1f)
				{
					Rest(part);
				}
				yield return new WaitForFixedUpdate();
			}
		}
		Guard(on: false);
		Speed(0f, 3f);
		yield return Play("Fall", 0.08f, 0, 1);
	}

	private IEnumerator Cuts()
	{
		Hold(!S.onGround);
		GameObject foe = Foe(14f);
		Meet(foe);
		Sound("Slash Antic");
		Voice("Slash Antic", always: true);
		Show("Air Slash Antic Flash");
		yield return Play("Slash Antic", 0.08f, 1, 3);
		Hold(floating: true);
		Guard(on: true);
		Petals("Pt Charge", 0.2f);
		for (int i = 0; i < 2; i++)
		{
			Meet(foe);
			Sound((i == 0) ? "Slash 1" : "Slash 4");
			Voice((i == 0) ? "Slash 1" : "Slash 4", always: true);
			string part = ((i == 0) ? "Slash Hit 2" : "Slash Hit 4");
			Swing(part, (i == 0) ? 0.9f : 1.15f);
			Play("Slash", 0.2f, i * 8, i * 8 + 5);
			Shake((i == 0) ? "SmallShake" : "AverageShake");
			for (float t = 0f; t < 0.2f; t += Time.fixedDeltaTime)
			{
				Keep();
				Speed((float)Way * Mathf.Max(6f, 52f - t * 260f), 0f);
				if (t > 0.1f)
				{
					Rest(part);
				}
				yield return new WaitForFixedUpdate();
			}
		}
		Guard(on: false);
		Hold(!S.onGround);
		yield return Play("Slash", 0.1f, 13, 14);
	}

	private IEnumerator Spear()
	{
		Hold(floating: true);
		Voice("Slash Antic", always: true);
		Sound("Tele Out");
		Speed(0f, S.onGround ? 34 : 8);
		yield return Play("Tele Out", 0.12f, 0, 4);
		Guard(on: true);
		Sound("Charge");
		Take("Shoot Down");
		Swing("Reach Down", 0.7f, 270f);
		Vector2 way = Towards(Slant(14f, 55f, 90f, 78f));
		for (float t = 0f; t < 0.7f; t += Time.fixedDeltaTime)
		{
			if (S.onGround)
			{
				break;
			}
			Keep();
			Body.linearVelocity = way * Dives(66f);
			yield return new WaitForFixedUpdate();
		}
		Rest("Reach Down");
		Speed(0f, 0f);
		if (!S.onGround)
		{
			Guard(on: false);
			yield return Play("Fall", 0.08f, 0, 1);
			yield break;
		}
		Sound("Stun Land");
		Show("Slam Effect");
		Show("Cast Silk Round");
		Petals("Pt Charge", 0.12f);
		Shake("AverageShake");
		Blast(Feet + Vector2.up * 0.8f, 3.2f, 1.4f);
		yield return Play("Stun Recover", 0.2f);
		Guard(on: false);
		yield return Play("Antic", 0.08f, 1, 2);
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
			return Vanish();
		}
		if (num < 4.5f)
		{
			if (turn % 2 != 0)
			{
				return All();
			}
			return Storm();
		}
		if (turn % 3 != 0)
		{
			if (turn % 3 != 1)
			{
				if (!(num < 9f) || turn % 2 != 0)
				{
					return Pins();
				}
				return Cuts();
			}
			return Weave();
		}
		return Knots();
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

	protected override void End()
	{
		base.End();
		Rest("Slice Effect");
	}
}
