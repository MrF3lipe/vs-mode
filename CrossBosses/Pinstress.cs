using System;
using System.Collections;
using GlobalEnums;
using UnityEngine;

namespace CrossBosses;

internal class Pinstress : Shell
{
	private int turn;

	internal override float DashTime => 0.19f;

	internal override string Glide => "Brolly";

	protected override float Near => 4f;

	protected override Manner Ways => new Manner
	{
		Apart = 5f,
		Rest = 1.2f,
		Longest = 1.8f,
		Bold = 0.35f,
		Enter = AirDash,
		Hop = "Jump"
	};

	protected override void Awake()
	{
		base.Awake();
		Reach("Reach Front", new Vector2(-2.2f, -0.9f), new Vector2(6f, 3.8f));
		Reach("Reach Cross", new Vector2(-1.7f, -0.4f), new Vector2(5.2f, 4.8f));
		Reach("Reach Up", new Vector2(0f, 2f), new Vector2(4.6f, 5.2f));
		Reach("Reach Down", new Vector2(0f, -3f), new Vector2(3.4f, 4.6f));
	}

	protected override string Pose(string hers, HeroControllerStates s, Vector2 speed)
	{
		if (s.dead || Defeat.Now)
		{
			return Defeat.Down ? "Stun Land#3" : "Stun Air#2";
		}
		string result;
		if (hers == "Roar Lock")
		{
			result = "Block 1#3";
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
				result = "Stun Air#2";
			}
			else if (s.dashing || s.backDashing)
			{
				result = "Dash Antic G#9";
			}
			else if (hers.Contains("Bind") || hers.Contains("Needolin"))
			{
				result = "Block 2#3";
			}
			else if (hers.Contains("Taunt") || hers.Contains("Challenge"))
			{
				result = "Flourish";
			}
			else if (s.wallSliding)
			{
				result = "Block 1#5";
			}
			else if (s.onGround)
			{
				if (hers.StartsWith("HardLand"))
				{
					result = "Retreat#6";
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
				result = "Jump";
			}
		}
		return result;
	}

	protected override void Cry()
	{
		if (!Sound("Stun Start"))
		{
			Voice("Block Hit", always: true);
		}
	}

	internal override bool Instead(HeroSounds what)
	{
		switch (what)
		{
		case HeroSounds.JUMP:
		case HeroSounds.WALLJUMP:
			return Sound("Jump");
		case HeroSounds.BACKDASH:
		case HeroSounds.DASH:
			return Sound("Retreat Air");
		case HeroSounds.SOFT_LANDING:
			return Sound("Land");
		default:
			return false;
		}
	}

	internal override void Dashed()
	{
		Petals("Pt Dash", 0.1f);
	}

