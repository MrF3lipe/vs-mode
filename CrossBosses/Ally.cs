using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using UnityEngine;

namespace CrossBosses;

internal abstract class Ally
{
	protected GameObject? Copy;

	public abstract string Name { get; }

	public abstract string Setting { get; }

	public GameObject? Body => Copy;

	public virtual bool Ready => Copy;

	public abstract string Picture { get; }

	public abstract string Line { get; }

	public virtual bool StaysOnGround => true;

	public virtual string Exit
	{
		get
		{
			if (!StaysOnGround)
			{
				return "Tele Out";
			}
			return "Jump";
		}
	}

	public virtual float Haste => 0.5f;

	public abstract HashSet<string> Hasty { get; }

	public abstract HashSet<string> AttackStates { get; }

	public virtual HashSet<string> Counted { get; } = new HashSet<string> { "Stomp", "Throw", "Wildslash", "Charge", "Slam 2" };

	public virtual void Draw(Rect box, Color tint)
	{
		Paint.Picture(box, Paint.Portrait(Picture), tint, mirror: true);
	}

	public virtual void Tile(Rect box, Color tint)
	{
		Paint.Cut(box, Paint.Portrait(Picture), tint, mirror: true, 1.15f, 0.2f, -0.02f);
	}

	public virtual bool With(Fighter player)
	{
		return true;
	}

	public virtual string Doing(AllyGuide self)
	{
		if (!self.Brain)
		{
			return "";
		}
		return self.Brain.ActiveStateName;
	}

	public abstract IEnumerator Load(Transform shelf);

	public abstract GameObject Spawn(ArenaSpace space, float heroX, GameObject? target);

	public virtual Vector2 Off(float side)
	{
		return new Vector2(side * 9f, 34f);
	}

	public virtual void Joined(PlayMakerFSM brain)
	{
	}

	public abstract void Guide(AllyGuide self, GameObject? target);

	public virtual void Entered(AllyGuide self, string state)
	{
	}

	public virtual void Release()
	{
	}

	protected void Keep(GameObject original, Transform shelf)
	{
		Copy = UnityEngine.Object.Instantiate(original, shelf);
		Copy.name = original.name;
		Copy.SetActive(value: false);
	}

	protected GameObject Clone(float x, float y)
	{
		GameObject? gameObject = UnityEngine.Object.Instantiate(Copy, new Vector3(x, y, 0.005f), Quaternion.identity);
		gameObject.name = Copy.name;
		return gameObject;
	}

	protected static void Strip<T>(GameObject go) where T : Component
	{
		T[] componentsInChildren = go.GetComponentsInChildren<T>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			UnityEngine.Object.DestroyImmediate(componentsInChildren[i]);
		}
	}

	protected static PlayMakerFSM? Brain(GameObject go, string name)
	{
		return go.GetComponents<PlayMakerFSM>().FirstOrDefault((PlayMakerFSM f) => f.FsmName == name);
	}

	protected static void Shorten(PlayMakerFSM brain, string state, float min, float max)
	{
		FsmStateAction[] array = brain.Fsm.GetState(state)?.Actions ?? Array.Empty<FsmStateAction>();
		foreach (FsmStateAction fsmStateAction in array)
		{
			if (fsmStateAction is WaitRandom waitRandom)
			{
				waitRandom.timeMin = min;
				waitRandom.timeMax = max;
			}
			else if (fsmStateAction is Wait wait)
			{
				wait.time = max;
			}
		}
	}

	protected static void Skip(PlayMakerFSM brain, string state, params string[] actions)
	{
		FsmStateAction[] array = brain.Fsm.GetState(state)?.Actions ?? Array.Empty<FsmStateAction>();
		foreach (FsmStateAction fsmStateAction in array)
		{
			if (Enumerable.Contains(actions, fsmStateAction.GetType().Name))
			{
				fsmStateAction.Enabled = false;
			}
		}
	}
}
