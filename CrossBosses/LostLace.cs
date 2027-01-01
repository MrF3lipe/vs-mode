using System;
using System.Collections;
using GlobalEnums;
using UnityEngine;

namespace CrossBosses;

internal class LostLace : Shell
{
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
		Apart = 5.5f,
		Rest = 1.5f,
		Longest = 2.1f,
		Bold = 0.35f,
		Out = "Dive In Ground",
		In = "Dive Out Ground",
		Gone = "Dive In 2",
		Came = "Dive Out G",
		Flare = () =>
		{
			Well(Feet);
		}
	};

	protected override void Awake()
	{
		base.Awake();
		Reach("Reach Up", new Vector2(0f, 1.9f), new Vector2(3.8f, 3.4f));
		Reach("Reach Down", new Vector2(0f, -1.7f), new Vector2(2.2f, 3.2f));
		Reach("Reach Whip", new Vector2(6.1f, 0.1f), new Vector2(11.4f, 3f));
	}

	protected override string Pose(string hers, HeroControllerStates s, Vector2 speed)
	{
		if (s.dead || Defeat.Now)
		{
			return Defeat.Down ? "Stun Dark" : "Stun Air Dark";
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
				result = "Stun Air Dark";
			}
			else if (s.dashing || s.backDashing)
			{
				result = "Forward Hop#3";
			}
			else if (hers.Contains("Bind") || hers.Contains("Needolin"))
			{
				result = "Conduct";
			}
			else if (hers.Contains("Taunt") || hers.Contains("Challenge"))
			{
				result = "Laugh";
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
		Petals("Pt MovePetal", 0.15f);
	}

	internal override void Healing(bool done)
	{
		if (done)
		{
			Well(Feet, 0.7f);
			Sound("Dive Out G");
		}
		else
		{
			Voice("Counter Antic", always: true);
		}
	}

	private void Well(Vector2 floor, float size = 1f)
	{
		GameObject gameObject = Place("Splash", floor + Vector2.up * 2.7f * size, 1.5f, "", size);
		if ((object)gameObject != null)
		{
			Animator[] componentsInChildren = gameObject.GetComponentsInChildren<Animator>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].speed = 1.25f;
			}
		}
	}

	private void Erupt(Vector2 floor, float wait, float power, HeroHit.Several of)
	{
		Noise("Tendril:Antic");
		GameObject gameObject = Place("Tendril/tendril antic", floor + Vector2.up * 0.6f, wait + 0.12f);
		if ((object)gameObject != null)
		{
			Animator component = gameObject.GetComponent<Animator>();
			if ((object)component != null && (bool)component)
			{
				component.Play(0, 0, Mathf.Clamp01((1.1f - wait) / 1.35f));
			}
		}
		Shell.Later(wait, () =>
		{
			if ((bool)this)
			{
				GameObject gameObject2 = Place("Tendril/Lost_Lace_tendril_set", floor + Vector2.up * 5f, 1.6f);
				if ((object)gameObject2 != null)
				{
					Animator component2 = gameObject2.GetComponent<Animator>();
					if ((object)component2 != null && (bool)component2)
					{
						component2.Play(0, 0, 0.07f);
						component2.speed = 1.15f;
					}
				}
				Noise("Tendril:Attack");
				if (!(power <= 0f))
				{
					Shake("AverageShake");
					for (int i = 0; i < 2; i++)
					{
						Shell.Later(0.05f + (float)i * 0.15f, () =>
						{
							if ((bool)this)
							{
								Blast(floor + new Vector2(0.4f, 2.2f), new Vector2(4f, 5f), power, of);
							}
						});
					}
				}
			}
		});
	}

	private void Noise(string step)
	{
		Sound(step);
		if (From.Voices.TryGetValue(step, out RandomAudioClipTable value) && (bool)value)
		{
			value.SpawnAndPlayOneShot(null, Me.position, forcePlay: true);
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
				Do(Pogo("Downstab", "Stomp", (Clip: "Evade", From: 1, To: 3), (Clip: "Stomp End", From: 0, To: 3), (Clip: "Fall", From: 0, To: 1)));
				return;
			}
			break;
		}
		if (Charging)
		{
			Sound("ComboSlash 6");
			Voice("ComboSlash 6");
			Petals("Pt SkidPetal", 0.12f);
			Do(Charge("Combo Slash 1", 1f, (Clip: "", From: 0, To: 0), (Clip: "Combo Slash Triple", From: 26, To: 27), (Clip: "Combo Slash Triple", From: 28, To: 31), 26f, 0.14f));
		}
		else if (!S.onGround)
		{
			Do(High(Aloft()));
		}
		else
		{
			Do(Slash(Next()));
		}
	}

	private IEnumerator High(int n)
	{
		string step = ((n == 0) ? "ComboSlash 2" : "ComboSlash 4");
		string part = ((n == 0) ? "Combo Slash 1" : "Combo Slash 2");
		int first = ((n == 0) ? 14 : 20);
		Petals("Pt MovePetal", 0.1f);
		Sound(step);
		Voice(step);
		Swing(part, 0.7f);
		yield return Play("Combo Slash Triple", 0.12f, first, first + 1);
		Rest(part);
		yield return Play("Combo Slash Triple", 0.07f, first + 2, first + 3);
	}

	private IEnumerator Slash(int number)
	{
		string text;
		switch (number)
		{
		case 2:
			Sound("Charge");
			Voice("ComboSlash 6");
			Show("Dash Burst");
			Petals("Pt MovePetal", 0.1f);
			Step(1.2f, 0.1f);
			Swing("Charge Hit", 1.1f);
			yield return Play("Charge Strike", 0.1f, 0, 1);
			Rest("Charge Hit");
			yield return Play("Charge Strike", 0.16f, 2, 3);
			yield break;
		default:
			text = "Combo Strike 2";
			break;
		case 0:
			text = "Combo Strike 1";
			break;
		}
		string clip = text;
		string part = ((number == 0) ? "Combo Slash 1" : "Combo Slash 2");
		string step = ((number == 0) ? "Quick Slash 1" : "ComboSlash 4");
		if (number == 0)
		{
			yield return Play("Quick Slash", 0.03f, 1, 1);
		}
		Sound(step);
		Voice(step);
		Petals("Pt MovePetal", 0.1f);
		Swing(part, 0.7f);
		yield return Play(clip, 0.1f, 0, 1);
		Rest(part);
		yield return Play(clip, 0.11f, 2, 4);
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

	protected override void Skills()
	{
		Pick((Cost: 1, Move: Dive), (Cost: 4, Move: Whip), (Cost: 6, Move: Fountain), (Cost: 4, Move: S.onGround ? new Func<IEnumerator>(Summon) : new Func<IEnumerator>(Plunge)));
	}

	protected override Func<IEnumerator>? Heavy(int way)
	{
		return Surge;
	}

	private IEnumerator Surge()
	{
		bool low = S.onGround;
		Hold(floating: true);
		Meet(Foe(16f));
		float lean = (low ? 0f : Slant(16f, -25f, 45f, 0f));
		Voice("Charge Antic", always: true);
		Sound("Charge Antic");
		yield return Play("Charge Antic", 0.1f, 1, 3);
		Sound("Charge");
		Show("Dash Burst");
		Petals("Pt Charge Wake", 0.2f);
		if (low)
		{
			Show("Lost_Lace_Wake", 0.45f);
		}
		IEnumerator s = Rush("Charge Hit", "Charge", 70f, 0.2f, 0.56f, 3, lean);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		Rest("Lost_Lace_Wake");
		Petals("Pt SkidPetal", 0.12f);
		yield return Play("Charge Strike", 0.17f, 1, 3);
	}

	private IEnumerator Dive()
	{
		float since = Time.time;
		Hold(floating: true);
		GameObject foe = Foe(20f);
		Meet(foe);
		if (S.onGround)
		{
			Sound("Dive In 1");
			yield return Play("Dive In Ground", 0.13f, 1, 4);
		}
		else
		{
			Sound("Downstab");
			Guard(on: true);
			Take("Stomp");
			for (float t = 0f; t < 0.6f; t += Time.fixedDeltaTime)
			{
				if (S.onGround)
				{
					break;
				}
				Keep();
				Speed(0f, -62f);
				yield return new WaitForFixedUpdate();
			}
			Speed(0f, 0f);
			if (!S.onGround)
			{
				Guard(on: false);
				yield return Play("Fall", 0.08f, 0, 1);
				yield break;
			}
		}
		int i = 0;
		while (true)
		{
			Sound("Dive In 2");
			Well(Feet);
			Guard(on: true);
			Hide(on: true);
			float t;
			for (t = 0f; t < 0.15f; t += Time.fixedDeltaTime)
			{
				Keep();
				Speed(0f, 0f);
				yield return new WaitForFixedUpdate();
			}
			Vector2 to = Beside(20f, 0.6f, i > 0, 0f, out foe);
			Leap(to);
			Meet(foe);
			Hide(on: false);
			Sound((i == 0) ? "Dive Out G" : "Dive Out A");
			Voice("ComboSlash 2");
			Well(Feet);
			Shake("SmallShake");
			Blast(Feet + new Vector2((float)Way * 1.4f, 2.2f), new Vector2(4.6f, 4.6f), (i == 0) ? 0.85f : 0.8f);
			Look.Play("Dive Out Air");
			t = 0f;
			float up = 17f;
			for (; t < 0.15f; t += Time.fixedDeltaTime)
			{
				Keep();
				Speed(0f, up);
				up *= 0.8f;
				yield return new WaitForFixedUpdate();
			}
			if (i == 0)
			{
				IEnumerator s = Longer(since);
				while (s.MoveNext())
				{
					yield return s.Current;
				}
			}
			if (i > 0 || !Held || Alone || !Pay(1))
			{
				break;
			}
			Take("Stomp");
			for (up = 0f; up < 0.2f; up += Time.fixedDeltaTime)
			{
				if (S.onGround)
				{
					break;
				}
				Keep();
				Speed(0f, -50f);
				yield return new WaitForFixedUpdate();
			}
			i++;
		}
		Guard(on: false);
		Speed(0f, 0f);
		yield return Play("Dive Out Ground", 0.1f, 2, 3);
	}

	private IEnumerator Whip()
	{
		bool low = S.onGround;
		string way = (low ? "G" : "A");
		string arm = "Whip Attack " + way;
		Hold(!low);
		GameObject foe = Foe(16f);
		Meet(foe);
		Voice("Tendril " + way + " Antic", always: true);
		Sound("Tendril " + way + " Antic");
		Play("Tendril Whip " + way, 0.2f, 2, low ? 8 : 7);
		for (float t = 0f; t < 0.2f; t += Time.fixedDeltaTime)
		{
			if (low)
			{
				Speed(Way * ((!foe || !(Mathf.Abs(Shell.Heart(foe).x - Me.position.x) < Shell.Girth(foe) + 2.4f)) ? 11 : 0), Body.linearVelocity.y);
			}
			else
			{
				Keep();
				Speed(0f, 1f);
			}
			yield return new WaitForFixedUpdate();
		}
		float num = (low ? 0f : Slant(14f, 0f, 75f, 38f));
		string[] array = new string[2] { arm, "Reach Whip" };
		foreach (string path in array)
		{
			Transform transform = Part(path);
			if ((object)transform != null)
			{
				transform.localRotation = Quaternion.Euler(0f, 0f, 0f - num);
			}
		}
		Show(arm, 0.6f);
		Shake("AverageShake");
		Look.PlayFromFrame("Tendril Whip " + way, low ? 9 : 10);
		IEnumerator s = Many("Reach Whip", 3, 0.6f, 0.13f, () =>
		{
			if (!low)
			{
				Keep();
			}
			Speed(0f, low ? Body.linearVelocity.y : 0f);
		});
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		yield return new WaitForSeconds(0.06f);
		Rest(arm);
		if (low)
		{
			yield return Play("Tendril Whip End G", 0.13f);
		}
		else
		{
			yield return Play("Tendril Whip End A", 0.2f, 0, 5);
		}
	}

	private IEnumerator Fountain()
	{
		bool low = S.onGround;
		Hold(floating: true);
		Speed(0f, (!low) ? 2 : 0);
		GameObject foe = Foe(22f);
		Meet(foe);
		Voice("Vomit Antic", always: true);
		yield return Play("Cast Roar", 0.2f, 0, 3);
		Speed(0f, 0f);
		Sound("Vomit Start");
		Show("Vomit Antic Effect", 0.75f);
		Look.PlayFromFrame("Cast Roar", 5);
		for (float t = 0f; t < 0.12f; t += Time.fixedDeltaTime)
		{
			Keep();
			Speed(0f, 0f);
			yield return new WaitForFixedUpdate();
		}
		HeroHit.Several of = new HeroHit.Several
		{
			Most = 4
		};
		float[] aside = new float[4] { 0f, 1.1f, -0.9f, 0.4f };
		for (int n = 0; n < 4; n++)
		{
			Sound("Vomit Fire");
			Show("Vomit Spit Effect");
			Shake("SmallShake");
			Vector2 vector = (Vector2)Me.position + Vector2.up * 1.6f;
			Vector2 vector2 = (((bool)foe && foe.activeInHierarchy) ? Shell.Heart(foe) : (vector + new Vector2(Way * 7, -2f)));
			float num = vector2.y - vector.y;
			float num2 = Mathf.Max((low ? 26 : 20) + 2 * n, (num > 0f) ? Mathf.Sqrt(124f * (num + 1.2f)) : 0f);
			float num3 = (num2 + Mathf.Sqrt(num2 * num2 - 124f * num)) / 62f;
			float x = (vector2.x - vector.x + aside[n]) / num3;
			Glob(vector, new Vector2(x, num2), of);
			Glob(vector, new Vector2((float)(-Way) * (2.5f + 6.5f * (float)n), num2), of);
			for (float t = 0f; t < 0.1f; t += Time.fixedDeltaTime)
			{
				Keep();
				Speed(0f, 0f);
				yield return new WaitForFixedUpdate();
			}
		}
		Rest("Vomit Antic Effect");
		Sound("Vomit End");
		yield return Play("Cast Roar End", 0.22f, 0, 5);
		void Glob(Vector2 from, Vector2 speed, HeroHit.Several all)
		{
			Transform transform = Part("Glob");
			if ((object)transform != null)
			{
				Shot shot = Shot.Throw(transform.gameObject, from, speed, Vector2.down * 62f, 2.4f, this, 0.72f, Blow);
				shot.Stops = true;
				shot.Girth = 0.4f;
				HeroHit component = shot.GetComponent<HeroHit>();
				if ((object)component != null)
				{
					component.Of = all;
				}
				shot.Ends = (Vector2 where) =>
				{
					if ((bool)this)
					{
						Noise("Glob:Land");
						Sound("Glob:Break");
						Place("Splash", where + Vector2.up * 0.6f, 0.8f, "", 0.4f);
						Blast(where, 1.3f, 0.3f, all);
					}
				};
			}
		}
	}

	private IEnumerator Summon()
	{
		Hold();
		Speed(0f, 0f);
		GameObject foe = Foe(22f);
		Meet(foe);
		Voice("Summon Antic", always: true);
		yield return Play("Tendril Summon", 0.12f, 1, 2);
		Sound("Summon Thwip");
		Play("Tendril Summon", 0.26f, 3, 9);
		Vector2 vector = (foe ? Shell.Heart(foe) : (Feet + new Vector2(Way * 6, 1f)));
		HeroHit.Several of = new HeroHit.Several
		{
			Most = 2
		};
		Vector2? vector2 = Shell.Floor(Feet, vector.x, 14f);
		if (vector2.HasValue)
		{
			Vector2 below = vector2.GetValueOrDefault();
			Erupt(below, 0.3f, 0.85f, of);
		}
		for (int i = -1; i < 2; i += 2)
		{
			for (int j = 1; j < 3; j++)
			{
				vector2 = Shell.Floor(Feet, vector.x + (float)i * 5.2f * (float)j);
				if (vector2.HasValue)
				{
					Vector2 valueOrDefault = vector2.GetValueOrDefault();
					Erupt(valueOrDefault, 0.3f + (float)j * 0.12f, 0.85f, of);
				}
			}
		}
		yield return new WaitForSeconds(0.26f);
		yield return Play("Tendril Summon", 0.2f, 10, 13);
	}

	private IEnumerator Plunge()
	{
		Hold(floating: true);
		Meet(Foe(14f));
		Speed(0f, 6f);
		Voice("Downstab", always: true);
		yield return Play("Downstab Antic Q", 0.11f, 2, 4);
		Meet(Foe(14f));
		Sound("Downstab");
		Show("AirDash Burst");
		IEnumerator s = Fall("Downstab Hit", "Downstab", Slant(16f, 38f, 86f, 60f), 64f, 0.8f, 50f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		if (!S.onGround)
		{
			yield return Play("Fall", 0.08f, 0, 1);
			yield break;
		}
		Shake("AverageShake");
		Sound("Splash In");
		Well(Feet);
		Petals("Pt SkidPetal", 0.2f);
		HeroHit.Several of = new HeroHit.Several
		{
			Most = 2
		};
		Vector2 from = Feet;
		Look.Play("Downstab End");
		for (int i = 0; i < 2; i++)
		{
			int m = i;
			Shell.Later(0.05f + (float)i * 0.13f, () =>
			{
				if ((bool)this)
				{
					for (int j = -1; j < 2; j += 2)
					{
						Vector2? vector = Shell.Floor(from, from.x + (float)j * (1.6f + (float)(3 * m)));
						if (vector.HasValue)
						{
							Vector2 valueOrDefault = vector.GetValueOrDefault();
							Place("Wake", valueOrDefault + Vector2.up * 0.26f, 0.9f);
							Blast(valueOrDefault + Vector2.up * 1.9f, new Vector2(3.4f, 4f), 0.55f, of);
						}
					}
				}
			});
		}
		yield return Play("Downstab End", 0.2f, 0, 3);
	}

	protected override IEnumerator? Arrive()
	{
		return Emerge();
	}

	private IEnumerator Emerge()
	{
		Hold(floating: true);
		Hide(on: true);
		Leap(Beside(40f, 1f, behind: false, 0f, out GameObject foe));
		Meet(foe);
		yield return new WaitForSeconds(0.2f);
		Hide(on: false);
		Well(Feet);
		Sound("Dive Out A");
		Voice("Death Pose", always: true);
		Blast(Feet + new Vector2((float)Way * 1.4f, 2.2f), new Vector2(4.6f, 4.6f), 0.8f);
		yield return Play("Dive Out Air", 0.24f);
		yield return Play("Laugh", 0.3f);
	}

	protected override IEnumerator? Help(Vector2 to, bool ground, GameObject foe)
	{
		float num = Mathf.Abs(to.x);
		if (!ground || num > 18f)
		{
			return null;
		}
		turn++;
		if (to.y > 4f)
		{
			if (turn % 2 != 0)
			{
				return Summon();
			}
			return Fountain();
		}
		if (num < 4f && turn % 2 == 0)
		{
			return All();
		}
		return (turn % 4) switch
		{
			0 => Summon(), 
			1 => (num < 11f) ? Whip() : Dive(), 
			2 => Dive(), 
			_ => (turn % 8 == 3) ? Fountain() : ((num < 13f) ? Surge() : Dive()), 
		};
	}

	private IEnumerator All()
	{
		Speed(0f, 0f);
		for (int i = 0; i < 3; i++)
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
		Rest("Whip Attack G");
		Rest("Whip Attack A");
		Rest("Lost_Lace_Wake");
		Rest("Vomit Antic Effect");
	}
}