	internal override void Healing(bool done)
	{
		if (done)
		{
			Show("Sphere Flash");
			Voice("Jump Antic", always: true);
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
				Do(Pogo("A Dash Antic 2", "Dash Attack", (Clip: "Butt Bounce", From: 0, To: 3), (Clip: "Bounce", From: 0, To: 0), (Clip: "Fall", From: 0, To: 1), 84f));
				return;
			}
			break;
		}
		if (Charging)
		{
			Sound("G Dash");
			Show("Dash Effect");
			Petals("Pt Dash", 0.12f);
			Do(Charge("Dash Hit G", 1f, (Clip: "", From: 0, To: 0), (Clip: "Dash Attack", From: 0, To: -1), (Clip: "Dash End", From: 0, To: 3), 32f));
		}
		else if (!S.onGround)
		{
			Do(Slash(-Aloft(), 0.7f));
		}
		else
		{
			int num = Next(4);
			num = ((num <= 0) ? (-1) : (num - 1));
			Do(Slash(num, (num == 2) ? 1.1f : 0.7f));
		}
	}

	private IEnumerator Slash(int n, float power)
	{
		if (n == 2)
		{
			Sound("G Dash");
			Step(0.7f, 0.1f);
			Swing("Reach Cross", power);
			yield return Play("Flourish", 0.13f, 0, 2);
			Rest("Reach Cross");
			yield return Play("Recover", 0.15f);
			yield break;
		}
		Swing("Reach Front", power);
		Fling("Dart", (Vector2)Me.position + new Vector2((float)Way * 0.9f, 0.25f), Slant(8f, -14f, 14f, 0f), 42f, 0.09f, "Dart");
		if (n < 0)
		{
			Sound("A Throw");
			yield return Play("Dart Followup", 0.1f, 6, 7);
			Rest("Reach Front");
			yield return Play("Dart Followup", 0.08f, 8, 9);
		}
		else if (n == 0)
		{
			Sound("Throw");
			yield return Play("Dart Throw", 0.1f, 0, 1);
			Rest("Reach Front");
			yield return Play("Dart Throw", 0.08f, 2, 3);
		}
		else
		{
			Sound("A Rethrow");
			yield return Play("Dart Throw Down Single", 0.1f, 6, 7);
			Rest("Reach Front");
			yield return Play("Dart Throw Down Single", 0.08f, 8, 9);
		}
	}

	private IEnumerator Up()
	{
		Sound("Throw");
		Swing("Reach Up", 0.8f, 90f);
		yield return Play("Flourish", 0.13f, 3, 4);
		Rest("Reach Up");
		yield return Play("Flourish", 0.07f, 5, 5);
	}

	protected override void Skills()
	{
		Pick((Cost: 1, Move: Pins), (Cost: 4, Move: Cross), (Cost: 6, Move: Rain), (Cost: 4, Move: AirDash));
	}

	protected override Func<IEnumerator>? Heavy(int way)
	{
		return Dash;
	}

	private IEnumerator Pins()
	{
		float since = Time.time;
		bool flag = !S.onGround;
		Hold(flag);
		float angle = Slant(24f, -35f, flag ? 60 : 6, (flag && !Alone && Shell.Keys.Down.IsPressed) ? 35 : 0);
		yield return Play("Dart Throw Antic", 0.08f, 3, 5);
		Pin(angle, 0.95f);
		Sound("Throw");
		Voice("Throw");
		yield return Play("Dart Throw", 0.1f, 0, 2);
		IEnumerator s = Longer(since);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		if (!Held || !Pay(1))
		{
			yield return Play("Recover", 0.07f);
			yield break;
		}
		s = Away();
		while (s.MoveNext())
		{
			yield return s.Current;
		}
	}

	private void Pin(float angle, float power)
	{
		Transform transform = Part("Dart");
		if ((object)transform != null)
		{
			Shot.Throw(transform.gameObject, (Vector2)Me.position + new Vector2((float)Way * 0.7f, -0.1f), Towards(angle) * 46f, Vector2.zero, 0.5f, this, power, Blow, "Dart").Along();
		}
	}

	private IEnumerator Dash()
	{
		Hold();
		Voice("G Dash Antic");
		Sound("G Dash Antic");
		yield return Play("Dash Antic G", 0.1f, 6, 9);
		for (int i = 0; i < 2; i++)
		{
			Sound("G Dash");
			Show("Dash Effect");
			Petals("Pt Dash", 0.2f);
			IEnumerator s = Rush("Dash Hit G", "Dash Attack", 72f, 0.17f, 0.38f);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
			Hold();
			if (i == 1)
			{
				break;
			}
			Speed(Way * 7, 0f);
			Voice("Dash Followup Antic1");
			yield return Play("Dash Followup Skid", 0.1f, 1, 4);
			Meet(Foe(16f));
			Sound("Dash Followup Antic2");
			Speed(0f, 0f);
			yield return Play("Dash Followup Antic", 0.09f, 3, 6);
		}
		yield return Play("Dash End", 0.13f, 0, 3);
	}

	private IEnumerator AirDash()
	{
		bool onGround = S.onGround;
		Hold(floating: true);
		if (onGround)
		{
			Sound("Jump");
			Petals("Pt Dash", 0.05f);
		}
		Voice("A Dash Antic 1");
		Sound("A Dash Antic 1");
		Speed(-Way * 5, onGround ? 33 : 4);
		yield return Play("Dash Antic A", 0.12f, 4, 7);
		Sound("A Dash Antic 2");
		Show("ADash Effect");
		IEnumerator s = Fall("Dash Hit", "Dash Attack", Slant(16f, 18f, 82f, 40f), 66f, 1.5f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		if (!S.onGround)
		{
			yield return Play("Fall", 0.08f, 0, 1);
			yield break;
		}
		Sound("A Dash Land");
		Show("Slam Effect Land");
		Petals("Pt Slam", 0.1f);
		Shake("SmallShake");
		yield return Play("Air Dash To Ground Dash", 0.1f, 3, 7);
		Meet(Foe(12f));
		Sound("G Dash");
		Show("Dash Effect");
		s = Rush("Dash Hit G", "Dash Attack", 60f, 0.14f, 0.35f, 2);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		yield return Play("Dash End", 0.12f, 0, 2);
	}

	private IEnumerator Rain()
	{
		bool low = S.onGround;
		Hold(!low);
		GameObject foe = Foe(24f);
		Meet(foe);
		Voice("Brolly Launch Antic", always: true);
		if (low)
		{
			yield return Play("Antic", 0.08f);
		}
		Hold(floating: true);
		Sound("Brolly Launch");
		Sound("Air To Brolly");
		Petals("Pt Dash", 0.12f);
		Show("Retreat Air Effect");
		Look.Play("Brolly");
		Guard(on: true);
		HeroHit.Several pins = new HeroHit.Several
		{
			Most = 5
		};
		float up = (low ? 34 : 26);
		float next = 0.3f;
		int thrown = 0;
		for (float t = 0f; t < 1.05f; t += Time.fixedDeltaTime)
		{
			Keep();
			Speed(foe ? Mathf.Clamp((Shell.Heart(foe).x - Me.position.x) * 5f, -17f, 17f) : ((float)(Way * 6)), up);
			up = Mathf.MoveTowards(up, -1.5f, 95f * Time.fixedDeltaTime);
			if (t > 0.25f)
			{
				Guard(on: false);
			}
			if (t >= next && thrown < 9)
			{
				next += 0.075f;
				Down((float)(thrown * 37 % 60 - 30) * 0.9f, 0.6f, pins);
				if (thrown++ % 2 == 0)
				{
					Sound("Down Throw");
				}
			}
			yield return new WaitForFixedUpdate();
		}
		yield return Play("Brolly End", 0.08f);
	}

	private void Down(float aside, float power, HeroHit.Several? of = null)
	{
		Transform transform = Part("Dart");
		if ((object)transform != null)
		{
			Vector2 vector = Quaternion.Euler(0f, 0f, aside) * Vector2.down;
			Shot shot = Shot.Throw(transform.gameObject, (Vector2)Me.position + Vector2.down * 0.8f, vector * 40f, Vector2.zero, 0.6f, this, power, Blow, "Dart");
			shot.GetComponent<HeroHit>().Of = of;
			shot.Along();
		}
	}

	private IEnumerator Cross()
	{
		bool air = !S.onGround;
		Hold(air);
		if (air)
		{
			Speed(0f, 1.5f);
		}
		Voice("CrossSlash Antic", always: true);
		Sound("CrossSlash Antic");
		Show("Sphere Flash");
		Play("Cross Slash Antic", 0.3f);
		IEnumerator s = Brace(Lasts);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		if ((bool)Struck)
		{
			Voice("Block Hit", always: true);
			Shake("AverageShake");
			Play("Cross Slash Block", 0.14f, 0, 2);
			for (float t = 0f; t < 0.14f; t += Time.fixedDeltaTime)
			{
				Speed((float)(-Way * 20) * (1f - t / 0.14f), 0f);
				yield return new WaitForFixedUpdate();
			}
		}
		Meet(Foe(20f));
		Sound("CrossSlash");
		Voice("CrossSlash");
		Shake("AverageShake");
		float angle = Slant(9f, -30f, air ? 60 : 4, air ? 18 : 0);
		float back = 24f;
		CrossCut(air ? ((Vector2)Me.position + Towards(angle) * 3f) : ((Vector2)(Part("CrossSlash Point")?.position ?? (Me.position + Vector3.right * Way * 1.2f))), angle, 0.95f * Answer, 1.2f * Answer);
		Play("Cross Slash", 0.3f, 0, 3);
		for (float t = 0f; t < 0.32f; t += Time.fixedDeltaTime)
		{
			if (air)
			{
				Keep();
			}
			Speed((float)(-Way) * back, air ? 0f : Body.linearVelocity.y);
			back *= 0.8f;
			yield return new WaitForFixedUpdate();
		}
	}

	private IEnumerator Away()
	{
		float num;
		if (S.onGround)
		{
			Hold();
			Voice("Retreat To Throw");
			Sound("Retreat Air");
			Petals("Pt Dash", 0.1f);
			Play("RetreatToThrow", 0.24f, 0, 6);
			Guard(on: true);
			for (float t = 0f; t < 0.24f; t += Time.fixedDeltaTime)
			{
				Speed((float)(-Way * 32) * (1f - 0.8f * t / 0.24f), Body.linearVelocity.y);
				if (t > 0.14f)
				{
					Guard(on: false);
				}
				yield return new WaitForFixedUpdate();
			}
			Meet(Foe(24f));
			num = Slant(24f, -25f, 6f, 0f);
		}
		else
		{
			Hold(floating: true);
			Voice("Retreat Air Antic");
			Sound("Retreat Air");
			Show("Retreat Air Effect");
			Look.Play("Retreat Air");
			Guard(on: true);
			float t = 26f;
			float up = 13f;
			for (float t2 = 0f; t2 < 0.3f; t2 += Time.fixedDeltaTime)
			{
				Keep();
				Speed((float)(-Way) * t, up);
				t *= 0.95f;
				up--;
				if (t2 > 0.18f)
				{
					Guard(on: false);
				}
				yield return new WaitForFixedUpdate();
			}
			Meet(Foe(24f));
			num = Slant(24f, -10f, 70f, 30f);
		}
		Speed(-Way * 3, S.onGround ? Body.linearVelocity.y : 0f);
		Sound("A Throw");
		Voice("A Throw", always: true);
		for (int i = -1; i <= 1; i++)
		{
			Pin(num + (float)(i * 9), 0.42f);
		}
		yield return Play("Dart Throw", 0.16f, 0, 3);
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
		if (num < 4f && turn % 2 == 0)
		{
			return All();
		}
		if (!(num < 9f) || !(to.y < 2.5f) || turn % 2 != 0)
		{
			if (turn % 3 != 0)
			{
				return Pins();
			}
			return Cross();
		}
		return Dash();
	}

	private IEnumerator All()
	{
		Speed(0f, 0f);
		for (int i = 0; i < 3; i++)
		{
			IEnumerator s = Slash(i, (i == 2) ? 1.1f : 0.7f);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
		}
	}
}
