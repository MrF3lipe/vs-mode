using System;
using System.Collections;
using System.Linq;
using GlobalEnums;
using UnityEngine;

namespace CrossBosses;

internal class Judge : Shell
{
	private LineRenderer? links;

	private AudioSource? whirr;

	private float depth;

	private GameObject? ball;

	private int turn;

	private float U => Mathf.Abs(transform.lossyScale.y);

	protected override float Heft => 1.2f;

	protected override float Steps => 9f;

	protected override float Runs => 9.4f;

	protected override float Lift
	{
		get
		{
			if (S.onGround && !Moving && Look.CurrentClip?.name == "Run")
			{
				return Look.CurrentFrame switch
				{
					1 => 0.18f, 
					2 => 0.42f, 
					3 => 0.3f, 
					_ => 0f, 
				};
			}
			return 0f;
		}
	}

	internal override float DashTime => 0.19f;

	protected override float Near => 3.6f;

	protected override float Pace => 6.5f;

	protected override Manner Ways => new Manner
	{
		Apart = 4f,
		Rest = 1.5f,
		Longest = 2.2f,
		Bold = 0.6f,
		Enter = Stomp,
		Aside = 0f
	};

	protected override void Awake()
	{
		base.Awake();
		whirr = Part("Spin Loop")?.GetComponent<AudioSource>();
		Transform transform = Part("Chain");
		if ((object)transform != null)
		{
			MeshRenderer component = transform.GetComponent<MeshRenderer>();
			Material material = (((object)component != null && (bool)component) ? component.sharedMaterial : null);
			float z = transform.position.z;
			UnityEngine.Object.DestroyImmediate(transform.gameObject);
			if ((bool)material)
			{
				GameObject gameObject = new GameObject("Links")
				{
					layer = base.gameObject.layer
				};
				gameObject.transform.SetParent(base.transform, worldPositionStays: false);
				links = gameObject.AddComponent<LineRenderer>();
				links.sharedMaterial = material;
				links.useWorldSpace = true;
				links.positionCount = 16;
				links.textureMode = LineTextureMode.Tile;
				LineRenderer? lineRenderer = links;
				float startWidth = (links.endWidth = 0.2f);
				lineRenderer.startWidth = startWidth;
				links.numCornerVertices = 2;
				links.enabled = false;
				depth = z;
			}
		}
		Reach("Reach Front", new Vector2(-2.4f, -0.4f), new Vector2(5.4f, 6f));
		Reach("Reach Round", new Vector2(-1.1f, 0f), new Vector2(7.8f, 6.8f));
		Reach("Reach Slam", new Vector2(-1.2f, -0.6f), new Vector2(5.6f, 7.4f));
		Reach("Reach Low", new Vector2(-2.3f, -2f), new Vector2(6f, 4.6f));
		Reach("Reach Up", new Vector2(-0.8f, 4.2f), new Vector2(6.2f, 6f));
		Reach("Reach Down", new Vector2(-0.4f, -3.4f), new Vector2(5f, 4.4f));
		Reach("Reach Body", new Vector2(0f, -1.4f), new Vector2(5f, 6.4f));
		Reach("Reach Charge", new Vector2(-1.2f, -1.8f), new Vector2(6.4f, 5f));
	}

