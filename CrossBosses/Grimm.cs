using System;
using System.Collections;
using System.Collections.Generic;
using GlobalEnums;
using UnityEngine;

namespace CrossBosses;

internal class Grimm : Shell
{
	private class Thorn : MonoBehaviour
	{
		private tk2dSpriteAnimator look;

		private Collider2D[] shapes;

		public void Ready()
		{
			look = GetComponent<tk2dSpriteAnimator>();
			shapes = GetComponents<Collider2D>();
			Collider2D[] array = shapes;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].enabled = false;
			}
			MeshRenderer component = GetComponent<MeshRenderer>();
			if ((object)component != null)
			{
				component.enabled = true;
			}
			gameObject.SetActive(value: true);
			if ((bool)look)
			{
				look.Play("Spike Ready");
			}
			UnityEngine.Object.Destroy(gameObject, 2f);
		}

		public void Strike(float power, int blow, Shell by, HeroHit.Several of)
		{
			if (!this)
			{
				return;
			}
			HeroHit component = GetComponent<HeroHit>();
			component.Power = power;
			component.Direction = 90f;
			component.Fixed = blow;
			component.Of = of;
			component.OnHit = (GameObject _) =>
			{
				if ((bool)by)
				{
					by.Thump(hard: false);
				}
			};
			if ((bool)look)
			{
				look.Play("Spike Up");
			}
			Collider2D[] array = shapes;
			for (int num = 0; num < array.Length; num++)
			{
				array[num].enabled = true;
			}
			StartCoroutine(Go());
		}

		private IEnumerator Go()
		{
			yield return new WaitForSeconds(0.3f);
			Collider2D[] array = shapes;
			foreach (Collider2D collider2D in array)
			{
				if ((bool)collider2D)
				{
					collider2D.enabled = false;
				}
			}
			if ((bool)look)
			{
				look.Play("Spike Down");
			}
			yield return new WaitForSeconds(0.2f);
			UnityEngine.Object.Destroy(gameObject);
		}
	}

	private bool dimmed;

	private int turn;

	protected override string Running => "Evade";

	internal override float DashTime => 0.19f;

	protected override Manner Ways => new Manner
	{
		Apart = 5.4f,
		Rest = 1.7f,
		Longest = 2f,
		Bold = 0.4f,
		Enter = Drill,
		Out = "Tele Out",
		In = "Tele In",
		Gone = "Tele Out",
		Came = "Tele In",
		Flare = Flames
	};

	protected override void Awake()
	{
		base.Awake();
		Reach("Reach Up", new Vector2(-0.4f, 2.6f), new Vector2(5.2f, 6f));
		Reach("Reach Rise", new Vector2(-0.4f, 1.3f), new Vector2(5.2f, 8.6f));
		Reach("Reach Down", new Vector2(0f, -2.6f), new Vector2(3.4f, 4.4f));
		Reach("Reach Front", new Vector2(-2.6f, -0.4f), new Vector2(6.6f, 5f));
		Reach("Reach Round", new Vector2(-0.4f, -0.4f), new Vector2(11f, 5f));
		Reach("Reach Balloon", new Vector2(0f, -0.6f), new Vector2(7f, 6.8f));
	}

	protected override string Pose(string hers, HeroControllerStates s, Vector2 speed)
	{
		if (s.dead || Defeat.Now)
		{
			return Defeat.Down ? "G Dash Antic#3" : "Death Stun";
		}
		string result;
		if (hers == "Roar Lock")
		{
			result = "Slash Antic#2";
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
				result = "Death Stun";
			}
			else if (s.dashing || s.backDashing)
			{
				result = "Tele Out*0.2";
			}
			else if (hers.Contains("Bind") || hers.Contains("Needolin"))
			{
				result = "Absorb Start";
			}
			else if (hers.Contains("Taunt") || hers.Contains("Challenge"))
			{
				result = "Bow";
			}
			else if (s.wallSliding)
			{
				result = "Evade End#0";
			}
			else if (s.onGround)
			{
				if (hers.StartsWith("HardLand"))
				{
					result = "G Dash Antic#2";
				}
				else if (Mathf.Abs(speed.x) > 1f)
				{
					result = "Evade";
				}
				else
				{
					result = (hers.StartsWith("Land") ? "Evade End" : "Idle");
				}
			}
			else
			{
				result = ((speed.y > 1.5f) ? "Air Dash Antic#2" : "Balloon Antic");
			}
		}
		return result;
	}

	protected override void Cry()
	{
		Sound("Evade Antic");
	}

	internal override bool Instead(HeroSounds what)
	{
		if ((uint)(what - 6) <= 1u)
		{
			return Sound("Evade");
		}
		return false;
	}

	internal override void Dashed()
	{
		Petals("Dust Ground", 0.12f);
	}

	internal override void Healing(bool done)
	{
		if (done)
		{
			Flames();
			Sound("Tele In");
		}
		else
		{
			Sound("Spike Antic");
		}
	}

	private void Flames()
	{
		Burst("Tele In Effects/Flame Pillar", 0.24f, "Pillar");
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
			Sound("Slash 1");
			Petals("Dust Ground", 0.1f);
			Do(Charge("Reach Front", 1f, (Clip: "Slash 1", From: 0, To: 0), (Clip: "Slash 3", From: 0, To: -1), (Clip: "Slash Recover", From: 1, To: 1), 30f));
		}
		else if (!S.onGround)
		{
			Do(Slash(Aloft(), 0.7f));
		}
		else
		{
			int num = Next();
			Do(Slash(num, (num == 2) ? 1.1f : 0.7f));
		}
	}

	private IEnumerator Slash(int number, float power)
	{
		string part = ((number == 2) ? "Reach Round" : "Reach Front");
		Sound("Slash 1");
		if (S.onGround)
		{
			Petals("Dust Ground", 0.06f);
		}
		Swing(part, power);
		if (number != 1)
		{
			yield return Play("Slash 1", 0.035f);
			yield return Play("Slash 2", 0.07f);
		}
		if (number != 0)
		{
			yield return Play("Slash 3", (number == 1) ? 0.1f : 0.05f);
		}
		Rest(part);
		yield return Play("Slash Recover", (number == 2) ? 0.17f : 0.09f, (number != 2) ? 1 : 0);
	}

	private IEnumerator Up()
	{
		Sound("Slash 1");
		Swing("Reach Up", 0.8f, 90f);
		yield return Play("Uppercut", 0.13f);
		Rest("Reach Up");
		yield return Play("Slash Recover", 0.07f, 1, 1);
	}

	private IEnumerator Down()
	{
		Shell.Hero.CancelHeroJump();
		Sound("AD Fire");
		bool bounced = false;
		HeroHit heroHit = Swing("Reach Down", 0.8f, 270f);
		if ((object)heroHit != null)
		{
			heroHit.OnHit = (GameObject _) =>
			{
				Spring();
			};
			heroHit.OnPlate = Spring;
		}
		Look.Play("Air Dash");
		for (float t = 0f; t < 0.34f; t += Time.fixedDeltaTime)
		{
			if (bounced)
			{
				break;
			}
			if (S.onGround)
			{
				break;
			}
			Speed(Body.linearVelocity.x, -26f);
			yield return new WaitForFixedUpdate();
		}
		Rest("Reach Down");
		Busy(0f, bounced ? 0.06f : 0.1f);
		if (bounced)
		{
			yield return Play("Air Dash Antic", 0.2f, 0, 4);
		}
		else if (S.onGround)
		{
			Petals("Dust Ground", 0.08f);
			yield return Play("G Dash Antic", (Mathf.Abs(Shell.Hero.move_input) > 0.1f) ? 0.06f : 0.16f, 0, 1);
		}
		else
		{
			yield return Play("Air Dash Antic", 0.08f, 0, 1);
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
		Pick((Cost: 1, Move: () => Bats(!S.onGround, () => Held)), (Cost: 4, Move: S.onGround ? new Func<IEnumerator>(Slide) : new Func<IEnumerator>(Drill)), (Cost: 6, Move: S.onGround ? new Func<IEnumerator>(Rise) : new Func<IEnumerator>(Balloon)), (Cost: 4, Move: S.onGround ? new Func<IEnumerator>(Spikes) : new Func<IEnumerator>(Pillars)));
	}

	protected override Func<IEnumerator>? Heavy(int way)
	{
		return Cape;
	}

	private IEnumerator Cape()
	{
		bool air = !S.onGround;
		Hold(air);
		Meet(Foe(13f));
		Sound("Slash Antic");
		yield return Play("Slash Antic", 0.13f, 1, 3);
		Sound("Slash 1");
		Guard(on: true);
		if (!air)
		{
			Petals("Dust Ground", 0.25f);
		}
		Show("G Dash Effect");
		Vector2 way = Towards(air ? Slant(13f, -25f, 45f, 0f) : 0f);
		float speed = 46f;
		for (int i = 0; i < 3; i++)
		{
			HeroHit heroHit = Swing((i == 2) ? "Reach Round" : "Reach Front", 0.5f);
			if ((object)heroHit != null && i == 1)
			{
				heroHit.OnHit = null;
			}
			Play("Slash " + (i + 1), 0.08f);
			for (float t = 0f; t < 0.08f; t += Time.fixedDeltaTime)
			{
				Keep();
				Body.linearVelocity = way * speed;
				speed *= 0.95f;
				yield return new WaitForFixedUpdate();
			}
			Rest((i == 2) ? "Reach Round" : "Reach Front");
		}
		Guard(on: false);
		Hold(!S.onGround);
		Speed(Way * 6, 0f);
		if (S.onGround)
		{
			GameObject gameObject = Foe(6.5f);
			if ((object)gameObject != null)
			{
				Meet(gameObject);
				Hold(floating: true);
				Sound("Uppercut Antic");
				yield return Play("Uppercut Antic", 0.09f, 1, 2);
				IEnumerator s = Soar(0.7f, 3.8f, -1, 0.12f);
				while (s.MoveNext())
				{
					yield return s.Current;
				}
				yield break;
			}
		}
		yield return Play("Slash Recover", 0.17f);
	}

	private IEnumerator Bats(bool air, Func<bool> held)
	{
		float pressed = Time.time;
		Hold(air);
		IEnumerator s = Cast(air, great: false);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		while (held() && Time.time - pressed < 0.26f)
		{
			yield return null;
		}
		if (!held() || !Pay(1))
		{
			yield return Play("Cast Return", 0.08f, 0, 1);
			yield break;
		}
		Vector2 here = Me.position;
		Sound("Tele Out");
		Flames();
		yield return Play("Tele Out", 0.08f, 2, 5);
		Guard(on: true);
		Hide(on: true);
		yield return new WaitForSeconds(0.05f);
		GameObject gameObject = Foe(22f);
		float x = (gameObject ? (gameObject.transform.position.x + (float)Way * (Shell.Girth(gameObject) + 5.5f)) : (here.x + (float)(Way * 10)));
		Vector2 to;
		if (air)
		{
			to = Shell.Air(here, new Vector2(x, here.y));
		}
		else
		{
			to = Shell.Ground(here, x);
			to = ((to == here) ? here : (to + Vector2.up * (Height + 0.05f)));
		}
		Leap(to);
		Face(gameObject ? (gameObject.transform.position.x - to.x) : (here.x - to.x));
		Hide(on: false);
		Flames();
		Sound("Tele In");
		yield return Play("Tele In", 0.08f, 1, 4);
		Guard(on: false);
		Hold(air);
		s = Cast(air, great: true);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		yield return Play("Cast Return", 0.09f, 0, 1);
	}

	private IEnumerator Cast(bool air, bool great)
	{
		Sound("FB Antic");
		yield return Play("Cast Antic", 0.09f, 1, 3);
		Look.Play("Cast");
		float angle = Slant(20f, -35f, air ? 60 : 5, (air && !Alone && Shell.Keys.Down.IsPressed) ? 35 : 0);
		float across = -Way;
		string path = ((great && (bool)Part("Great Bat")) ? "Great Bat" : "Firebat");
		Transform model = Part(path);
		if ((object)model != null)
		{
			for (int i = 0; i < 3; i++)
			{
				Sound("Firebat " + (i + 1));
				Vector2 vector = Towards(angle + (float)(i switch
				{
					0 => 0, 
					1 => -15, 
					_ => air ? 15 : 3, 
				}));
				Vector2 vector2 = Vector2.Perpendicular(Towards(angle)) * across;
				Vector2 pull = vector2 * i switch
				{
					0 => 0, 
					1 => 30, 
					_ => air ? (-30) : (-5), 
				};
				GameObject model2 = model.gameObject;
				vector2 = Me.position;
				float x = (float)Way * 0.9f;
				Alight(Shot.Throw(model2, vector2 + new Vector2(x, i switch
				{
					0 => 0.1f, 
					1 => 0.6f, 
					_ => -0.5f, 
				}), vector * ((i == 2) ? 28 : 35), pull, 0.66f, this, great ? 0.42f : 0.36f, Blow, great ? "" : "Firebat", 0f).gameObject);
				yield return new WaitForSeconds(0.07f);
			}
		}
	}

	private static void Alight(GameObject what, float much = 1f)
	{
		ParticleSystem[] componentsInChildren = what.GetComponentsInChildren<ParticleSystem>();
		foreach (ParticleSystem particleSystem in componentsInChildren)
		{
			if (much < 1f)
			{
				Dim(particleSystem, much);
			}
			particleSystem.Play();
		}
	}

	private static void Dim(ParticleSystem fire, float much)
	{
		ParticleSystem.MainModule main = fire.main;
		ParticleSystem.MinMaxGradient startColor = main.startColor;
		main.startColor = ((startColor.mode == ParticleSystemGradientMode.TwoColors) ? new ParticleSystem.MinMaxGradient(To(startColor.colorMin), To(startColor.colorMax)) : new ParticleSystem.MinMaxGradient(To(startColor.color)));
		Color To(Color k)
		{
			return new Color(k.r * much, k.g * much, k.b * much, k.a);
		}
	}

	private IEnumerator Balloon()
	{
		Hold(floating: true);
		Sound("Balloon Antic");
		yield return Play("Balloon Antic", 0.09f);
		Guard(on: true);
		Sound("Inflate");
		Burst("Inflate Burst", 0.2f, "", fade: true);
		Shake("AverageShake");
		Look.Play("Balloon");
		Petals("Pt Balloon", 0.6f);
		float lift = 7f;
		int n = 0;
		HeroHit.Several of = new HeroHit.Several
		{
			Most = 5
		};
		IEnumerator s = Many("Reach Balloon", 9, 0.2f, 0.08f, () =>
		{
			Keep();
			Speed(0f, (lift > 1f) ? lift : 0f);
			lift *= 0.85f;
			if (n++ % 8 == 0)
			{
				Spit(n / 8, of);
			}
		});
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		Sound("Deflate");
		Guard(on: false);
		yield return Play("Balloon End", 0.12f);
	}

	private void Spit(int round, HeroHit.Several of)
	{
		Transform model = Part("Fireball");
		Vector2 here;
		if ((object)model != null)
		{
			here = Me.position;
			Ball(Towards(Slant(24f, -60f, 60f, 5f)));
			float[] array = new float[7] { -28f, 6f, 42f, 138f, 174f, 208f, 270f };
			foreach (float num in array)
			{
				Ball(Quaternion.Euler(0f, 0f, num + (float)((round % 2 != 0) ? 12 : 0)) * Vector2.right);
			}
		}
		void Ball(Vector2 way)
		{
			Shot shot = Shot.Throw(model.gameObject, here + way * 1.6f, way * 27f, Vector2.down * 14f, 0.8f, this, 0.2f, Blow);
			HeroHit component = shot.GetComponent<HeroHit>();
			if ((object)component != null)
			{
				component.Of = of;
			}
			Alight(shot.gameObject);
		}
	}

	private IEnumerator Pillars()
	{
		Hold(floating: true);
		Sound("Tele In");
		yield return Play("Absorb Start", 0.14f, 4, 8);
		Take("Absorb#0");
		Shake("SmallShake");
		HeroHit.Several of = new HeroHit.Several
		{
			Most = 3
		};
		Vector2 here = Me.position;
		float x = here.x + (float)(Way * 3);
		for (int i = 0; i < 4; i++)
		{
			GameObject gameObject = Foe(24f);
			x = (((object)gameObject != null) ? Shell.Heart(gameObject).x : (x + (float)Way * 2.4f));
			Pillar(Shell.Ground(here, x), i == 3, of);
			for (float t = 0f; t < 0.17f * Calm; t += Time.fixedDeltaTime)
			{
				Keep();
				Speed(0f, 0f);
				yield return new WaitForFixedUpdate();
			}
		}
		yield return Play("Air Dash Antic", 0.14f, 1, 4);
	}

	private void Pillar(Vector2 at, bool last, HeroHit.Several of)
	{
		Plant("Fire Pillar", at + Vector2.up * 0.3f, 0.8f, 2f, 0.25f, 0.13f, 0.75f, new Vector2(0f, 5.4f), new Vector2(2.2f, 11.8f), 1.3f, 90f, of, () =>
		{
			if ((bool)this)
			{
				Sound("Tele Out");
				Shake(last ? "AverageShake" : "SmallShake");
				Shell.Ebb(Place("Fire Pillar/Pt Afterburn", at + Vector2.up * 0.2f, 1.6f), 0.4f);
			}
		});
	}

	private void Trail(float seconds, bool low)
	{
		Game.Instance.StartCoroutine(Go());
		IEnumerator Go()
		{
			Vector2 last = new Vector2(-9999f, 0f);
			for (float t = 0f; t < seconds; t += Time.deltaTime)
			{
				if (!this)
				{
					break;
				}
				Vector2 vector = (low ? (Feet + Vector2.up * 0.25f) : ((Vector2)Me.position + Vector2.down * 0.6f));
				if (Vector2.Distance(vector, last) > 1.2f)
				{
					last = vector;
					Shell.Ebb(Place("Fire Trail", vector, 1.5f), 0.45f);
				}
				yield return null;
			}
		}
	}

	private void Burn(Vector2 a, Vector2 b)
	{
		GameObject go = new GameObject("Reach Fire")
		{
			layer = 17
		};
		go.SetActive(value: false);
		go.transform.position = (a + b) / 2f + Vector2.up * 0.6f;
		go.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
		BoxCollider2D boxCollider2D = go.AddComponent<BoxCollider2D>();
		boxCollider2D.isTrigger = true;
		boxCollider2D.size = new Vector2(Mathf.Abs(a.x - b.x) + 1f, 1.3f);
		HeroHit h = go.AddComponent<HeroHit>();
			h.PvpOwner = PvpOwner;
			PvpSides.Claim(go, this);
		h.Fixed = Blow;
		go.SetActive(value: true);
		h.Power = 0.25f;
		h.Direction = 90f;
		h.Of = new HeroHit.Several
		{
			Most = 2
		};
		h.OnHit = (GameObject _) =>
		{
			if ((bool)this)
			{
				Thump(hard: false);
			}
		};
		UnityEngine.Object.Destroy(go, 0.55f);
		Shell.Later(0.3f, () =>
		{
			if ((bool)go)
			{
				h.Again();
			}
		});
	}

	private IEnumerator Rise()
	{
		Hold(floating: true);
		Sound("Tele Out");
		Flames();
		Vector2 from = Me.position;
		yield return Play("Tele Out", 0.1f);
		Guard(on: true);
		Hide(on: true);
		float x = from.x + (float)(Way * 6);
		GameObject foe = null;
		for (float t = 0f; t < 0.16f; t += Time.deltaTime)
		{
			GameObject gameObject = Foe(40f);
			if ((object)gameObject != null && Mathf.Abs(gameObject.transform.position.x - from.x) < 18f)
			{
				foe = gameObject;
				x = gameObject.transform.position.x - (float)Way * (Shell.Girth(gameObject) * 0.5f + 0.9f);
			}
			Speed(0f, 0f);
			yield return null;
		}
		Vector2 vector = Shell.Ground(from, x);
		float y = vector.y + Height + 0.05f;
		Leap(new Vector2(vector.x, y));
		if ((bool)foe)
		{
			Face(foe.transform.position.x - vector.x);
		}
		Hide(on: false);
		Flames();
		Sound("Tele In");
		Sound("Uppercut Antic");
		yield return Play("Uppercut Antic", 0.13f);
		IEnumerator s = Soar(1.9f, 6.5f, 3, 0.2f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
	}

	private IEnumerator Soar(float power, float high, int embers, float seconds)
	{
		Sound("Uppercut Up");
		Petals("Dust Uppercut", 0.2f);
		Look.Play("Uppercut");
		Swing("Reach Rise", power, 90f);
		float top = Shell.Air(Me.position, (Vector2)Me.position + Vector2.up * high).y;
		for (float t = 0f; t < seconds; t += Time.fixedDeltaTime)
		{
			if (!(Me.position.y < top))
			{
				break;
			}
			Keep();
			Speed(Way * 3, 42f);
			yield return new WaitForFixedUpdate();
		}
		Rest("Reach Rise");
		Speed(0f, 0f);
		Guard(on: false);
		Shake((embers > 1) ? "EnemyKillShake" : "AverageShake");
		HeroHit.Several of = new HeroHit.Several
		{
			Most = 3
		};
		if (embers < 0)
		{
			yield return Play("Uppercut End", 0.12f);
			Speed(0f, 0f);
			yield break;
		}
		if (!dimmed)
		{
			ParticleSystem particleSystem = Part("Uppercut Explode")?.GetComponent<ParticleSystem>();
			if ((object)particleSystem != null && (bool)particleSystem)
			{
				dimmed = true;
				Dim(particleSystem, 0.45f);
			}
		}
		Sound("UP Explode");
		Petals("Uppercut Explode", 0.03f);
		Transform transform = Part("Ember");
		if ((object)transform != null)
		{
			for (int i = -embers; i <= embers; i++)
			{
				Shot shot = Shot.Throw(transform.gameObject, (Vector2)Me.position + new Vector2((float)i * 0.7f, (float)(-Mathf.Abs(i)) * 0.15f), new Vector2(i * 8, 3f), Vector2.down * 55f, 0.8f, this, (embers > 1) ? 0.4f : 0.2f, Blow);
				HeroHit component = shot.GetComponent<HeroHit>();
				if ((object)component != null)
				{
					component.Of = of;
				}
				Alight(shot.gameObject, 0.4f);
			}
		}
		yield return Play("Uppercut End", 0.12f);
		Speed(0f, 0f);
	}

	private Thorn? Grow(Vector2 at)
	{
		Transform transform = Part("Spike");
		if ((object)transform == null)
		{
			return null;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(transform.gameObject, new Vector3(at.x, at.y - 0.1f, transform.position.z), Quaternion.Euler(0f, 0f, UnityEngine.Random.Range(-5f, 5f)));
		gameObject.transform.localScale = new Vector3((UnityEngine.Random.value < 0.5f) ? 0.85f : (-0.85f), 0.85f, 1f);
		Thorn thorn = gameObject.AddComponent<Thorn>();
		thorn.Ready();
		return thorn;
	}

	private IEnumerator Spikes()
	{
		Hold();
		Sound("Spike Antic");
		Vector2 vector = (Vector2)Me.position + Vector2.down * Height;
		float num = Foe(13f)?.transform.position.x ?? (vector.x + (float)(Way * 2));
		List<Thorn> thorns = new List<Thorn>();
		for (int i = -10; i <= 10; i++)
		{
			float num2 = num + (float)i * 2.1f;
			float num3 = Mathf.Abs(num2 - vector.x);
			if ((num3 < 1.1f || num3 > 11f) ? true : false)
			{
				continue;
			}
			Vector2 at = Shell.Ground(vector + Vector2.up, num2);
			if (Mathf.Abs(at.y - vector.y) < 2.5f && Mathf.Abs(at.x - num2) < 0.4f)
			{
				Thorn thorn = Grow(at);
				if ((object)thorn != null)
				{
					thorns.Add(thorn);
				}
			}
		}
		yield return Play("Capespike Cast", 0.24f, 0, 6);
		Sound("Up");
		Shake("EnemyKillShake");
		HeroHit.Several of = new HeroHit.Several();
		foreach (Thorn item in thorns)
		{
			item.Strike(2f, Blow, this, of);
		}
		for (int j = 0; j < 2; j++)
		{
			yield return Play("Capespike Cast", 0.13f, 7, 9);
		}
		yield return Play("Tele In", 0.08f, 3, 4);
	}

	private IEnumerator Slide()
	{
		Hold();
		Meet(Foe(17f));
		Sound("GD Antic");
		yield return Play("G Dash Antic", 0.13f, 0, 2);
		IEnumerator s = Low(0.24f, 0.56f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
	}

	private IEnumerator Low(float seconds, float power)
	{
		Vector2 from = Feet;
		Sound("G Dash");
		Show("G Dash Effect");
		Petals("Dust Ground", 0.3f);
		Trail(seconds + 0.1f, low: true);
		IEnumerator s = Rush("Dash Spike", "G Dash", 64f, seconds, power);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		Burn(from, Feet);
		Hold();
		Speed(Way * 6, 0f);
		yield return Play("Evade End", 0.14f);
	}

	private IEnumerator Drill()
	{
		Hold(floating: true);
		Meet(Foe(17f));
		Sound("AD Antic");
		yield return Play("Air Dash Antic", 0.1f, 1, 5);
		Guard(on: true);
		Sound("AD Fire");
		Show("A Dash Effect");
		Look.Play("Air Dash");
		float num = Slant(16f, 35f, 90f, 60f);
		Tilt(num - 90f);
		Swing("Reach Down", 0.8f, 270f);
		Vector2 way = Towards(num);
		Trail(0.3f, low: false);
		for (float t = 0f; t < 0.6f; t += Time.fixedDeltaTime)
		{
			if (S.onGround)
			{
				break;
			}
			Keep();
			Body.linearVelocity = way * Dives(58f);
			yield return new WaitForFixedUpdate();
		}
		Rest("Reach Down");
		Tilt(0f);
		Speed(0f, 0f);
		Guard(on: false);
		if (!S.onGround)
		{
			yield return Play("Air Dash Antic", 0.1f, 0, 1);
			yield break;
		}
		Hold();
		Sound("GD Antic");
		Show("Slam Effect");
		Shake("AverageShake");
		Petals("Dust Ground", 0.2f);
		Blast(Feet + Vector2.up * 0.7f, 2.6f, 0.4f);
		Meet(Foe(17f));
		yield return Play("G Dash Antic", 0.14f, 0, 2);
		IEnumerator s = Low(0.2f, 0.12f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
	}

	protected override IEnumerator? Help(Vector2 to, bool ground, GameObject foe)
	{
		float num = Mathf.Abs(to.x);
		if (!ground || num > 17f)
		{
			return null;
		}
		turn++;
		if (to.y > 4f || turn % 5 == 0)
		{
			return Rise();
		}
		if (turn % 4 == 0 && to.y < 3f)
		{
			if (turn % 8 != 0)
			{
				return Spikes();
			}
			return Pillars();
		}
		if (num < 4f)
		{
			if (turn % 3 != 0)
			{
				return All();
			}
			return Balloon();
		}
		if (!(num < 7f) || !(to.y > 2f))
		{
			if (!(num < 13f) || turn % 3 != 0)
			{
				return Bats(air: false, () => true);
			}
			return Slide();
		}
		return Balloon();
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
