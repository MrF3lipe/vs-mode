using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace CrossBosses;

internal abstract class RoomAlly : Ally
{
	private readonly List<AsyncOperationHandle<SceneInstance>> rooms = new List<AsyncOperationHandle<SceneInstance>>();

	protected static readonly Vector2 Itself = new Vector2(float.NaN, 0f);

	protected abstract string Room { get; }

	protected abstract string Original { get; }

	internal static bool RoomOpen { get; set; }

	protected virtual (string Path, Vector2 At, string Name)[] Along => Array.Empty<(string, Vector2, string)>();

	protected virtual string Conductor => "";

	protected virtual string Cousin => "";

	protected virtual (string Path, string Name, string Hits)[] Called => Array.Empty<(string, string, string)>();

	protected abstract void Tidy(GameObject copy);

	protected virtual void Finish(Transform shelf)
	{
	}

	protected virtual void Meet(GameObject? cousin)
	{
	}

	protected virtual void Hear(PlayMakerFSM script)
	{
	}

	protected virtual void Hire(GameObject copy, GameObject model, string name, string hits)
	{
	}

	private IEnumerator Open(string name, Action<List<Transform>> with)
	{
		RoomLoaded.Told += Quiet;
		bool extras = SceneAdditiveLoadConditional.LoadInSequence;
		SceneAdditiveLoadConditional.LoadInSequence = false;
		RoomOpen = true;
		AsyncOperationHandle<SceneInstance> room;
		try
		{
			room = Addressables.LoadSceneAsync("Scenes/" + name, LoadSceneMode.Additive, SceneReleaseMode.OnlyReleaseSceneOnHandleRelease);
			rooms.Add(room);
			yield return room;
		}
		finally
		{
			RoomLoaded.Told -= Quiet;
			if (extras)
			{
				SceneAdditiveLoadConditional.LoadInSequence = true;
			}
			RoomOpen = false;
		}
		if (room.Status != AsyncOperationStatus.Succeeded)
		{
			throw new Exception("the room " + name + " didn't load", room.OperationException);
		}
		Scene scene = room.Result.Scene;
		with(scene.GetRootGameObjects().SelectMany((GameObject r) => r.GetComponentsInChildren<Transform>(includeInactive: true)).ToList());
		yield return SceneManager.UnloadSceneAsync(scene);
		void Quiet(Scene s, LoadSceneMode mode)
		{
			if (s.name == name && mode == LoadSceneMode.Additive)
			{
				GameObject[] rootGameObjects = s.GetRootGameObjects();
				for (int i = 0; i < rootGameObjects.Length; i++)
				{
					rootGameObjects[i].SetActive(value: false);
				}
			}
		}
	}

	private static Transform? Search(List<Transform> all, string path)
	{
		return all.FirstOrDefault((Transform t) =>
		{
			if (t.name == path.Substring(path.LastIndexOf('/') + 1))
			{
				int num = path.IndexOf('/');
				if (num >= 0)
				{
					if ((bool)t.parent)
					{
						return t.parent.name == path.Substring(0, num);
					}
					return false;
				}
				return true;
			}
			return false;
		});
	}

	public override IEnumerator Load(Transform shelf)
	{
		Dictionary<string, GameObject> guests = new Dictionary<string, GameObject>();
		foreach (IGrouping<string, (string, string, string)> other in from c in Called
			where c.Path.Contains('!')
			group c by c.Path.Split('!')[0])
		{
			yield return Open(Native.Exact(other.Key), (List<Transform> all) =>
			{
				foreach (var item7 in other)
				{
					string item = item7.Item1;
					Transform transform = Search(all, item.Split('!')[1]);
					if ((object)transform != null)
					{
						GameObject gameObject = UnityEngine.Object.Instantiate(transform.gameObject, shelf);
						gameObject.SetActive(value: false);
						guests[item] = gameObject;
					}
				}
			});
		}
		bool found = false;
		yield return Open(Room, (List<Transform> all) =>
		{
			Transform transform = (from t in all
				where t.name == Original
				orderby ((bool)t.GetComponent<HealthManager>()) ? 1 : 0 descending
				select t).FirstOrDefault();
			found = transform;
			if (found)
			{
				Keep(transform.gameObject, shelf);
				(string, Vector2, string)[] along = Along;
				for (int num = 0; num < along.Length; num++)
				{
					(string, Vector2, string) tuple = along[num];
					string item = tuple.Item1;
					Vector2 item2 = tuple.Item2;
					string item3 = tuple.Item3;
					Transform transform2 = Search(all, item);
					if ((object)transform2 == null)
					{
						Game.Log.LogWarning(Name + " comes without " + item);
					}
					else
					{
						GameObject gameObject = new GameObject(item3);
						gameObject.SetActive(value: false);
						gameObject.transform.SetParent(Copy.transform, worldPositionStays: false);
						GameObject gameObject2 = UnityEngine.Object.Instantiate(transform2.gameObject, gameObject.transform);
						gameObject2.name = transform2.name;
						bool flag = float.IsNaN(item2.x);
						gameObject2.transform.localPosition = (flag ? new Vector3(0f, 0f, transform2.position.z - transform.transform.position.z) : (transform2.position - new Vector3(item2.x, item2.y, transform.transform.position.z)));
						gameObject2.transform.localRotation = (flag ? Quaternion.identity : transform2.rotation);
						gameObject2.transform.localScale = (flag ? new Vector3(Mathf.Abs(transform2.lossyScale.x), Mathf.Abs(transform2.lossyScale.y), 1f) : transform2.lossyScale);
						gameObject2.SetActive(value: true);
						Collider2D[] componentsInChildren = gameObject2.GetComponentsInChildren<Collider2D>(includeInactive: true);
						for (int num2 = 0; num2 < componentsInChildren.Length; num2++)
						{
							UnityEngine.Object.DestroyImmediate(componentsInChildren[num2]);
						}
					}
				}
				(string, string, string)[] called = Called;
				for (int num = 0; num < called.Length; num++)
				{
					(string, string, string) tuple2 = called[num];
					string item4 = tuple2.Item1;
					string item5 = tuple2.Item2;
					string item6 = tuple2.Item3;
					GameObject gameObject3 = (guests.TryGetValue(item4, out GameObject value) ? value : Search(all, item4)?.gameObject);
					if ((bool)gameObject3)
					{
						Hire(Copy, gameObject3, item5, item6);
					}
					else
					{
						Game.Log.LogWarning(Name + " comes without " + item4);
					}
				}
				if (Conductor != "")
				{
					PlayMakerFSM playMakerFSM = Search(all, Conductor)?.GetComponent<PlayMakerFSM>();
					if ((object)playMakerFSM != null)
					{
						Hear(playMakerFSM);
					}
				}
				if (Cousin != "")
				{
					Meet(Search(all, Cousin)?.gameObject);
				}
				Tidy(Copy);
				Finish(shelf);
			}
		});
		foreach (GameObject value2 in guests.Values)
		{
			UnityEngine.Object.Destroy(value2);
		}
		if (!found)
		{
			throw new Exception("not in the expected room");
		}
	}

	public override void Release()
	{
		foreach (AsyncOperationHandle<SceneInstance> room in rooms)
		{
			if (room.IsValid())
			{
				Addressables.Release(room);
			}
		}
		rooms.Clear();
	}
}