	protected override string Pose(string hers, HeroControllerStates s, Vector2 speed)
	{
		if (s.dead || Defeat.Now)
		{
			return Defeat.Down ? "Stun Ground" : "Stun Air";
		}
		string result;
		if (hers == "Roar Lock")
		{
			result = "Antic#3";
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
				result = "Dash#1";
			}
			else if (hers.Contains("Bind") || hers.Contains("Needolin"))
			{
				result = "Sing";
			}
			else if (hers.Contains("Taunt") || hers.Contains("Challenge"))
			{
				result = "Roar";
			}
			else if (s.wallSliding)
			{
				result = "Evade#4";
			}
			else if (s.onGround)
			{
				if (hers.StartsWith("HardLand"))
				{
					result = "Land";
				}
				else if (Mathf.Abs(speed.x) > 1f)
				{
					result = "Run";
				}
				else
				{
					result = (hers.StartsWith("Land") ? "Dash Land" : "Idle");
				}
			}
			else
			{
				result = ((speed.y > 1.5f) ? "Leap Rise" : "Leap Fall");
			}
		}
		return result;
	}

	protected override void Cry()
	{
		Voice("Stun Damage", always: true);
	}

	internal override bool Instead(HeroSounds what)
	{
		switch (what)
		{
		case HeroSounds.JUMP:
		case HeroSounds.WALLJUMP:
			return Sound("OJump Antic");
		case HeroSounds.BACKDASH:
		case HeroSounds.DASH:
			return Sound("Dash Antic");
		case HeroSounds.SOFT_LANDING:
			return Sound("Dash Land");
		case HeroSounds.HARD_LANDING:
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
			Shake("SmallShake");
		}
		else
		{
			Voice("Sing", always: true);
		}
	}

	private void Ring(float size, int from, int to, float seconds, float up = 0f, bool burns = false, bool rising = false)
	{
		Unring();
		Transform transform = Part(burns ? "Swing Attack Flame" : "Swing Attack");
		if ((object)transform == null)
		{
			return;
		}
		tk2dSpriteAnimator component = transform.GetComponent<tk2dSpriteAnimator>();
		if ((object)component == null)
		{
			return;
		}
		tk2dSpriteAnimationClip clipByName = component.GetClipByName("Spin Attack");
		if (clipByName != null)
		{
			transform.localScale = new Vector3(size * Gear.Longer.x, (rising ? (0f - size) : size) * Gear.Longer.y, 1f);
			transform.localPosition = new Vector3(-1.1f, 0.3f + up, transform.localPosition.z);
			transform.gameObject.SetActive(value: true);
			MeshRenderer component2 = transform.GetComponent<MeshRenderer>();
			if ((object)component2 != null)
			{
				component2.enabled = true;
			}
			float num = ((seconds > 0f) ? ((float)(to - from + 1) / (seconds * Calm)) : clipByName.fps);
			component.Play(clipByName, ((float)from + 0.01f) / num, num);
		}
	}

	private void Unring()
	{
		Rest("Swing Attack");
		Rest("Swing Attack Flame");
	}

	private void Whirr(bool on)
	{
		if ((bool)whirr)
		{
			if (on && !whirr.isPlaying)
			{
				whirr.volume = 1f;
				whirr.Play();
			}
			else if (!on && whirr.isPlaying)
			{
				whirr.Stop();
			}
		}
	}

	protected override void End()
	{
		base.End();
		Unring();
		Whirr(on: false);
		if ((bool)links)
		{
			links.enabled = false;
		}
		if ((bool)ball)
		{
			UnityEngine.Object.Destroy(ball);
		}
		ball = null;
	}

	protected override void Attack(AttackDirection where)
	{
		switch (where)
		{
		case AttackDirection.upward:
			Busy(0.22f, 0.35f);
			Do(Up());
			return;
		case AttackDirection.downward:
			if (!S.onGround)
			{
				Busy(0.2f, 0.3f);
				Do(Pogo("Spin End", "Stomp", (Clip: "Leap Rise", From: 0, To: 2), (Clip: "Dash Land", From: 0, To: 1), (Clip: "Leap Fall", From: 0, To: 1)));
				return;
			}
			break;
		}
		if (Charging)
		{
			Voice("Dash Antic");
			Sound("Throw Rise");
			Do(Charge("Reach Low", 1f, (Clip: "Charge", From: 0, To: 0), (Clip: "Charge End", From: 0, To: 1), (Clip: "Charge End", From: 2, To: 5), 28f, 0.16f));
		}
		else if (!S.onGround)
		{
			Do(High(Aloft()));
		}
		else
		{
			Do(Swings(Next()));
		}
	}

	private IEnumerator Swings(int n)
	{
		switch (n)
		{
		case 0:
			Sound("Throw Rise");
			Voice("Spin Antic");
			Swing("Reach Front", 0.7f);
			Ring(0.95f, 6, 8, 0.16f, 0f, burns: false, rising: true);
			yield return Play("Spinning", 0.16f, 0, 1);
			Rest("Reach Front");
			Unring();
			yield return Play("Spinning", 0.09f, 2, 2);
			break;
		case 1:
			Sound("Catch");
			Swing("Reach Round", 0.7f);
			Ring(0.95f, 5, 9, 0.18f);
			yield return Play("Spinning", 0.18f, 2, 4);
			Rest("Reach Round");
			Unring();
			yield return Play("Spin End", 0.09f, 1, 1);
			break;
		default:
			Voice("Throw Rise");
			Step(0.8f, 0.1f);
			yield return Play("Stomp Land", 0.05f, 0, 0);
			Sound("Stomp Land");
			Swing("Reach Slam", 1.1f);
			Show("Land Effect", 0.9f);
			Shake("SmallShake");
			yield return Play("Stomp Land", 0.12f, 1, 2);
			Rest("Reach Slam");
			yield return Play("Stomp Recover", 0.17f, 0, 2);
			break;
		}
	}

	private IEnumerator High(int n)
	{
		if (n == 0)
		{
			Sound("Throw Rise");
			Voice("Spin Antic");
			Swing("Reach Front", 0.7f);
			Ring(0.95f, 7, 8, 0.12f);
			yield return Play("Throw", 0.12f, 0, 1);
			Rest("Reach Front");
			Unring();
			yield return Play("Throw Pull", 0.06f);
		}
		else
		{
			Sound("Catch");
			Swing("Reach Round", 0.7f);
			Ring(0.95f, 5, 8, 0.13f);
			yield return Play("Spinning", 0.13f, 3, 5);
			Rest("Reach Round");
			Unring();
			yield return Play("Leap Fall", 0.06f, 0, 0);
		}
	}

	private IEnumerator Up()
	{
		Sound("Catch");
		Swing("Reach Up", 0.8f, 90f);
		Ring(0.85f, 6, 9, 0.14f, 3.6f);
		yield return Play("Spinning", 0.14f, 3, 5);
		Rest("Reach Up");
		Unring();
		yield return Play("Spin End", 0.07f, 2, 2);
	}

	protected override void Skills()
	{
		Pick((Cost: 1, Move: Fling), (Cost: 4, Move: Blazing), (Cost: 6, Move: Rage), (Cost: 4, Move: S.onGround ? new Func<IEnumerator>(Court) : new Func<IEnumerator>(Stomp)));
	}

	protected override Func<IEnumerator>? Heavy(int way)
	{
		return Onto;
	}

	private IEnumerator Onto()
	{
		bool air = !S.onGround;
		Hold(air);
		GameObject foe = Foe(18f);
		Meet(foe);
		Voice("Jump Antic", always: true);
		if (!air)
		{
			Sound("Jump Antic");
			yield return Play("Antic", 0.09f, 2, 4);
		}
		Vector2 from = Me.position;
		float num = (foe ? Mathf.Clamp(Shell.Heart(foe).x - from.x, -9f, 9f) : ((float)(Way * 7)));
		Vector2 down = Shell.Ground(from, from.x + num);
		float floor = down.y + Height;
		Vector2 top = Shell.Air(from, new Vector2(from.x + num * (air ? 0.35f : 0.55f), Mathf.Max(from.y, floor + (air ? 0f : 3.2f)) + 1.4f));
		Shake("SmallShake");
		Take("Leap Rise");
		float up = (air ? 0.12f : 0.2f) * Calm;
		for (float t = 0f; t < 1f; t += Time.fixedDeltaTime / up)
		{
			Keep();
			Body.linearVelocity = Vector2.zero;
			Me.position = Vector2.Lerp(from, top, 1f - (1f - t) * (1f - t));
			yield return new WaitForFixedUpdate();
		}
		num = ((!foe) ? down.x : Mathf.Clamp(Shell.Heart(foe).x, Mathf.Min(from.x - 10f, top.x - 4f), Mathf.Max(from.x + 10f, top.x + 4f)));
		Take("Leap Fall");
		Guard(on: true);
		Swing("Reach Body", 0.8f, 270f);
		Vector2 way = (new Vector2(Mathf.Clamp(num, top.x - 6f, top.x + 6f), floor) - (Vector2)Me.position).normalized;
		if (way.y > -0.45f)
		{
			way = new Vector2(way.x, -0.45f).normalized;
		}
		for (float t = 0f; t < 0.6f; t += Time.fixedDeltaTime)
		{
			if (S.onGround)
			{
				break;
			}
			Keep();
			Body.linearVelocity = way * (Alone ? 38 : 54);
			yield return new WaitForFixedUpdate();
		}
		Rest("Reach Body");
		Speed(0f, 0f);
		Guard(on: false);
		if (S.onGround)
		{
			Hold();
			Sound("Land");
			Voice("Land", always: true);
			Show("Land Effect", 1.1f);
			Shake("EnemyKillShake");
			Blast(Feet + Vector2.up * 0.9f, 2.8f, 1.25f);
			yield return Play("Land", 0.34f, 0, 5);
		}
	}

	private void Stretch(Vector2 hand, Vector2 end, float slack)
	{
		if ((bool)links)
		{
			links.enabled = true;
			for (int i = 0; i < links.positionCount; i++)
			{
				float num = (float)i / ((float)links.positionCount - 1f);
				Vector2 vector = Vector2.Lerp(hand, end, num) + Vector2.down * slack * 4f * num * (1f - num);
				links.SetPosition(i, new Vector3(vector.x, vector.y, depth));
			}
		}
	}

	private IEnumerator Fling()
	{
		float since = Time.time;
		bool air = !S.onGround;
		Hold(air);
		GameObject foe = Foe(15f);
		Meet(foe);
		Voice("Throw Antic", always: true);
		Sound("Throw Antic");
		yield return Play("Throw Start", 0.1f, 5, 6);
		yield return Play("Throw Start", 0.05f, 7, 7);
		float x = Me.position.x + (float)Way * 8.5f;
		if ((bool)foe && (Shell.Heart(foe).x - Me.position.x) * (float)Way > 0f)
		{
			x = Me.position.x + (float)Way * Mathf.Clamp(Mathf.Abs(Shell.Heart(foe).x - Me.position.x), 3f, 10f);
		}
		Vector2 at = Shell.Ground(Feet + Vector2.up, x);
		if ((bool)foe && Shell.Heart(foe).y - at.y > 5f)
		{
			at = Shell.Heart(foe);
		}
		else
		{
			at += Vector2.up * 0.5f;
		}
		Vector2 top = transform.TransformPoint(new Vector3(-0.5f, 4.7f));
		Voice("Throw Rise", always: true);
		Sound("Throw Rise");
		Look.Play("Throw");
		ball = Place("Censer Throw", top, 4f);
		float lasts = 0.23f * Calm;
		for (float t = 0f; t < 1f; t += Time.fixedDeltaTime / lasts)
		{
			if (air)
			{
				Keep();
			}
			Speed(0f, air ? 0f : Body.linearVelocity.y);
			Vector2 end = Vector2.Lerp(top, at, t) + Vector2.up * 4f * 2.6f * t * (1f - t);
			if ((bool)ball)
			{
				ball.transform.position = new Vector3(end.x, end.y, ball.transform.position.z);
				ball.transform.Rotate(0f, 0f, (float)(-Way * 900) * Time.fixedDeltaTime);
			}
			Stretch(Hand(), end, -1.2f * (1f - t));
			yield return new WaitForFixedUpdate();
		}
		if ((bool)ball)
		{
			ball.SetActive(value: false);
		}
		Sound("Slam Type");
		Shake("AverageShake");
		GameObject slam = Place("Censer Slam", at, 3f);
		Stretch(Hand(), at, 0.5f);
		Blast(at + Vector2.up * 0.3f, 2f, 1f);
		for (float t = 0f; t < 0.1f * Calm; t += Time.fixedDeltaTime)
		{
			if (air)
			{
				Keep();
			}
			Speed(0f, air ? 0f : Body.linearVelocity.y);
			yield return new WaitForFixedUpdate();
		}
		IEnumerator s = Longer(since);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		if (Held && Pay(1))
		{
			Sound("Add Flame");
			GameObject gameObject = Place("Censer Slam Flame", at, 2.2f);
			if ((object)gameObject != null)
			{
				Animator[] componentsInChildren = gameObject.GetComponentsInChildren<Animator>(includeInactive: true);
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].speed = 2.6f;
				}
			}
			for (float t = 0f; t < 0.24f * Calm; t += Time.fixedDeltaTime)
			{
				if (air)
				{
					Keep();
				}
				Speed(0f, air ? 0f : Body.linearVelocity.y);
				yield return new WaitForFixedUpdate();
			}
			Shake("AverageShake");
			Blast(at + Vector2.up * 0.6f, 2.8f, 0.8f);
			yield return new WaitForSeconds(0.12f);
		}
		if ((bool)slam)
		{
			UnityEngine.Object.Destroy(slam);
		}
		if ((bool)ball)
		{
			ball.SetActive(value: true);
		}
		Play("Pull Antic", 0.05f);
		Sound("Pull Back");
		Look.Play("Throw Pull");
		for (float t = 0f; t < 1f; t += Time.fixedDeltaTime / 0.13f)
		{
			if (air)
			{
				Keep();
			}
			Speed(0f, air ? 0f : Body.linearVelocity.y);
			Vector2 vector = transform.TransformPoint(new Vector3(1.5f, 0.1f));
			Vector2 end2 = Vector2.Lerp(at, vector, t * t);
			if ((bool)ball)
			{
				ball.transform.position = new Vector3(end2.x, end2.y, ball.transform.position.z);
			}
			Stretch(vector, end2, 0f);
			yield return new WaitForFixedUpdate();
		}
		if ((bool)ball)
		{
			UnityEngine.Object.Destroy(ball);
		}
		ball = null;
		if ((bool)links)
		{
			links.enabled = false;
		}
		Sound("Catch");
		yield return Play("Catch", 0.13f);
		Vector2 Hand()
		{
			return transform.TransformPoint(new Vector3(-4.3f, -1.7f));
		}
	}

	private GameObject? Kindle(string part, Vector2 at, float seconds, float size = 1f)
	{
		GameObject go = Place(part, at, seconds, "", size);
		if ((object)go == null)
		{
			return null;
		}
		foreach (Transform item in go.transform)
		{
			item.gameObject.SetActive(value: true);
		}
		ParticleSystem[] componentsInChildren = go.GetComponentsInChildren<ParticleSystem>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].Play();
		}
		SpriteRenderer[] glow = go.GetComponentsInChildren<SpriteRenderer>();
		Game.Instance.StartCoroutine(Dim());
		return go;
		IEnumerator Dim()
		{
			Color[] own = glow.Select((SpriteRenderer g) => g.color).ToArray();
			for (float t = 0f; t < seconds; t += Time.deltaTime)
			{
				if (!go)
				{
					break;
				}
				float num = Mathf.Clamp01(1.25f - 1.6f * t / seconds);
				for (int num2 = 0; num2 < glow.Length; num2++)
				{
					if ((bool)glow[num2])
					{
						glow[num2].color = new Color(own[num2].r, own[num2].g, own[num2].b, own[num2].a * num);
					}
				}
				yield return null;
			}
		}
	}

	private void Column(Vector2 floor, float size, float wait, float power, HeroHit.Several of)
	{
		GameObject go = Place("Column", floor, wait + 1.6f, "", size, 0f, play: false);
		if ((object)go == null)
		{
			return;
		}
		Transform smoke = go.transform.Find("Pt Antic");
		Transform fire = go.transform.Find("Pt Attack");
		ParticleSystem[] componentsInChildren = go.GetComponentsInChildren<ParticleSystem>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].Stop(withChildren: true, ParticleSystemStopBehavior.StopEmittingAndClear);
		}
		if ((bool)smoke)
		{
			componentsInChildren = smoke.GetComponentsInChildren<ParticleSystem>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].Play();
			}
		}
		float high = 12f * Mathf.Abs(go.transform.lossyScale.y);
		Shell.Later(wait, () =>
		{
			if ((bool)go)
			{
				if ((bool)smoke)
				{
					ParticleSystem[] componentsInChildren2 = smoke.GetComponentsInChildren<ParticleSystem>();
					for (int j = 0; j < componentsInChildren2.Length; j++)
					{
						componentsInChildren2[j].Stop(withChildren: true, ParticleSystemStopBehavior.StopEmitting);
					}
				}
				if ((bool)fire)
				{
					ParticleSystem[] componentsInChildren2 = fire.GetComponentsInChildren<ParticleSystem>();
					for (int j = 0; j < componentsInChildren2.Length; j++)
					{
						componentsInChildren2[j].Play();
					}
				}
				if ((bool)this)
				{
					Sound("Column:Flare");
					Shake("SmallShake");
					Blast(floor + Vector2.up * high / 2f, new Vector2(1.7f, high), power, of, 0.2f);
				}
			}
		});
	}

	private IEnumerator Blazing()
	{
		bool air = !S.onGround;
		Hold(air);
		Meet(Foe(16f));
		Voice("Charge Antic 1", always: true);
		Sound("Charge Antic 1");
		Speed(-Way * 4, air ? 4f : Body.linearVelocity.y);
		yield return Play("Charge Antic", 0.09f, 1, 1);
		Sound("Charge Flame");
		Kindle("Charge Antic Flame", transform.position, 0.8f);
		Speed(0f, air ? 0f : Body.linearVelocity.y);
		yield return Play("Charge Antic", 0.15f, 2, 3);
		float lean = (air ? Slant(16f, 6f, 62f, 28f) : 0f);
		Sound("Charge Start");
		Voice("Charge Start", always: true);
		Shake("AverageShake");
		Whirr(on: true);
		if (!air)
		{
			Show("Charge Grind", 0.4f);
		}
		HeroHit.Several of = new HeroHit.Several
		{
			Most = 2
		};
		StartCoroutine(Trail(of));
		IEnumerator s = Rush("Reach Charge", "Charge#1", 46f, 0.36f, 0.45f, 3, lean);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		Whirr(on: false);
		Rest("Charge Grind");
		Hold(!S.onGround);
		Speed(Way * 9, 0f);
		Sound("Charge End");
		yield return Play("Charge End", 0.3f, 0, 5);
	}

	private IEnumerator Trail(HeroHit.Several of)
	{
		float last = Me.position.x - (float)Way * 0.5f;
		int i = 0;
		while (i < 5)
		{
			if (Mathf.Abs(Me.position.x - last) > 1.9f && Moving)
			{
				last = Me.position.x;
				i++;
				Vector2? vector = Shell.Floor(Feet, last, 9f);
				if (vector.HasValue)
				{
					Vector2 valueOrDefault = vector.GetValueOrDefault();
					Column(valueOrDefault, 0.62f, 0.3f, 0.5f, of);
				}
			}
			yield return new WaitForFixedUpdate();
		}
	}

	private IEnumerator Rage()
	{
		bool air = !S.onGround;
		Hold(air);
		Voice("Rage Roar 1", always: true);
		Sound("Flame Roar 1");
		Kindle("Roar Glow Antic", base.transform.position, 0.7f);
		yield return Play("Roar", 0.16f, 0, 2);
		Sound("Flame Roar 4");
		Kindle("Roar Glow", base.transform.position, 1.3f);
		Shake("BigShake");
		Lighten(0.2f);
		Blast(base.transform.position, 3.4f, 0.7f);
		yield return Play("Roar", 0.15f, 3, 5);
		yield return Play("Spin Start", 0.07f, 6, 7);
		Sound("Spinning");
		Whirr(on: true);
		Look.Play("Spinning");
		Ring(1.4f, 0, 9, 0f, 0f, burns: true);
		Transform transform = Part("Swing Flame");
		if ((object)transform != null)
		{
			transform.localScale = Vector3.one * 1.4f;
			Show("Swing Flame", 0.8f);
		}
		HeroHit.Several of = new HeroHit.Several
		{
			Most = 2
		};
		for (int i = 0; i < 3; i++)
		{
			for (int j = -1; j < 2; j += 2)
			{
				int way = j;
				Shell.Later((0.05f + 0.15f * (float)i) * Calm, () =>
				{
					if ((bool)this)
					{
						Front(way, 0.4f, of);
					}
				});
			}
		}
		IEnumerator s = Many("Swing Attack Flame/Hit Circle", 4, 0.33f, 0.13f, () =>
		{
			if (air)
			{
				Keep();
			}
			Speed(0f, air ? 0f : Body.linearVelocity.y);
		});
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		Unring();
		Whirr(on: false);
		ParticleSystem[] array = Part("Pt Swing Flame End")?.GetComponentsInChildren<ParticleSystem>(includeInactive: true) ?? Array.Empty<ParticleSystem>();
		for (int num = 0; num < array.Length; num++)
		{
			array[num].Play();
		}
		Sound("Spin End");
		Voice("Spin End");
		yield return Play("Spin End", 0.24f);
	}

	private void Front(int side, float power, HeroHit.Several of)
	{
		GameObject go = Place("Front", transform.position, 1.7f, "", 0.55f);
		Vector2 from;
		GameObject harm;
		if ((object)go != null)
		{
			Vector3 localScale = go.transform.localScale;
			go.transform.localScale = new Vector3((float)(-side) * Mathf.Abs(localScale.x), localScale.y, 1f);
			Sound("Front:Flare");
			from = go.transform.position;
			harm = new GameObject("Reach Fire")
			{
				layer = 17
			};
			harm.SetActive(value: false);
			harm.transform.SetParent(go.transform, worldPositionStays: false);
			harm.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
			BoxCollider2D boxCollider2D = harm.AddComponent<BoxCollider2D>();
			boxCollider2D.isTrigger = true;
			boxCollider2D.offset = new Vector2(-7f, -1f);
			boxCollider2D.size = new Vector2(5f, 18f);
			HeroHit heroHit = harm.AddComponent<HeroHit>();
			heroHit.Power = power;
			heroHit.Direction = ((side <= 0) ? 180 : 0);
			heroHit.Fixed = Blow;
			heroHit.Of = of;
			harm.SetActive(value: true);
			Game.Instance.StartCoroutine(Run());
		}
		IEnumerator Run()
		{
			for (float t = 0f; t < 0.6f; t += Time.deltaTime)
			{
				if (!go)
				{
					break;
				}
				float num = t / 0.6f;
				go.transform.position = new Vector3(from.x + (float)side * 5.5f * (1f - (1f - num) * (1f - num)), from.y, go.transform.position.z);
				if (t > 0.42f && (bool)harm)
				{
					UnityEngine.Object.Destroy(harm);
				}
				yield return null;
			}
		}
	}

	private IEnumerator Court()
	{
		Hold();
		Speed(0f, 0f);
		GameObject foe = Foe(24f);
		Meet(foe);
		Voice("Rage Roar 1", always: true);
		Sound("Flame Roar 1");
		yield return Play("Roar", 0.12f, 0, 2);
		Shake("AverageShake");
		int way = Way;
		Vector2 from = Feet;
		Vector2 heart = (foe ? Shell.Heart(foe) : (from + new Vector2(way * 6, 1f)));
		bool high = heart.y - from.y > 5f;
		float apart = (foe ? Shell.Girth(foe) : 1f) + 2f;
		for (int i = -1; i < 2; i += 2)
		{
			int s = i;
			Shell.Later((i == way) ? 0f : 0.17f, () =>
			{
				if ((bool)this)
				{
					Game.Instance.StartCoroutine(Bailiff(Shell.Ground(from + Vector2.up, (foe ? Shell.Heart(foe).x : heart.x) + (float)s * apart), -s, foe, high));
				}
			});
		}
		yield return Play("Roar", 0.36f, 3, 5);
	}

	private IEnumerator Bailiff(Vector2 floor, int way, GameObject? foe, bool high)
	{
		tk2dSpriteAnimator he = Enlist("Judge", floor, way, left: false, "Idle");
		if ((object)he == null)
		{
			yield break;
		}
		Vector2 to = he.transform.position;
		if (high && (bool)foe)
		{
			to.y = Shell.Heart(foe).y + 0.4f;
		}
		he.transform.position = new Vector3(to.x - (float)(way * 8), to.y + 5f, he.transform.position.z);
		HeroHit.Several of = new HeroHit.Several();
		Heard("Judge", "Jump");
		he.Play("Jump");
		yield return Shell.Carry(he, to, 0.34f, 1f, 3f);
		if (!he)
		{
			yield break;
		}
		Heard("Judge", "Jump Swipe 1");
		Shell.Act(he, "Jump Swipe", 0.12f);
		Cut(he, "JumpSwipe Hit 1", 0.7f, way, of, 0.08f);
		Shell.Later(0.06f, () =>
		{
			if ((bool)he)
			{
				Cut(he, "JumpSwipe Hit 2", 0.7f, way, of, 0.1f);
			}
		});
		yield return new WaitForSeconds(0.08f);
		if (!he)
		{
			yield break;
		}
		if (!high)
		{
			Heard("Judge", "Swipe Thump?");
			Shell.Flare(he, "Club Slam Effect");
			Shell.Kick(he, "Pt Thump", 0.1f);
			if ((bool)this)
			{
				Shake("SmallShake");
			}
		}
		yield return Shell.Act(he, "Jump Swipe End", 0.24f);
		if ((bool)he)
		{
			Heard("Judge", "Evade");
			he.Play("Jump");
			yield return Shell.Off(he, new Vector2(-way * 16, 30f), 0.38f);
		}
	}

	private IEnumerator Stomp()
	{
		bool low = S.onGround;
		Hold(floating: true);
		Voice("Stomp JumpAntic", always: true);
		Sound("Stomp JumpAntic");
		Kindle("Stomp Antic Flame", base.transform.position, 0.9f);
		GameObject gameObject = Foe(9f);
		float x = (gameObject ? Mathf.Clamp((Shell.Heart(gameObject).x - Me.position.x) / 0.3f, -26f, 26f) : 0f);
		if (low)
		{
			Shake("SmallShake");
			Play("Stomp Leap", 0.22f, 0, 3);
			float up = 36f;
			for (float t = 0f; t < 0.22f * Calm; t += Time.fixedDeltaTime)
			{
				Keep();
				Speed(x, up);
				up *= 0.89f;
				yield return new WaitForFixedUpdate();
			}
		}
		else
		{
			Speed(x * 0.4f, 8f);
			yield return Play("Stomp Leap", 0.12f, 2, 3);
		}
		Speed(0f, 1f);
		yield return Play("Stomp Leap", 0.07f, 4, 6);
		Voice("Stomp Down", always: true);
		IEnumerator s = Fall("Reach Down", "Stomp", 90f, Alone ? 44 : 62, 0.6f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		if (!S.onGround)
		{
			yield break;
		}
		Hold();
		Sound("Stomp Land");
		Sound("Stomp Flames");
		Show("Land Effect", 1.1f);
		Shake("BigShake");
		Play("Stomp Land", 0.18f);
		Blast(Feet + Vector2.up, 3f, low ? 0.9f : 0.95f);
		HeroHit.Several of = new HeroHit.Several();
		for (int i = -1; i < 2; i += 2)
		{
			Transform transform = Part("Wave");
			if ((object)transform != null)
			{
				Shot shot = Shot.Throw(transform.gameObject, Feet + new Vector2((float)i * 1.2f, 0.1f), new Vector2(i * 16, 0f), new Vector2(i * 45, 0f), low ? 0.55f : 0.7f, this, 0.7f, Blow);
				HeroHit component = shot.GetComponent<HeroHit>();
				if ((object)component != null)
				{
					component.Of = of;
				}
				ParticleSystem[] componentsInChildren = shot.GetComponentsInChildren<ParticleSystem>();
				for (int j = 0; j < componentsInChildren.Length; j++)
				{
					componentsInChildren[j].Play();
				}
			}
		}
		yield return new WaitForSeconds(0.18f);
		yield return Play("Stomp Recover", 0.26f, 0, 4);
	}

	protected override IEnumerator? Help(Vector2 to, bool ground, GameObject foe)
	{
		float num = Mathf.Abs(to.x);
		if (!ground || num > 18f)
		{
			return null;
		}
		turn++;
		if (turn % 7 == 0)
		{
			return Rage();
		}
		if (to.y > 4f)
		{
			return Fling();
		}
		if (num < 4.5f)
		{
			if (turn % 2 != 0)
			{
				return All();
			}
			return Stomp();
		}
		return (turn % 3) switch
		{
			0 => Onto(), 
			1 => Fling(), 
			_ => (num < 13f) ? Blazing() : Onto(), 
		};
	}

	private IEnumerator All()
	{
		Speed(0f, 0f);
		for (int i = 0; i < 3; i++)
		{
			IEnumerator s = Swings(i);
			while (s.MoveNext())
			{
				yield return s.Current;
			}
		}
	}
}
