using System;
using System.Collections;
using System.Linq;
using GlobalEnums;
using UnityEngine;

namespace CrossBosses;

internal class KnightAlly : Shell
{
	private int turn;

	private int soul;

	private const float Fallen = 47.4f;

	protected override float Pace => 8.3f;

	protected override float Near => 3.6f;

	protected override float Apart => 2.8f;

	protected override float Rests => UnityEngine.Random.Range(0.6f, 1.1f);

	internal override float DashTime => 0.2f;

	protected override void Awake()
	{
		base.Awake();
		turn = UnityEngine.Random.Range(0, 3);
		Hide(on: true);
		Reach("Reach Fall", new Vector2(0f, -1f), new Vector2(2.4f, 3.4f));
	}

	protected override string Pose(string hers, HeroControllerStates s, Vector2 speed)
	{
		if (!Leaving)
		{
			if (!s.onGround)
			{
				if (!(speed.y > 0f))
				{
					return "Fall";
				}
				return "Airborne";
			}
			if (!(Mathf.Abs(speed.x) > 0.5f))
			{
				return "Idle";
			}
			return "Run";
		}
		return "SD Dash";
	}

	protected override IEnumerator? Help(Vector2 to, bool ground, GameObject foe)
	{
		if (!ground)
		{
			return null;
		}
		float num = Mathf.Abs(to.x) - Shell.Girth(foe);
		float num2 = Shell.Heart(foe).y - Me.position.y;
		if (num > 16f)
		{
			return null;
		}
		if (soul >= 3)
		{
			soul = 0;
			if (!(num2 > 3f) || !(num < 4f))
			{
				if (!(num > 4f) && turn % 2 != 0)
				{
					return Dive(foe);
				}
				return Shade(foe);
			}
			return Shriek(foe);
		}
		if (num > 7f)
		{
			return null;
		}
		turn++;
		if (num2 > 9f)
		{
			return null;
		}
		return (turn % 3) switch
		{
			0 => Pogo(foe), 
			1 => (num2 > 2.6f) ? Upwards(foe) : Strikes(foe), 
			_ => (num2 > 2.6f) ? Pogo(foe) : Great(foe), 
		};
	}

	private HeroHit? Nail(string part, float power, float? direction = null)
	{
		Sound(part);
		string part2 = "Attacks/" + part;
		HeroHit heroHit = Blade(part2, part switch
		{
			"Slash" => "SlashEffect", 
			"AltSlash" => "SlashEffectAlt", 
			"UpSlash" => "UpSlashEffect", 
			"DownSlash" => "DownSlashEffect", 
			_ => "NA Big Slash Effect", 
		}, power, direction);
		if ((object)heroHit == null)
		{
			return null;
		}
		Action<GameObject> was = heroHit.OnHit;
		bool paid = false;
		heroHit.OnHit = (GameObject who) =>
		{
			was?.Invoke(who);
			if (!paid)
			{
				paid = true;
				soul++;
			}
		};
		return heroHit;
	}

	private IEnumerator Until(float most)
	{
		for (float t = 0f; t < most && (!(t > 0.1f) || !S.onGround); t += Time.fixedDeltaTime)
		{
			yield return new WaitForFixedUpdate();
		}
	}

	protected override IEnumerator? Arrive()
	{
		return Drop();
	}

	private IEnumerator Drop()
	{
		Hold(floating: true);
		GameObject gameObject = Foe(60f);
		if ((object)gameObject == null)
		{
			Hide(on: false);
			yield break;
		}
		Vector2 near = Shell.Heart(gameObject);
		Vector2? vector = Shell.Floor(near, near.x, 12f);
		float num = near.x;
		Vector2? player;
		if (!vector.HasValue)
		{
			float x = near.x;
			player = Shell.Player;
			num = x + (float)((player.HasValue && player.GetValueOrDefault().x > near.x) ? (-3) : 3);
			if (!Open(gameObject, num))
			{
				num = Me.position.x;
			}
		}
		Leap(Shell.Air(new Vector2(num, near.y + 0.5f), new Vector2(num, near.y + 9f)));
		player = Shell.Player;
		if (player.HasValue)
		{
			Face(player.GetValueOrDefault().x - num);
		}
		Hide(on: false);
		IEnumerator s = Quake();
		while (s.MoveNext())
		{
			yield return s.Current;
		}
	}

	protected override IEnumerator? Parting()
	{
		return Away();
	}

