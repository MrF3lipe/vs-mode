using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GlobalEnums;
using UnityEngine;

namespace CrossBosses;

internal class HornetAlly : Shell
{
	private static int visits;

	private int turn;

	private int tried;

	private bool bound;

	private readonly List<GameObject> loose = new List<GameObject>();

	protected override float Pace => 8.3f;

	protected override float Near => 5f;

	protected override float Apart => 5.2f;

	protected override float Rests => Random.Range(0.8f, 1.4f);

	private Vector2 Hand => (Vector2)Me.position + new Vector2((float)Way * 1.1f, 0f);

	internal override float DashTime => 0.2f;

	protected override void Awake()
	{
		base.Awake();
		turn = visits++;
		Hide(on: true);
		Reach("Reach Stab", new Vector2(-2.1f, -0.4f), new Vector2(3.8f, 1.3f));
		Reach("Reach Spear", new Vector2(-6.2f, -0.25f), new Vector2(11f, 1.8f));
		Reach("Reach Dive", new Vector2(-0.9f, -0.9f), new Vector2(2.4f, 2.8f));
		Reach("Reach Charge", new Vector2(-0.8f, -0.1f), new Vector2(4.6f, 1.9f));
		Ring("Reach Storm", Vector2.zero, 4f);
	}

	protected override string Pose(string hers, HeroControllerStates s, Vector2 speed)
	{
		if (Leaving) return "Super Jump Loop";
		if (s.dead) return "Recoil";
		if (s.recoilFrozen || s.recoiling) return "Recoil";
		if (hers == "BindCharge Ground" || hers == "BindCharge Air")
		{
			return s.onGround ? "BindCharge Ground" : "BindCharge Air";
		}
		if (s.dashing) return s.onGround ? "Dash" : "Air Dash";
		if (!s.onGround) return (speed.y > 0f) ? "Airborne" : "Fall";
		if (Mathf.Abs(speed.x) > 0.5f) return "Run";
		return "Idle";
	}

	protected override void End()
	{
		foreach (GameObject item in loose)
		{
			if ((bool)item)
			{
				Object.Destroy(item);
			}
		}
		loose.Clear();
		base.End();
	}

	private GameObject? Loose(GameObject? g)
	{
		if ((bool)g)
		{
			loose.Add(g);
		}
		return g;
	}

	protected override IEnumerator? Help(Vector2 to, bool ground, GameObject foe)
	{
		if (!ground)
		{
			return null;
		}
		float num = Mathf.Abs(to.x) - Shell.Girth(foe);
		if (num > 18f)
		{
			return null;
		}
		bool flag = Shell.Heart(foe).y - Me.position.y > 3f;
		turn++;
		if (!bound && ++tried >= 2 && num < 11f && Bound.Can(foe))
		{
			bound = true;
			return Bind(foe);
		}
		return (turn % 4) switch
		{
			0 => flag ? Spear(foe) : Cuts(foe), 
			1 => Storm(foe), 
			2 => Spear(foe), 
			_ => flag ? Rising(foe) : Through(foe), 
		};
	}

	protected override IEnumerator? Arrive()
	{
		return Drop();
	}

	private IEnumerator Drop()
	{
		Hold(floating: true);
		GameObject foe = Foe(60f);
		if ((object)foe == null)
		{
			Hide(on: false);
			yield break;
		}
		Vector2 vector = Shell.Heart(foe);
		Vector2? player = Shell.Player;
		float num;
		if (player.HasValue)
		{
			Vector2 valueOrDefault = player.GetValueOrDefault();
			if (Mathf.Abs(valueOrDefault.x - vector.x) > 0.3f)
			{
				num = 0f - Mathf.Sign(valueOrDefault.x - vector.x);
				goto IL_00aa;
			}
		}
		num = 1f;
		goto IL_00aa;
		IL_00aa:
		float side = num;
		if (!Open(foe, vector.x + side * 5f))
		{
			side = 0f - side;
		}
		Vector2 to = Shell.Air(vector + Vector2.up * 0.5f, vector + new Vector2(side * 8f, 11.5f));
		Leap(to);
		Face(0f - side);
		Hide(on: false);
		Take("DownSpike");
		Voice("Silk:Taunt Antic", always: true);
		Sound("Jump:Dash Start");
		HeroHit hit = Swing("Reach Dive", 1.2f, 270f);
		for (float t = 0f; t < 0.7f; t += Time.fixedDeltaTime)
		{
			if (!foe)
			{
				break;
			}
			vector = Shell.Heart(foe);
			Vector2 vector2 = vector - (Vector2)Me.position;
			if (vector2.magnitude < 1.4f || (S.onGround && t > 0.05f) || ((bool)hit && hit.Landed(foe.GetComponent<HealthManager>())))
			{
				break;
			}
			Body.linearVelocity = vector2.normalized * 40f;
			yield return new WaitForFixedUpdate();
		}
		Sound("DownSlash");
		Rest("Reach Dive");
		IEnumerator s = Off(side);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
	}

