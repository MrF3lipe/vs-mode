using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CrossBosses;

internal class HornetCostume : Costume
{
	private HeroController? from;

	private static readonly string[] Extra = new string[11]
	{
		"Rune", "Shaman", "Zap", "zap", "Flintstone", "Breaker", "Tinker", "Sucker", "Thunk", "Imbue",
		"Poison"
	};

	public override string Name => "Hornet";

	protected override string Room => "";

	protected override string Original => "";

	protected override string Script => "";

	public override string Exit => "Super Jump Loop";

	protected override string[] Hits { get; } = new string[4] { "Slash", "AltSlash", "UpSlash", "DownSlash" };

	protected override string[] Leave { get; } = new string[0];

	public override bool Ready
	{
		get
		{
			if ((bool)Copy)
			{
				return from;
			}
			return false;
		}
	}

	public override Vector2 Off(float side)
	{
		return new Vector2(0f, 44f);
	}

	protected override Shell Dress(GameObject body)
	{
		return body.AddComponent<HornetAlly>();
	}

	protected override IEnumerator Fetch(Transform shelf)
	{
		if ((bool)Copy)
		{
			Object.Destroy(Copy);
		}
		Copy = null;
		Sounds.Clear();
		Voices.Clear();
		HeroController instance = HeroController.instance;
		Transform transform = instance.transform;
		MeshRenderer component = instance.GetComponent<MeshRenderer>();
		GameObject bit = transform.Find("Special Attacks/Parry Thread").gameObject;
		Copy = Bit("Hornet", shelf);
		MeshRenderer component2 = Copy.GetComponent<MeshRenderer>();
		component2.sortingLayerID = component.sortingLayerID;
		component2.sortingOrder = component.sortingOrder;
		Transform transform2 = Copy.transform;
		string[] array = new string[4] { "Needle", "Thread", "Swirl", "Dust" };
		for (int i = 0; i < array.Length; i++)
		{
			Bit(array[i], transform2);
		}
		array = new string[9] { "Attacks/Default/Slash", "Attacks/Default/AltSlash", "Attacks/Default/UpSlash", "Attacks/Default/DownSlash", "Special Attacks/Sphere Ball", "Special Attacks/Sphere Flash", "Special Attacks/Needle Throw", "Special Attacks/Silk Charge DashBurst", "Special Attacks/Parry DashBurst" };
		foreach (string text in array)
		{
			Transform transform3 = transform.Find(text);
			if ((object)transform3 == null)
			{
				Game.Log.LogWarning("Hornet has no " + text);
				continue;
			}
			GameObject go = Object.Instantiate(transform3.gameObject, transform2);
			go.name = transform3.name;
			go.SetActive(value: false);
			go.transform.localPosition = transform3.localPosition;
			go.transform.localScale = transform3.localScale;
			bool swing = text.StartsWith("Attacks");
			foreach (Transform item in (from t in go.GetComponentsInChildren<Transform>(includeInactive: true)
				where (bool)t && t != go.transform && (swing || Extra.Any(t.name.Contains))
				select t).ToList())
			{
				if ((bool)item)
				{
					Object.DestroyImmediate(item.gameObject);
				}
			}
			if (!swing)
			{
				continue;
			}
			AudioSource component3 = go.GetComponent<AudioSource>();
			if ((object)component3 != null)
			{
				AudioClip clip = component3.clip;
				if ((object)clip != null)
				{
					Sounds[go.name] = new List<AudioEvent[]> { new AudioEvent[1]
					{
						new AudioEvent
						{
							Clip = clip,
							PitchMin = component3.pitch * 0.96f,
							PitchMax = component3.pitch * 1.04f,
							Volume = component3.volume
						}
					} };
				}
			}
		}
		PlayMakerFSM[] components = instance.GetComponents<PlayMakerFSM>();
		foreach (PlayMakerFSM playMakerFSM in components)
		{
			string text2 = playMakerFSM.FsmName switch
			{
				"Silk Specials" => "Silk:", 
				"Harpoon Dash" => "Harp:", 
				"Superjump" => "Jump:", 
				"Nail Arts" => "Art:", 
				_ => "", 
			};
			if (text2 != null && text2.Length > 0)
			{
				Listen(playMakerFSM, text2, live: true);
			}
		}
		Tidy(Copy);
		from = instance;
		Game.Log.LogInfo("Hornet can help: " + string.Join(", ", Sounds.Keys.Concat(Voices.Keys.Select((string v) => v + " (voice)"))));
		GameObject Bit(string name, Transform under)
		{
			GameObject gameObject = Object.Instantiate(bit, under);
			gameObject.name = name;
			gameObject.SetActive(value: false);
			foreach (Transform item2 in gameObject.transform.Cast<Transform>().ToList())
			{
				Object.DestroyImmediate(item2.gameObject);
			}
			MonoBehaviour[] components2 = gameObject.GetComponents<MonoBehaviour>();
			foreach (MonoBehaviour monoBehaviour in components2)
			{
				bool flag = monoBehaviour;
				if (flag)
				{
					bool flag2 = ((monoBehaviour is tk2dSprite || monoBehaviour is tk2dSpriteAnimator) ? true : false);
					flag = !flag2;
				}
				if (flag)
				{
					Object.DestroyImmediate(monoBehaviour);
				}
			}
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localScale = Vector3.one;
			gameObject.GetComponent<tk2dSpriteAnimator>().playAutomatically = false;
			return gameObject;
		}
		yield break;
	}
}