	private IEnumerator Away()
	{
		Hold(floating: true);
		Sound("SuperDash Charge");
		Show("Effects/SD Charge", 0.6f);
		yield return Play("SD Charge Ground", 0.36f);
		Show("Effects/SD Burst");
		Show("Effects/SD Bling");
		Show("Effects/SD Trail", 2f);
		Sound("SuperDashing");
		Take("SD Dash");
	}

	protected override IEnumerator? Over(GameObject foe)
	{
		return Shadow(foe);
	}

	private IEnumerator Shadow(GameObject foe)
	{
		float side = Mathf.Sign(foe.transform.position.x - Me.position.x);
		float goal = foe.transform.position.x + side * (Shell.Girth(foe) + Apart);
		Face(side);
		Hold(floating: true);
		Sound("Dash");
		Show("Effects/Shadow Burst");
		Take("Shadow Dash");
		for (float t = 0f; t < 0.5f; t += Time.fixedDeltaTime)
		{
			if (!((goal - Me.position.x) * side > 0.3f))
			{
				break;
			}
			Speed(side * 30f, 0f);
			yield return new WaitForFixedUpdate();
		}
		Hold();
		Speed(side * 3f, 0f);
		if ((bool)foe)
		{
			Meet(foe);
		}
		IEnumerator s = Until(0.5f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		Speed(0f, 0f);
	}

	private IEnumerator Strikes(GameObject foe)
	{
		for (int i = 0; i < 3; i++)
		{
			if (!foe)
			{
				break;
			}
			IEnumerator s = Close(foe, 1.3f, 8.3f, "Run", (i == 0) ? 0.8f : 0.2f);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
			bool flag = i % 2 == 1;
			string part = (flag ? "AltSlash" : "Slash");
			HeroHit h = Nail(part, 0.6f);
			Play(flag ? "SlashAlt" : "Slash", 0.22f, 0, 5);
			for (float t = 0f; t < 0.15f * Calm; t += Time.fixedDeltaTime)
			{
				if ((bool)h && t > 0.04f && (bool)foe && h.Landed(foe.GetComponent<HealthManager>()))
				{
					Speed(-Way * 3, Body.linearVelocity.y);
				}
				yield return new WaitForFixedUpdate();
			}
			Rest("Attacks/" + part);
			Speed(0f, Body.linearVelocity.y);
			yield return new WaitForSeconds(0.1f);
		}
	}

	private IEnumerator Upwards(GameObject foe)
	{
		for (int i = 0; i < 2; i++)
		{
			if (!foe)
			{
				break;
			}
			IEnumerator s = Close(foe, 0.4f, 8.3f, "Run", 0.6f);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
			if (!foe)
			{
				break;
			}
			Hold();
			float num = Mathf.Clamp((from c in foe.GetComponents<Collider2D>()
				where c.enabled
				select c.bounds.min.y).DefaultIfEmpty(Shell.Heart(foe).y).Min() - Me.position.y - 1f, 1f, 6f);
			Sound("Jump");
			Take("Airborne");
			Speed(Mathf.Clamp((Shell.Heart(foe).x - Me.position.x) * 3f, -8f, 8f), Mathf.Sqrt(94.8f * num));
			for (float t = 0f; t < 0.6f; t += Time.fixedDeltaTime)
			{
				if (!(Body.linearVelocity.y > 5f))
				{
					break;
				}
				yield return new WaitForFixedUpdate();
			}
			Nail("UpSlash", 0.7f, 90f);
			Play("UpSlash", 0.2f, 0, 5);
			yield return new WaitForSeconds(0.16f * Calm);
			Rest("Attacks/UpSlash");
			Take("Fall");
			s = Until(0.8f);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
			Speed(0f, 0f);
		}
	}

	private IEnumerator Great(GameObject foe)
	{
		IEnumerator s = Close(foe, 1.7f, 8.3f, "Run");
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		Sound("Nail Art Charge");
		Show("Effects/NA Charge", 0.45f);
		Take("Idle");
		yield return new WaitForSeconds(0.45f);
		if ((bool)foe)
		{
			Meet(foe);
		}
		Rest("Effects/NA Charge");
		Nail("Great Slash", 1.7f);
		Play("NA Big Slash", 0.26f);
		for (float t = 0f; t < 0.12f; t += Time.fixedDeltaTime)
		{
			Speed(Way * 8, Body.linearVelocity.y);
			yield return new WaitForFixedUpdate();
		}
		Speed(0f, 0f);
		yield return new WaitForSeconds(0.24f);
		Rest("Attacks/Great Slash");
	}

	private IEnumerator Pogo(GameObject foe)
	{
		IEnumerator s = Close(foe, 1.4f, 8.3f, "Run");
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		if (!foe)
		{
			yield break;
		}
		Hold();
		float num = Mathf.Clamp(Shell.Top(foe) - Feet.y + 1.8f, 2.4f, 9f);
		Sound("Jump");
		Take("Airborne");
		Speed(0f, Mathf.Sqrt(94.8f * num));
		if (num > 5.5f)
		{
			yield return new WaitForSeconds(0.12f);
			Show("Effects/Double J Wings");
			Take("Double Jump");
		}
		int off = 0;
		for (float t = 0f; t < 2.8f; t += Time.fixedDeltaTime)
		{
			if (!foe)
			{
				break;
			}
			if (off >= 3)
			{
				break;
			}
			if (t > 0.2f && S.onGround)
			{
				break;
			}
			float num2 = Shell.Heart(foe).x - Me.position.x;
			Speed(Mathf.Clamp(num2 * 7f, -9f, 9f), Mathf.Max(Body.linearVelocity.y, -20f));
			yield return new WaitForFixedUpdate();
			if (!foe || Body.linearVelocity.y > -1f || Feet.y - Shell.Top(foe) > 1.3f)
			{
				continue;
			}
			bool landed = false;
			HeroHit heroHit = Nail("DownSlash", 0.55f, 270f);
			if ((object)heroHit == null)
			{
				break;
			}
			Action<GameObject> was = heroHit.OnHit;
			heroHit.OnHit = (GameObject who) =>
			{
				was?.Invoke(who);
				landed = true;
			};
			heroHit.OnPlate = () =>
			{
				landed = true;
			};
			Play("DownSlash", 0.2f, 0, 5);
			for (float w = 0f; w < 0.15f; w += Time.fixedDeltaTime)
			{
				if (landed)
				{
					break;
				}
				if (S.onGround)
				{
					break;
				}
				yield return new WaitForFixedUpdate();
			}
			if (landed)
			{
				off++;
				Speed(Body.linearVelocity.x, (off < 3) ? 15 : 12);
				yield return new WaitForSeconds(0.1f);
			}
			else
			{
				yield return new WaitForSeconds(0.08f);
			}
			Rest("Attacks/DownSlash");
			if (S.onGround)
			{
				break;
			}
			Take("Fall");
		}
		float num3;
		if (!S.onGround)
		{
			if ((bool)foe)
			{
				Vector2? player = Shell.Player;
				if (player.HasValue)
				{
					num3 = 0f - Mathf.Sign(player.GetValueOrDefault().x - foe.transform.position.x);
					goto IL_0483;
				}
			}
			num3 = -Way;
			goto IL_0483;
		}
		goto IL_0500;
		IL_0483:
		float num4 = num3;
		Speed(num4 * 8.3f, Mathf.Max(Body.linearVelocity.y, 6f));
		Take("Airborne");
		s = Until(1.2f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		goto IL_0500;
		IL_0500:
		Speed(0f, 0f);
		if ((bool)foe)
		{
			Meet(foe);
		}
		yield return Play("Land", 0.08f);
	}

	private IEnumerator Dive(GameObject foe)
	{
		IEnumerator s = Close(foe, 1f, 8.3f, "Run");
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		if ((bool)foe)
		{
			Hold();
			Sound("Jump");
			Take("Airborne");
			Speed(Mathf.Clamp((Shell.Heart(foe).x - Me.position.x) * 3f, -8f, 8f), 19f);
			yield return new WaitForSeconds(0.24f);
			s = Quake();
			while (s.MoveNext())
			{
				yield return s.Current;
			}
		}
	}

	private void Glow(string path, float seconds, float bright)
	{
		SpriteRenderer light = Part(path)?.GetComponent<SpriteRenderer>();
		if ((object)light != null && (bool)light)
		{
			Show(path, seconds + 0.1f);
			StartCoroutine(Fade());
		}
		IEnumerator Fade()
		{
			for (float t = 0f; t < seconds; t += Time.deltaTime)
			{
				float num = 1f - t / seconds;
				light.color = new Color(1f, 1f, 1f, bright * num * num);
				yield return null;
			}
			light.color = Color.clear;
		}
	}

	private IEnumerator Quake()
	{
		Hold(floating: true);
		Speed(0f, 0f);
		Sound("Quake Antic");
		Glow("Spells/Q Flash Start", 0.25f, 0.6f);
		yield return Play("Quake Antic", 0.17f);
		Take("Quake Fall 2");
		Show("Spells/Q Trail 2");
		HeroHit heroHit = Swing("Reach Fall", 0.7f, 270f);
		if ((object)heroHit != null)
		{
			heroHit.Of = new HeroHit.Several();
		}
		for (float t = 0f; t < 0.8f && (!(t > 0.04f) || !S.onGround); t += Time.fixedDeltaTime)
		{
			Keep();
			Speed(0f, -50f);
			yield return new WaitForFixedUpdate();
		}
		Rest("Reach Fall");
		Speed(0f, 0f);
		Hold();
		if (S.onGround)
		{
			Sound("Q2 Land");
			Show("Spells/Q Slam 2");
			Show("Spells/Q Pillar");
			Glow("Spells/Q Flash Slam", 0.35f, 0.45f);
			Swing("Spells/Q Slam 2/Hit L", "Spells/Q Slam 2/Hit R", 1.2f, 90f);
			Play("Quake Land 2", 0.4f);
			yield return new WaitForSeconds(0.25f);
			Rest("Spells/Q Slam 2/Hit L");
			Rest("Spells/Q Slam 2/Hit R");
			yield return new WaitForSeconds(0.4f);
		}
	}

	private IEnumerator Shade(GameObject foe)
	{
		IEnumerator s = Level(foe, 6f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		bool air = !S.onGround;
		Hold(floating: true);
		if ((bool)foe)
		{
			Meet(foe);
		}
		yield return Play("Fireball Antic", 0.09f);
		Sound("Cast:Cast Right");
		Place("Cast", (Vector2)Me.position + new Vector2((float)Way * 0.4f, -0.5f), 1f);
		Transform transform = Part("Shade Soul");
		if ((object)transform != null)
		{
			MeshRenderer component = Shot.Throw(transform.gameObject, (Vector2)Me.position + new Vector2((float)Way * 1.2f, -0.45f), new Vector2(Way * 40, 0f), Vector2.zero, 0.55f, this, 1.8f, Blow).Along(drawnRight: true).GetComponent<MeshRenderer>();
			if ((object)component != null)
			{
				component.enabled = true;
			}
		}
		Play("Fireball2 Cast", 0.2f);
		for (float t = 0f; t < 0.32f; t += Time.fixedDeltaTime)
		{
			Speed((float)(-Way * 7) * Mathf.Max(0f, 1f - t / 0.2f), 0f);
			yield return new WaitForFixedUpdate();
		}
		Hold();
		if (air)
		{
			Take("Fall");
			s = Until(1f);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
			Speed(0f, 0f);
		}
	}

	private IEnumerator Shriek(GameObject foe)
	{
		IEnumerator s = Close(foe, 0.3f, 8.3f, "Run", 0.7f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		if ((bool)foe && Shell.Heart(foe).y - Me.position.y > 7f)
		{
			s = Level(foe, Shell.Heart(foe).y - Me.position.y - 5f);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
		}
		bool air = !S.onGround;
		Hold(floating: true);
		Sound("Scream Antic2");
		yield return Play("Scream Start", 0.1f);
		Show("Spells/Scr Heads 2", 0.75f);
		Show("Spells/Scr Base 2", 0.75f);
		Take("Scream 2");
		string[] array;
		for (int i = 0; i < 3; i++)
		{
			HeroHit.Several one = new HeroHit.Several();
			array = new string[3] { "L", "R", "U" };
			foreach (string text in array)
			{
				Swing("Spells/Scr Heads 2/Hit " + text, 0.75f, one, 90f);
			}
			yield return new WaitForSeconds(0.17f);
		}
		array = new string[3] { "L", "R", "U" };
		foreach (string text2 in array)
		{
			Rest("Spells/Scr Heads 2/Hit " + text2);
		}
		yield return Play("Scream End 2", 0.08f);
		Hold();
		if (air)
		{
			Take("Fall");
			s = Until(1.2f);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
			Speed(0f, 0f);
		}
	}

	protected override void Attack(AttackDirection where)
	{
	}

	protected override void Skills()
	{
	}

	protected override void Cry()
	{
	}

	internal override bool Instead(HeroSounds what)
	{
		return false;
	}

	internal override void Dashed()
	{
	}

	internal override void Healing(bool done)
	{
	}
}
