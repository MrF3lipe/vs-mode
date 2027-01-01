using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using GlobalEnums;
using HarmonyLib;
using HutongGames.PlayMaker;
using InControl;
using UnityEngine;

namespace CrossBosses;

internal abstract class Shell : MonoBehaviour
{
	public Fighter Who;

	public Costume From;

	public bool Alone;

	public bool Turned;

	internal PvpFighter? PvpOwner;

	internal bool PvpSound(string name) => Sound(name);
	internal void PvpCry() => Cry();

	internal void PvpReveal()
	{
		hidden = false;
		if ((bool)skin)
		{
			skin.enabled = true;
		}
		if ((bool)Look && Look.CurrentClip == null && From != null && !string.IsNullOrEmpty(From.Stance))
		{
			Look.Play(From.Stance);
		}
	}

	internal Rigidbody2D PvpBody => Body;

	internal HeroControllerStates PvpState => S;

	internal Vector2 PvpFeet => Feet;

	internal float PvpPace => Pace;

	internal bool PvpHolding => holding;

	internal void PvpFace(float side) => Face(side);

	internal void PvpSpeed(float x, float y) => Speed(x, y);

	internal void RunPvpSkills() => Skills();

	internal void RunPvpAttack(AttackDirection where) => Attack(where);

	internal void RunPvpStop() => Stop();

	protected tk2dSpriteAnimator Look;

	protected Rigidbody2D Body;

	private readonly HeroControllerStates own = new HeroControllerStates();

	private MeshRenderer skin;

	private MeshRenderer hers;

	private tk2dSpriteAnimator herLook;

	private Coroutine? move;

	private bool moving;

	private bool holding;

	private bool regain;

	private bool guarded;

	private bool hidden;

	private bool wasHurt;

	private float nextLog;

	private float clearing = -1f;

	private int mine;

	private float began;

	private float round;

	private Vector3 home;

	private static readonly Dictionary<PlayerAction, float> pressed = new Dictionary<PlayerAction, float>();

	internal const float Begins = 0.17f;

	private bool drawn;

	private float let = -1f;

	private static readonly AccessTools.FieldRef<HeroController, float> Drawn = AccessTools.FieldRefAccess<HeroController, float>("nailChargeTimer");

	private bool great;

	private float dashed;

	private float pierced = -1f;

	private static readonly SecondLook Plain = new SecondLook();

	private Guest.Plan? seen;

	private bool[] taken = new bool[3];

	private int dressed;

	private tk2dSpriteAnimation? first;

	internal static int Tried = -1;

	public const int Mask = 3;

	private const float Gathering = 0.22f;

	private const float PerMask = 0.86f;

	private const float Binding = 1.05f;

	private float tired;

	private Focus? light;

	private Silk? wrapped;

	private const float Weight = 0.79f;

	private const int Terrain = 256;

	private GameObject? target;

	private float rested;

	private float leapt;

	private bool leaving;

	private Manner? manner;

	private bool arrived;

	private bool posted;

	private bool brief;

	private bool bold;

	private float called = -1f;

	private float crossed;

	private float hopped;

	private float closing = -1f;

	private const float Plunging = 44f;

	private readonly Dictionary<GameObject, (float Since, float Lasting)> shown = new Dictionary<GameObject, (float, float)>();

	internal static Action<string, HeroHit>? Swung;

	private readonly Dictionary<Transform, Vector3> stretched = new Dictionary<Transform, Vector3>();

	private readonly HashSet<Transform> lowered = new HashSet<Transform>();

	private AudioSource? voice;

	private static bool speaking;

	private static readonly FieldInfo? Kind = AccessTools.Field(typeof(RandomAudioClipTable), "type");

	private float thumped;

	private int chain;

	private float chained;

	private int lift;

	private float lifted;

	private static readonly AccessTools.FieldRef<HeroController, float> Cooldown = AccessTools.FieldRefAccess<HeroController, float>("attack_cooldown");

	private static readonly AccessTools.FieldRef<HeroController, float> Lasting = AccessTools.FieldRefAccess<HeroController, float>("attackDuration");

	private static readonly AccessTools.FieldRef<HeroController, float> Passed = AccessTools.FieldRefAccess<HeroController, float>("attack_time");

	private static readonly MethodInfo Turn = AccessTools.Method(typeof(HeroController), "TrySetCorrectFacing");

	public static Shell? Worn { get; private set; }

	protected static HeroController Hero => HeroController.instance;

	protected static HeroActions Keys => GameManager.instance.inputHandler.inputActions;

	protected HeroControllerStates S
	{
		get
		{
			if (!Alone)
			{
				return Hero.cState;
			}
			return own;
		}
	}

	protected Transform Me
	{
		get
		{
			if (!Alone)
			{
				return Hero.transform;
			}
			return transform;
		}
	}

	public Vector2 Middle => Me.position;

	protected bool Right => S.facingRight;

	internal tk2dSpriteAnimator Picture => Look;

	internal bool Rightward => Right;

	protected int Way
	{
		get
		{
			if (!Right)
			{
				return -1;
			}
			return 1;
		}
	}

	public bool Moving => moving;

	public bool Countering { get; protected set; }

	protected GameObject? Struck { get; private set; }

	protected virtual float Lift => 0f;

	protected float Round
	{
		get
		{
			if (!Moving && !(round <= 0f))
			{
				return Mathf.Clamp01((Time.time - began) / round);
			}
			return -1f;
		}
	}

	private bool Hurt
	{
		get
		{
			if (!Defeat.Now && !Hero.cState.recoilFrozen && !Hero.cState.recoiling && !Hero.cState.dead && !Hero.cState.hazardDeath && !Hero.cState.hazardRespawning)
			{
				return GameManager.instance.IsInSceneTransition;
			}
			return true;
		}
	}

	protected bool Free
	{
		get
		{
			if (!holding && !regain && !Hero.controlReqlinquished && Hero.CanInput() && !Hero.cState.transitioning && !GameManager.instance.isPaused)
			{
				return Time.timeScale > 0.5f;
			}
			return false;
		}
	}

	private bool Taken
	{
		get
		{
			if (holding)
			{
				return HeroController.ControlVersion != mine;
			}
			return false;
		}
	}

	private static IEnumerable<PlayerAction> Buttons
	{
		get
		{
			yield return Keys.QuickCast;
			yield return Keys.SuperDash;
		}
	}

	internal static float Drawing => 0.62f * Gear.Draw;

	internal bool Draws
	{
		get
		{
			if (!Alone && !Hurt && !S.attacking && !holding && !regain && (!Hero.controlReqlinquished || S.umbrellaFloating) && !GameManager.instance.isPaused)
			{
				return Heavy(0) != null;
			}
			return false;
		}
	}

	protected virtual float Runs => 9.6f;

	protected virtual float Steps => 8.3f;

	protected virtual string Running => "Run";

	public bool Sprinting { get; private set; }

	internal virtual string Glide => "";

	internal virtual bool Binds => false;

	internal bool Threads
	{
		get
		{
			if (!Binds)
			{
				return !Orb.Here;
			}
			return true;
		}
	}

	protected virtual float Pace => 7.5f;

	protected virtual float Near => 3.2f;

	protected virtual float Rests
	{
		get
		{
			Manner manner = Own;
			if (manner == null)
			{
				return UnityEngine.Random.Range(1.2f, 2f);
			}
			return UnityEngine.Random.Range(manner.Rest, manner.Longest);
		}
	}

	protected virtual Manner? Ways => null;

	private Manner? Own
	{
		get
		{
			if (!Alone)
			{
				return null;
			}
			return manner ?? (manner = Ways);
		}
	}

	protected bool Leaving => leaving;

	internal bool Gone { get; private set; }

	protected virtual float Apart => Own?.Apart ?? 0f;

	protected static Vector2? Player
	{
		get
		{
			GameObject hero = KnightMod.Hero;
			if ((object)hero == null || !hero)
			{
				return null;
			}
			return hero.transform.position;
		}
	}

	protected float Answer
	{
		get
		{
			if (!Struck)
			{
				return 1f;
			}
			return 1.35f;
		}
	}

	protected float Lasts { get; private set; }

	protected int Blow
	{
		get
		{
			if (!Alone)
			{
				return 0;
			}
			return 12;
		}
	}

	protected float Calm
	{
		get
		{
			if (!Alone)
			{
				return 1f;
			}
			return 1.6f;
		}
	}

	internal abstract float DashTime { get; }

	private float Stout => Mathf.Clamp(Flesh.Half(this, Look.Sprite) - 0.23f, 0f, 0.9f);

	protected float Height
	{
		get
		{
			if (Alone)
			{
				return 0f - From.Whole;
			}
			BoxCollider2D component = Hero.GetComponent<BoxCollider2D>();
			return component.size.y / 2f - component.offset.y;
		}
	}

	protected virtual float Heft => 1f;

	protected bool Charging
	{
		get
		{
			if (!Alone && S.onGround && (Sprinting || Time.time - dashed < 0.16f))
			{
				return Mathf.Abs(Body.linearVelocity.x) > 6f;
			}
			return false;
		}
	}

	protected bool Held
	{
		get
		{
			if (!Alone)
			{
				return Keys.SuperDash.IsPressed;
			}
			return true;
		}
	}

	protected Vector2 Feet => (Vector2)Me.position + Vector2.down * Height;

	public static void PutOn(Shell s)
	{
		if ((bool)Worn && Worn != s)
		{
			TakeOff();
		}
		Worn = s;
		Mend();
	}

	private static void Mend()
	{
		PlayMakerFSM playMakerFSM = Hero.GetComponents<PlayMakerFSM>().FirstOrDefault((PlayMakerFSM f) => f.FsmName == "Roar and Wound States");
		if ((object)playMakerFSM == null)
		{
			return;
		}
		FsmState state = playMakerFSM.Fsm.GetState("Idle");
		if (state == null)
		{
			return;
		}
		foreach (FsmTransition item in playMakerFSM.FsmStates.Where((FsmState s) => s.Name.StartsWith("Damage Check")).SelectMany((FsmState s) => s.Transitions))
		{
			if (item.EventName == "CANCEL" && string.IsNullOrEmpty(item.ToState))
			{
				item.ToState = state.Name;
				item.ToFsmState = state;
			}
		}
	}

	public static void TakeOff()
	{
		Shell worn = Worn;
		if ((object)worn == null)
		{
			return;
		}
		Worn = null;
		if ((bool)worn)
		{
			worn.Stop();
			worn.Unguard();
			if (worn.regain)
			{
				worn.GiveBack();
			}
			Flesh.Restore();
			Doubles.Show();
			if ((bool)worn.hers)
			{
				worn.hers.forceRenderingOff = false;
			}
			UnityEngine.Object.Destroy(worn.gameObject);
		}
	}

