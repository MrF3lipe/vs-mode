using System.Collections;
using GlobalEnums;
using UnityEngine;

namespace CrossBosses;

internal class Quirrel : Shell
{
	private Collider2D body;

	private Vector2 stood;

	private int turn;

	private float landed;

	protected override float Pace => 0f;

	internal override float DashTime => 0.2f;

	protected override void Awake()
	{
		base.Awake();
		body = GetComponent<BoxCollider2D>();
		stood = Me.position;
		landed = Time.time;
		Reach("Reach Cut", Vector2.zero, new Vector2(11f, 1.8f));
		Reach("Reach Dive", new Vector2(-1.2f, From.Whole + 1.5f), new Vector2(4.4f, 3.2f));
	}

	protected override string Pose(string hers, HeroControllerStates s, Vector2 speed)
	{
		if (!s.onGround)
		{
			return "Quirrel Arrive#2";
		}
		return "Wait";
	}

	protected override void End()
	{
		if ((bool)body && !body.enabled)
		{
			Leap(stood);
			body.enabled = true;
		}
		base.End();
	}

	protected override IEnumerator? Help(Vector2 to, bool ground, GameObject foe)
	{
		if (ground)
		{
			landed = Time.time;
		}
		else if (Time.time < landed + 1.5f)
		{
			return null;
		}
		if (ground)
		{
			stood = Me.position;
		}
		if (turn == 0)
		{
			Sound("Voice Intro");
		}
		if (turn++ % 3 != 2 || !(to.y < 0.5f))
		{
			return Cut(foe);
		}
		return Dive(foe);
	}

	private IEnumerator Off()
	{
		Sound("Leap Out SFX");
		yield return Play("Quirrel Leave", 0.1f, 5, 6);
		Hold(floating: true);
		yield return Play("Quirrel Leave", 0.12f, 7, 9);
		Hide(on: true);
		body.enabled = false;
		yield return new WaitForSeconds(0.3f);
	}

	private IEnumerator Land(Vector2 from, float x, float power)
	{
		Vector2 vector = Shell.Ground(from, x);
		Leap((vector == from) ? stood : (vector + Vector2.up * (Height + 0.05f)));
		stood = Me.position;
		Tilt(0f);
		GameObject gameObject = Foe(60f);
		if ((object)gameObject != null)
		{
			Face(gameObject.transform.position.x - Me.position.x);
		}
		Hide(on: false);
		Sound("Q Arrive");
		yield return Play("Quirrel Arrive", 0.07f, 0, 1);
		if (power > 0f)
		{
			Swing("Reach Dive", power);
		}
		yield return Play("Quirrel Arrive", 0.07f, 2, 3);
		Rest("Reach Dive");
		body.enabled = true;
		yield return Play("Quirrel Arrive", 0.1f, 4, 5);
	}

	private IEnumerator Cut(GameObject foe)
	{
		int way = ((foe.transform.position.x > Me.position.x) ? 1 : (-1));
		IEnumerator s = Off();
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		if (!foe)
		{
			yield break;
		}
		Vector2 vector = Shell.Heart(foe);
		if ((bool)Physics2D.Raycast(vector, Vector2.left * way, 6.5f, 256) && !Physics2D.Raycast(vector, Vector2.right * way, 6.5f, 256))
		{
			way = -way;
		}
		Face(way);
		Leap(vector);
		float num = Random.Range(-10f, 10f);
		if ((bool)Physics2D.Raycast(vector, Vector2.down, 2.5f, 256))
		{
			num = Mathf.Abs(num);
		}
		Tilt(num);
		Hide(on: false);
		Sound("Slash Antic");
		Play("Slash Antic", 0.36f, 0, 9);
		for (float t = 0f; t < 0.36f * Calm; t += Time.fixedDeltaTime)
		{
			if ((bool)foe)
			{
				Leap(Vector2.MoveTowards(Me.position, Shell.Heart(foe), 30f * Time.fixedDeltaTime));
			}
			yield return new WaitForFixedUpdate();
		}
		Sound("Slash");
		yield return Play("Slash Antic", 0.03f, 10, 10);
		HeroHit heroHit = Swing("Reach Cut", 2.4f);
		if ((object)heroHit != null)
		{
			heroHit.Of = new HeroHit.Several();
		}
		Play("Slash", 0.13f, 0, 3);
		yield return new WaitForSeconds(0.1f);
		Rest("Reach Cut");
		yield return new WaitForSeconds(0.1f);
		Hide(on: true);
		yield return new WaitForSeconds(0.2f);
		vector = (foe ? Shell.Heart(foe) : ((Vector2)Me.position));
		s = Land(vector, vector.x + (float)way * ((foe ? Shell.Girth(foe) : 1f) + 3.5f), 0f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
	}

	private IEnumerator Dive(GameObject foe)
	{
		int way = ((foe.transform.position.x > Me.position.x) ? 1 : (-1));
		IEnumerator s = Off();
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		if ((bool)foe)
		{
			Vector2 vector = Shell.Heart(foe);
			s = Land(vector, vector.x - (float)way * (Shell.Girth(foe) + 1.2f), 1.3f);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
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
