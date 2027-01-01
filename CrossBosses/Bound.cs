using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using HutongGames.PlayMaker;
using UnityEngine;

namespace CrossBosses;

internal class Bound : MonoBehaviour
{
	private readonly List<(Fsm Script, bool Manual, bool Fixed, bool Late)> scripts = new List<(Fsm, bool, bool, bool)>();

	private readonly List<tk2dSpriteAnimator> pictures = new List<tk2dSpriteAnimator>();

	private readonly List<(Animator, float)> others = new List<(Animator, float)>();

	private PlayMakerFSM? main;

	private string was = "";

	private HealthManager life;

	private Rigidbody2D? body;

	private RigidbodyConstraints2D ties;

	private Vector2 speed;

	private Vector3 at;

	private float until;

	private bool held;

	private static readonly Regex Never = new Regex("stun|stagger|roar|death|dead|die|kill|wake|intro|sleep|dorm|phase|tele|burrow|dig|under|enter|leave|explo|init|reset|pause|title|start|end battle|transition|rage|recover from|inert|refight", RegexOptions.IgnoreCase);

	public bool Holds => held;

	private bool Same
	{
		get
		{
			if ((bool)main && main.enabled && !main.Fsm.IsSwitchingState)
			{
				return main.ActiveStateName == was;
			}
			return false;
		}
	}

	private static PlayMakerFSM? Main(GameObject foe)
	{
		return (from f in foe.GetComponents<PlayMakerFSM>()
			where f.enabled && (f.Fsm?.Started ?? false)
			orderby f.FsmStates.Length descending
			select f).FirstOrDefault();
	}

	public static bool Can(GameObject foe)
	{
		string text = Why(foe);
		_ = text != "";
		return text == "";
	}