	protected virtual void Awake()
	{
		Look = GetComponent<tk2dSpriteAnimator>();
		skin = GetComponent<MeshRenderer>();
		Animator[] componentsInChildren = GetComponentsInChildren<Animator>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].fireEvents = false;
		}
		foreach (Transform item in base.transform)
		{
			if (item.name.StartsWith("Pt "))
			{
				ParticleSystem[] componentsInChildren2 = item.GetComponentsInChildren<ParticleSystem>(includeInactive: true);
				foreach (ParticleSystem obj in componentsInChildren2)
				{
					ParticleSystem.MainModule main = obj.main;
					main.playOnAwake = false;
					obj.Stop(withChildren: false, ParticleSystemStopBehavior.StopEmittingAndClear);
				}
			}
		}
		Collider2D[] components = GetComponents<Collider2D>();
		for (int i = 0; i < components.Length; i++)
		{
			UnityEngine.Object.DestroyImmediate(components[i]);
		}
		if (Alone)
		{
			gameObject.layer = 14;
			Body = gameObject.AddComponent<Rigidbody2D>();
			Body.freezeRotation = true;
			Body.gravityScale = 0.79f;
			Body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
			BoxCollider2D boxCollider2D = gameObject.AddComponent<BoxCollider2D>();
			float full = From.Full;
			boxCollider2D.size = new Vector2(0.8f, 2f) / full;
			boxCollider2D.offset = new Vector2(0f, From.Whole + 1.03f) / full;
			boxCollider2D.sharedMaterial = new PhysicsMaterial2D
			{
				friction = 0f,
				bounciness = 0f
			};
			Face(Turned ? 1 : (-1));
		}
		else
		{
			home = transform.localPosition;
			Body = Hero.GetComponent<Rigidbody2D>();
			hers = Hero.GetComponent<MeshRenderer>();
			herLook = Hero.GetComponent<tk2dSpriteAnimator>();
		}
	}

	private void OnDestroy()
	{
		Unguard();
		if (Worn == this)
		{
			Worn = null;
			Flesh.Restore();
		}
		if (!Worn && (bool)hers)
		{
			hers.forceRenderingOff = false;
		}
	}

	public void Flash()
	{
		SpriteFlash component = GetComponent<SpriteFlash>();
		if ((object)component != null && (bool)component)
		{
			component.flashWhiteQuick();
		}
	}

	protected abstract string Pose(string hers, HeroControllerStates s, Vector2 speed);

	protected virtual void Again()
	{
	}

	protected abstract void Attack(AttackDirection where);

	protected abstract void Skills();

	protected abstract IEnumerator? Help(Vector2 to, bool ground, GameObject foe);

	private void Update()
	{
		if (Alone)
		{
			if (PvpOwner != null)
			{
				PvpOwner.TickShell();
			}
			else
			{
				Think();
			}
		}
		else
		{
			if (!Hero)
			{
				return;
			}
			Shelter();
			bool hurt = Hurt;
			if (hurt && !wasHurt && !GameManager.instance.IsInSceneTransition)
			{
				Flash();
				Cry();
			}
			wasHurt = hurt;
			if (Taken)
			{
				holding = (regain = false);
				Stop();
				Hero.AffectedByGravity(gravityApplies: true);
			}
			else if (regain && HeroController.ControlVersion != mine)
			{
				regain = false;
			}
			if (hurt)
			{
				if (Moving)
				{
					Stop();
				}
			}
			else if (regain)
			{
				GiveBack();
			}
			else if (Moving && !holding && (Hero.cState.dashing || Hero.controlReqlinquished))
			{
				Stop();
			}
			Hurry();
			foreach (PlayerAction button in Buttons)
			{
				if (button.WasPressed)
				{
					pressed[button] = Time.unscaledTime;
				}
			}
			if (Keys.Attack.WasReleased && drawn)
			{
				drawn = false;
				let = Time.unscaledTime;
			}
			Fold();
			try
			{
				if (!Hurt && Free && !Lets() && !Heals())
				{
					Skills();
				}
			}
			catch (Exception arg)
			{
				if (Time.time > nextLog)
				{
					nextLog = Time.time + 5f;
					Game.Log.LogError($"{Who.Name}'s skills: {arg}");
				}
			}
		}
	}

	protected static bool Asked(PlayerAction b)
	{
		if (!pressed.TryGetValue(b, out var value) || Time.unscaledTime - value > 0.22f)
		{
			return false;
		}
		pressed.Remove(b);
		return true;
	}

	private static bool Waits(PlayerAction b)
	{
		if (pressed.TryGetValue(b, out var value))
		{
			return Time.unscaledTime - value <= 0.22f;
		}
		return false;
	}

	private void Fold()
	{
		PlayMakerFSM umbrellaFSM = default;
		int num;
		if (!(Glide == "") && !holding && !Hurt && Hero.controlReqlinquished)
		{
			umbrellaFSM = Hero.umbrellaFSM;
			if ((object)umbrellaFSM != null)
			{
				num = ((!umbrellaFSM) ? 1 : 0);
				goto IL_0048;
			}
		}
		num = 1;
		goto IL_0048;
		IL_0048:
		bool flag = (byte)num != 0;
		if (!flag)
		{
			string activeStateName = umbrellaFSM.ActiveStateName;
			bool flag2 = ((activeStateName == "Init" || activeStateName == "Idle") ? true : false);
			flag = flag2;
		}
		if (!flag && (Waits(Keys.QuickCast) || Waits(Keys.SuperDash) || Time.unscaledTime - let < 0.2f))
		{
			umbrellaFSM.SendEvent("TOOLTHROW CANCEL");
		}
	}

	protected virtual Func<IEnumerator>? Heavy(int way)
	{
		return null;
	}

	private bool Lets()
	{
		if (Time.unscaledTime - let > 0.2f)
		{
			return false;
		}
		let = -1f;
		Func<IEnumerator> func = Heavy(Keys.Up.IsPressed ? 1 : (Keys.Down.IsPressed ? (-1) : 0));
		if (func == null)
		{
			return false;
		}
		if (Moving)
		{
			Stop();
		}
		great = true;
		Do(func());
		return true;
	}

	internal float Faster(float hers)
	{
		return hers * Runs / 8.3f * (Sprinting ? Gear.Sprint : 1f);
	}

	private void Hurry()
	{
		if (!Keys.Dash.IsPressed || Hurt || holding || S.wallSliding)
		{
			Sprinting = false;
		}
		else if (S.dashing)
		{
			Sprinting = true;
		}
		if (S.dashing)
		{
			dashed = Time.time;
		}
	}

	internal static float Breath(tk2dSpriteAnimationClip clip)
	{
		int num = clip.frames.Length - ((clip.wrapMode == tk2dSpriteAnimationClip.WrapMode.LoopSection) ? clip.loopStart : 0);
		return Mathf.Min(clip.fps, Mathf.Max(5f, (float)num / 0.95f));
	}

	private void Stride(float speed)
	{
		if (!Moving)
		{
			tk2dSpriteAnimationClip currentClip = Look.CurrentClip;
			if (currentClip != null && currentClip.fps > 0f && currentClip.name == From.Stance)
			{
				Look.ClipFps = Breath(currentClip);
			}
		}
		int num;
		if (S.onGround && !Moving)
		{
			tk2dSpriteAnimationClip currentClip2 = Look.CurrentClip;
			if (currentClip2 != null)
			{
				num = ((currentClip2.name == Running) ? 1 : 0);
				goto IL_0085;
			}
		}
		num = 0;
		goto IL_0085;
		IL_0085:
		bool flag = (byte)num != 0;
		if (flag)
		{
			Look.ClipFps = Look.CurrentClip.fps * Mathf.Clamp(speed / Steps, 0.55f, 2.2f);
		}
		if (!Moving)
		{
			Tilt((flag && Sprinting) ? 6 : 0);
		}
	}

	private void LateUpdate()
	{
		Fade();
		if (Alone)
		{
			skin.enabled = !hidden && (PvpOwner == null || PvpOwner.ShouldRenderSprite);
		}
		else
		{
			if (!Hero)
			{
				return;
			}
			hers.forceRenderingOff = true;
			skin.enabled = hers.enabled && !hidden;
			if (Hero.cState.invulnerable && !guarded && !Hero.cState.recoilFrozen)
			{
				skin.enabled &= (int)(Time.time * 14f) % 2 == 0;
			}
		}
		if (!Alone)
		{
			transform.localPosition = home + Vector3.up * Lift;
		}
		tk2dBaseSprite sprite = Look.Sprite;
		Color color;
		if (Who.Second != null || Dress() <= 0)
		{
			color = Color.white;
		}
		else
		{
			color = (Alone ? new Color(0.55f, 0.75f, 1f) : new Color(1f, 0.58f, 0.52f));
		}
		sprite.color = color;
		if (Who.Second != null)
		{
			int num = Dress();
			if (num != dressed)
			{
				Change(num);
			}
		}
		if (!Alone && Pierced())
		{
			return;
		}
		if (!Alone)
		{
			bool flag = Draws && Drawn(Hero) >= Drawing;
			if (flag && !drawn)
			{
				Flash();
			}
			drawn = flag;
		}
		if (!Moving)
		{
			Take((!Alone && Glide != "" && Hero.cState.umbrellaFloating) ? Glide : Pose(Alone ? (PvpOwner != null ? PvpOwner.PvpClipHint : "") : (herLook.CurrentClip?.name ?? ""), S, Body.linearVelocity));
		}
		Stride(Mathf.Abs(Body.linearVelocity.x));
		if (!Alone && !hidden)
		{
			Flesh.Follow(this, Look.Sprite, (S.onGround && !holding) || (S.onGround && Mathf.Abs(Body.linearVelocity.y) < 1f));
		}
	}

	private bool Pierced()
	{
		if (!Hero.cState.hazardDeath)
		{
			pierced = -1f;
			return false;
		}
		if (pierced < 0f)
		{
			pierced = Time.time;
		}
		Doubles.Hide(herLook.Library);
		float num = Time.time - pierced;
		Take(Pose("Stun", S, Vector2.zero));
		Tilt(-10f * Mathf.Clamp01(num / 0.25f));
		skin.enabled = num < 0.7f;
		transform.localPosition = home + Vector3.up * (1.3f * Mathf.Sin(Mathf.Clamp01(num / 0.6f) * MathF.PI * 0.62f));
		Look.Sprite.color = new Color(1f, 1f, 1f, 1f - Mathf.Clamp01((num - 0.4f) / 0.3f));
		return true;
	}

	protected void Take(string want)
	{
		int num = -1;
		int num2 = want.IndexOf('#');
		if (num2 > 0)
		{
			num = want[num2 + 1] - 48;
			want = want.Substring(0, num2);
		}
		float num3 = 0f;
		int num4 = want.IndexOf('*');
		bool flag = num4 > 0;
		if (flag)
		{
			if (num4 < want.Length - 1)
			{
				num3 = float.Parse(want.Substring(num4 + 1), CultureInfo.InvariantCulture);
			}
			want = want.Substring(0, num4);
		}
		if ((!(Look.CurrentClip?.name == want) || (flag && ((num3 > 0f) ? (Time.time - began >= num3) : (!Look.Playing)))) && Look.GetClipByName(want) != null)
		{
			round = num3;
			began = Time.time;
			if (flag)
			{
				Look.Stop();
				Again();
			}
			if (num3 > 0f)
			{
				Play(want, num3);
			}
			else
			{
				Look.Play(want);
			}
			if (num >= 0)
			{
				Look.Stop();
				Look.SetFrame(num);
			}
		}
	}

	private int Dress()
	{
		if (seen != Guest.Now)
		{
			seen = Guest.Now;
			taken = (Who.Second ?? Plain).Taken(Who.Name, seen, From.Home);
		}
		if (Tried < 0)
		{
			if (!Free(0))
			{
				if (!Free(1))
				{
					return 2;
				}
				return 1;
			}
			return 0;
		}
		return Tried;
		bool Free(int i)
		{
			if (!taken[i])
			{
				if (Alone && (bool)Worn && Worn.GetType() == GetType())
				{
					return Worn.Dress() != i;
				}
				return true;
			}
			return false;
		}
	}

	private void Change(int look)
	{
		SecondLook second = Who.Second;
		dressed = look;
		if ((object)first == null)
		{
			first = Look.Library;
		}
		bool flag = look == 1 && second.Version != "" && (bool)From.Other;
		tk2dSpriteAnimation tk2dSpriteAnimation2 = (flag ? From.Other : first);
		if (Look.Library != tk2dSpriteAnimation2)
		{
			string text = Look.CurrentClip?.name ?? From.Stance;
			Look.Library = tk2dSpriteAnimation2;
			Look.Stop();
			Look.Play((Look.GetClipByName(text) != null) ? text : From.Stance);
		}
		GameObject body = gameObject;
		float hue;
		if ((look == 0) | flag)
		{
			hue = 0f;
		}
		else if (look == 1)
		{
			hue = second.Hue;
		}
		else
		{
			hue = ((second.Third != 0f) ? second.Third : (0f - second.Hue));
		}
		Dyed.Give(body, hue);
		GameObject body2 = gameObject;
		Color? colour;
		if ((look == 0) | flag)
		{
			colour = null;
		}
		else
		{
			colour = ((look == 1) ? second.Glow : (second.Dim ?? second.Glow));
		}
		Halo.Give(body2, colour);
		Game.Log.LogInfo(string.Format("{0}{1} in look {2}{3}", Who.Name, Alone ? " (ally)" : "", look, flag ? ", the second version" : ""));
	}

	private bool Heals()
	{
		bool now = Keys.Cast.WasPressed;
		bool num;
		if (!Threads)
		{
			if (!Keys.Cast.IsPressed || !S.onGround)
			{
				goto IL_0064;
			}
			if (now)
			{
				goto IL_0066;
			}
			num = Time.time < tired;
		}
		else
		{
			num = !now;
		}
		if (num)
		{
			goto IL_0064;
		}
		goto IL_0066;
		IL_0064:
		return false;
		IL_0066:
		PlayerData instance = PlayerData.instance;
		if (!Rules.Healing.Value && Game.Instance.Fighting)
		{
			Refuse();
			return false;
		}
		if (instance.health >= instance.CurrentMaxHealth)
		{
			return false;
		}
		if (instance.silk < (Threads ? 9 : 3))
		{
			Refuse();
			return false;
		}
		Do(Threads ? Bind() : Gather());
		return true;
		void Refuse()
		{
			if (now)
			{
				Orb.Refuse();
			}
		}
	}

	private IEnumerator Gather()
	{
		Hold();
		PlayerData pd = PlayerData.instance;
		string pose = Pose("BindCharge Ground", S, Vector2.zero);
		Take(pose);
		Healing(done: false);
		try { light = Focus.Begin(Me.position + Vector3.down * Height); } catch { light = null; }
		int spent = 0;
		int healed = 0;
		for (float t = 0f; t < 0.16f; t += Time.deltaTime)
		{
			if (!S.onGround)
			{
				yield return null;
				yield break;
			}
			Speed(0f, Body.linearVelocity.y);
			Take(pose);
			yield return null;
		}
		while ((healed == 0 || On()) && S.onGround && pd.silk >= 3 && pd.health < pd.CurrentMaxHealth)
		{
			bool two = Gear.Twice && pd.CurrentMaxHealth - pd.health > 1 && pd.silk >= 5;
			int cost = (two ? 5 : 3);
			float t = 0.86f * Gear.Mending(two);
			for (float t2 = 0f; t2 < t; t2 += Time.deltaTime)
			{
				if (!S.onGround || (healed > 0 && !On()))
				{
					yield break;
				}
				Speed(0f, Body.linearVelocity.y);
				Take(pose);
				float num = t2 / t * (float)cost;
				while (spent < Mathf.FloorToInt(num))
				{
					spent++;
					Hero.TakeSilk(1);
				}
				Orb.Drained = num - (float)spent;
				yield return null;
			}
			while (spent < cost)
			{
				spent++;
				Hero.TakeSilk(1);
			}
			spent = 0;
			Orb.Drained = 0f;
			Hero.AddHealth((!two) ? 1 : 2);
			healed++;
			if ((bool)light)
			{
				light.Healed();
			}
			else
			{
				Focus.HealedPlain();
			}
			Healing(done: true);
			Flash();
			Shake("SmallShake");
		}
		tired = Time.time + 0.3f;
		yield return new WaitForSeconds(0.1f);
		bool On()
		{
			if (Keys.Cast.IsPressed)
			{
				return S.onGround;
			}
			return false;
		}
	}

	private IEnumerator Bind()
	{
		bool air = !S.onGround;
		Hold(air);
		string pose = Pose(air ? "BindCharge Air" : "BindCharge Ground", S, Vector2.zero);
		Take(pose);
		Healing(done: false);
		Hero.TakeSilk(9);
		wrapped = Silk.Begin(Me);
		float fall = (air ? Mathf.Clamp(Body.linearVelocity.y, -6f, 6f) : 0f);
		float whole = 1.05f * Gear.Mending(Gear.Twice);
		for (float t = 0f; t < whole; t += Time.fixedDeltaTime)
		{
			if (air)
			{
				Keep();
				fall = Mathf.MoveTowards(fall, 0f, 30f * Time.fixedDeltaTime);
			}
			Speed(0f, air ? fall : Body.linearVelocity.y);
			Take(pose);
			yield return new WaitForFixedUpdate();
		}
		if ((bool)wrapped)
		{
			wrapped.Healed();
		}
		wrapped = null;
		Hero.AddHealth(Gear.Twice ? 4 : 3);
		Healing(done: true);
		Flash();
		Shake("EnemyKillShake");
		for (float t = 0f; t < 0.22f; t += Time.fixedDeltaTime)
		{
			if (air)
			{
				Keep();
			}
			Speed(0f, air ? 0f : Body.linearVelocity.y);
			yield return new WaitForFixedUpdate();
		}
	}

	public void Aim(GameObject? foe)
	{
		target = foe;
	}

	public void Leave(float side)
	{
		leaving = true;
		Stop();
		hidden = false;
		Face(side);
	}

	protected virtual IEnumerator? Arrive()
	{
		Manner manner = Own;
		if (manner == null || manner.Enter == null)
		{
			return null;
		}
		return Descend(manner);
	}

	protected virtual IEnumerator? Parting()
	{
		Manner manner = Own;
		if (manner != null)
		{
			if (manner.Leave == null)
			{
				if (!(manner.Out != ""))
				{
					return null;
				}
				return Last(Vanish(manner));
			}
			return Last(manner.Leave());
		}
		return null;
	}

	private IEnumerator Last(IEnumerator steps)
	{
		while (steps.MoveNext())
		{
			yield return steps.Current;
		}
		Gone = true;
	}

	internal bool Farewell()
	{
		IEnumerator enumerator = Parting();
		if (enumerator == null)
		{
			return false;
		}
		Do(enumerator);
		return true;
	}

	protected virtual IEnumerator? Over(GameObject foe)
	{
		Manner manner = Own;
		if (manner != null)
		{
			if (!(manner.Out != ""))
			{
				return Vault(foe, manner);
			}
			return Across(foe, manner);
		}
		return null;
	}

	private IEnumerator Descend(Manner m)
	{
		Hold(floating: true);
		GameObject gameObject = target;
		Vector2 vector;
		float num;
		if ((object)gameObject != null && (bool)gameObject)
		{
			vector = Heart(gameObject);
			Vector2? player = Player;
			if (player.HasValue)
			{
				Vector2 valueOrDefault = player.GetValueOrDefault();
				if (Mathf.Abs(valueOrDefault.x - vector.x) > 0.5f)
				{
					num = Mathf.Sign(vector.x - valueOrDefault.x);
					goto IL_00a3;
				}
			}
			num = -Way;
			goto IL_00a3;
		}
		goto IL_0183;
		IL_00a3:
		float num2 = num;
		float num3 = ((m.Aside > 0f) ? (Girth(gameObject) + m.Aside) : 0f);
		if (num3 > 0f && !Open(gameObject, vector.x + num2 * num3))
		{
			num2 = 0f - num2;
		}
		float num4 = vector.y + 9f;
		AllyGuide component = GetComponent<AllyGuide>();
		if ((object)component != null && (bool)component)
		{
			num4 = Mathf.Min(num4, Mathf.Max(component.Space.Floor + 12f, vector.y + 5f));
		}
		Vector2 to = Air(vector, new Vector2(vector.x + num2 * num3, num4));
		if (to.y > vector.y + 3f)
		{
			Leap(to);
		}
		Meet(gameObject);
		goto IL_0183;
		IL_0183:
		if (m.In != "")
		{
			Flash(m);
			yield return Play(m.In, 0.14f);
		}
		else
		{
			for (float t = 0f; t < 0.14f; t += Time.fixedDeltaTime)
			{
				if (S.onGround)
				{
					break;
				}
				Speed(0f, -24f);
				Take(Pose("", S, Body.linearVelocity));
				yield return new WaitForFixedUpdate();
			}
		}
		IEnumerator s = m.Enter();
		while (s.MoveNext())
		{
			yield return s.Current;
		}
	}

	private void Flash(Manner m)
	{
		Hide(on: false);
		m.Flare?.Invoke();
		if (m.Came != "")
		{
			Sound(m.Came);
		}
	}

	private IEnumerator Vanish(Manner m)
	{
		Hold();
		if (m.Gone != "")
		{
			Sound(m.Gone);
		}
		m.Flare?.Invoke();
		yield return Play(m.Out, 0.16f);
		Hide(on: true);
	}

	private IEnumerator Across(GameObject foe, Manner m)
	{
		float side = Mathf.Sign(foe.transform.position.x - Me.position.x);
		IEnumerator s = Vanish(m);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		for (float t = 0f; t < 0.34f; t += Time.deltaTime)
		{
			Speed(0f, 0f);
			yield return null;
		}
		if ((bool)foe)
		{
			Vector2 vector = Ground(Heart(foe), foe.transform.position.x + side * (Girth(foe) + m.Apart));
			if (Mathf.Abs(vector.x - foe.transform.position.x) > 1f)
			{
				Leap(new Vector2(vector.x, vector.y + Height + 0.05f));
			}
			Meet(foe);
		}
		Flash(m);
		yield return Play(m.In, 0.16f);
	}

	private IEnumerator Vault(GameObject foe, Manner m)
	{
		float num = Mathf.Sign(foe.transform.position.x - Me.position.x);
		float x = foe.transform.position.x + num * (Girth(foe) + m.Apart);
		Face(num);
		if (!Sound("Jump"))
		{
			Sound("Jump Launch");
		}
		IEnumerator s = Arc(x, Mathf.Clamp(Top(foe) - Feet.y + 1f, 3.2f, 8.5f), m.Vault);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		Sound("Land");
		if ((bool)foe)
		{
			Meet(foe);
		}
	}

	private IEnumerator Retreat(GameObject foe, Manner m)
	{
		float num = Mathf.Sign(Me.position.x - foe.transform.position.x);
		float num2 = foe.transform.position.x + num * (Girth(foe) + m.Apart);
		Face(0f - num);
		if (!Sound("Evade"))
		{
			Sound("Jump");
		}
		IEnumerator s = Arc(Mathf.MoveTowards(Me.position.x, num2, 5.5f), 1.1f, m.Hop, 0.7f);
		while (s.MoveNext())
		{
			yield return s.Current;
		}
		if ((bool)foe)
		{
			Meet(foe);
		}
	}

	protected void Brief()
	{
		brief = true;
	}

	protected bool Open(GameObject foe, float x)
	{
		AllyGuide component = GetComponent<AllyGuide>();
		if ((object)component != null && (bool)component && (x < component.Space.Left + 1.2f || x > component.Space.Right - 1.2f))
		{
			return false;
		}
		Vector2 origin = Heart(foe);
		if (!Physics2D.Raycast(origin, new Vector2(x - origin.x, 0f), Mathf.Abs(x - origin.x) + 0.8f, 256))
		{
			return Physics2D.Raycast(new Vector2(x, origin.y + 0.5f), Vector2.down, 14f, 256);
		}
		return false;
	}

	private float Post(GameObject foe, out bool other)
	{
		float x = foe.transform.position.x;
		float num = Mathf.Sign(Me.position.x - x);
		float num2 = Girth(foe) + Apart;
		other = false;
		Vector2? player = Player;
		if (player.HasValue)
		{
			Vector2 valueOrDefault = player.GetValueOrDefault();
			if (Mathf.Abs(valueOrDefault.x - x) < 12f && Mathf.Sign(valueOrDefault.x - x) == num)
			{
				other = Open(foe, x - num * num2);
				num2 = Mathf.Clamp(Mathf.Abs(valueOrDefault.x - x) + 2.4f, num2, num2 + 5f);
			}
		}
		return x + num * num2;
	}

	protected IEnumerator Close(GameObject foe, float apart, float speed, string clip, float most = 0.9f)
	{
		for (float t = 0f; t < most; t += Time.fixedDeltaTime)
		{
			if (!foe)
			{
				break;
			}
			float num = foe.transform.position.x - Me.position.x;
			if (Mathf.Abs(num) < Girth(foe) + apart || !S.onGround)
			{
				break;
			}
			Face(num);
			if ((bool)Physics2D.Raycast(Me.position, Vector2.right * Way, 1f, 256))
			{
				break;
			}
			Take(clip);
			Speed((float)Way * speed, Body.linearVelocity.y);
			yield return new WaitForFixedUpdate();
		}
		Speed(0f, Body.linearVelocity.y);
		if ((bool)foe)
		{
			Meet(foe);
		}
	}

	protected IEnumerator Arc(float x, float high, string clip, float most = 1.6f)
	{
		Hold();
		float num = (0f - Physics2D.gravity.y) * 0.79f;
		float num2 = Mathf.Sqrt(2f * num * Mathf.Max(high, 0.5f));
		float num3 = 2f * num2 / num;
		Speed((x - Me.position.x) / num3, num2);
		if (clip != "")
		{
			Take(clip);
		}
		for (float t = 0f; t < most; t += Time.fixedDeltaTime)
		{
			yield return new WaitForFixedUpdate();
			if (t > 0.1f && S.onGround)
			{
				break;
			}
			if (clip == "" && !S.onGround)
			{
				Take(Pose("", S, Body.linearVelocity));
			}
		}
		Speed(0f, Body.linearVelocity.y);
	}

	protected HeroHit? Blade(string part, string swing, float power, float? direction = null)
	{
		HeroHit heroHit = Swing(part, power, direction);
		if ((object)heroHit == null)
		{
			return null;
		}
		MeshRenderer mesh = heroHit.GetComponent<MeshRenderer>();
		if ((bool)mesh)
		{
			mesh.enabled = true;
		}
		tk2dSpriteAnimator component = heroHit.GetComponent<tk2dSpriteAnimator>();
		tk2dSpriteAnimationClip clip;
		if ((object)component != null && (bool)component)
		{
			clip = component.GetClipByName(swing) ?? component.DefaultClip;
			if (clip != null)
			{
				component.Play(clip, 0.0001f, clip.fps / Calm);
				StartCoroutine(Done());
			}
		}
		return heroHit;
		IEnumerator Done()
		{
			yield return new WaitForSeconds((float)clip.frames.Length * Calm / clip.fps);
			if ((bool)mesh)
			{
				mesh.enabled = false;
			}
		}
	}

	protected IEnumerator Level(GameObject foe, float most, string clip = "Airborne")
	{
		float num = Mathf.Min(Heart(foe).y - Me.position.y, most);
		if (num < 1.4f)
		{
			Hold();
			Speed(0f, 0f);
			yield break;
		}
		Hold(floating: true);
		Take(clip);
		float goal = Me.position.y + num;
		RaycastHit2D raycastHit2D = Physics2D.Raycast(Me.position, Vector2.up, num + 1.6f, 256);
		if ((object)raycastHit2D.collider != null)
		{
			goal = Mathf.Min(goal, raycastHit2D.point.y - 1.8f);
		}
		for (float t = 0f; t < 0.5f; t += Time.fixedDeltaTime)
		{
			if (!(Me.position.y < goal - 0.1f))
			{
				break;
			}
			Speed(0f, Mathf.Min(26f, (goal - Me.position.y) * 9f + 3f));
			yield return new WaitForFixedUpdate();
		}
		Speed(0f, 0f);
	}

	protected static float Top(GameObject foe)
	{
		return (from c in foe.GetComponents<Collider2D>()
			where c.enabled
			select c.bounds.max.y).DefaultIfEmpty(foe.transform.position.y).Max();
	}

	protected GameObject Ring(string name, Vector2 middle, float radius)
	{
		GameObject gameObject = Reach(name, middle, Vector2.one);
		UnityEngine.Object.DestroyImmediate(gameObject.GetComponent<BoxCollider2D>());
		CircleCollider2D circleCollider2D = gameObject.AddComponent<CircleCollider2D>();
		circleCollider2D.isTrigger = true;
		circleCollider2D.offset = middle;
		circleCollider2D.radius = radius;
		return gameObject;
	}

	private void Think()
	{
		Vector2 vector = new Vector2(transform.position.x, transform.position.y + From.Whole + 0.3f);
		S.onGround = Body.linearVelocity.y < 0.5f && (bool)Physics2D.OverlapBox(vector + Vector2.down * 0.32f, new Vector2(0.6f, 0.14f), 0f, 256);
		if (leaving || Moving)
		{
			return;
		}
		if (called < 0f)
		{
			called = Time.time;
		}
		if (!arrived && ((bool)target || Time.time > called + 0.25f))
		{
			arrived = true;
			IEnumerator enumerator = Arrive();
			if (enumerator != null)
			{
				Brief();
				Do(enumerator);
				return;
			}
		}
		if (!target || Time.timeScale == 0f)
		{
			Speed(0f, Body.linearVelocity.y);
			return;
		}
		Vector2 to = target.transform.position - transform.position;
		if (Mathf.Abs(to.x) > 0.3f)
		{
			Face(to.x);
		}
		if (Time.time > rested && bold && closing < 0f)
		{
			closing = Time.time;
		}
		if (Time.time > rested && (!bold || !(Time.time < closing + 1.2f) || !S.onGround || !(to.y < 4f) || !(Mathf.Abs(to.x) > Near) || !(Mathf.Abs(to.x) < 14f)))
		{
			try
			{
				IEnumerator enumerator2 = Help(to, S.onGround, target);
				if (enumerator2 != null)
				{
					Do(enumerator2);
					return;
				}
			}
			catch (Exception arg)
			{
				rested = Time.time + 2f;
				Game.Log.LogError($"{Who.Name} as a helper: {arg}");
			}
		}
		float num = ((Mathf.Abs(to.x) > Near) ? (Mathf.Sign(to.x) * Pace) : 0f);
		if (Apart > 0f && Time.time < rested && S.onGround)
		{
			float num2 = Post(target, out var other);
			if (other && Time.time > crossed + 4f)
			{
				IEnumerator enumerator3 = Over(target);
				if (enumerator3 != null)
				{
					crossed = Time.time;
					Brief();
					Do(enumerator3);
					return;
				}
			}
			AllyGuide component = GetComponent<AllyGuide>();
			if ((object)component != null && (bool)component)
			{
				num2 = Mathf.Clamp(num2, component.Space.Left + 1f, component.Space.Right - 1f);
			}
			float num3 = num2 - transform.position.x;
			Manner manner = Own;
			if (manner != null && !(manner.Hop == "") && Mathf.Abs(num3) > 1.8f && num3 * to.x < 0f && Time.time > hopped + 1.5f)
			{
				hopped = Time.time;
				Brief();
				Do(Retreat(target, manner));
				return;
			}
			posted = Mathf.Abs(num3) < (posted ? 2.2f : 0.7f);
			num = (posted ? 0f : (Mathf.Sign(num3) * Pace));
			if (num != 0f)
			{
				Face(num);
			}
			to.y = 0f;
		}
		if (num != 0f && (bool)Physics2D.Raycast(transform.position, new Vector2(num, 0f), 1f, 256))
		{
			num = 0f;
		}
		bool flag = Pace > 0f && S.onGround && Time.time > leapt + 1f && Mathf.Abs(to.x) < 9f && to.y > 3.5f;
		if (flag)
		{
			leapt = Time.time;
		}
		Speed(num, flag ? Mathf.Sqrt(-2f * Physics2D.gravity.y * 0.79f * Mathf.Min(to.y + 1f, 9f)) : Body.linearVelocity.y);
	}

	protected void Do(IEnumerator steps)
	{
		if (Moving)
		{
			Stop();
		}
		moving = true;
		Coroutine coroutine = StartCoroutine(Run(steps));
		move = (moving ? coroutine : null);
	}

	private IEnumerator Run(IEnumerator steps)
	{
		while (true)
		{
			object current;
			try
			{
				if (!steps.MoveNext())
				{
					break;
				}
				current = steps.Current;
				goto IL_005f;
			}
			catch (Exception arg)
			{
				Game.Log.LogError($"{Who.Name}'s move broke off: {arg}");
			}
			break;
			IL_005f:
			yield return current;
		}
		move = null;
		moving = false;
		End();
	}

	private void Stop()
	{
		if (move != null)
		{
			StopCoroutine(move);
		}
		move = null;
		moving = false;
		StopAllCoroutines();
		End();
	}

	protected virtual void End()
	{
		HeroHit[] componentsInChildren = GetComponentsInChildren<HeroHit>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].gameObject.SetActive(value: false);
		}
		if (!Alone)
		{
			Orb.Drained = 0f;
			if ((bool)light)
			{
				light.End();
			}
			light = null;
			if ((bool)wrapped)
			{
				wrapped.End();
			}
			wrapped = null;
		}
		Countering = (great = false);
		hidden = Gone;
		Struck = null;
		Guard(on: false);
		Tilt(0f);
		if (brief)
		{
			rested = Mathf.Max(rested, Time.time + 0.35f);
		}
		else
		{
			rested = Time.time + Rests;
			closing = -1f;
			Manner manner = Own;
			bold = manner != null && UnityEngine.Random.value < manner.Bold;
		}
		brief = (posted = false);
		if (holding)
		{
			holding = false;
			regain = !Alone;
			if (Alone || !Hurt)
			{
				Speed(Body.linearVelocity.x * 0.3f, Body.linearVelocity.y);
				GiveBack();
			}
		}
	}

	protected void Hold(bool floating = false)
	{
		if (!holding && !Alone)
		{
			Hero.RelinquishControl();
			mine = HeroController.ControlVersion;
		}
		holding = true;
		Falls(!floating);
		Speed(0f, floating ? 0f : Body.linearVelocity.y);
	}

	protected void Keep()
	{
		if (holding)
		{
			if (!Alone && !Hero.controlReqlinquished)
			{
				Hero.RelinquishControl();
				mine = HeroController.ControlVersion;
			}
			Falls(on: false);
		}
	}

	private void Falls(bool on)
	{
		if (Alone)
		{
			Body.gravityScale = (on ? 0.79f : 0f);
		}
		else
		{
			Hero.AffectedByGravity(on);
		}
	}

	private void GiveBack()
	{
		regain = false;
		if (Alone)
		{
			Falls(on: true);
		}
		else if ((bool)Hero)
		{
			Hero.AffectedByGravity(gravityApplies: true);
			Hero.RegainControl();
			Hero.StartAnimationControl();
		}
	}

	protected void Speed(float x, float y)
	{
		Body.linearVelocity = new Vector2(x, Alone ? Mathf.Max(y, -44f) : y);
	}

	protected float Dives(float speed)
	{
		if (!Alone)
		{
			return speed;
		}
		return Mathf.Min(speed, 44f);
	}

	protected void Guard(bool on)
	{
		if (Alone || !Hero)
		{
			return;
		}
		if (!on)
		{
			if (guarded && clearing < 0f)
			{
				clearing = Time.time;
			}
			return;
		}
		clearing = -1f;
		if (!guarded)
		{
			guarded = true;
			Hero.AddInvulnerabilitySource(this);
		}
	}

	protected void Slip()
	{
		Guard(on: true);
		Guard(on: false);
	}

	private void Unguard()
	{
		clearing = -1f;
		if (guarded)
		{
			guarded = false;
			if ((bool)Hero)
			{
				Hero.RemoveInvulnerabilitySource(this);
			}
		}
	}

	private void Shelter()
	{
		if (guarded && !(clearing < 0f))
		{
			float num = Time.time - clearing;
			if (num > 0.7f || (num > 0.05f && !Within()))
			{
				Unguard();
			}
		}
	}

	private bool Within()
	{
		Rect? now = Flesh.Now;
		if (now.HasValue)
		{
			Rect valueOrDefault = now.GetValueOrDefault();
			return Physics2D.OverlapBoxAll(valueOrDefault.center, valueOrDefault.size + Vector2.one * 0.3f, 0f).Any((Collider2D c) =>
			{
				if (c.enabled)
				{
					HealthManager component = c.GetComponent<HealthManager>();
					if ((object)component != null)
					{
						return component.hp > 0;
					}
					return false;
				}
				return false;
			});
		}
		return false;
	}

	protected void Hide(bool on)
	{
		hidden = on;
	}

	protected void Tilt(float angle)
	{
		transform.localRotation = Quaternion.Euler(0f, 0f, (Alone && Right) ? (0f - angle) : angle);
	}

	protected WaitForSeconds Play(string clip, float seconds, int from = 0, int to = -1)
	{
		tk2dSpriteAnimationClip clipByName = Look.GetClipByName(clip);
		if (clipByName == null)
		{
			Game.Log.LogWarning(Who.Name + " has no movement " + clip);
			return new WaitForSeconds(seconds);
		}
		if (to < 0)
		{
			to = clipByName.frames.Length - 1;
		}
		seconds *= Calm;
		float num = (float)(to - from + 1) / Mathf.Max(clipByName.fps, 1f);
		if (holding && !Alone && seconds < num)
		{
			seconds = Mathf.Min(num, seconds * (clip.Contains("Antic") ? 1.7f : ((clip.Contains("Recover") || clip.EndsWith("End") || clip.Contains("Land")) ? 1.3f : 1f)));
		}
		float num2 = (float)(to - from + 1) / seconds;
		Look.Play(clipByName, ((float)from + 0.01f) / num2, num2);
		Lasts = seconds;
		return new WaitForSeconds(seconds);
	}

	protected void Still(string clip, int picture)
	{
		if (Look.GetClipByName(clip) != null)
		{
			Look.Play(clip);
			Look.Stop();
			Look.SetFrame(picture);
		}
	}

	protected Transform? Part(string path)
	{
		return transform.Find(path);
	}

	protected void Show(string path, float lasting = 0f)
	{
		Transform transform = Part(path);
		if ((object)transform != null)
		{
			transform.gameObject.SetActive(value: false);
			transform.gameObject.SetActive(value: true);
			shown[transform.gameObject] = (Time.time, lasting);
		}
	}

	protected void Show(string path, string clip)
	{
		Show(path);
		tk2dSpriteAnimator tk2dSpriteAnimator2 = Part(path)?.GetComponent<tk2dSpriteAnimator>();
		if ((object)tk2dSpriteAnimator2 != null && (bool)tk2dSpriteAnimator2 && tk2dSpriteAnimator2.GetClipByName(clip) != null)
		{
			tk2dSpriteAnimator2.Stop();
			tk2dSpriteAnimator2.Play(clip);
		}
	}

	private void Fade()
	{
		if (shown.Count == 0)
		{
			return;
		}
		(GameObject, float, float)[] array = shown.Select((KeyValuePair<GameObject, (float Since, float Lasting)> s) => (Key: s.Key, Since: s.Value.Since, Lasting: s.Value.Lasting)).ToArray();
		for (int num = 0; num < array.Length; num++)
		{
			var (gameObject, num2, num3) = array[num];
			if (!gameObject || !gameObject.activeSelf)
			{
				shown.Remove(gameObject);
				continue;
			}
			float num4 = Time.time - num2;
			float num5 = ((num3 > 0f) ? num3 : 1.6f);
			if (num3 <= 0f)
			{
				tk2dSpriteAnimator component = gameObject.GetComponent<tk2dSpriteAnimator>();
				if ((object)component != null && (bool)component)
				{
					if (num4 > 0.05f && !component.Playing)
					{
						num5 = 0f;
					}
					else
					{
						tk2dSpriteAnimationClip currentClip = component.CurrentClip;
						if (currentClip != null && currentClip.fps > 0f)
						{
							num5 = Mathf.Min(num5, (float)currentClip.frames.Length / currentClip.fps);
						}
					}
				}
			}
			if (num4 >= num5)
			{
				gameObject.SetActive(value: false);
				shown.Remove(gameObject);
			}
		}
	}

	protected void Burst(string path, float seconds, string clip = "", bool fade = false)
	{
		Transform transform = Part(path);
		if ((object)transform == null)
		{
			return;
		}
		Vector3 was = transform.lossyScale;
		GameObject go = UnityEngine.Object.Instantiate(transform.gameObject, transform.position, transform.rotation);
		go.transform.localScale = was;
		MeshRenderer component = go.GetComponent<MeshRenderer>();
		if ((object)component != null)
		{
			component.enabled = true;
		}
		go.SetActive(value: true);
		UnityEngine.Object.Destroy(go, seconds);
		if (clip != "")
		{
			tk2dSpriteAnimator component2 = go.GetComponent<tk2dSpriteAnimator>();
			if ((object)component2 != null && (bool)component2)
			{
				component2.Play(clip);
			}
		}
		SpriteRenderer drawn;
		if (fade)
		{
			drawn = go.GetComponent<SpriteRenderer>();
			if ((object)drawn != null && (bool)drawn)
			{
				Game.Instance.StartCoroutine(Fade());
			}
		}
		IEnumerator Fade()
		{
			Color c = drawn.color;
			for (float t = 0f; t < seconds; t += Time.deltaTime)
			{
				if (!go)
				{
					break;
				}
				float num = t / seconds;
				go.transform.localScale = was * (0.35f + 0.65f * Mathf.Sqrt(num));
				drawn.color = new Color(c.r, c.g, c.b, c.a * (1f - num * num));
				yield return null;
			}
		}
	}

	protected HeroHit? Swing(string path, float power, float? direction = null)
	{
		Transform transform = Part(path);
		if ((object)transform == null)
		{
			return null;
		}
		HeroHit component = transform.GetComponent<HeroHit>();
		transform.gameObject.SetActive(value: false);
		component.PvpOwner = PvpOwner;
		component.Once = false;
		component.Power = power;
		component.Direction = direction ?? ((float)((!Right) ? 180 : 0));
		component.Fixed = Blow;
		component.Earns = !holding || great;
		great = false;
		Stretch(transform, component.Earns);
		component.Of = null;
		bool landed = false;
		component.OnHit = (GameObject _) =>
		{
			if (!landed)
			{
				landed = true;
				Thump(power >= 1.4f);
			}
		};
		transform.gameObject.SetActive(value: true);
		if (S.onGround && !direction.HasValue)
		{
			Lower(transform);
		}
		Swung?.Invoke(path, component);
		return component;
	}

	private void Stretch(Transform part, bool blade)
	{
		Vector2 vector = ((blade && !Alone) ? Gear.Longer : Vector2.one);
		if (!(vector == Vector2.one) || stretched.ContainsKey(part))
		{
			if (!stretched.TryGetValue(part, out var value))
			{
				value = (stretched[part] = part.localScale);
			}
			part.localScale = new Vector3(value.x * vector.x, value.y * vector.y, value.z);
		}
	}

	protected void Swing(string part, string other, float power, float? direction = null)
	{
		HeroHit.Several of = new HeroHit.Several();
		HeroHit heroHit = Swing(part, power, direction);
		if ((object)heroHit != null)
		{
			heroHit.Of = of;
		}
		HeroHit heroHit2 = Swing(other, power, direction);
		if ((object)heroHit2 != null)
		{
			heroHit2.Of = of;
		}
	}

	protected void Swing(string part, float power, HeroHit.Several one, float? direction = null)
	{
		HeroHit heroHit = Swing(part, power, direction);
		if ((object)heroHit != null)
		{
			heroHit.Of = one;
		}
	}

	private void Lower(Transform part)
	{
		if (!lowered.Add(part))
		{
			return;
		}
		HeroHit component = part.GetComponent<HeroHit>();
		if ((object)component == null)
		{
			return;
		}
		Bounds[] array = (from c in component.GetComponents<Collider2D>()
			where c.enabled
			select c.bounds).ToArray();
		if (array == null || array.Length <= 0)
		{
			return;
		}
		float num = array.Min((Bounds b) => b.min.y);
		float num2 = Feet.y + 0.8f;
		if (!(num < num2 + 0.15f) && !(num > num2 + 2f))
		{
			float num3 = array.Min((Bounds b) => b.min.x);
			float num4 = array.Max((Bounds b) => b.max.x);
			float num5 = (num4 - num3) * 0.12f;
			Vector2 vector = part.InverseTransformPoint(new Vector2(num3 + num5, num2));
			Vector2 vector2 = part.InverseTransformPoint(new Vector2(num4 - num5, num + 0.3f));
			BoxCollider2D boxCollider2D = part.gameObject.AddComponent<BoxCollider2D>();
			boxCollider2D.isTrigger = true;
			boxCollider2D.offset = (vector + vector2) / 2f;
			boxCollider2D.size = new Vector2(Mathf.Abs(vector2.x - vector.x), Mathf.Abs(vector2.y - vector.y));
		}
	}

	protected IEnumerator Many(string part, int times, float power, float gap = 0.062f, Action? each = null, bool carries = false)
	{
		gap *= Calm;
		Dictionary<GameObject, int> met = new Dictionary<GameObject, int>();
		for (int i = 0; i < times; i++)
		{
			int now = i;
			HeroHit heroHit = Swing(part, power);
			if ((object)heroHit != null)
			{
				Action<GameObject> first = ((i > 0 && i < times - 1) ? null : heroHit.OnHit);
				heroHit.OnHit = (GameObject who) =>
				{
					met[who] = now;
					first?.Invoke(who);
				};
			}
			for (float t = 0f; t < gap; t += Time.fixedDeltaTime)
			{
				each?.Invoke();
				yield return new WaitForFixedUpdate();
			}
			if (!carries)
			{
				continue;
			}
			foreach (GameObject item in (from m in met
				where m.Value < now && (bool)m.Key && m.Key.activeInHierarchy
				select m.Key).ToList())
			{
				HeroHit.Strike(item, gameObject, power, 90f, 1f, full: false, Blow);
			}
		}
		Rest(part);
	}

	protected void Cling(GameObject? foe, float apart, float speed, bool up)
	{
		Keep();
		if (!foe)
		{
			Speed(0f, 0f);
			return;
		}
		Vector2 vector = (Vector2)foe.transform.position - (Vector2)Me.position;
		float num = Mathf.Abs(vector.x) - Girth(foe) - apart - Stout;
		Speed((num > 0f) ? (Mathf.Sign(vector.x) * Mathf.Min(speed, num / Time.fixedDeltaTime)) : 0f, (up && Mathf.Abs(vector.y) > 0.8f) ? Mathf.Clamp(vector.y * 8f, 0f - speed, speed) : 0f);
	}

	protected float Slant(float reach, float low, float high, float otherwise)
	{
		GameObject gameObject = Foe(reach);
		if ((object)gameObject == null)
		{
			return otherwise;
		}
		Vector2 vector = Heart(gameObject) - (Vector2)Me.position;
		if (vector.x * (float)Way < ((vector.y < -1.5f) ? (-1f) : 0.3f))
		{
			return otherwise;
		}
		return Mathf.Clamp(Mathf.Atan2(0f - vector.y, Mathf.Abs(vector.x)) * 57.29578f, low, high);
	}

	protected Vector2 Towards(float angle)
	{
		return new Vector2((float)Way * Mathf.Cos(angle * (MathF.PI / 180f)), 0f - Mathf.Sin(angle * (MathF.PI / 180f)));
	}

	protected IEnumerator Await(string stance, Func<float, bool> on, Action? each = null)
	{
		Countering = true;
		if (stance != "")
		{
			Look.Play(stance);
		}
		for (float t = 0f; on(t); t += Time.deltaTime)
		{
			if ((bool)Struck)
			{
				break;
			}
			each?.Invoke();
			yield return null;
		}
		Countering = false;
		if ((bool)Struck)
		{
			Guard(on: true);
			GameObject gameObject = Attacker(16f);
			if ((object)gameObject != null)
			{
				Face(gameObject.transform.position.x - Me.position.x);
			}
			else if (Struck != base.gameObject)
			{
				Face(Struck.transform.position.x - Me.position.x);
			}
			Lighten(0.33f);
			GameManager.instance.FreezeMoment(FreezeMomentTypes.NailClashEffect);
			Hero.AddSilk(1, heroEffect: false);
		}
	}

	protected IEnumerator Brace(float seconds, Action? each = null)
	{
		return Await("", (float t) => t < seconds, each);
	}

	protected void Hit(GameObject foe, float power, float stagger = 1f, bool full = true)
	{
		HeroHit.Strike(foe, gameObject, power, (!Right) ? 180 : 0, stagger, full, Blow);
	}

	protected void Rest(string path)
	{
		Part(path)?.gameObject.SetActive(value: false);
	}

	protected bool Sound(string step)
	{
		if (!From.Sounds.TryGetValue(step, out List<AudioEvent[]> value))
		{
			return false;
		}
		foreach (AudioEvent[] item in value)
		{
			item[UnityEngine.Random.Range(0, item.Length)].SpawnAndPlayOneShot(Me.position);
		}
		return true;
	}

	protected void Voice(string step, bool always = false)
	{
		if (!From.Voices.TryGetValue(step, out RandomAudioClipTable value) || !value)
		{
			return;
		}
		speaking = true;
		try
		{
			if (always && (bool)voice)
			{
				voice.Stop();
			}
			AudioSource now = null;
			now = value.SpawnAndPlayOneShot(null, Me.position, always, 1f, () =>
			{
				if (voice == now)
				{
					voice = null;
				}
			});
			if ((bool)now)
			{
				voice = now;
			}
		}
		finally
		{
			speaking = false;
		}
	}

	protected abstract void Cry();

	internal abstract bool Instead(HeroSounds what);

	internal static bool Mute(RandomAudioClipTable table)
	{
		if ((bool)Worn && !speaking)
		{
			object obj = Kind?.GetValue(table);
			if (obj != null)
			{
				return Convert.ToInt32(obj) == 1;
			}
		}
		return false;
	}

	internal abstract void Dashed();

	internal abstract void Healing(bool done);

	protected internal void Thump(bool hard)
	{
		if (!Alone && (hard || !(Time.unscaledTime < thumped + 0.16f)))
		{
			thumped = Time.unscaledTime;
			GameManager.instance.FreezeMoment(hard ? FreezeMomentTypes.EnemyDeathShort : FreezeMomentTypes.QuickFreeze);
			if (hard)
			{
				Shake("EnemyKillShake");
			}
		}
	}

	protected void Shake(string how)
	{
		if (!Alone && (bool)GameCameras.instance && (bool)GameCameras.instance.cameraShakeFSM)
		{
			GameCameras.instance.cameraShakeFSM.SendEvent(how);
		}
	}

	protected void Lighten(float how)
	{
		if (!Alone && (bool)GameManager.instance.cameraCtrl)
		{
			GameManager.instance.cameraCtrl.ScreenFlash(new Color(1f, 1f, 1f, how));
		}
	}

	protected void Petals(string path, float seconds)
	{
		Transform transform = Part(path);
		if ((object)transform != null)
		{
			Game.Instance.StartCoroutine(Scatter(transform.GetComponentsInChildren<ParticleSystem>(includeInactive: true), seconds));
		}
	}

	protected static IEnumerator Scatter(ParticleSystem[] all, float seconds)
	{
		ParticleSystem[] array = all;
		foreach (ParticleSystem particleSystem in array)
		{
			if ((bool)particleSystem)
			{
				particleSystem.gameObject.SetActive(value: true);
				particleSystem.Play(withChildren: false);
			}
		}
		yield return new WaitForSeconds(seconds);
		array = all;
		foreach (ParticleSystem particleSystem2 in array)
		{
			if ((bool)particleSystem2)
			{
				particleSystem2.Stop(withChildren: false, ParticleSystemStopBehavior.StopEmitting);
			}
		}
	}

	protected GameObject Reach(string name, Vector2 middle, Vector2 size)
	{
		GameObject gameObject = new GameObject(name);
		gameObject.layer = 17;
		gameObject.SetActive(value: false);
		gameObject.transform.SetParent(transform, worldPositionStays: false);
		BoxCollider2D boxCollider2D = gameObject.AddComponent<BoxCollider2D>();
		boxCollider2D.isTrigger = true;
		boxCollider2D.offset = middle;
		boxCollider2D.size = size;
		gameObject.AddComponent<HeroHit>().Nail = true;
		return gameObject;
	}

	protected GameObject? Attacker(float reach)
	{
		HealthManager healthManager = (((bool)Struck && Struck != gameObject) ? Struck.GetComponentInParent<HealthManager>() : null);
		if (!healthManager || healthManager.hp <= 0)
		{
			return Foe(reach);
		}
		return healthManager.gameObject;
	}

	protected void Plant(string part, Vector2 at, float size, float speed, float wait, float lasting, float power, Vector2 middle, Vector2 reach, float gone, float direction = 90f, HeroHit.Several? of = null, Action? then = null)
	{
		Transform transform = Part(part);
		if ((object)transform == null)
		{
			return;
		}
		Vector3 lossyScale = transform.lossyScale;
		GameObject gameObject = UnityEngine.Object.Instantiate(transform.gameObject, new Vector3(at.x, at.y, transform.position.z), Quaternion.identity);
		gameObject.transform.localScale = new Vector3(Mathf.Abs(lossyScale.x) * size, Mathf.Abs(lossyScale.y) * size, 1f);
		Animator[] componentsInChildren = gameObject.GetComponentsInChildren<Animator>(includeInactive: true);
		foreach (Animator obj in componentsInChildren)
		{
			obj.fireEvents = false;
			obj.speed = speed;
		}
		gameObject.SetActive(value: true);
		UnityEngine.Object.Destroy(gameObject, gone);
		GameObject harm = new GameObject("Reach")
		{
			layer = 17
		};
		harm.SetActive(value: false);
		harm.transform.SetParent(gameObject.transform, worldPositionStays: false);
		harm.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
		BoxCollider2D boxCollider2D = harm.AddComponent<BoxCollider2D>();
		boxCollider2D.isTrigger = true;
		boxCollider2D.offset = middle;
		boxCollider2D.size = reach;
		HeroHit heroHit = harm.AddComponent<HeroHit>();
		heroHit.PvpOwner = PvpOwner;
		PvpSides.Claim(gameObject, this);
		heroHit.Power = power;
		heroHit.Direction = direction;
		heroHit.Fixed = Blow;
		heroHit.Of = of;
		heroHit.OnHit = (GameObject _) =>
		{
			if ((bool)this)
			{
				Thump(hard: false);
			}
		};
		Later(wait, () =>
		{
			if ((bool)harm)
			{
				harm.SetActive(value: true);
				then?.Invoke();
				UnityEngine.Object.Destroy(harm, lasting);
			}
		});
	}

	protected static void Later(float seconds, Action what)
	{
		Game.Instance.StartCoroutine(Wait());
		IEnumerator Wait()
		{
			yield return new WaitForSeconds(seconds);
			what();
		}
	}

	protected void Puff(string path, Vector3 at)
	{
		Transform transform = Part(path);
		if ((object)transform != null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(transform.gameObject, new Vector3(at.x, at.y, transform.position.z), Quaternion.identity);
			gameObject.transform.localScale = new Vector3(Mathf.Abs(transform.lossyScale.x), Mathf.Abs(transform.lossyScale.y), 1f);
			gameObject.SetActive(value: true);
			ParticleSystem[] componentsInChildren = gameObject.GetComponentsInChildren<ParticleSystem>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].Play();
			}
			UnityEngine.Object.Destroy(gameObject, 4f);
		}
	}

	protected void Face(float side)
	{
		if (side == 0f)
		{
			return;
		}
		if (!Alone)
		{
			if (side > 0f)
			{
				Hero.FaceRight();
			}
			else
			{
				Hero.FaceLeft();
			}
		}
		else
		{
			S.facingRight = side > 0f;
			transform.localScale = new Vector3((side > 0f == From.DrawnRight) ? From.Full : (0f - From.Full), From.Full, 1f);
		}
	}

	protected GameObject? Foe(float reach)
	{
		Vector2 b = Me.position;
		GameObject gameObject = (Alone ? target : AllyGuide.Nearest(Game.Instance.Bosses, b.x));
		if (!gameObject || !(Vector2.Distance(gameObject.transform.position, b) < reach))
		{
			return null;
		}
		return gameObject;
	}

	protected static float Girth(GameObject foe)
	{
		float value = (from c in foe.GetComponents<Collider2D>()
			where c.enabled
			select c.bounds.extents.x).DefaultIfEmpty(1f).Max();
		return Mathf.Clamp(value, 0.5f, 3f);
	}

	protected static Vector2 Heart(GameObject foe)
	{
		return (from c in foe.GetComponents<Collider2D>()
			where c.enabled
			orderby c.bounds.size.x * c.bounds.size.y descending
			select c).FirstOrDefault()?.bounds.center ?? foe.transform.position;
	}

	protected void Leap(Vector2 to)
	{
		Me.position = new Vector3(to.x, to.y, Me.position.z);
		Speed(0f, 0f);
	}

	protected int Next(int of = 3)
	{
		chain = ((!(Time.time - chained > 0.8f)) ? ((chain + 1) % of) : 0);
		chained = Time.time;
		bool flag = chain == of - 1;
		Busy((flag ? 0.28f : 0.19f) * Heft, (flag ? 0.46f : 0.28f) * Heft);
		return chain;
	}

	protected int Aloft()
	{
		lift = ((!(Time.time - lifted > 0.8f)) ? (1 - lift) : 0);
		lifted = Time.time;
		Busy(0.2f, 0.32f);
		return lift;
	}

	protected IEnumerator Charge(string part, float power, (string Clip, int From, int To) before, (string Clip, int From, int To) blow, (string Clip, int From, int To) after, float speed = 25f, float seconds = 0.17f, float? direction = null)
	{
		Busy(0.3f, 0.42f);
		Hold();
		if (before.Clip != "")
		{
			Speed((float)Way * speed * 0.6f, Body.linearVelocity.y);
			yield return Play(before.Clip, 0.05f, before.From, before.To);
		}
		HeroHit heroHit = Swing(part, power, direction);
		if ((object)heroHit != null)
		{
			heroHit.Earns = true;
			Stretch(heroHit.transform, blade: true);
		}
		Play(blow.Clip, seconds, blow.From, blow.To);
		for (float t = 0f; t < seconds; t += Time.fixedDeltaTime)
		{
			Speed((float)Way * speed * (1f - 0.7f * t / seconds), Body.linearVelocity.y);
			yield return new WaitForFixedUpdate();
		}
		Rest(part);
		Speed((float)Way * speed * 0.15f, Body.linearVelocity.y);
		yield return Play(after.Clip, 0.15f, after.From, after.To);
	}

	protected void Slow(float slow, float seconds)
	{
		if (!Alone)
		{
			Game.Instance.StartCoroutine(Wait());
		}
		IEnumerator Wait()
		{
			TimeManager.TimeControlInstance held = TimeManager.CreateTimeControl(slow);
			yield return new WaitForSecondsRealtime(seconds);
			held.Release();
		}
	}

	protected void Pick((int Cost, Func<IEnumerator> Move) throws, (int Cost, Func<IEnumerator> Move) main, (int Cost, Func<IEnumerator> Move) up, (int Cost, Func<IEnumerator> Move) down)
	{
		if (PvpOwner != null)
		{
			if (PvpOwner.Input.ConsumeQuickSkill())
			{
				if (Pay(throws.Cost))
				{
					Do(throws.Move());
				}
			}
			else if (PvpOwner.Input.ConsumeSkill())
			{
				var chosen = PvpOwner.Input.Up ? up : (PvpOwner.Input.Down ? down : main);
				if (chosen.Cost == 0 || Pay(chosen.Cost))
				{
					Do(chosen.Move());
				}
			}
			return;
		}
		if (Asked(Keys.SuperDash))
		{
			if (Pay(throws.Cost))
			{
				Do(throws.Move());
			}
		}
		else if (Asked(Keys.QuickCast))
		{
			(int, Func<IEnumerator>) tuple;
			if (Keys.Up.IsPressed)
			{
				tuple = up;
			}
			else
			{
				tuple = (Keys.Down.IsPressed ? down : main);
			}
			if (tuple.Item1 == 0 || Pay(tuple.Item1))
			{
				Do(tuple.Item2());
			}
		}
	}

	protected IEnumerator Longer(float since)
	{
		while (Held && !Alone && Time.time - since < 0.24f)
		{
			yield return null;
		}
	}

	protected IEnumerator Pogo(string sound, string fall, (string Clip, int From, int To) up, (string Clip, int From, int To) land, (string Clip, int From, int To) miss, float lean = 0f, float power = 0.8f, string part = "Reach Down")
	{
		Hero.CancelHeroJump();
		Sound(sound);
		bool bounced = false;
		HeroHit heroHit = Swing(part, power, 270f);
		if ((object)heroHit != null)
		{
			heroHit.OnHit = (GameObject _) =>
			{
				Spring();
			};
			heroHit.OnPlate = Spring;
		}
		Look.Stop();
		Take(fall);
		Tilt(lean);
		Transform transform = Part(part);
		if ((object)transform != null)
		{
			transform.rotation = Quaternion.identity;
		}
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
		Rest(part);
		Tilt(0f);
		Transform transform2 = Part(part);
		if ((object)transform2 != null)
		{
			transform2.localRotation = Quaternion.identity;
		}
		Busy(0f, bounced ? 0.06f : 0.1f);
		if (bounced)
		{
			yield return Play(up.Clip, 0.2f, up.From, up.To);
		}
		else if (S.onGround)
		{
			Sound("Land");
			yield return Play(land.Clip, (Mathf.Abs(Hero.move_input) > 0.1f) ? 0.06f : 0.16f, land.From, land.To);
		}
		else
		{
			yield return Play(miss.Clip, 0.08f, miss.From, miss.To);
		}
		void Spring()
		{
			if (!bounced && !S.onGround)
			{
				bounced = true;
				Thump(hard: false);
				Hero.Bounce(resetAirMoves: true);
			}
		}
	}

	protected IEnumerator Rush(string part, string clip, float speed, float seconds, float power, int most = 3, float lean = 0f, float drawn = 0f)
	{
		Guard(on: true);
		Take(clip);
		Tilt(lean - drawn);
		Vector2 way = Towards(lean);
		float next = 0f;
		int blows = 0;
		Dictionary<GameObject, int> met = new Dictionary<GameObject, int>();
		for (float t = 0f; t < seconds; t += Time.fixedDeltaTime)
		{
			if (t >= next && blows < most)
			{
				next += 0.066f;
				HeroHit heroHit = Swing(part, power);
				if ((object)heroHit != null)
				{
					Action<GameObject> first = ((blows > 0) ? null : heroHit.OnHit);
					heroHit.OnHit = (GameObject gameObject2) =>
					{
						met.TryGetValue(gameObject2, out var value);
						met[gameObject2] = value + 1;
						first?.Invoke(gameObject2);
					};
				}
				blows++;
			}
			Keep();
			Body.linearVelocity = way * speed;
			speed *= 0.93f;
			yield return new WaitForFixedUpdate();
		}
		for (float t = 0f; t < 0.1f; t += Time.fixedDeltaTime)
		{
			if (!Within())
			{
				break;
			}
			Keep();
			Body.linearVelocity = way * Mathf.Max(speed, 34f);
			yield return new WaitForFixedUpdate();
		}
		Rest(part);
		Tilt(0f);
		Guard(on: false);
		Speed(Way * 6, 0f);
		foreach (var (who, num2) in met)
		{
			if (num2 < most)
			{
				StartCoroutine(After(who, most - num2, power, (Way <= 0) ? 180 : 0));
			}
		}
	}

	protected IEnumerator After(GameObject who, int times, float power, float way)
	{
		while (times > 0)
		{
			yield return new WaitForSeconds(0.055f);
			if (!who || !who.activeInHierarchy)
			{
				break;
			}
			HeroHit.Strike(who, gameObject, power, way, 1f, full: false, Blow);
			times--;
		}
	}

	protected IEnumerator Fall(string part, string clip, float angle, float speed, float power, float drawn = 0f, float most = 0.7f)
	{
		Guard(on: true);
		Take(clip);
		Tilt(angle - drawn);
		Swing(part, power);
		Vector2 way = Towards(angle);
		speed = Dives(speed);
		for (float t = 0f; t < most; t += Time.fixedDeltaTime)
		{
			if (S.onGround)
			{
				break;
			}
			Keep();
			Body.linearVelocity = way * speed;
			yield return new WaitForFixedUpdate();
		}
		Rest(part);
		Tilt(0f);
		Speed(0f, 0f);
		Guard(on: false);
	}

	protected Vector2 Beside(float reach, float apart, bool behind, float above, out GameObject? foe)
	{
		foe = Foe(reach);
		Vector2 vector = Me.position;
		float x = vector.x + (float)(Way * 6);
		if ((bool)foe)
		{
			float num = Mathf.Sign(foe.transform.position.x - vector.x);
			x = foe.transform.position.x + (behind ? num : (0f - num)) * ((apart < 0f) ? 0f : (Girth(foe) + apart + Stout));
		}
		Vector2 vector2 = Ground(vector, x);
		Vector2 vector3 = ((vector2 == vector) ? vector : new Vector2(vector2.x, vector2.y + Height + 0.05f));
		if (!(above > 0f))
		{
			return vector3;
		}
		return Air(vector3, vector3 + Vector2.up * above);
	}

	protected void Meet(GameObject? foe)
	{
		if ((bool)foe && Mathf.Abs(foe.transform.position.x - Me.position.x) > 0.3f)
		{
			Face(foe.transform.position.x - Me.position.x);
		}
	}

	protected void Blast(Vector2 at, float radius, float power, HeroHit.Several? of = null, float lasting = 0.12f)
	{
		GameObject gameObject = new GameObject("Reach Blast");
		gameObject.layer = 17;
		gameObject.SetActive(value: false);
		gameObject.transform.position = at;
		gameObject.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
		CircleCollider2D circleCollider2D = gameObject.AddComponent<CircleCollider2D>();
		circleCollider2D.isTrigger = true;
		circleCollider2D.radius = radius;
		HeroHit heroHit = gameObject.AddComponent<HeroHit>();
		heroHit.Fixed = Blow;
		heroHit.PvpOwner = PvpOwner;
		PvpSides.Claim(gameObject, this);
		gameObject.SetActive(value: true);
		heroHit.Power = power;
		heroHit.Direction = 90f;
		heroHit.Of = of;
		heroHit.OnHit = (GameObject _) =>
		{
			if ((bool)this)
			{
				Thump(power >= 1.4f);
			}
		};
		UnityEngine.Object.Destroy(gameObject, lasting);
	}

	protected void Blast(Vector2 middle, Vector2 size, float power, HeroHit.Several? of = null, float lasting = 0.12f)
	{
		GameObject gameObject = new GameObject("Reach Blast");
		gameObject.layer = 17;
		gameObject.SetActive(value: false);
		gameObject.transform.position = middle;
		gameObject.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
		BoxCollider2D boxCollider2D = gameObject.AddComponent<BoxCollider2D>();
		boxCollider2D.isTrigger = true;
		boxCollider2D.size = size;
		HeroHit heroHit = gameObject.AddComponent<HeroHit>();
		heroHit.Fixed = Blow;
		heroHit.PvpOwner = PvpOwner;
		PvpSides.Claim(gameObject, this);
		gameObject.SetActive(value: true);
		heroHit.Power = power;
		heroHit.Direction = 90f;
		heroHit.Of = of;
		heroHit.OnHit = (GameObject _) =>
		{
			if ((bool)this)
			{
				Thump(hard: false);
			}
		};
		UnityEngine.Object.Destroy(gameObject, lasting);
	}

	protected tk2dSpriteAnimator? Enlist(string who, Vector2 at, int way, bool left = true, string stance = "")
	{
		Transform transform = Part(who);
		if ((object)transform == null)
		{
			return null;
		}
		Vector3 lossyScale = transform.lossyScale;
		float num = Mathf.Abs(lossyScale.y);
		if (stance != "")
		{
			float? num2 = Costume.Lowest(transform.GetComponent<tk2dSpriteAnimator>(), stance);
			if (num2.HasValue)
			{
				float valueOrDefault = num2.GetValueOrDefault();
				at.y -= valueOrDefault * num;
			}
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(transform.gameObject, new Vector3(at.x, at.y, transform.position.z + 0.003f), Quaternion.identity);
		gameObject.name = "Cross Bosses " + who;
		gameObject.transform.localScale = new Vector3((float)(left ? (-way) : way) * Mathf.Abs(lossyScale.x), num, 1f);
		HeroHit[] componentsInChildren = gameObject.GetComponentsInChildren<HeroHit>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].gameObject.SetActive(value: false);
		}
		ParticleSystem[] componentsInChildren2 = gameObject.GetComponentsInChildren<ParticleSystem>(includeInactive: true);
		for (int i = 0; i < componentsInChildren2.Length; i++)
		{
			ParticleSystem.MainModule main = componentsInChildren2[i].main;
			main.playOnAwake = false;
		}
		MeshRenderer component = gameObject.GetComponent<MeshRenderer>();
		if ((object)component != null)
		{
			component.enabled = true;
		}
		gameObject.SetActive(value: true);
		UnityEngine.Object.Destroy(gameObject, 5f);
		return gameObject.GetComponent<tk2dSpriteAnimator>();
	}

	protected void Heard(string who, string step)
	{
		if ((bool)this)
		{
			Sound(who + ":" + step);
			Voice(who + ":" + step, always: true);
		}
	}

	protected static void Kick(tk2dSpriteAnimator? he, string part, float seconds)
	{
		if ((bool)he)
		{
			Transform transform = he.transform.Find(part);
			if ((object)transform != null)
			{
				transform.gameObject.SetActive(value: true);
				Game.Instance.StartCoroutine(Scatter(transform.GetComponentsInChildren<ParticleSystem>(includeInactive: true), seconds));
			}
		}
	}

	protected static void Flare(tk2dSpriteAnimator? he, string part)
	{
		if (!he)
		{
			return;
		}
		Transform transform = he.transform.Find(part);
		if ((object)transform != null)
		{
			transform.gameObject.SetActive(value: false);
			transform.gameObject.SetActive(value: true);
			MeshRenderer component = transform.GetComponent<MeshRenderer>();
			if ((object)component != null)
			{
				component.enabled = true;
			}
		}
	}

	protected static IEnumerator Carry(tk2dSpriteAnimator? he, Vector2 to, float seconds, float bend = 1f, float arc = 0f)
	{
		if (!he)
		{
			yield break;
		}
		Vector2 from = he.transform.position;
		if (arc == 0f)
		{
			RaycastHit2D raycastHit2D = Physics2D.Raycast(from, to - from, (to - from).magnitude + 0.8f, 256);
			if ((object)raycastHit2D.collider != null && raycastHit2D.distance > 0.9f && Mathf.Abs(raycastHit2D.normal.x) > 0.7f)
			{
				to = raycastHit2D.point - (to - from).normalized * 0.9f;
			}
		}
		float t = 0f;
		while ((bool)he && t < 1f)
		{
			t = Mathf.Min(1f, t + Time.deltaTime / Mathf.Max(0.01f, seconds));
			Vector2 vector = Vector2.Lerp(from, to, Mathf.Pow(t, bend));
			vector.y += arc * 4f * t * (1f - t);
			he.transform.position = new Vector3(vector.x, vector.y, he.transform.position.z);
			yield return null;
		}
	}

	protected static IEnumerator Off(tk2dSpriteAnimator? he, Vector2 speed, float seconds)
	{
		float t = 0f;
		while ((bool)he && t < seconds)
		{
			he.transform.position += (Vector3)(speed * Time.deltaTime);
			he.Sprite.color = new Color(1f, 1f, 1f, 1f - Mathf.Clamp01((t / seconds - 0.55f) / 0.4f));
			yield return null;
			t += Time.deltaTime;
		}
		if ((bool)he)
		{
			UnityEngine.Object.Destroy(he.gameObject);
		}
	}

	protected static WaitForSeconds Act(tk2dSpriteAnimator look, string clip, float seconds, int from = 0, int to = -1)
	{
		if ((bool)look)
		{
			tk2dSpriteAnimationClip clipByName = look.GetClipByName(clip);
			if (clipByName != null)
			{
				if (to < 0)
				{
					to = clipByName.frames.Length - 1;
				}
				float num = (float)(to - from + 1) / seconds;
				look.Play(clipByName, ((float)from + 0.01f) / num, num);
				return new WaitForSeconds(seconds);
			}
		}
		return new WaitForSeconds(seconds);
	}

	protected void Cut(tk2dSpriteAnimator look, string part, float power, int way, HeroHit.Several? of, float seconds)
	{
		if (!look)
		{
			return;
		}
		HeroHit h = look.transform.Find(part)?.GetComponent<HeroHit>();
		if ((object)h == null)
		{
			return;
		}
		h.gameObject.SetActive(value: false);
		h.Power = power;
		h.Direction = ((way <= 0) ? 180 : 0);
		h.Fixed = Blow;
		h.Of = of;
		h.PvpOwner = PvpOwner;
		h.OnHit = (GameObject _) =>
		{
			if ((bool)this)
			{
				Thump(hard: false);
			}
		};
		h.gameObject.SetActive(value: true);
		Later(seconds, () =>
		{
			if ((bool)h)
			{
				h.gameObject.SetActive(value: false);
			}
		});
	}

	protected void CrossCut(Vector2 at, float angle, float first, float second)
	{
		Transform transform = Part("Cross");
		GameObject go;
		float side;
		SpriteRenderer light;
		if ((object)transform != null)
		{
			Vector3 lossyScale = transform.lossyScale;
			go = UnityEngine.Object.Instantiate(transform.gameObject, new Vector3(at.x, at.y, transform.position.z), Quaternion.Euler(0f, 0f, (float)(-Way) * angle));
			go.transform.localScale = new Vector3((float)(-Way) * Mathf.Abs(lossyScale.x), Mathf.Abs(lossyScale.y), 1f);
			Rigidbody2D component = go.GetComponent<Rigidbody2D>();
			if ((object)component != null && (bool)component)
			{
				component.bodyType = RigidbodyType2D.Kinematic;
				component.linearVelocity = Vector2.zero;
			}
			go.SetActive(value: true);
			UnityEngine.Object.Destroy(go, 0.4f);
			side = ((Way <= 0) ? 180 : 0);
			Line("Damager1", first, 0f, 0.06f);
			Line("Damager2", second, 0.06f, 0.3f);
			light = go.transform.Find("White Flash R")?.GetComponent<SpriteRenderer>();
			if ((object)light != null && (bool)light)
			{
				Game.Instance.StartCoroutine(Dim());
			}
		}
		IEnumerator Dim()
		{
			Color c = light.color;
			for (float t = 0f; t < 0.25f; t += Time.deltaTime)
			{
				if (!light)
				{
					break;
				}
				light.color = new Color(c.r, c.g, c.b, c.a * (1f - t / 0.25f));
				yield return null;
			}
			if ((bool)light)
			{
				light.enabled = false;
			}
		}
		void Line(string name, float power, float from, float to)
		{
			Later(from, () =>
			{
				if ((bool)go)
				{
					Transform t = go.transform.Find(name);
					if ((object)t != null)
					{
						HeroHit component2 = t.GetComponent<HeroHit>();
						if ((object)component2 != null)
						{
							component2.Power = power;
							component2.Direction = side;
							component2.Fixed = Blow;
							t.gameObject.SetActive(value: true);
							component2.OnHit = (GameObject _) =>
							{
								if ((bool)this)
								{
									Thump(hard: false);
								}
							};
							Later(to - from, () =>
							{
								if ((bool)t)
								{
									t.gameObject.SetActive(value: false);
								}
							});
						}
					}
				}
			});
		}
	}

	protected GameObject? Place(string path, Vector2 at, float seconds, string clip = "", float size = 1f, float turn = 0f, bool play = true)
	{
		Transform transform = Part(path);
		if ((object)transform == null)
		{
			return null;
		}
		Vector3 lossyScale = transform.lossyScale;
		GameObject gameObject = UnityEngine.Object.Instantiate(transform.gameObject, new Vector3(at.x, at.y, transform.position.z), Quaternion.Euler(0f, 0f, turn));
		gameObject.transform.localScale = new Vector3(lossyScale.x * size, lossyScale.y * size, 1f);
		Animator[] componentsInChildren = gameObject.GetComponentsInChildren<Animator>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].fireEvents = false;
		}
		Collider2D[] componentsInChildren2 = gameObject.GetComponentsInChildren<Collider2D>(includeInactive: true);
		for (int i = 0; i < componentsInChildren2.Length; i++)
		{
			UnityEngine.Object.Destroy(componentsInChildren2[i]);
		}
		MeshRenderer component = gameObject.GetComponent<MeshRenderer>();
		if ((object)component != null)
		{
			component.enabled = true;
		}
		gameObject.SetActive(value: true);
		if (clip != "")
		{
			tk2dSpriteAnimator component2 = gameObject.GetComponent<tk2dSpriteAnimator>();
			if ((object)component2 != null && (bool)component2)
			{
				int num = clip.IndexOf('#');
				if (num < 0)
				{
					component2.Play(clip);
				}
				else
				{
					component2.Play(clip.Substring(0, num));
					component2.Stop();
					component2.SetFrame(clip[num + 1] - 48);
				}
			}
		}
		if (play)
		{
			ParticleSystem[] componentsInChildren3 = gameObject.GetComponentsInChildren<ParticleSystem>();
			foreach (ParticleSystem particleSystem in componentsInChildren3)
			{
				if (particleSystem.gameObject == gameObject || particleSystem.name != "Impact Particles")
				{
					particleSystem.Play();
				}
			}
		}
		UnityEngine.Object.Destroy(gameObject, seconds);
		return gameObject;
	}

	protected void Fling(string path, Vector2 from, float angle, float speed, float seconds, string clip = "")
	{
		Vector2 way = Towards(angle);
		GameObject go = Place(path, from, seconds, clip);
		if ((object)go != null)
		{
			Vector3 localScale = go.transform.localScale;
			go.transform.localScale = new Vector3((way.x < 0f) ? Mathf.Abs(localScale.x) : (0f - Mathf.Abs(localScale.x)), localScale.y, 1f);
			go.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2((way.x < 0f) ? (0f - way.y) : way.y, Mathf.Abs(way.x)) * 57.29578f);
			Game.Instance.StartCoroutine(Fly());
		}
		IEnumerator Fly()
		{
			while ((bool)go)
			{
				go.transform.position += (Vector3)(way * speed * Time.deltaTime);
				yield return null;
			}
		}
	}

	protected void Step(float far, float seconds)
	{
		if (!S.onGround || Alone)
		{
			return;
		}
		int way = Way;
		GameObject gameObject = Foe(8f);
		if ((object)gameObject != null)
		{
			float num = (Heart(gameObject).x - Me.position.x) * (float)way;
			if (num > 0f)
			{
				far = Mathf.Min(far, num - Girth(gameObject) - Stout - 0.5f);
			}
		}
		if (!(far < 0.05f))
		{
			StartCoroutine(Go());
		}
		IEnumerator Go()
		{
			for (float t = 0f; t < seconds; t += Time.fixedDeltaTime)
			{
				if (!S.onGround)
				{
					break;
				}
				float num2 = far * Time.fixedDeltaTime / seconds;
				Vector2 position = Body.position;
				if ((bool)Physics2D.BoxCast(position, new Vector2(0.5f, 2f), 0f, Vector2.right * way, num2 + 0.35f, 256) || !Physics2D.Raycast(position + Vector2.right * way * 0.8f, Vector2.down, Height + 0.6f, 256))
				{
					break;
				}
				Body.position = position + Vector2.right * way * num2;
				yield return new WaitForFixedUpdate();
			}
		}
	}

	protected static void Ebb(GameObject? what, float after)
	{
		if (!what)
		{
			return;
		}
		Later(after, () =>
		{
			if ((bool)what)
			{
				ParticleSystem[] componentsInChildren = what.GetComponentsInChildren<ParticleSystem>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].Stop(withChildren: false, ParticleSystemStopBehavior.StopEmitting);
				}
			}
		});
	}

	protected static Vector2? Floor(Vector2 near, float x, float most = 2.5f)
	{
		Vector2 value = Ground(near + Vector2.up, x);
		if (!(Mathf.Abs(value.y - near.y) < most) || !(Mathf.Abs(value.x - x) < 0.5f))
		{
			return null;
		}
		return value;
	}

	protected bool Pay(int silk)
	{
		if (PvpOwner != null)
		{
			return PvpOwner.PaySilk(silk);
		}
		if (Alone)
		{
			return true;
		}
		silk = Gear.Price(silk);
		if (PlayerData.instance.silk >= silk)
		{
			Hero.TakeSilk(silk);
			return true;
		}
		Orb.Refuse();
		return false;
	}

	internal void Strike(AttackDirection where)
	{
		if (PvpOwner != null)
		{
			Attack(where);
			return;
		}
		if (!holding && !regain)
		{
			Turn.Invoke(Hero, (from p in Turn.GetParameters()
				select (!(p.ParameterType == typeof(bool))) ? p.DefaultValue : ((object)true)).ToArray());
			Attack(where);
		}
	}

	protected void Busy(float lasting, float pause)
	{
		if (!Alone)
		{
			Hero.cState.attacking = lasting > 0f;
			Lasting(Hero) = lasting;
			Passed(Hero) = 0f;
			Cooldown(Hero) = pause;
		}
	}

	internal bool Catch(GameObject? by, HazardType kind)
	{
		if ((kind != HazardType.ENEMY && kind != HazardType.EXPLOSION) || 1 == 0)
		{
			return false;
		}
		if (Countering)
		{
			Countering = false;
			Struck = (by ? by : gameObject);
			return true;
		}
		if (!guarded)
		{
			return Struck;
		}
		return true;
	}

	protected static Vector2 Air(Vector2 from, Vector2 to)
	{
		Vector2 vector = to - from;
		if (vector.magnitude < 0.1f)
		{
			return from;
		}
		RaycastHit2D raycastHit2D = Physics2D.Raycast(from, vector.normalized, vector.magnitude + 0.8f, 256);
		if ((object)raycastHit2D.collider != null)
		{
			to = raycastHit2D.point - vector.normalized * 1.2f;
		}
		if (!Physics2D.OverlapBox(to + Vector2.down * 0.5f, new Vector2(0.6f, 2f), 0f, 256))
		{
			return to;
		}
		return from;
	}

	protected static Vector2 Ground(Vector2 from, float x)
	{
		float num = Mathf.Sign(x - from.x);
		RaycastHit2D raycastHit2D = Physics2D.Raycast(from, Vector2.right * num, Mathf.Abs(x - from.x) + 0.8f, 256);
		if ((object)raycastHit2D.collider != null)
		{
			x = raycastHit2D.point.x - num * 0.9f;
		}
		float[] array = new float[2] { x, from.x };
		foreach (float x2 in array)
		{
			RaycastHit2D raycastHit2D2 = Physics2D.Raycast(new Vector2(x2, from.y + 0.5f), Vector2.down, 25f, 256);
			if ((bool)raycastHit2D2 && !Physics2D.OverlapBoxAll(raycastHit2D2.point + Vector2.up * 0.8f, new Vector2(1.2f, 1.8f), 0f).Any((Collider2D c) =>
			{
				DamageHero component = c.GetComponent<DamageHero>();
				bool flag = (object)component != null && (bool)component;
				if (flag)
				{
					HazardType hazardType = component.hazardType;
					bool flag2 = (((uint)hazardType <= 1u || hazardType == HazardType.EXPLOSION) ? true : false);
					flag = !flag2;
				}
				return flag;
			}))
			{
				return new Vector2(x2, raycastHit2D2.point.y);
			}
		}
		return from;
	}
}
