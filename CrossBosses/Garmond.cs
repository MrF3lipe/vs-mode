using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HutongGames.PlayMaker;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.ResourceManagement.ResourceProviders;

namespace CrossBosses;

internal class Garmond : Ally
{
	private const string Package = "localpoolprefabs_assets_garmond.bundle";

	private const string Asset = "Assets/Prefabs/Hornet NPCs/Garmond Fighter.prefab";

	private AsyncOperationHandle<IList<IAssetBundleResource>> packages;

	private bool loaded;

	public override string Name => "Garmond & Zaza";

	public override string Picture => "SS_GarmondandZaza";

	public override string Line => "Charges on the back of Zaza, lance first";

	public override string Setting => "Garmond";

	public override HashSet<string> Hasty { get; } = new HashSet<string>
	{
		"Chase Antic", "Wildslash Antic", "Wildslash End", "Jump Antic", "Stomp Antic 1", "Stomp Land", "Charge Antic 1", "Charge Antic 2", "Charge End", "Land",
		"Enter Land", "Skid"
	};

	public override HashSet<string> AttackStates { get; } = new HashSet<string>
	{
		"Wildslash Antic", "Wildslash", "Jump Antic", "Jump Launch", "Jump Air", "Stomp Antic 1", "Stomp Antic 2", "Stomp", "Charge Antic 1", "Charge Antic 2",
		"Charge"
	};

	public override IEnumerator Load(Transform shelf)
	{
		IResourceLocation resourceLocation = (from l in Addressables.ResourceLocators.SelectMany((IResourceLocator l) => l.AllLocations)
			where l.HasDependencies && l.Dependencies.Any(IsHis)
			orderby l.Dependencies.Count
			select l).FirstOrDefault() ?? throw new Exception("his package isn't in the game's catalogue");
		Game.Log.LogInfo($"Garmond found through {resourceLocation.PrimaryKey}, {resourceLocation.Dependencies.Count} packages");
		packages = Addressables.ResourceManager.ProvideResources<IAssetBundleResource>(resourceLocation.Dependencies.ToList());
		loaded = true;
		yield return packages;
		if (packages.Status != AsyncOperationStatus.Succeeded)
		{
			throw new Exception("his packages didn't load", packages.OperationException);
		}
		AssetBundle assetBundle = packages.Result.Select((IAssetBundleResource p) => p?.GetAssetBundle()).FirstOrDefault((AssetBundle b) => (bool)b && b.Contains("Assets/Prefabs/Hornet NPCs/Garmond Fighter.prefab")) ?? throw new Exception("he isn't in his package");
		AssetBundleRequest request = assetBundle.LoadAssetAsync<GameObject>("Assets/Prefabs/Hornet NPCs/Garmond Fighter.prefab");
		yield return request;
		if (!(request.asset is GameObject original))
		{
			throw new Exception("he couldn't be read from his package");
		}
		Keep(original, shelf);
	}

	private static bool IsHis(IResourceLocation d)
	{
		if (!d.InternalId.Replace('\\', '/').EndsWith("localpoolprefabs_assets_garmond.bundle", StringComparison.OrdinalIgnoreCase))
		{
			return d.PrimaryKey?.EndsWith("localpoolprefabs_assets_garmond.bundle", StringComparison.OrdinalIgnoreCase) ?? false;
		}
		return true;
	}

	public override GameObject Spawn(ArenaSpace space, float heroX, GameObject? target)
	{
		GameObject gameObject = new GameObject("Garmond Home");
		gameObject.transform.position = new Vector3(space.Centre, space.Floor + 3f, 0f);
		GameObject gameObject2 = Clone(Mathf.Clamp(heroX + 5f, space.Left + 8f, space.Right - 3f), space.Floor + 3.2f);
		gameObject2.transform.SetParent(gameObject.transform, worldPositionStays: true);
		return gameObject2;
	}

	public override void Guide(AllyGuide self, GameObject? target)
	{
		FsmVariables fsmVariables = self.Brain.FsmVariables;
		if (!self.Prepared)
		{
			if (self.Brain.ActiveStateName != "Dormant")
			{
				return;
			}
			Ally.Skip(self.Brain, "Auto Target", "GetTrackTriggerClosestObject");
			fsmVariables.FindFsmBool("Auto Target").Value = true;
			fsmVariables.FindFsmBool("Hero Battle").Value = false;
			fsmVariables.FindFsmBool("Enemy Fighter").Value = false;
			DamageEnemies[] componentsInChildren = self.GetComponentsInChildren<DamageEnemies>(includeInactive: true);
			foreach (DamageEnemies damageEnemies in componentsInChildren)
			{
				if (!damageEnemies.multiHitter)
				{
					damageEnemies.damageDealt = 15;
				}
			}
			Ally.Shorten(self.Brain, "Idle", 0.05f, 0.15f);
			Ally.Shorten(self.Brain, "No Target Idle", 0.1f, 0.2f);
			Ally.Shorten(self.Brain, "Enter Idle", 0.05f, 0.1f);
			self.Prepared = true;
			self.Brain.SetState("Jump In");
		}
		fsmVariables.FindFsmGameObject("Target").Value = target;
	}

	public override void Entered(AllyGuide self, string state)
	{
		if ((state == "Chase Antic" || state == "Chase Target") ? true : false)
		{
			FsmFloat fsmFloat = self.Brain.FsmVariables.FindFsmFloat("Chase Time");
			if (fsmFloat != null)
			{
				fsmFloat.Value = Mathf.Min(fsmFloat.Value, UnityEngine.Random.Range(0f, 0.4f));
			}
		}
	}

	public override void Release()
	{
		if (loaded && packages.IsValid())
		{
			Addressables.Release(packages);
		}
		loaded = false;
	}
}