	private IEnumerator Off(float side)
	{
		float x = Me.position.x + side * 6f;
		GameObject gameObject = Foe(40f);
		if ((object)gameObject != null)
		{
			x = gameObject.transform.position.x + side * (Shell.Girth(gameObject) + Apart);
			Face(0f - side);
			if (!Open(gameObject, x))
			{
				x = Me.position.x + side * 2f;
			}
		}
		IEnumerator s = Arc(x, 3.4f, "DownSpikeBounce 1");
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		Play("Land", 0.16f);
		yield return new WaitForSeconds(0.12f);
	}

	private IEnumerator Back()
	{
		GameObject gameObject = Foe(30f);
		if ((object)gameObject == null)
		{
			yield break;
		}
		float num = Mathf.Sign(Me.position.x - gameObject.transform.position.x);
		float x = gameObject.transform.position.x + num * (Shell.Girth(gameObject) + Apart);
		if (Open(gameObject, x))
		{
			Face(0f - num);
			Sound("Jump:Fall Catch Needle");
			IEnumerator s = Arc(x, 1.7f, "Sprint Backflip");
			while (s.MoveNext())
			{
				yield return s.Current;
			}
			Play("Land", 0.16f);
			yield return new WaitForSeconds(0.1f);
		}
	}

	protected override IEnumerator? Over(GameObject foe)
	{
		return Cross(foe);
	}

	private IEnumerator Cross(GameObject foe)
	{
		float num = Mathf.Sign(foe.transform.position.x - Me.position.x);
		float x = foe.transform.position.x + num * (Shell.Girth(foe) + Apart);
		float a = Mathf.Max(3.2f, Shell.Heart(foe).y - Me.position.y + 3f);
		Face(num);
		IEnumerator s = Arc(x, Mathf.Min(a, 7f), "Hop To Somersault");
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		if ((bool)foe)
		{
			Meet(foe);
		}
		Play("Land", 0.16f);
		yield return new WaitForSeconds(0.1f);
	}

	protected override IEnumerator? Parting()
	{
		return Away();
	}

	private IEnumerator Away()
	{
		Hold(floating: true);
		yield return Play("Super Jump Antic", 0.13f);
		Sound("Jump:Throw Needle");
		Voice("Jump:Throw Needle");
		Play("Super Jump Throw", 0.14f);
		GameObject thread = Strand();
		Vector2 from = (Vector2)Me.position + Vector2.up;
		for (float t = 0f; t < 0.22f; t += Time.deltaTime)
		{
			Span(thread, from, from + Vector2.up * 16f * Mathf.Clamp01(t / 0.12f));
			yield return null;
		}
		if ((bool)thread)
		{
			thread.transform.SetParent(transform, worldPositionStays: true);
			loose.Remove(thread);
		}
		Take("Super Jump Loop");
		Sound("Jump:Dash Start");
	}

	private IEnumerator Cuts(GameObject foe)
	{
		IEnumerator s = Close(foe, 1.7f, 14f, "Sprint");
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		Sound("Slash");
		Blade("Slash", "SlashEffect", 0.7f);
		yield return Play("Slash", 0.17f);
		Rest("Slash");
		if ((bool)foe)
		{
			Meet(foe);
		}
		Sound("AltSlash");
		Blade("AltSlash", "SlashEffectAlt", 0.7f);
		yield return Play("SlashAlt", 0.17f);
		Rest("AltSlash");
		if ((bool)foe)
		{
			Meet(foe);
		}
		yield return Play("Dash Attack Antic", 0.1f);
		Sound("Slash");
		Swing("Reach Stab", 1.1f);
		Play("Dash Attack", 0.14f);
		for (float t = 0f; t < 0.12f; t += Time.fixedDeltaTime)
		{
			Speed(Way * 16, Body.linearVelocity.y);
			yield return new WaitForFixedUpdate();
		}
		Speed(0f, 0f);
		Rest("Reach Stab");
		yield return Play("Dash Attack Recover", 0.1f);
		s = Back();
		while (s.MoveNext())
		{
			yield return s.Current;
		}
	}

