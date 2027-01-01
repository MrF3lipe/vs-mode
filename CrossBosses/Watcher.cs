using System;
using System.Collections;
using GlobalEnums;
using UnityEngine;

namespace CrossBosses;

internal class Watcher : Shell
{
	private AudioSource? steps;

	private int turn;

	protected override float Steps => 9.5f;

	protected override float Runs => 10.2f;

	internal override float DashTime => 0.19f;

	protected override float Near => 3.8f;

	protected override Manner Ways => new Manner
	{
		Apart = 3.8f,
		Rest = 1.3f,
		Longest = 2f,
		Bold = 0.6f,
		Enter = Slam,
		Aside = 3f,
		Leave = Sink
	};

	protected override void Awake()
	{
		base.Awake();
		steps = Part("Audio Loop Run")?.GetComponent<AudioSource>();
		Reach("Reach Down", new Vector2(-0.6f, -2.4f), new Vector2(3.8f, 3.8f));
	}

	protected override string Pose(string hers, HeroControllerStates s, Vector2 speed)
	{
		string text;
		if (s.dead || Defeat.Now)
		{
			text = (Defeat.Down ? "Stun Land#3" : "Stun Air");
		}
		else
		{
			string text2;
			if (hers == "Roar Lock")
			{
				text2 = "Block";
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
				else if (s.dashing || s.backDashing)
				{
					text2 = "Run#2";
				}
				else if (hers.Contains("Bind") || hers.Contains("Needolin"))
				{
					text2 = "Sing";
				}
				else if (hers.Contains("Taunt") || hers.Contains("Challenge"))
				{
					text2 = "Roar";
				}
				else if (s.wallSliding)
				{
					text2 = "Evade#1";
				}
				else if (s.onGround)
				{
					if (hers.StartsWith("HardLand"))
					{
						text2 = "Recover#1";
					}
					else if (Mathf.Abs(speed.x) > 1f)
					{
						text2 = "Run";
					}
					else
					{
						text2 = (hers.StartsWith("Land") ? "Dash End" : "Idle");
					}
				}
				else
				{
					text2 = ((speed.y > 1.5f) ? "Jump" : "Fall");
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

	private void OnDisable()
	{
		if ((bool)steps)
		{
			steps.Stop();
		}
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
			return Sound("Jump Away Launch");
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
		Show("Dash Burst");
		Petals("Pt Evade", 0.1f);
	}

	internal override void Healing(bool done)
	{
		if (done)
		{
			Petals("Pt Evade", 0.1f);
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
				Do(Pogo("Jump Slash New", "Jump Slash#4", (Clip: "Jump", From: 0, To: 2), (Clip: "Dash End", From: 0, To: 1), (Clip: "Fall", From: 0, To: 1), 48f));
				return;
			}
			break;
		}
		if (Charging)
		{
			Voice("Slash Combo 1");
			Sound("Slash Combo 5");
			Petals("Pt Dash", 0.1f);
			Do(Charge("ComboSlash Hit 4", 1f, (Clip: "Overhead Slash 1", From: 3, To: 3), (Clip: "Overhead Slash 2", From: 0, To: 1), (Clip: "Overhead Slash 3", From: 0, To: 0), 28f, 0.16f));
		}
		else if (!S.onGround)
		{
			Do((Aloft() == 0) ? High() : Across(0.7f));
		}
		else
		{
			Do(Blow(Next()));
		}
	}

	private IEnumerator High(float power = 0.7f)
	{
		Sound("Jump Slash New");
		Swing("ComboSlash Hit 9", power);
		yield return Play("Jump Slash", 0.13f, 1, 3);
		Rest("ComboSlash Hit 9");
		yield return Play("Jump Slash", 0.07f, 4, 4);
	}

	private new IEnumerator Blow(int n)
	{
		switch (n)
		{
		case 0:
			Sound("Slash Combo 9");
			Voice("Slash Combo 1");
			Swing("ComboSlash Hit 9", 0.7f);
			yield return Play("Overhead Slash 2", 0.11f);
			Rest("ComboSlash Hit 9");
			yield return Play("Overhead Slash 3", 0.08f);
			break;
		case 1:
			Sound("Uppercut 1");
			Voice("Slash Combo 5");
			Swing("Uppercut Hit 1", "Uppercut Hit 2", 0.7f);
			yield return Play("Uppercut", 0.12f, 1, 4);
			Rest("Uppercut Hit 1");
			Rest("Uppercut Hit 2");
			yield return Play("Uppercut", 0.08f, 5, 5);
			break;
		default:
		{
			yield return Play("Forward Slash 1", 0.05f, 4, 5);
			Step(0.8f, 0.1f);
			IEnumerator s = Across(1.1f);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
			break;
		}
		}
	}

	private IEnumerator Across(float power)
	{
		Sound("F Slash 2");
		Voice("Slash Combo 9");
		Swing("ComboSlash Hit 4", "ComboSlash Hit 5", power);
		yield return Play("Forward Slash 2", 0.12f);
		Rest("ComboSlash Hit 4");
		Rest("ComboSlash Hit 5");
		yield return Play("Forward Slash 3", (power > 1f) ? 0.17f : 0.07f, 0, (power > 1f) ? 1 : 0);
	}

	private IEnumerator Cut(int n, float power = 0f)
	{
		switch (n)
		{
		case 0:
			Sound("Slash Combo 1");
			Voice("Slash Combo 1");
			yield return Play("Slash Combo", 0.03f, 0, 0);
			Swing("ComboSlash Hit 3", (power > 0f) ? power : 0.7f);
			yield return Play("Slash Combo", 0.09f, 1, 2);
			Rest("ComboSlash Hit 3");
			yield return Play("Slash Combo", 0.08f, 3, 4);
			yield break;
		case 1:
			Sound("Slash Combo 5");
			Voice("Slash Combo 5");
			Swing("ComboSlash Hit 4", "ComboSlash Hit 5", (power > 0f) ? power : 0.7f);
			yield return Play("Slash Combo", 0.12f, 11, 13);
			Rest("ComboSlash Hit 4");
			Rest("ComboSlash Hit 5");
			yield return Play("Slash Combo", 0.08f, 14, 15);
			yield break;
		}
		Sound("Slash Combo 9");
		Voice("Slash Combo 9");
		yield return Play("Slash Combo", 0.05f, 16, 17);
		Swing("ComboSlash Hit 9", (power > 0f) ? power : 1.1f);
		yield return Play("Slash Combo", 0.07f, 18, 19);
		if (S.onGround)
		{
			Sound("Slash Sand Impact?");
			Show("Slam Effect");
			Petals("Pt SwordSlam", 0.06f);
		}
		Rest("ComboSlash Hit 9");
		yield return Play("Slash Combo", 0.18f, 20, 24);
	}

	private IEnumerator Up()
	{
		Sound("Slash Combo 9");
		Swing("ComboSlash Hit 8", 0.8f, 90f);
		yield return Play("Overhead Slash 2", 0.13f, 0, 1);
		Rest("ComboSlash Hit 8");
		yield return Play("Uppercut", 0.07f, 5, 5);
	}

	protected override void Skills()
	{
		Pick((Cost: 1, Move: Approach), (Cost: 4, Move: S.onGround ? new Func<IEnumerator>(Whole) : new Func<IEnumerator>(Cuts)), (Cost: 6, Move: Rise), (Cost: 4, Move: S.onGround ? new Func<IEnumerator>(Dig) : new Func<IEnumerator>(Slam)));
	}

	protected override Func<IEnumerator>? Heavy(int way)
	{
		return Through;
	}

	private void Spout(Vector2 at, float size, float power, HeroHit.Several? of = null, string which = "sand_burst_effect_uppercut")
	{
		Place(which, at + Vector2.up * 0.2f, 2.2f, "", Alone ? (size * 0.45f) : size);
		Blast(at + Vector2.up * 2.6f * size, 2.6f * size, power, of, 0.16f);
		Shake("SmallShake");
	}

	private IEnumerator Approach()
	{
		float since = Time.time;
		float angle = (S.onGround ? 0f : Slant(18f, -25f, 50f, 0f));
		bool flag = !S.onGround;
		Hold(floating: true);
		GameObject foe = Foe(18f);
		Meet(foe);
		Sound("Dash To Antic");
		Sound("Evade");
		Voice("Dash To Antic");
		Show("Dash Burst");
		Petals("Pt Dash", 0.2f);
		Guard(on: true);
		Take(flag ? "Run#2" : "Run");
		Tilt(angle);
		Vector2 way = Towards(angle);
		float on = 64f;
		for (float t = 0f; t < 0.2f; t += Time.fixedDeltaTime)
		{
			Keep();
			if ((bool)foe && (Shell.Heart(foe).x - Me.position.x) * (float)Way < Shell.Girth(foe) + 2.4f)
			{
				break;
			}
			Body.linearVelocity = way * on;
			on *= 0.96f;
			yield return new WaitForFixedUpdate();
		}
		Guard(on: false);
		Tilt(0f);
		Hold(!S.onGround);
		Speed(Way * 5, 0f);
		IEnumerator s = (S.onGround ? Cut(0, 0.95f) : High(0.95f));
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		s = Longer(since);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		if (!Held || !Pay(1))
		{
			yield break;
		}
		Meet(foe);
		if (!foe)
		{
			Hold(!S.onGround);
			Speed(Way * 9, 0f);
			s = Across(0.9f);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
			yield break;
		}
		Hold(floating: true);
		Guard(on: true);
		Sound("Evade");
		Show("Dash Burst");
		Petals("Pt Dash", 0.15f);
		Take("Run#2");
		float past = Mathf.Abs(Shell.Heart(foe).x - Me.position.x) + Shell.Girth(foe) + 2.2f;
		for (float t = 0f; t < 0.14f; t += Time.fixedDeltaTime)
		{
			Keep();
			Speed((float)Way * past / 0.14f, 0f);
			yield return new WaitForFixedUpdate();
		}
		Guard(on: false);
		Hold(!S.onGround);
		Meet(foe);
		Sound("Slash Combo 9");
		Voice("Slash Combo 9", always: true);
		Speed(Way * 6, 0f);
		yield return Play("Slash Combo Switchup", 0.04f, 7, 7);
		Swing("ComboSlash Hit 9", 1.05f);
		yield return Play("Slash Combo Switchup", 0.14f, 8, 11);
		Rest("ComboSlash Hit 9");
		yield return Play("Slash Combo Switchup", 0.1f, 12, 13);
	}

	private IEnumerator Whole()
	{
		Hold();
		Meet(Foe(12f));
		Voice("Slash Combo Antic", always: true);
		Sound("Slash Combo Antic");
		Play("Slash Combo Antic Q", 0.14f, 0, 5);
		IEnumerator s = Brace(Lasts);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		if ((bool)Struck)
		{
			Caught();
		}
		Petals("Pt Dash", 0.1f);
		GameObject foe = Foe(9f);
		for (int i = 0; i < 3; i++)
		{
			Hold(floating: true);
			Guard(on: true);
			float step = 0.09f;
			for (float t = 0f; t < step; t += Time.fixedDeltaTime)
			{
				if (t < 0.01f)
				{
					Play("Slash Combo", step, i switch
					{
						1 => 9, 
						0 => 0, 
						_ => 15, 
					}, i switch
					{
						1 => 10, 
						0 => 0, 
						_ => 16, 
					});
				}
				if ((bool)foe)
				{
					Cling(foe, 1.6f, 44f, up: false);
				}
				else
				{
					Keep();
					Speed(Way * 20, 0f);
				}
				yield return new WaitForFixedUpdate();
			}
			Guard(on: false);
			Speed(Way * 3, 0f);
			s = Cut(i, i switch
			{
				1 => 0.62f, 
				2 => 1f, 
				_ => 0.6f, 
			} * Answer);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
			if (i < 2)
			{
				Meet(foe);
			}
		}
		yield return Play("Slash Combo", 0.16f, 30, 33);
	}

	private IEnumerator Cuts()
	{
		Hold(floating: true);
		GameObject foe = Foe(9f);
		Meet(foe);
		Guard(on: true);
		Voice("Slash Combo Antic Q", always: true);
		yield return Play("Jump Slash", 0.05f, 0, 0);
		for (int i = 0; i < 3; i++)
		{
			Sound(i switch
			{
				2 => "Slash Combo 9", 
				1 => "Slash Combo 5", 
				_ => "Slash Combo 1", 
			});
			string part = i switch
			{
				2 => "ComboSlash Hit 9", 
				1 => "ComboSlash Hit 4", 
				_ => "ComboSlash Hit 3", 
			};
			Swing(part, (i == 2) ? 1.05f : 0.55f, (i == 2) ? new float?(270f) : ((float?)null));
			switch (i)
			{
			case 1:
				Play("Slash Combo", 0.13f, 11, 13);
				break;
			case 2:
				Play("Slash Combo Switchup", 0.16f, 8, 11);
				break;
			default:
				Play("Overhead Slash 2", 0.13f);
				break;
			}
			for (float t = 0f; t < 0.13f; t += Time.fixedDeltaTime)
			{
				if ((bool)foe)
				{
					Cling(foe, 1.2f, 36f, up: true);
				}
				else
				{
					Keep();
					Speed(Way * 14, 0f);
				}
				yield return new WaitForFixedUpdate();
			}
			Rest(part);
		}
		Guard(on: false);
		Speed(-Way * 3, 8f);
		yield return Play("Jump", 0.1f);
	}

	private IEnumerator Slam()
	{
		Hold(floating: true);
		Voice("Jump Slash Antic", always: true);
		Speed(0f, 9f);
		yield return Play("Jump", 0.12f);
		Speed(0f, 0f);
		Sound("Jump Slash New");
		Guard(on: true);
		yield return Play("Jump Slash", 0.05f, 0, 1);
		Take("Jump Slash#4");
		Tilt(25f);
		Swing("ComboSlash Hit 9", 0.6f, 270f);
		Vector2 way = Towards(Slant(14f, 55f, 88f, 70f));
		for (float t = 0f; t < 0.7f; t += Time.fixedDeltaTime)
		{
			if (S.onGround)
			{
				break;
			}
			Keep();
			Body.linearVelocity = way * Dives(56f);
			yield return new WaitForFixedUpdate();
		}
		Rest("ComboSlash Hit 9");
		Tilt(0f);
		Speed(0f, 0f);
		if (!S.onGround)
		{
			Guard(on: false);
			yield return Play("Fall", 0.08f, 0, 1);
			yield break;
		}
		Sound("Slash Sand Impact?");
		Show("Slam Effect");
		Petals("Pt SwordSlam", 0.1f);
		Shake("AverageShake");
		Take("Slash Combo#9");
		Play("Slash Combo", 0.3f, 20, 29);
		HeroHit.Several of = new HeroHit.Several
		{
			Most = 1
		};
		Vector2 feet = Feet;
		Guard(on: false);
		Spout(feet, 0.6f, 1.5f, of);
		if (!Alone)
		{
			int[] array = new int[2] { -1, 1 };
			foreach (int num in array)
			{
				Vector2? vector = Shell.Floor(feet, feet.x + (float)(num * 3));
				if (vector.HasValue)
				{
					Vector2 valueOrDefault = vector.GetValueOrDefault();
					Spout(valueOrDefault, 0.3f, 1.5f, of);
				}
			}
		}
		yield return new WaitForSeconds(0.24f);
		yield return Play("Slash Combo", 0.12f, 30, 33);
	}

	private IEnumerator Sink()
	{
		Hold();
		Voice("Dig In 1", always: true);
		Sound("Dig In 1");
		Play("Dig In", 0.24f);
		yield return new WaitForSeconds(0.2f);
		Sound("Dig In 2");
		Place("sand_burst_effect_in", Feet + Vector2.up * 0.2f, 2f, "", 0.45f);
		yield return new WaitForSeconds(0.16f);
		Hide(on: true);
		yield return new WaitForSeconds(0.3f);
	}

	private IEnumerator Dig()
	{
		Hold(floating: true);
		_ = (Vector2)Me.position;
		Voice("Dig In 1", always: true);
		Sound("Dig In 1");
		if (!S.onGround)
		{
			for (float t = 0f; t < 0.5f; t += Time.fixedDeltaTime)
			{
				if (S.onGround)
				{
					break;
				}
				Take("Fall");
				Keep();
				Speed(0f, -50f);
				yield return new WaitForFixedUpdate();
			}
		}
		Hold(floating: true);
		Play("Dig In", 0.22f);
		yield return new WaitForSeconds(0.11f);
		Sound("Dig In 2");
		Place("sand_burst_effect_in", Feet + Vector2.up * 0.2f, 2f, "", Alone ? 0.45f : 0.8f);
		Guard(on: true);
		yield return new WaitForSeconds(0.11f);
		Hide(on: true);
		Vector2 from = Me.position;
		float x = from.x + (float)(Way * 6);
		GameObject foe = null;
		for (float t = 0f; t < 0.26f; t += Time.deltaTime)
		{
			GameObject gameObject = Foe(40f);
			if ((object)gameObject != null && Mathf.Abs(gameObject.transform.position.x - from.x) < 18f)
			{
				foe = gameObject;
				x = gameObject.transform.position.x - (float)Way * 0.8f;
			}
			Speed(0f, 0f);
			yield return null;
		}
		Vector2 spot = Shell.Ground(from, x);
		Leap(new Vector2(spot.x, spot.y + Height + 0.05f));
		Meet(foe);
		Petals("Pt DigOut Antic", 0.15f);
		Sound("Dig Out Antic");
		Shake("SmallShake");
		yield return new WaitForSeconds(0.13f);
		Hide(on: false);
		Voice("Uppercut 1", always: true);
		Sound("Uppercut 1");
		Sound("Dig Out 1");
		Place("sand_burst_effect_out", spot + Vector2.up * 0.2f, 2.4f, "", Alone ? 0.45f : 0.9f);
		Blast(spot + Vector2.up * 2.6f, 3f, 1f, null, 0.2f);
		Swing("Uppercut Hit 2", 1.15f, 90f);
		Shake("AverageShake");
		Play("Uppercut", 0.26f, 1, 5);
		float up = 40f;
		for (float t = 0f; t < 0.24f; t += Time.fixedDeltaTime)
		{
			Keep();
			Speed(Way * 3, up);
			up *= 0.86f;
			if (t > 0.14f)
			{
				Rest("Uppercut Hit 2");
			}
			yield return new WaitForFixedUpdate();
		}
		Guard(on: false);
		Speed(0f, 2f);
		yield return Play("Uppercut", 0.14f, 6, 11);
	}

	private void Caught()
	{
		Slow(0.22f, 0.3f);
		Sound("Blocked Hit");
		Voice("Blocked Hit", always: true);
		Shake("EnemyKillShake");
	}

	private IEnumerator Through()
	{
		Hold(!S.onGround);
		Meet(Foe(16f));
		Sound("Evade");
		Show("Dash Burst");
		Petals("Pt Evade", 0.1f);
		Play("Evade", 0.17f);
		float since = Time.time;
		IEnumerator s = Brace(0.17f, () =>
		{
			Speed((float)(-Way * 24) * (1f - (Time.time - since) / 0.17f), S.onGround ? Body.linearVelocity.y : 0f);
		});
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		if ((bool)Struck)
		{
			Caught();
			yield return Play("Block Hit", 0.1f, 0, 1);
		}
		Hold(floating: true);
		Sound("F Slash Antic");
		Voice("F Slash Antic", always: true);
		yield return Play("Forward Slash 1", 0.09f, 3, 5);
		Sound("F Slash 2");
		Show("Dash Burst");
		Petals("Pt Dash", 0.15f);
		Shake("AverageShake");
		s = Rush("ComboSlash Hit 4", "Forward Slash 2", 70f, 0.2f, 0.68f * Answer);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		Hold(!S.onGround);
		Speed(Way * 7, 0f);
		yield return Play("Forward Slash 3", 0.16f);
	}

	private IEnumerator Rise()
	{
		bool low = S.onGround;
		Hold(!low);
		Meet(Foe(12f));
		Voice("Uppercut Antic", always: true);
		Sound("Uppercut Antic");
		Play("Uppercut Antic Q", 0.14f, 1, 4);
		IEnumerator s = Brace(Lasts);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		if ((bool)Struck)
		{
			Caught();
		}
		Hold(floating: true);
		Sound("Uppercut 1");
		Voice("Uppercut 1", always: true);
		if (low)
		{
			Place("sand_burst_effect_uppercut", Feet + new Vector2((float)Way * 1.4f, 0.2f), 2.2f, "", 0.9f);
			Petals("Pt SwordSlam", 0.08f);
		}
		Shake("AverageShake");
		Guard(on: true);
		GameObject met = null;
		HeroHit heroHit = Swing("Uppercut Hit 1", 1.2f * Answer);
		if ((object)heroHit != null)
		{
			Action<GameObject> first = heroHit.OnHit;
			heroHit.OnHit = (GameObject who) =>
			{
				met = who;
				first?.Invoke(who);
			};
		}
		Play("Uppercut", 0.24f, 0, 5);
		float on = 62f;
		float up = 62f;
		bool second = false;
		for (float t = 0f; t < 0.26f; t += Time.fixedDeltaTime)
		{
			Keep();
			Speed((float)Way * on, up);
			on *= 0.8f;
			up *= 0.86f;
			if (t > 0.09f && !second)
			{
				second = true;
				Rest("Uppercut Hit 1");
				HeroHit heroHit2 = Swing("Uppercut Hit 2", 1.5f * Answer, 90f);
				if ((object)heroHit2 != null)
				{
					heroHit2.Except = met;
				}
				if ((bool)met)
				{
					StartCoroutine(After(met, 1, 1.5f * Answer, 90f));
				}
			}
			yield return new WaitForFixedUpdate();
		}
		Rest("Uppercut Hit 2");
		Guard(on: false);
		Speed(Way * 3, 4f);
		yield return Play("Uppercut", 0.12f, 6, 11);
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
			return Dig();
		}
		if (num < 5f)
		{
			if (turn % 2 != 0)
			{
				return All();
			}
			return Whole();
		}
		if (!(num < 14f) || !(to.y < 3f))
		{
			return null;
		}
		if (turn % 2 != 0)
		{
			return Approach();
		}
		return Through();
	}

	private IEnumerator All()
	{
		Speed(0f, 0f);
		for (int i = 0; i < 3; i++)
		{
			IEnumerator s = Blow(i);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
		}
	}
}
