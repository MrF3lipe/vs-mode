using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CrossBosses;

internal class AllyGuide : MonoBehaviour
{
	public Ally Who;

	public PlayMakerFSM Brain;

	public ArenaSpace Space;

	public List<HealthManager> Bosses = new List<HealthManager>();

	public bool Prepared;

	public GameObject? Goal;

	private GameObject? last;

	private float lastSeen;

	private float outside;

	private bool failed;

	private string state = "";

	private tk2dSpriteAnimator? animator;

	public int Attacks { get; private set; }

	public bool Attacking
	{
		get
		{
			if (!failed)
			{
				return Who.AttackStates.Contains(state);
			}
			return false;
		}
	}

	private void Awake()
	{
		animator = GetComponent<tk2dSpriteAnimator>();
	}

	public static GameObject? Nearest(IEnumerable<HealthManager> bosses, float x)
	{
		HealthManager healthManager = (from b in bosses.Where(Reachable)
			orderby Mathf.Abs(b.transform.position.x - x)
			select b).FirstOrDefault();
		if (!healthManager)
		{
			return null;
		}
		return healthManager.gameObject;
	}

	private static bool Reachable(HealthManager b)
	{
		if (!b || b.hp <= 0 || !b.gameObject.activeInHierarchy)
		{
			return false;
		}
		MeshRenderer component = b.GetComponent<MeshRenderer>();
		Collider2D[] components = b.GetComponents<Collider2D>();
		if (!component || component.enabled)
		{
			if (components.Length != 0)
			{
				return components.Any((Collider2D c) => c.enabled);
			}
			return true;
		}
		return false;
	}

	private void Update()
	{
		if (failed)
		{
			return;
		}
		try
		{
			Vector3 position = transform.position;
			GameObject gameObject = Nearest(Bosses, position.x);
			if ((bool)gameObject)
			{
				last = gameObject;
				lastSeen = Time.time;
			}
			else if (!last || !last.activeInHierarchy || Time.time - lastSeen > 1.2f || last.GetComponent<HealthManager>().hp <= 0)
			{
				last = null;
			}
			Who.Guide(this, last);
			if (Who.StaysOnGround && Prepared)
			{
				StopAtEdge(position);
				StayInside(transform.position);
			}
			string text = Who.Doing(this);
			if (text != state)
			{
				if (Who.Counted.Contains(text))
				{
					Attacks++;
					Game.Log.LogInfo(Who.Name + ": " + text + (last ? (" at " + last.name) : ""));
				}
				state = text;
				Who.Entered(this, text);
			}
			if ((bool)animator && Who.Hasty.Contains(state))
			{
				animator.UpdateAnimation(Time.deltaTime * Who.Haste);
			}
		}
		catch (Exception arg)
		{
			failed = true;
			Game.Log.LogError($"{Who.Name} stopped being guided: {arg}");
		}
	}

	public IEnumerator Depart()
	{
		enabled = false;
		if ((bool)Brain)
		{
			Brain.enabled = false;
		}
		Shell component = GetComponent<Shell>();
		if ((object)component != null && (bool)component)
		{
			component.Leave((!(transform.position.x < Space.Centre)) ? 1 : (-1));
		}
		DamageEnemies[] componentsInChildren = GetComponentsInChildren<DamageEnemies>();
		foreach (DamageEnemies damageEnemies in componentsInChildren)
		{
			if (damageEnemies.gameObject != gameObject)
			{
				damageEnemies.gameObject.SetActive(value: false);
			}
		}
		AllyHit[] componentsInChildren2 = GetComponentsInChildren<AllyHit>();
		for (int i = 0; i < componentsInChildren2.Length; i++)
		{
			componentsInChildren2[i].gameObject.SetActive(value: false);
		}
		Shell self = GetComponent<Shell>();
		if ((object)self != null && (bool)self && self.Farewell())
		{
			while (self.Moving)
			{
				yield return null;
			}
			if (self.Gone)
			{
				UnityEngine.Object.Destroy(transform.root.gameObject);
				yield break;
			}
		}
		Collider2D[] componentsInChildren3 = GetComponentsInChildren<Collider2D>();
		for (int i = 0; i < componentsInChildren3.Length; i++)
		{
			componentsInChildren3[i].enabled = false;
		}
		AudioSource[] componentsInChildren4 = GetComponentsInChildren<AudioSource>();
		foreach (AudioSource audioSource in componentsInChildren4)
		{
			if (audioSource.loop)
			{
				audioSource.Stop();
			}
		}
		Rigidbody2D component2 = GetComponent<Rigidbody2D>();
		string exit = Who.Exit;
		bool flag = exit != "Tele Out";
		float side = ((!(transform.position.x < Space.Centre)) ? 1 : (-1));
		if ((bool)component2)
		{
			component2.bodyType = RigidbodyType2D.Kinematic;
			component2.linearVelocity = (flag ? Who.Off(side) : Vector2.zero);
		}
		if ((bool)animator)
		{
			tk2dSpriteAnimationClip clipByName = animator.GetClipByName(exit);
			if (clipByName != null)
			{
				animator.PlayFromFrame(clipByName, 0);
			}
		}
		yield return new WaitForSeconds(flag ? 0.8f : 0.3f);
		UnityEngine.Object.Destroy(transform.root.gameObject);
	}

	private void StopAtEdge(Vector3 here)
	{
		float num = Mathf.Clamp(here.x, Space.Left + 0.5f, Space.Right - 0.5f);
		if (num != here.x)
		{
			transform.position = new Vector3(num, here.y, here.z);
			Rigidbody2D component = GetComponent<Rigidbody2D>();
			if ((object)component != null && component.linearVelocity.x * (here.x - num) > 0f)
			{
				component.linearVelocity = new Vector2(0f, component.linearVelocity.y);
			}
		}
	}

	private void StayInside(Vector3 here)
	{
		bool flag = here.y > Space.Floor && here.x > Space.Left - 1.5f && here.x < Space.Right + 1.5f;
		outside = (flag ? 0f : (outside + Time.deltaTime));
		if (!(outside < 1f))
		{
			outside = 0f;
			transform.position = new Vector3(Mathf.Clamp(here.x, Space.Left + 3f, Space.Right - 3f), Space.Floor + 6f, here.z);
			Rigidbody2D component = GetComponent<Rigidbody2D>();
			if ((object)component != null)
			{
				component.linearVelocity = Vector2.zero;
			}
			Game.Log.LogInfo($"brought {Who.Name} back onto the platform from {(Vector2)here}");
		}
	}
}