	public static string Why(GameObject foe)
	{
		if (!foe || (bool)foe.GetComponent<Bound>())
		{
			return "held already";
		}
		HealthManager component = foe.GetComponent<HealthManager>();
		if ((object)component == null || !component)
		{
			return "nobody";
		}
		if (component.hp < 25)
		{
			return "nearly beaten";
		}
		if (component.IsInvincible)
		{
			return "can't be hurt";
		}
		if (!foe.GetComponents<Collider2D>().Any((Collider2D c) => c.enabled))
		{
			return "not here";
		}
		MeshRenderer component2 = foe.GetComponent<MeshRenderer>();
		if ((object)component2 != null && !component2.enabled)
		{
			return "not to be seen";
		}
		PlayMakerFSM playMakerFSM = Main(foe);
		if ((object)playMakerFSM == null)
		{
			return "no script";
		}
		if (Never.IsMatch(playMakerFSM.ActiveStateName))
		{
			return "in the middle of " + playMakerFSM.ActiveStateName;
		}
		Vector3 vector = (from c in foe.GetComponents<Collider2D>()
			where c.enabled
			select c.bounds.size into s
			orderby s.x * s.y descending
			select s).First();
		if (vector.x > 9f || vector.y > 11f)
		{
			return "too large";
		}
		HeroController silentInstance = HeroController.SilentInstance;
		PlayMakerFSM playMakerFSM2 = default;
		int num;
		if ((object)silentInstance != null)
		{
			playMakerFSM2 = silentInstance.GetComponents<PlayMakerFSM>().FirstOrDefault((PlayMakerFSM f) => f.FsmName == "Roar and Wound States");
			num = ((playMakerFSM2?.enabled ?? false) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		bool flag = (byte)num != 0;
		bool flag2;
		if (flag)
		{
			string activeStateName = playMakerFSM2.ActiveStateName;
			flag2 = ((activeStateName == null || (activeStateName != null && activeStateName.Length == 0) || activeStateName == "Init" || activeStateName == "Idle") ? true : false);
			flag = !flag2;
		}
		if (flag)
		{
			return "has hold of the player: " + playMakerFSM2.ActiveStateName;
		}
		PlayMakerFSM playMakerFSM3 = default;
		int num2;
		if (KnightMod.Active)
		{
			GameObject hero = KnightMod.Hero;
			if ((object)hero != null && (bool)hero)
			{
				playMakerFSM3 = hero.GetComponents<PlayMakerFSM>().FirstOrDefault((PlayMakerFSM f) => f.FsmName == "Roar Lock");
				num2 = ((playMakerFSM3?.enabled ?? false) ? 1 : 0);
				goto IL_0269;
			}
		}
		num2 = 0;
		goto IL_0269;
		IL_02c2:
		if (flag)
		{
			return "has hold of the Knight: " + playMakerFSM3.ActiveStateName;
		}
		return "";
		IL_0269:
		flag = (byte)num2 != 0;
		if (flag)
		{
			string activeStateName = playMakerFSM3.ActiveStateName;
			if (activeStateName != null && (activeStateName == null || activeStateName.Length != 0))
			{
				switch (activeStateName)
				{
				case "Init":
				case "Idle":
				case "Detect":
					break;
				default:
					goto IL_02b8;
				}
			}
			flag2 = true;
			goto IL_02bb;
		}
		goto IL_02c2;
		IL_02b8:
		flag2 = false;
		goto IL_02bb;
		IL_02bb:
		flag = !flag2;
		goto IL_02c2;
	}

	public static Bound? On(GameObject foe, float seconds)
	{
		string text = Why(foe);
		if (text != "")
		{
			return null;
		}
		Bound bound = foe.AddComponent<Bound>();
		try
		{
			bound.Tie(seconds);
			return bound;
		}
		catch (Exception arg)
		{
			Game.Log.LogError($"{foe.name} couldn't be held: {arg}");
			bound.Free();
			return null;
		}
	}

	private void Tie(float seconds)
	{
		held = true;
		until = Time.time + seconds;
		at = transform.position;
		life = GetComponent<HealthManager>();
		main = Main(gameObject);
		was = main.ActiveStateName;
		PlayMakerFSM[] componentsInChildren = GetComponentsInChildren<PlayMakerFSM>();
		foreach (PlayMakerFSM playMakerFSM in componentsInChildren)
		{
			if (playMakerFSM.enabled)
			{
				Fsm fsm = playMakerFSM.Fsm;
				if (fsm != null)
				{
					scripts.Add((fsm, fsm.ManualUpdate, fsm.HandleFixedUpdate, fsm.HandleLateUpdate));
					fsm.ManualUpdate = true;
					bool handleFixedUpdate = (fsm.HandleLateUpdate = false);
					fsm.HandleFixedUpdate = handleFixedUpdate;
				}
			}
		}
		tk2dSpriteAnimator[] componentsInChildren2 = GetComponentsInChildren<tk2dSpriteAnimator>();
		foreach (tk2dSpriteAnimator tk2dSpriteAnimator2 in componentsInChildren2)
		{
			if (tk2dSpriteAnimator2.enabled && !tk2dSpriteAnimator2.Paused)
			{
				tk2dSpriteAnimator2.Pause();
				pictures.Add(tk2dSpriteAnimator2);
			}
		}
		Animator[] componentsInChildren3 = GetComponentsInChildren<Animator>();
		foreach (Animator animator in componentsInChildren3)
		{
			others.Add((animator, animator.speed));
			animator.speed = 0f;
		}
		Rigidbody2D component = GetComponent<Rigidbody2D>();
		if ((object)component != null && (bool)component)
		{
			body = component;
			ties = component.constraints;
			speed = component.linearVelocity;
			if (component.bodyType != RigidbodyType2D.Static)
			{
				component.linearVelocity = Vector2.zero;
			}
			component.constraints = RigidbodyConstraints2D.FreezeAll;
		}
		iTween.Pause(gameObject);
	}

	private void Update()
	{
		if (held && (Time.time >= until || !life || life.hp <= 0 || !Same))
		{
			Free();
		}
	}

	private void LateUpdate()
	{
		if (held && Same)
		{
			transform.position = at;
		}
	}

	private void OnDisable()
	{
		Free();
	}

	public void Free()
	{
		if (!held)
		{
			UnityEngine.Object.Destroy(this);
			return;
		}
		held = false;
		bool same = Same;
		if ((bool)body)
		{
			body.constraints = ties;
			if (same && body.bodyType != RigidbodyType2D.Static)
			{
				body.linearVelocity = speed;
			}
		}
		foreach (var script in scripts)
		{
			Fsm item = script.Script;
			bool item2 = script.Manual;
			bool item3 = script.Fixed;
			bool item4 = script.Late;
			item.ManualUpdate = item2;
			item.HandleFixedUpdate = item3;
			item.HandleLateUpdate = item4;
		}
		foreach (tk2dSpriteAnimator picture in pictures)
		{
			if ((bool)picture)
			{
				picture.Resume();
			}
		}
		foreach (var (animator, num) in others)
		{
			if ((bool)animator)
			{
				animator.speed = num;
			}
		}
		iTween.Resume(gameObject);
		UnityEngine.Object.Destroy(this);
	}
}
