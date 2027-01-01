using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HutongGames.PlayMaker;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnitySceneRepacker;

namespace CrossBosses;

internal class Cloth : Ally
{
	private readonly RepackedAsset source;

	public override string Name => "Cloth";

	public override string Picture => "Ally_Cloth";

	public override string Line => "Leaps at opponents and brings her great club down on them";

	public override string Setting => "Cloth";

	public override HashSet<string> Hasty { get; } = new HashSet<string> { "Slam Recover 2", "Slam Recover", "Slam 2" };

	public override HashSet<string> AttackStates { get; } = new HashSet<string> { "Enter", "Collider On", "Launch", "In Air", "Slam 2" };

	public Cloth(RepackedAssets package)
	{
		source = package.Request("Fungus3_23_boss", "Battle Scene/Cloth Entry/Cloth Fighter");
	}

	public override IEnumerator Load(Transform shelf)
	{
		AsyncOperationHandle<GameObject> load = source.Load();
		yield return load;
		if (load.Status != AsyncOperationStatus.Succeeded)
		{
			throw new Exception("she couldn't be converted", load.OperationException);
		}
		Keep(load.Result, shelf);
		GameObject gameObject = Copy.transform.Find("Hit").gameObject;
		foreach (PlayMakerFSM item in from f in gameObject.GetComponents<PlayMakerFSM>()
			where f.FsmName == "damages_enemy"
			select f)
		{
			UnityEngine.Object.DestroyImmediate(item);
		}
		gameObject.AddComponent<AllyHit>().Damage = 15;
		BoxCollider2D component = gameObject.GetComponent<BoxCollider2D>();
		if ((object)component != null)
		{
			component.offset = new Vector2(1.3f, -0.6f);
			component.size = new Vector2(8.6f, 5f);
		}
		GameObject gameObject2 = new GameObject("Body");
		gameObject2.layer = 17;
		gameObject2.SetActive(value: false);
		gameObject2.transform.SetParent(Copy.transform, worldPositionStays: false);
		BoxCollider2D boxCollider2D = gameObject2.AddComponent<BoxCollider2D>();
		boxCollider2D.isTrigger = true;
		boxCollider2D.offset = new Vector2(0f, -1f);
		boxCollider2D.size = new Vector2(3.4f, 4f);
		gameObject2.AddComponent<AllyHit>().Damage = 8;
	}

	public override GameObject Spawn(ArenaSpace space, float heroX, GameObject? target)
	{
		return Clone(Mathf.Clamp(target ? target.transform.position.x : (heroX + 3f), space.Left + 1.5f, space.Right - 1.5f), space.Floor + 15f);
	}

	public override void Entered(AllyGuide self, string state)
	{
		Transform transform = self.transform.Find("Body");
		bool active;
		if ((object)transform != null)
		{
			GameObject gameObject = transform.gameObject;
			switch (state)
			{
			case "In Air":
			case "Launch":
			case "Enter":
			case "Collider On":
				active = true;
				break;
			default:
				active = false;
				break;
			}
			gameObject.SetActive(active);
		}
		if (state == "Slam")
		{
			self.Brain.SetState("Slam 2");
		}
		active = ((state == "Launch" || state == "In Air") ? true : false);
		if (!active || !self.Goal)
		{
			return;
		}
		Rigidbody2D component = self.GetComponent<Rigidbody2D>();
		if ((object)component != null && component.linearVelocity.y > 5f)
		{
			float a = Mathf.Min(self.Goal.transform.position.y - self.transform.position.y + 3f, 12f);
			float num = Mathf.Sqrt(2f * Gravity(component) * Mathf.Max(a, 3f));
			if (num > component.linearVelocity.y)
			{
				component.linearVelocity = new Vector2(component.linearVelocity.x, num);
			}
		}
	}

	private static float Gravity(Rigidbody2D body)
	{
		return Mathf.Max(1f, (0f - Physics2D.gravity.y) * body.gravityScale);
	}

	private static void Steer(AllyGuide self, GameObject target)
	{
		Rigidbody2D component = self.GetComponent<Rigidbody2D>();
		if ((object)component != null && Time.timeScale != 0f)
		{
			float num = Gravity(component);
			float y = component.linearVelocity.y;
			float num2 = Mathf.Max(0f, self.transform.position.y - 2.6f - self.Space.Floor);
			float num3 = Mathf.Max(0.1f, (y + Mathf.Sqrt(y * y + 2f * num * num2)) / num);
			Rigidbody2D component2 = target.GetComponent<Rigidbody2D>();
			float num4 = (((object)component2 != null) ? Mathf.Clamp(component2.linearVelocity.x, -12f, 12f) : 0f);
			float num5 = target.transform.position.x + num4 * Mathf.Min(num3, 0.35f) - Mathf.Sign(self.transform.localScale.x) * 1.2f;
			component.linearVelocity = new Vector2(Mathf.MoveTowards(component.linearVelocity.x, Mathf.Clamp((num5 - self.transform.position.x) / num3, -26f, 26f), 120f * Time.deltaTime), y);
		}
	}

	public override void Guide(AllyGuide self, GameObject? target)
	{
		FsmVariables fsmVariables = self.Brain.FsmVariables;
		self.Goal = target;
		fsmVariables.FindFsmGameObject("Target").Value = target;
		fsmVariables.FindFsmGameObject("Boss").Value = (target ? target : HeroController.instance.gameObject);
		bool flag = target;
		if (flag)
		{
			bool flag2;
			switch (self.Brain.ActiveStateName)
			{
			case "In Air":
			case "Launch":
			case "Collider On":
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
			Steer(self, target);
		}
		if (!self.Prepared && !(self.Brain.ActiveStateName != "Wait"))
		{
			Ally.Skip(self.Brain, "Idle", "FindClosest");
			Ally.Skip(self.Brain, "Get Target", "FindClosest");
			Ally.Skip(self.Brain, "Slam", "SendMessage");
			Ally.Skip(self.Brain, "Triumph Antic", "FaceObject");
			Ally.Skip(self.Brain, "Triumph", "CreateObject");
			Ally.Shorten(self.Brain, "Idle", 0.05f, 0.15f);
			self.Prepared = true;
			self.Brain.SendEvent("CLOTH ENTER");
		}
	}
}
