using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HutongGames.PlayMaker;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnitySceneRepacker;

namespace CrossBosses;

internal class YoungHornet : Ally
{
	private readonly RepackedAsset source;

	private static readonly string[] Hits = new string[4] { "Hit GDash", "Hit ADash", "Sphere Ball", "Needle" };

	private const float HerFloor = 27f;

	private const float HerLeft = 15f;

	private const float HerRight = 37.5f;

	private bool waited;

	public override string Name => "Hornet of Hallownest";

	public override string Picture => "GG_Hornet_1";

	public override string Line => "Younger, and just as quick with her needle";

	public override string Setting => "HornetOfHallownest";

	public override float Haste => 0.3f;

	public override HashSet<string> Hasty { get; } = new HashSet<string>
	{
		"GDash Antic", "GDash Recover1", "GDash Recover2", "Jump Antic", "Land", "ADash Antic", "Hard Land", "Sphere Antic G", "Sphere Antic A", "Sphere Recover",
		"Throw Antic", "Throw Recover", "Run Antic"
	};

	public override HashSet<string> AttackStates { get; } = new HashSet<string>
	{
		"GDash Antic", "G Dash", "Jump Antic", "Jump", "In Air", "ADash Antic", "A Dash", "Fire", "Wall L", "Wall R",
		"Jump L", "Jump R", "Sphere Antic G", "Sphere", "Sphere Antic A", "Sphere A", "Throw Antic", "Throw", "Thrown"
	};

	public override HashSet<string> Counted { get; } = new HashSet<string> { "G Dash", "A Dash", "Sphere", "Sphere A", "Thrown" };

	public YoungHornet(RepackedAssets package)
	{
		source = package.Request("GG_Hornet_1", "Boss Holder/Hornet Boss 1");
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
		Copy.layer = 14;
		foreach (PlayMakerFSM item in (from f in Copy.GetComponents<PlayMakerFSM>()
			where f.FsmName != "Control"
			select f).ToList())
		{
			UnityEngine.Object.DestroyImmediate(item);
		}
		Ally.Strip<DamageHero>(Copy);
		Ally.Strip<ExtraDamageable>(Copy);
		Ally.Strip<Recoil>(Copy);
		Ally.Strip<EnemyDeathEffects>(Copy);
		Ally.Strip<HealthManager>(Copy);
		foreach (Transform item2 in Copy.transform)
		{
			if (item2.name.EndsWith("Range") || item2.name.EndsWith("Check"))
			{
				item2.gameObject.SetActive(value: false);
			}
			else
			{
				if (!Enumerable.Contains(Hits, item2.name))
				{
					continue;
				}
				foreach (PlayMakerFSM item3 in item2.GetComponents<PlayMakerFSM>().Where((PlayMakerFSM f) =>
				{
					string fsmName = f.FsmName;
					return (fsmName == "damages_hero" || fsmName == "FSM") ? true : false;
				}).ToList())
				{
					UnityEngine.Object.DestroyImmediate(item3);
				}
				item2.gameObject.layer = 17;
				item2.gameObject.AddComponent<AllyHit>().Damage = 15;
			}
		}
		Copy.transform.Find("Needle/Needle Tink")?.gameObject.SetActive(value: false);
	}

	public override GameObject Spawn(ArenaSpace space, float heroX, GameObject? target)
	{
		return Clone(Mathf.Clamp(heroX + 4f, space.Left + 2f, space.Right - 2f), space.Floor + 9f);
	}

	public override void Joined(PlayMakerFSM brain)
	{
		Ally.Skip(brain, "GG Intro 1", "SetInvincible", "SetDamageHeroAmount");
		Ally.Skip(brain, "GG Reset", "SetInvincible", "SetDamageHeroAmount");
		Ally.Skip(brain, "GG Music", "SendEventByName");
		Ally.Skip(brain, "Music", "SendEventByName", "ApplyMusicCue", "TransitionToAudioSnapshot");
		Ally.Skip(brain, "Flourish", "SetGameObject", "ActivateGameObject", "SetFsmBool", "SetFsmString");
		Ally.Skip(brain, "Escalation", "GetFsmInt", "IntCompare");
		Ally.Skip(brain, "Idle", "SendRandomEvent");
	}

	private static void Measure(PlayMakerFSM brain, ArenaSpace space)
	{
		string[] array = new string[5] { "Floor Y", "Roof Y", "Sphere Y", "Min Dstab Height", "Air Dash Height" };
		foreach (string name in array)
		{
			FsmFloat fsmFloat = brain.FsmVariables.FindFsmFloat(name);
			if (fsmFloat != null)
			{
				fsmFloat.Value += space.Floor - 27f;
			}
		}
		float num = (space.Right - space.Left) / 3f;
		Set("Wall X Left", space.Left + 0.13f);
		Set("Wall X Right", space.Right + 0.4f);
		Set("Left X", space.Left + 1f);
		Set("Right X", space.Right - 1f);
		Set("Throw X L", space.Left + num);
		Set("Throw X R", space.Right - num);
		void Set(string name2, float value)
		{
			FsmFloat fsmFloat2 = brain.FsmVariables.FindFsmFloat(name2);
			if (fsmFloat2 != null)
			{
				fsmFloat2.Value = value;
			}
		}
	}

	public override void Guide(AllyGuide self, GameObject? target)
	{
		FsmVariables values = self.Brain.FsmVariables;
		string activeStateName = self.Brain.ActiveStateName;
		if (!self.Prepared)
		{
			bool flag;
			switch (activeStateName)
			{
			case "Inert":
			case "GG Intro 1":
			case "Refight Ready":
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (flag)
			{
				Measure(self.Brain, self.Space);
				self.Prepared = true;
				self.Brain.SetState("GG Fall");
			}
			return;
		}
		GameObject gameObject = (target ? target : HeroController.instance.gameObject);
		values.FindFsmGameObject("Hero Obj").Value = gameObject;
		Vector3 vector = gameObject.transform.position - self.transform.position;
		Notice("Evade Range", near: false);
		Notice("Run Away Check", near: false);
		Notice("Sphere Range", vector.magnitude < 4.2f);
		Notice("A Sphere Range", Mathf.Abs(vector.x) < 5f);
		Notice("A Dash Range", vector.y < -1.5f && Mathf.Abs(vector.x) > 1f);
		values.FindFsmFloat("Idle Wait Min").Value = (target ? 0.05f : 600f);
		values.FindFsmFloat("Idle Wait Max").Value = (target ? 0.2f : 600f);
		if ((bool)target && activeStateName == "Idle" && !waited)
		{
			self.Brain.SetState("G Sphere?");
		}
		waited = target;
		void Notice(string what, bool near)
		{
			FsmBool fsmBool = values.FindFsmBool(what);
			if (fsmBool != null)
			{
				fsmBool.Value = (bool)target & near;
			}
		}
	}

	public override void Entered(AllyGuide self, string state)
	{
		if ((state == "GG Music" || state == "Flourish") ? true : false)
		{
			self.Brain.SetState("Idle");
		}
	}
}