	private IEnumerator Rising(GameObject foe)
	{
		IEnumerator s = Close(foe, 1f, 14f, "Sprint");
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		if (!foe)
		{
			yield break;
		}
		float num = Mathf.Clamp(Shell.Heart(foe).y - Me.position.y, 1f, 9f);
		Hold();
		Speed((Shell.Heart(foe).x - Me.position.x) * 1.5f, Mathf.Sqrt(94f * num));
		Take("Airborne");
		for (float t = 0f; t < 0.7f; t += Time.fixedDeltaTime)
		{
			if (!(Body.linearVelocity.y > 7f))
			{
				break;
			}
			yield return new WaitForFixedUpdate();
		}
		Sound("UpSlash");
		Blade("UpSlash", "UpSlashEffect", 1f, 90f);
		yield return Play("UpSlash", 0.2f);
		Rest("UpSlash");
		if ((bool)foe && Shell.Heart(foe).y < Me.position.y - 0.5f)
		{
			Meet(foe);
			Hold(floating: true);
			Take("DownSpike");
			Sound("DownSlash");
			Swing("Reach Dive", 0.8f, 270f);
			for (float t = 0f; t < 0.3f; t += Time.fixedDeltaTime)
			{
				if (S.onGround)
				{
					break;
				}
				if (!foe)
				{
					break;
				}
				if (!(((Vector2)Me.position - Shell.Heart(foe)).magnitude > 1.3f))
				{
					break;
				}
				Body.linearVelocity = (Shell.Heart(foe) - (Vector2)Me.position).normalized * 30f;
				yield return new WaitForFixedUpdate();
			}
			Rest("Reach Dive");
		}
		float num2 = (foe ? Mathf.Sign(Me.position.x - foe.transform.position.x) : ((float)(-Way)));
		s = Off((num2 == 0f) ? 1f : num2);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
	}

	private IEnumerator Spear(GameObject foe)
	{
		if (Mathf.Abs(foe.transform.position.x - Me.position.x) - Shell.Girth(foe) < 2.5f)
		{
			IEnumerator s = Back();
			while (s.MoveNext())
			{
				yield return s.Current;
			}
		}
		if ((bool)foe)
		{
			IEnumerator s = Level(foe, 7f);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
			bool flag = !S.onGround;
			if ((bool)foe)
			{
				Meet(foe);
			}
			Voice("Silk:N Throw Start", always: true);
			Sound("Silk:N Throw Start");
			yield return Play(flag ? "NeedleThrow AnticA" : "NeedleThrow AnticG", 0.2f);
			Sound("Silk:Start Throw");
			Take("NeedleThrow Throwing");
			Loose(Place("Needle Throw", Me.position, 1.2f));
			yield return new WaitForSeconds(0.05f);
			Swing("Reach Spear", 2f);
			yield return new WaitForSeconds(0.14f);
			Rest("Reach Spear");
			yield return new WaitForSeconds(0.2f);
			yield return Play("NeedleThrow Catch", 0.1f);
		}
	}

	private IEnumerator Storm(GameObject foe)
	{
		IEnumerator s = Close(foe, 1.8f, 14f, "Sprint");
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		if ((bool)foe)
		{
			s = Level(foe, 7f);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
			Hold(floating: true);
			Voice("Silk:A Sphere Antic", always: true);
			Speed(0f, S.onGround ? 5 : 0);
			Play("AirSphere Antic", 0.13f);
			for (float t = 0f; t < 0.2f; t += Time.fixedDeltaTime)
			{
				Speed(0f, Body.linearVelocity.y * 0.85f);
				yield return new WaitForFixedUpdate();
			}
			Speed(0f, 0f);
			Sound("Silk:A Sphere Start");
			Show("Sphere Flash");
			Take("AirSphere Attack");
			GameObject ball = Loose(Place("Sphere Ball", Me.position, 1.4f, "", 0.72f));
			s = Many("Reach Storm", 5, 0.42f, 0.075f);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
			Sound("Silk:A Sphere End");
			if ((bool)ball)
			{
				Object.Destroy(ball);
			}
			yield return Play("AirSphere End", 0.12f);
			Hold();
			s = Back();
			while (s.MoveNext())
			{
				yield return s.Current;
			}
		}
	}

