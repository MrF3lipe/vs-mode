using System;
using System.Collections;
using GlobalEnums;
using UnityEngine;

namespace CrossBosses;

internal class Broken : Shell
{
	private int turn;

	protected override string Running => "Walk";

	protected override float Steps => 7f;

	internal override float DashTime => 0.2f;

	protected override float Near => 2.6f;

	protected override Manner Ways => new Manner
	{
		Apart = 3.2f,
		Rest = 0.9f,
		Longest = 1.5f,
		Bold = 0.65f,
		Enter = Straight,
		Aside = 0f
	};

	protected override void Awake()
	{
		base.Awake();
		Reach("Reach Front", new Vector2(2f, 0.3f), new Vector2(4.6f, 3.2f));
		Reach("Reach Up", new Vector2(0.3f, 1.9f), new Vector2(4.6f, 3.4f));
		Reach("Reach Down", new Vector2(0f, -1.4f), new Vector2(2.2f, 2.8f));
	}

	protected override string Pose(string hers, HeroControllerStates s, Vector2 speed)
	{
		if (s.dead || Defeat.Now)
		{
			return Defeat.Down ? "Death Land#3" : "Death Air";
		}
		string result;
		if (hers == "Roar Lock")
		{
			result = "Overhead Antic#3";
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
				result = "Dash Attack 2";
			}
			else if (hers.Contains("Bind") || hers.Contains("Needolin"))
			{
				result = "Stun#2";
			}
			else if (hers.Contains("Taunt") || hers.Contains("Challenge"))
			{
				result = "Roar Loop";
			}
			else if (s.wallSliding)
			{
				result = "Fall#3";
			}
			else if (s.onGround)
			{
				if (hers.StartsWith("HardLand"))
				{
					result = "Downstab Land";
				}
				else if (Mathf.Abs(speed.x) > 1f)
				{
					result = "Walk";
				}
				else
				{
					result = (hers.StartsWith("Land") ? "Land" : "Idle");
				}
			}
			else
			{
				result = ((speed.y > 1.5f) ? "Jump" : "Fall");
			}
		}
		return result;
	}

	protected override void Cry()
	{
		Sound("Stun Start");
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
			return Sound("Evade Dash");
		case HeroSounds.SOFT_LANDING:
			return Sound("Land");
		default:
			return false;
		}
	}

	internal override void Dashed()
	{
	}

	internal override void Healing(bool done)
	{
		if (done)
		{
			Petals("Shake Gas", 0.1f);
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
				Do(Pogo("Dstab Fall", "Downstab", (Clip: "Jump", From: 0, To: 5), (Clip: "Downstab Land", From: 1, To: 4), (Clip: "Fall", From: 0, To: 1)));
				return;
			}
			break;
		}
		if (Charging)
		{
			Sound("Dash Attack");
			Show("Dash Burst");
			Show("Dash Slash");
			Do(Charge("Dash Slash Hit", 1f, (Clip: "Dash Antic 3", From: 0, To: 0), (Clip: "Dash Attack 1", From: 0, To: 4), (Clip: "Dash Recover", From: 0, To: 2), 34f, 0.2f));
		}
		else if (!S.onGround)
		{
			Do(Cut((Aloft() != 0) ? 1 : 2, 0.7f));
		}
		else
		{
			int num = Next();
			Do((num == 2) ? Cut(3, 1.1f) : Cut(num, 0.7f));
		}
	}

	private IEnumerator Cut(int n, float power)
	{
		switch (n)
		{
		case 0:
			Sound("Ohead Slashing");
			Show("Overhead Slash", "Overhead Slash");
			Swing("Reach Front", power);
			yield return Play("Overhead Slashing", 0.12f, 0, 1);
			Rest("Reach Front");
			Rest("Overhead Slash");
			yield return Play("Overhead Slashing", 0.08f, 2, 3);
			break;
		case 1:
			Sound("Ohead Slashing");
			yield return Play("Overhead Antic", 0.03f, 2, 2);
			Swing("Reach Front", power);
			yield return Play("Overhead Slashing", 0.12f, 5, 7);
			Rest("Reach Front");
			yield return Play("Overhead Slashing", 0.07f, 8, 9);
			break;
		case 2:
			Sound("Dash Attack 2");
			Show("Dash Slash");
			Swing("Dash Slash Hit", power);
			if (S.onGround)
			{
				Speed(Way * 9, Body.linearVelocity.y);
			}
			yield return Play("Dash Attack 2", 0.12f);
			Rest("Dash Slash Hit");
			yield return Play("Dash Attack 3", 0.09f);
			break;
		default:
			Sound("Ohead Slashing");
			Sound("Dash Attack 2");
			yield return Play("Evade", 0.05f, 1, 2);
			Show("Dash Slash");
			Show("Overhead Slash", "Overhead Slash");
			Swing("Reach Front", power);
			yield return Play("Overhead Slashing", 0.14f, 0, 2);
			Rest("Reach Front");
			Rest("Overhead Slash");
			yield return Play("Overhead Recover", 0.16f);
			break;
		}
	}

	private IEnumerator Up()
	{
		Sound("Ohead Slashing");
		Show("Overhead Slash", "Overhead Slash");
		Swing("Reach Up", 0.8f, 90f);
		yield return Play("Overhead Slashing", 0.13f, 5, 6);
		Rest("Reach Up");
		Rest("Overhead Slash");
		yield return Play("Overhead Antic", 0.07f, 0, 0);
	}

	protected override void Skills()
	{
		Pick((Cost: 1, Move: Spit), (Cost: 4, Move: S.onGround ? new Func<IEnumerator>(Flail) : new Func<IEnumerator>(Swarm)), (Cost: 6, Move: Shaken), (Cost: 4, Move: S.onGround ? new Func<IEnumerator>(Leap) : new Func<IEnumerator>(Straight)));
	}

	protected override Func<IEnumerator>? Heavy(int way)
	{
		return Dash;
	}

	private void Blob(Vector2 from, Vector2 speed, float power, HeroHit.Several? of, float seconds = 1.6f)
	{
		Transform transform = Part("Blob");
		if ((object)transform == null)
		{
			return;
		}
		Shot shot = Shot.Throw(transform.gameObject, from, speed, Vector2.down * 62f, seconds, this, power, Blow);
		shot.Stops = true;
		if (of != null)
		{
			HeroHit component = shot.GetComponent<HeroHit>();
			if ((object)component != null)
			{
				component.Of = of;
			}
		}
	}

	private IEnumerator Spit()
	{
		float since = Time.time;
		bool floating = !S.onGround;
		Hold(floating);
		Meet(Foe(18f));
		Sound("Shake Antic");
		yield return Play("Roar Start", 0.1f, 1, 2);
		Sound("Spawn");
		Petals("Shake Gas", 0.08f);
		Vector2 mouth = (Vector2)Me.position + new Vector2((float)Way * 0.7f, 0.5f);
		GameObject gameObject = Foe(18f);
		float far = (((object)gameObject != null) ? Mathf.Clamp(Mathf.Abs(Shell.Heart(gameObject).x - mouth.x), 2f, 15f) : 7f);
		float flight = 0.48f;
		Blob(mouth, new Vector2((float)Way * far / flight, 14.5f), 1f, null);
		yield return Play("Roar Loop", 0.12f);
		IEnumerator s = Longer(since);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		if (!Held || !Pay(1))
		{
			yield return Play("Roar End", 0.09f, 1, 1);
			yield break;
		}
		HeroHit.Several of = new HeroHit.Several
		{
			Most = 3
		};
		for (int i = 0; i < 3; i++)
		{
			Sound("Spawn");
			Blob(mouth, new Vector2((float)Way * (far + (float)(i - 1) * 2.2f) / (flight + 0.06f * (float)i), 14.5f + 2.6f * (float)i), 0.48f, of);
			Petals("Shake Gas", 0.05f);
			yield return Play("Roar Loop", 0.09f);
		}
		yield return Play("Roar End", 0.14f);
	}

	private IEnumerator Shaken()
	{
		Hold(!S.onGround);
		Speed(0f, 0f);
		Sound("Shake Antic");
		yield return Play("Shake Antic", 0.18f, 1, 4);
		Sound("Shaking Start");
		Petals("Shake Gas", 0.8f);
		Shake("AverageShake");
		Look.Play("Shake Loop");
		if (Look.CurrentClip != null)
		{
			Look.ClipFps = 26f;
		}
		HeroHit.Several of = new HeroHit.Several
		{
			Most = 4
		};
		Vector2 at = (Vector2)Me.position + Vector2.up * 0.4f;
		for (int i = 0; i < 14; i++)
		{
			float num = ((i % 2 == 0) ? 1 : (-1)) * (2 + i * 5 % 9);
			Blob(at, new Vector2(num * 1.35f, 20 + i * 7 % 9), 0.62f, of);
			if (i % 4 == 0)
			{
				Blast(Me.position, 3.3f, 0.45f, new HeroHit.Several());
				Sound("Spawn");
			}
			yield return new WaitForSeconds(0.05f);
		}
		yield return Play("Shake End", 0.24f, 0, 5);
	}

	private IEnumerator Swarm()
	{
		Hold(floating: true);
		Speed(0f, 3f);
		GameObject foe = Foe(24f);
		Meet(foe);
		Sound("Shake Antic");
		yield return Play("Roar Start", 0.12f, 1, 2);
		Petals("Shake Gas", 0.3f);
		Look.Play("Roar Loop");
		Vector2 from = Me.position;
		int way = Way;
		for (int i = 0; i < 3; i++)
		{
			float f = (float)(90 + way * (i - 1) * 62) * (MathF.PI / 180f);
			Vector2 at = Shell.Air(from, from + new Vector2(Mathf.Cos(f), Mathf.Sin(f)) * 2.6f);
			Heard("Balloon", "Spawn");
			Place("Balloon", at, 0.3f, "Spawn");
			Shell.Later(0.28f, () =>
			{
				Loosen(at, way, foe);
			});
			for (float t = 0f; t < 0.11f; t += Time.fixedDeltaTime)
			{
				Keep();
				Speed(0f, 0f);
				yield return new WaitForFixedUpdate();
			}
		}
		yield return Play("Roar End", 0.1f, 1, 1);
	}

	private void Loosen(Vector2 at, int way, GameObject? foe)
	{
		if (!this)
		{
			return;
		}
		Transform transform = Part("Balloon");
		if ((object)transform != null)
		{
			Vector2 vector = (foe ? (Shell.Heart(foe) - at) : new Vector2(way * 8, -3f));
			Shot shot = Shot.Throw(transform.gameObject, at, vector.normalized * 15f, Vector2.zero, 2.4f, this, 0.6f, Blow, "Chase");
			shot.Stops = true;
			shot.Break = "Death";
			shot.Goal = () => (!foe || !foe.activeInHierarchy) ? ((Vector2?)null) : new Vector2?(Shell.Heart(foe));
			shot.Turn = 190f;
		}
	}

	private IEnumerator Flail()
	{
		Hold();
		Meet(Foe(12f));
		Sound("Ohead Antic");
		yield return Play("Overhead Antic", 0.16f);
		GameObject foe = Foe(9f);
		Look.Play("Overhead Slashing");
		Look.ClipFps = 26f;
		Show("Overhead Slash", "Overhead Slash");
		tk2dSpriteAnimator tk2dSpriteAnimator2 = Part("Overhead Slash")?.GetComponent<tk2dSpriteAnimator>();
		if ((object)tk2dSpriteAnimator2 != null && (bool)tk2dSpriteAnimator2)
		{
			tk2dSpriteAnimator2.ClipFps = 26f;
		}
		for (int i = 0; i < 6; i++)
		{
			Sound("Ohead Slashing");
			HeroHit heroHit = Swing("Reach Front", (i == 5) ? 0.6f : 0.32f);
			if ((object)heroHit != null && i > 0 && i < 5)
			{
				heroHit.OnHit = null;
			}
			for (float t = 0f; t < 0.11f * Calm; t += Time.fixedDeltaTime)
			{
				if ((bool)foe)
				{
					Cling(foe, 0.5f, 11f, up: false);
				}
				else
				{
					Keep();
					Speed(Way * 8, 0f);
				}
				yield return new WaitForFixedUpdate();
			}
		}
		Rest("Reach Front");
		Rest("Overhead Slash");
		Hold();
		yield return Play("Overhead Recover", 0.14f);
	}

	private IEnumerator Dash()
	{
		bool floating = !S.onGround;
		Hold(floating);
		Meet(Foe(14f));
		Sound("Dash Antic");
		yield return Play("Dash Antic 1", 0.05f);
		yield return Play("Dash Antic 2", 0.09f);
		Sound("Dash Attack");
		Show("Dash Burst");
		Guard(on: true);
		Take("Dash Attack 1");
		GameObject met = null;
		HeroHit heroHit = Swing("Reach Front", 0.7f);
		if ((object)heroHit != null)
		{
			heroHit.OnHit = (GameObject who) =>
			{
				met = who;
				Thump(hard: false);
			};
		}
		float on = 50f;
		for (float t = 0f; t < 0.2f; t += Time.fixedDeltaTime)
		{
			if ((bool)met)
			{
				break;
			}
			Keep();
			Speed((float)Way * on, 0f);
			on *= 0.97f;
			yield return new WaitForFixedUpdate();
		}
		Rest("Reach Front");
		Speed(Way * (met ? 4 : 14), 0f);
		Sound("Dash Attack 2");
		Show("Dash Slash");
		Swing("Dash Slash Hit", 1.4f);
		yield return Play("Dash Attack 2", 0.12f);
		Rest("Dash Slash Hit");
		Guard(on: false);
		Hold(!S.onGround);
		Speed(Way * 3, 0f);
		yield return Play("Dash Recover", 0.18f);
	}

	private IEnumerator Lunge()
	{
		Hold(floating: true);
		Meet(Foe(16f));
		Sound("Dash Antic");
		yield return Play("Dash Antic 2", 0.16f);
		yield return Play("Dash Antic 3", 0.03f);
		Sound("Dash Attack");
		Show("Dash Burst");
		Guard(on: true);
		Take("Dash Attack 1");
		float angle = Slant(16f, -18f, S.onGround ? 26 : 44, 0f);
		Tilt(angle);
		Vector2 way = Towards(angle);
		GameObject met = null;
		HeroHit heroHit = Swing("Reach Front", 1f);
		if ((object)heroHit != null)
		{
			heroHit.OnHit = (GameObject who) =>
			{
				met = who;
				Thump(hard: false);
			};
		}
		for (float t = 0f; t < 0.26f; t += Time.fixedDeltaTime)
		{
			if ((bool)met && (Me.position.x - Shell.Heart(met).x) * (float)Way > Shell.Girth(met) + 1.2f)
			{
				break;
			}
			Keep();
			Body.linearVelocity = way * 50f;
			yield return new WaitForFixedUpdate();
		}
		Rest("Reach Front");
		if ((bool)met)
		{
			Meet(met);
			Tilt(0f);
		}
		Speed(-Way * (met ? 4 : (-12)), 0f);
		Sound("Dash Attack 2");
		Show("Dash Slash");
		Swing("Dash Slash Hit", 1.3f);
		yield return Play("Dash Attack 2", 0.12f);
		Rest("Dash Slash Hit");
		Tilt(0f);
		Guard(on: false);
		yield return Play("Dash Attack 3", 0.12f);
	}

	private IEnumerator Leap()
	{
		Hold(!S.onGround);
		Sound("Jump Antic");
		yield return Play("Jump Antic", 0.12f);
		Sound("Jump");
		Take("Jump");
		Vector2 from = Me.position;
		Vector2 to = Shell.Air(from, from + new Vector2(Way * 5, 6.2f));
		GameObject gameObject = Foe(20f);
		if ((object)gameObject != null)
		{
			to = Shell.Air(from, new Vector2(Shell.Heart(gameObject).x, Mathf.Clamp(Shell.Heart(gameObject).y + 4f, from.y + 5.2f, from.y + 7.2f)));
		}
		for (float t = 0f; t < 1f; t += Time.fixedDeltaTime / 0.24f)
		{
			Keep();
			Body.linearVelocity = Vector2.zero;
			Me.position = Vector2.Lerp(from, to, 1f - (1f - t) * (1f - t));
			yield return new WaitForFixedUpdate();
		}
		Hold(floating: true);
		Sound("Dstab Antic");
		yield return Play("Downstab Antic Quick", 0.14f);
		IEnumerator s = Down(0.7f, 1f, 6);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
	}

	private IEnumerator Straight()
	{
		Hold(floating: true);
		Broken broken = this;
		GameObject gameObject = Foe(9f);
		broken.Speed(((object)gameObject != null) ? Mathf.Clamp((Shell.Heart(gameObject).x - Me.position.x) / 0.12f, -28f, 28f) : 0f, 7f);
		Sound("Dstab Antic");
		yield return Play("Downstab Antic Quick", 0.12f);
		IEnumerator s = Down(0.7f, 0.9f, 4);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
	}

	private IEnumerator Down(float power, float landing, int blobs)
	{
		Guard(on: true);
		Sound("Dstab Fall");
		Show("Dstab Burst");
		Take("Downstab");
		Swing("Reach Down", power, 270f);
		for (float t = 0f; t < 0.7f; t += Time.fixedDeltaTime)
		{
			if (S.onGround)
			{
				break;
			}
			Keep();
			Speed(0f, -62f);
			yield return new WaitForFixedUpdate();
		}
		Rest("Reach Down");
		Speed(0f, 0f);
		Guard(on: false);
		if (S.onGround)
		{
			Sound("Dstab Land");
			Show("Dstab Slam");
			Shake("EnemyKillShake");
			Blast(Feet + Vector2.up * 0.6f, 3.5f, landing);
			HeroHit.Several of = new HeroHit.Several
			{
				Most = 2
			};
			for (int i = 0; i < blobs; i++)
			{
				float num = ((i % 2 == 0) ? 1 : (-1));
				int num2 = i / 2;
				Blob(Feet + Vector2.up * 0.8f, new Vector2(num * (float)(5 + 5 * num2), 19 - 2 * num2), 0.3f, of);
			}
			yield return Play("Downstab Land", 0.26f);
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
			return Leap();
		}
		if (num < 3.5f)
		{
			if (turn % 2 != 0)
			{
				return All();
			}
			return Flail();
		}
		if (turn % 4 != 0)
		{
			if (!(num < 11f) || turn % 2 != 0)
			{
				return Spit();
			}
			return Dash();
		}
		return Shaken();
	}

	private IEnumerator All()
	{
		Speed(0f, 0f);
		for (int i = 0; i < 3; i++)
		{
			IEnumerator s = Cut((i == 2) ? 3 : i, (i == 2) ? 1.1f : 0.7f);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
		}
	}

	protected override void End()
	{
		base.End();
		Rest("Overhead Slash");
	}
}
