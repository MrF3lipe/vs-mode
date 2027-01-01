using System;
using System.Collections;
using System.Linq;
using HarmonyLib;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnitySceneRepacker;

namespace CrossBosses;

internal abstract class HallowCostume : Costume
{
	private RepackedAssets? package;

	private RepackedAsset? source;

	private RepackedAsset[] more = Array.Empty<RepackedAsset>();

	protected virtual (string Path, string Script, string Child, string Name)[] Extras => Array.Empty<(string, string, string, string)>();

	public override bool Home
	{
		get
		{
			if (Game.InHk && (bool)GameManager.SilentInstance)
			{
				return GameManager.instance.sceneName == Room;
			}
			return false;
		}
	}

	protected override IEnumerator Fetch(Transform shelf)
	{
		if (package == null)
		{
			package = UnitySceneRepackerPlugin.RepackedAssets(OldGame.Folder, "cb_fighter_" + Name.Replace(" ", "").ToLowerInvariant());
			source = package.Request(Room, Original);
			more = Extras.Select(((string Path, string Script, string Child, string Name) e) => e.Path).Concat(Called.Select(((string Path, string Name, string Hits) tuple3) => tuple3.Path)).Select((string e) =>
			{
				string[] array = e.Split('!');
				return (array == null || array.Length != 2) ? package.Request(Room, e) : package.Request(array[0], array[1]);
			})
				.ToArray();
			package.Prepare();
		}
		Traverse state = Traverse.Create(package).Field("processing");
		float since = Time.realtimeSinceStartup;
		while (Time.realtimeSinceStartup - since < 60f && !Traverse.Create(state.GetValue()).Property("IsDone").GetValue<bool>())
		{
			yield return null;
		}
		AsyncOperationHandle<GameObject> load = source.Load();
		yield return load;
		if (load.Status != AsyncOperationStatus.Succeeded)
		{
			throw new Exception("couldn't be converted", load.OperationException);
		}
		Keep(load.Result, shelf);
		tk2dSpriteAnimation second = null;
		for (int i = Extras.Length; i < more.Length; i++)
		{
			(string, string, string) tuple = Called[i - Extras.Length];
			string name = tuple.Item2;
			string hits = tuple.Item3;
			AsyncOperationHandle<GameObject> one = more[i].Load();
			yield return one;
			if (one.Status == AsyncOperationStatus.Succeeded)
			{
				Hire(Copy, one.Result, name, hits);
				continue;
			}
			Game.Log.LogWarning(Name + " comes without " + name + ": " + one.OperationException?.Message);
		}
		for (int i = 0; i < Extras.Length; i++)
		{
			(string, string, string, string) tuple2 = Extras[i];
			string hits = tuple2.Item2;
			string name = tuple2.Item3;
			string name2 = tuple2.Item4;
			AsyncOperationHandle<GameObject> one = more[i].Load();
			yield return one;
			if (one.Status != AsyncOperationStatus.Succeeded)
			{
				Game.Log.LogWarning(Name + " comes without " + name2 + ": " + one.OperationException?.Message);
				continue;
			}
			if (name == "=")
			{
				tk2dSpriteAnimator component = one.Result.GetComponent<tk2dSpriteAnimator>();
				second = (((object)component != null && (bool)component) ? component.Library : null);
				continue;
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(one.Result, shelf);
			gameObject.SetActive(value: false);
			bool flag = name.Length > 0;
			if (flag)
			{
				char c = name[0];
				bool flag2 = ((c == '+' || c == '@') ? true : false);
				flag = flag2;
			}
			if (flag)
			{
				PlayMakerFSM playMakerFSM = Ally.Brain(gameObject, hits);
				if ((object)playMakerFSM != null)
				{
					Borrow(Copy, playMakerFSM, name, name2);
				}
				else
				{
					Game.Log.LogWarning(Name + ": no script " + hits + " for " + name2);
				}
				UnityEngine.Object.DestroyImmediate(gameObject);
				continue;
			}
			PlayMakerFSM playMakerFSM2 = Ally.Brain(gameObject, hits);
			if ((object)playMakerFSM2 != null)
			{
				Listen(playMakerFSM2);
			}
			if (name == ".")
			{
				gameObject.transform.SetParent(Copy.transform, worldPositionStays: false);
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.name = name2;
				continue;
			}
			if (name != "")
			{
				Transform transform = gameObject.transform.Find(name);
				if ((object)transform != null)
				{
					transform.gameObject.SetActive(value: false);
					transform.SetParent(Copy.transform, worldPositionStays: false);
					transform.localPosition = Vector3.zero;
					transform.name = name2;
				}
			}
			UnityEngine.Object.DestroyImmediate(gameObject);
		}
		Tidy(Copy);
		if (second != null)
		{
			Double(second, shelf);
		}
	}

	public override void Release()
	{
		package?.Dispose();
		package = null;
		source = null;
		more = Array.Empty<RepackedAsset>();
	}
}