	private IEnumerator Through(GameObject foe)
	{
		IEnumerator s;
		if (Mathf.Abs(foe.transform.position.x - Me.position.x) - Shell.Girth(foe) > 7.5f)
		{
			s = Close(foe, 5f, 14f, "Sprint");
			while (s.MoveNext())
			{
				yield return s.Current;
			}
		}
		if ((bool)foe)
		{
			s = Level(foe, 3f);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
		}
		if ((bool)foe)
		{
			Meet(foe);
		}
		Voice("Silk:Silk Charge Begin", always: true);
		Sound("Silk:Silk Charge Begin");
		yield return Play("Silk Charge Antic", 0.2f);
		Sound("Silk:Silk Charge Start");
		Loose(Place("Silk Charge DashBurst", Me.position, 1f));
		Hold(floating: true);
		s = Rush("Reach Charge", "Silk Charge", 52f, 0.24f, 0.7f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		Hold();
		Speed(Way * 5, 8f);
		Take("Silk Charge End");
		for (float t = 0f; t < 0.7f && (!(t > 0.12f) || !S.onGround); t += Time.fixedDeltaTime)
		{
			yield return new WaitForFixedUpdate();
		}
		Speed(0f, 0f);
		if ((bool)foe)
		{
			Meet(foe);
		}
		Play("Land", 0.16f);
		yield return new WaitForSeconds(0.1f);
	}

	private GameObject? Strand()
	{
		return Loose(Place("Thread", Me.position, 4f, "Harpoon Thread#3"));
	}

	private static void Span(GameObject? thread, Vector2 a, Vector2 b, float thick = 1.3f)
	{
		if ((bool)thread)
		{
			tk2dSprite component = thread.GetComponent<tk2dSprite>();
			if ((object)component != null)
			{
				Bounds bounds = component.GetBounds();
				float z = Mathf.Atan2(b.y - a.y, b.x - a.x) * 57.29578f;
				float num = Mathf.Max((b - a).magnitude, 0.1f) / Mathf.Max(bounds.size.x, 0.1f);
				thread.transform.localScale = new Vector3(num, thick, 1f);
				thread.transform.rotation = Quaternion.Euler(0f, 0f, z);
				Vector2 vector = (a + b) / 2f - (Vector2)(thread.transform.rotation * new Vector3(bounds.center.x * num, bounds.center.y * thick, 0f));
				thread.transform.position = new Vector3(vector.x, vector.y, thread.transform.position.z);
				component.color = new Color(1f, 1f, 1f, Random.Range(0.7f, 1f));
			}
		}
	}

	private IEnumerator Bind(GameObject foe)
	{
		IEnumerator s = Level(foe, 1.2f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		Meet(foe);
		Voice("Harp:Antic", always: true);
		Sound("Harp:Antic");
		yield return Play("NeedleThrow AnticG", 0.17f);
		if (!foe)
		{
			yield break;
		}
		Take("NeedleThrow Throwing");
		Sound("Silk:Start Throw");
		Vector2 start = Hand;
		GameObject thread = Strand();
		GameObject needle = Loose(Place("Needle", start, 3f, "Needle Fall#0"));
		for (float t = 0f; t < 0.12f; t += Time.deltaTime)
		{
			if (!foe)
			{
				break;
			}
			Vector2 b = Vector2.Lerp(start, Shell.Heart(foe), t / 0.12f);
			Vector2 vector = Shell.Heart(foe) - start;
			if ((bool)needle)
			{
				needle.transform.position = new Vector3(b.x, b.y, needle.transform.position.z);
				needle.transform.rotation = Quaternion.Euler(0f, 0f, (Way > 0) ? (Mathf.Atan2(vector.y, vector.x) * 57.29578f) : (Mathf.Atan2(0f - vector.y, 0f - vector.x) * 57.29578f));
			}
			Span(thread, Hand, b);
			yield return null;
		}
		if ((bool)needle)
		{
			Object.Destroy(needle);
		}
		if (!foe)
		{
			yield break;
		}
		Sound("Silk:Needle Thunk");
		Hit(foe, 0.8f);
		Bound held = Bound.On(foe, 1f);
		if ((object)held == null)
		{
			if ((bool)thread)
			{
				Object.Destroy(thread);
			}
			yield return Play("NeedleThrow Catch", 0.1f);
			yield break;
		}
		GameObject[] rings = new GameObject[2]
		{
			Loose(Place("Swirl", Shell.Heart(foe), 3f, "Bind Silk Loop")),
			Loose(Place("Swirl", Shell.Heart(foe), 3f, "Bind Silk Loop"))
		};
		float wide = (Shell.Girth(foe) * 2f + 2.4f) / 6f;
		float high = 0.6f;
		float num = (from c in foe.GetComponents<Collider2D>()
			where c.enabled
			select c.bounds.size.y).DefaultIfEmpty(2f).Max();
		high = Mathf.Clamp(num / 4f, 0.4f, 1.6f);
		if ((bool)rings[1])
		{
			rings[1].GetComponent<tk2dSpriteAnimator>()?.PlayFrom("Bind Silk Loop", 0.2f);
		}
		Take("Harpoon Dash");
		Sound("Jump:Dash Start");
		Hold(floating: true);
		for (float t = 0f; t < 0.3f; t += Time.fixedDeltaTime)
		{
			if (!foe)
			{
				break;
			}
			if (!held)
			{
				break;
			}
			if (!held.Holds)
			{
				break;
			}
			float num2 = Mathf.Abs(foe.transform.position.x - Me.position.x) - Shell.Girth(foe) - 2.6f;
			if (num2 < 0.2f)
			{
				break;
			}
			Speed((float)Way * Mathf.Min(34f, num2 / Time.fixedDeltaTime), 0f);
			Wind();
			yield return new WaitForFixedUpdate();
		}
		Hold();
		Speed(0f, 0f);
		Take("Get Parry Prepare");
		while ((bool)foe && (bool)held && held.Holds)
		{
			Wind();
			Tilt(Mathf.Sin(Time.time * 40f) * 0.6f);
			yield return null;
		}
		Tilt(0f);
		GameObject[] array = rings;
		foreach (GameObject gameObject in array)
		{
			if ((bool)gameObject)
			{
				Object.Destroy(gameObject);
			}
		}
		if ((bool)thread)
		{
			Object.Destroy(thread);
		}
		if ((bool)foe)
		{
			Sound("AltSlash");
			Blade("AltSlash", "SlashEffectAlt", 0.9f);
		}
		yield return Play("SlashAlt", 0.14f);
		Rest("AltSlash");
		s = Back();
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		void Wind()
		{
			if ((bool)foe)
			{
				Vector2 b2 = Shell.Heart(foe);
				for (int i = 0; i < 2; i++)
				{
					if ((bool)rings[i])
					{
						rings[i].transform.localScale = new Vector3((i == 0) ? wide : (0f - wide), high + 0.4f, 1f);
						rings[i].transform.position = new Vector3(b2.x, b2.y + 0.6f * high + ((i == 0) ? high : (0f - high)) * 0.8f, foe.transform.position.z - 0.02f);
					}
				}
				Span(thread, Hand, b2);
			}
		}
	}

	protected override void Attack(AttackDirection where)
	{
		Do(PvpSlash(where));
	}

	private IEnumerator PvpSlash(AttackDirection where)
	{
		string part = where switch
		{
			AttackDirection.upward => "UpSlash",
			AttackDirection.downward => "DownSlash",
			_ => (Random.value < 0.5f) ? "Slash" : "AltSlash",
		};
		string clip = where switch
		{
			AttackDirection.upward => "UpSlash",
			AttackDirection.downward => "DownSlash",
			_ => (part == "AltSlash") ? "SlashAlt" : "Slash",
		};
		string fx = (part == "AltSlash") ? "SlashEffectAlt" : (part + "Effect");
		Sound(part);
		Blade(part, fx, 1.0f);
		yield return Play(clip, 0.16f);
		Rest(part);
	}

	protected override void Skills()
	{
		GameObject? foe = HeroController.SilentInstance ? HeroController.SilentInstance.gameObject : Foe(40f);
		if (foe == null) return;
		Pick((Cost: 3, Move: () => Spear(foe)), (Cost: 4, Move: () => Storm(foe)), (Cost: 4, Move: () => Through(foe)), (Cost: 3, Move: () => Rising(foe)));
	}

	protected override void Cry()
	{
		HeroController hc = HeroController.SilentInstance;
		if ((bool)hc && hc.woundAudioTable != null)
		{
			hc.woundAudioTable.SpawnAndPlayOneShot(Me.position);
		}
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
