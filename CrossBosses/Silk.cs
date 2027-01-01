using System.Linq;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using UnityEngine;

namespace CrossBosses;

internal class Silk : MonoBehaviour
{
	private static AudioClip? wraps;

	private static AudioClip? bursts;

	private static bool looked;

	private Transform? who;

	private AudioSource? hum;

	private float ending = -1f;

	private static void Look()
	{
		if (looked)
		{
			return;
		}
		looked = true;
		PlayMakerFSM[] componentsInChildren = HeroController.instance.GetComponentsInChildren<PlayMakerFSM>(includeInactive: true);
		foreach (PlayMakerFSM playMakerFSM in componentsInChildren)
		{
			if (playMakerFSM.FsmStates.All((FsmState s) => s.Name != "Bind Burst"))
			{
				continue;
			}
			playMakerFSM.Fsm.InitData();
			FsmState[] fsmStates = playMakerFSM.FsmStates;
			foreach (FsmState fsmState in fsmStates)
			{
				FsmStateAction[] actions = fsmState.Actions;
				foreach (FsmStateAction fsmStateAction in actions)
				{
					if (fsmState.Name == "Bind Ground" && fsmStateAction is AudioPlaySimpleBool { oneShotClip: { Value: AudioClip value } })
					{
						wraps = value;
					}
					if (fsmState.Name == "Bind Burst" && fsmStateAction is AudioPlayerOneShotSingle { audioClip: { Value: AudioClip value2 } })
					{
						bursts = value2;
					}
				}
			}
			if ((bool)bursts)
			{
				break;
			}
		}
		AudioClip audioClip2 = Resources.FindObjectsOfTypeAll<AudioClip>().FirstOrDefault((AudioClip c) => c.name == "hornet_bind_pt_1");
		if ((object)audioClip2 != null && (bool)audioClip2)
		{
			wraps = audioClip2;
		}
		Game.Log.LogInfo("the bind's sounds: " + (wraps ? wraps.name : "none") + ", " + (bursts ? bursts.name : "none"));
	}

	private Transform? Part(string name)
	{
		return transform.Find(name);
	}

	public static Silk? Begin(Transform around)
	{
		Look();
		HeroController instance = HeroController.instance;
		Transform transform = instance.transform.Find("Bind Effects");
		if ((object)transform == null)
		{
			return null;
		}
		GameObject gameObject = new GameObject("CrossBosses silk");
		gameObject.SetActive(value: false);
		GameObject gameObject2 = Object.Instantiate(transform.gameObject, gameObject.transform);
		gameObject2.name = "Silk";
		PlayMakerFSM[] componentsInChildren = gameObject2.GetComponentsInChildren<PlayMakerFSM>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Object.DestroyImmediate(componentsInChildren[i]);
		}
		foreach (Transform item in gameObject2.transform)
		{
			item.gameObject.SetActive(value: false);
		}
		Collider2D[] componentsInChildren2 = gameObject2.GetComponentsInChildren<Collider2D>(includeInactive: true);
		for (int i = 0; i < componentsInChildren2.Length; i++)
		{
			componentsInChildren2[i].enabled = false;
		}
		Silk silk = gameObject2.AddComponent<Silk>();
		silk.who = around;
		gameObject2.transform.SetParent(null, worldPositionStays: false);
		gameObject2.transform.position = new Vector3(around.position.x, around.position.y, instance.transform.position.z - 0.01f);
		gameObject2.transform.localScale = Vector3.one;
		gameObject2.SetActive(value: true);
		Object.Destroy(gameObject);
		Transform transform2 = silk.Part("Bind Silk");
		if ((object)transform2 != null)
		{
			transform2.gameObject.SetActive(value: true);
			MeshRenderer component = transform2.GetComponent<MeshRenderer>();
			if ((object)component != null && (bool)component)
			{
				component.enabled = true;
			}
			tk2dSpriteAnimator component2 = transform2.GetComponent<tk2dSpriteAnimator>();
			if ((object)component2 != null && (bool)component2)
			{
				if (component2.GetClipByName("Bind Silk") != null)
				{
					component2.Play("Bind Silk");
				}
				else
				{
					component2.Play();
				}
			}
		}
		Transform transform3 = silk.Part("Pt Charge");
		if ((object)transform3 != null)
		{
			transform3.gameObject.SetActive(value: true);
			ParticleSystem[] componentsInChildren3 = transform3.GetComponentsInChildren<ParticleSystem>();
			for (int i = 0; i < componentsInChildren3.Length; i++)
			{
				componentsInChildren3[i].Play();
			}
		}
		if ((bool)wraps)
		{
			silk.hum = gameObject2.AddComponent<AudioSource>();
			AudioSource component3 = instance.GetComponent<AudioSource>();
			if ((object)component3 != null && (bool)component3)
			{
				silk.hum.outputAudioMixerGroup = component3.outputAudioMixerGroup;
			}
			silk.hum.clip = wraps;
			silk.hum.Play();
		}
		return silk;
	}

	public void Healed()
	{
		End();
		if ((bool)hum)
		{
			hum.volume = 0.4f;
		}
		if ((bool)bursts)
		{
			AudioEvent audioEvent = default;
			audioEvent.Clip = bursts;
			audioEvent.PitchMin = 1f;
			audioEvent.PitchMax = 1f;
			audioEvent.Volume = 1f;
			audioEvent.SpawnAndPlayOneShot(base.transform.position);
		}
		Transform transform = Part("Heal Anim");
		if ((object)transform != null)
		{
			transform.gameObject.SetActive(value: true);
			MeshRenderer component = transform.GetComponent<MeshRenderer>();
			if ((object)component != null && (bool)component)
			{
				component.enabled = true;
			}
			transform.GetComponent<tk2dSpriteAnimator>()?.PlayFromFrame(0);
		}
		Transform transform2 = Part("Pt Heal");
		if ((object)transform2 != null)
		{
			transform2.gameObject.SetActive(value: true);
			ParticleSystem[] componentsInChildren = transform2.GetComponentsInChildren<ParticleSystem>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].Play();
			}
		}
	}

	public void End()
	{
		if (ending >= 0f)
		{
			return;
		}
		ending = 0f;
		if ((bool)hum)
		{
			hum.volume = 0f;
		}
		Part("Bind Silk")?.gameObject.SetActive(value: false);
		Transform transform = Part("Pt Charge");
		if ((object)transform != null)
		{
			ParticleSystem[] componentsInChildren = transform.GetComponentsInChildren<ParticleSystem>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].Stop();
			}
		}
	}

	private void Update()
	{
		if ((bool)who)
		{
			transform.position = new Vector3(who.position.x, who.position.y, transform.position.z);
		}
		if (!(ending < 0f))
		{
			ending += Time.deltaTime;
			if (ending > 1.8f)
			{
				Object.Destroy(gameObject);
			}
		}
	}
}
