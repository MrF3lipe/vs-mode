using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using UnityEngine;

namespace CrossBosses;

internal static class Armour
{
	private class Blow
	{
		public GameObject Target;

		public HitInstance Hit;

		public HeroHit? By;

		public Collider2D? Part;
	}

	private static readonly List<Blow> waiting = new List<Blow>();

	private static readonly List<(HealthManager Body, GameObject By, float Until)> spared = new List<(HealthManager, GameObject, float)>();

	private static GameObject? striking;

	private static bool his;

	private static bool again;

	private static int told;

	private static float quiet;

	public static TinkEffect? Plate(GameObject thing)
	{
		TinkEffect component = thing.GetComponent<TinkEffect>();
		if ((object)component == null || !component || !component.IsActive)
		{
			return null;
		}
		return component;
	}

	public static void Begin(TakeDamage step)
	{
		int num;
		if (KnightMod.Active)
		{
			Fsm fsm = step.Fsm;
			if (fsm != null && fsm.Name == "damages_enemy" && fsm.Variables.FindFsmBool("FromKnight") != null && Game.InArena)
			{
				num = ((!Game.InHk || Native.Current != null || Guest.Here.Any((Guest g) => Native.Find(g.Is_.Key) != null)) ? 1 : 0);
				goto IL_0079;
			}
		}
		num = 0;
		goto IL_0079;
		IL_0079:
		his = (byte)num != 0;
		bool flag = his;
		if (flag)
		{
			string text = step.State?.Name;
			bool flag2 = ((text == "Parent" || text == "Grandparent") ? true : false);
			flag = flag2;
		}
		again = flag;
	}

	public static void End()
	{
		his = (again = false);
	}

	public static bool Pass(GameObject target, HitInstance hit)
	{
		if (!his)
		{
			return true;
		}
		if (!again && (bool)target)
		{
			waiting.Add(new Blow
			{
				Target = target,
				Hit = hit
			});
		}
		return false;
	}

	public static void Add(HeroHit by, Collider2D part)
	{
		if (!waiting.Any((Blow b) => b.By == by && b.Part == part))
		{
			waiting.Add(new Blow
			{
				Target = part.gameObject,
				By = by,
				Part = part
			});
		}
	}

	public static IEnumerator Deal()
	{
		WaitForFixedUpdate step = new WaitForFixedUpdate();
		while (true)
		{
			yield return step;
			if (waiting.Count == 0)
			{
				continue;
			}
			List<Blow> list = waiting.OrderByDescending((Blow b) =>
			{
				if ((bool)b.Target)
				{
					TinkEffect tinkEffect = Plate(b.Target);
					if ((object)tinkEffect != null)
					{
						return 1 + Mathf.Max(0, tinkEffect.HitPriority);
					}
				}
				return 0;
			}).ToList();
			waiting.Clear();
			foreach (Blow item in list)
			{
				if (!item.Target)
				{
					continue;
				}
				try
				{
					striking = (item.By ? item.By.gameObject : item.Hit.Source);
					if ((bool)item.By)
					{
						item.By.Land(item.Part);
					}
					else
					{
						HitTaker.Hit(item.Target, item.Hit);
					}
				}
				catch (Exception arg)
				{
					if (told++ < 5)
					{
						Game.Log.LogError($"A blow on {item.Target.name} failed: {arg}");
					}
				}
				finally
				{
					striking = null;
				}
			}
		}
	}

	public static void Spare(HealthManager? body, GameObject by)
	{
		if ((bool)body)
		{
			spared.RemoveAll(((HealthManager Body, GameObject By, float Until) s) => Time.time > s.Until || !s.Body);
			spared.Add((body, by, Time.time + 0.2f));
		}
	}

	public static bool Spared(HealthManager body, GameObject? by)
	{
		if (spared.Count == 0)
		{
			return false;
		}
		foreach (var item in spared)
		{
			if (item.Body == body && item.By == by && Time.time <= item.Until)
			{
				return true;
			}
		}
		return false;
	}

	public static void Protect(int sides, int side, List<HealthManager>? bodies)
	{
		if (!striking || ((sides >> side) & 1) == 0 || bodies == null)
		{
			return;
		}
		foreach (HealthManager body in bodies)
		{
			Spare(body, striking);
		}
	}

	public static bool Clink(TinkEffect plate, Collider2D part, HeroHit by)
	{
		int cardinalDirection = DirectionUtils.GetCardinalDirection(by.Direction);
		int num = cardinalDirection switch
		{
			0 => 1, 
			1 => 2, 
			2 => 0, 
			_ => 3, 
		};
		Traverse traverse = Traverse.Create(plate);
		if (((traverse.Field("directionMask").GetValue<int>() >> num) & 1) == 0)
		{
			return false;
		}
		Protect(traverse.Field("preventDamageDirection").GetValue<int>(), num, traverse.Field("preventDamageHealthManagers").GetValue<List<HealthManager>>());
		HeroController instance = HeroController.instance;
		if (Time.time >= quiet)
		{
			quiet = Time.time + 0.08f;
			Collider2D component = by.GetComponent<Collider2D>();
			Vector2 vector = part.ClosestPoint(((object)component != null && (bool)component) ? component.bounds.center : by.transform.position);
			if ((bool)plate.blockEffect)
			{
				plate.blockEffect.Spawn(new Vector3(vector.x, vector.y, 0.002f), Quaternion.Euler(0f, 0f, cardinalDirection * 90));
			}
			if ((bool)GameCameras.instance.cameraShakeFSM)
			{
				GameCameras.instance.cameraShakeFSM.SendEvent("EnemyKillShake");
			}
			if (plate.RecoilHero && by.Fixed == 0)
			{
				switch (cardinalDirection)
				{
				case 0:
					instance.RecoilLeft();
					break;
				case 2:
					instance.RecoilRight();
					break;
				case 1:
					instance.RecoilDown();
					break;
				}
			}
		}
		NonBouncer component2 = plate.GetComponent<NonBouncer>();
		if ((object)component2 == null || !component2 || !component2.active)
		{
			by.OnPlate?.Invoke();
		}
		if ((bool)plate.fsm)
		{
			if (plate.sendDirectionalFSMEvents)
			{
				PlayMakerFSM fsm = plate.fsm;
				fsm.SendEvent("TINK " + cardinalDirection switch
				{
					0 => "RIGHT", 
					1 => "UP", 
					2 => "LEFT", 
					_ => "DOWN", 
				});
			}
			if (plate.sendFSMEvent)
			{
				plate.fsm.SendEvent(plate.FSMEvent);
			}
		}
		Traverse traverse2 = traverse;
		Type[] paramTypes = new Type[2]
		{
			typeof(GameObject),
			typeof(HitInstance.HitDirection)
		};
		object gameObject = by.gameObject;
		HitInstance.HitDirection hitDirection = cardinalDirection switch
		{
			0 => HitInstance.HitDirection.Right, 
			1 => HitInstance.HitDirection.Up, 
			2 => HitInstance.HitDirection.Left, 
			_ => HitInstance.HitDirection.Down, 
		};
		traverse2.Method("SendHitInDirection", paramTypes, new object[2] { gameObject, hitDirection }).GetValue();
		plate.OnTinked?.Invoke();
		(cardinalDirection switch
		{
			0 => plate.OnTinkedRight, 
			1 => plate.OnTinkedUp, 
			2 => plate.OnTinkedLeft, 
			_ => plate.OnTinkedDown, 
		})?.Invoke();
		return true;
	}
}
