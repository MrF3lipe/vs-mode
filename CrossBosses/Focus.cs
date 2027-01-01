using System;
using UnityEngine;

namespace CrossBosses;

internal class Focus : MonoBehaviour
{
	private static AudioClip? healed;

	private static AudioClip? ready;

	private static bool looked;

	private tk2dSpriteAnimator? lines;

	private tk2dSpriteAnimator? burst;

	private ParticleSystem[] dust = Array.Empty<ParticleSystem>();

	private AudioSource? hum;

	private float ending = -1f;

	private static void Look()
	{
		if (looked)
		{
			return;
		}
		looked = true;
		AudioClip[] array = Resources.FindObjectsOfTypeAll<AudioClip>();
		foreach (AudioClip audioClip in array)
		{
			if (audioClip.name == "focus_health_heal")
			{
				healed = audioClip;
			}
			else if (audioClip.name == "focus_ready")
			{
				ready = audioClip;
			}
		}
	}

	private static void Play(AudioClip? c, float loud)
	{
		if ((bool)c && (bool)HeroController.SilentInstance)
		{
			AudioEvent audioEvent = new AudioEvent
			{
				Clip = c,
				PitchMin = 1f,
				PitchMax = 1f,
				Volume = loud
			};
			audioEvent.SpawnAndPlayOneShot(HeroController.instance.transform.position);
		}
	}

	public static void Ready()
	{
		Look();
		Play(ready, 0.6f);
	}

	public static Focus? Begin(Vector3 feet)
	{
		Look();
		if ((bool)KnightMod.Model)
		{
			Transform transform = KnightMod.Model.transform.Find("Focus Effects");
			if ((object)transform != null)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(transform.gameObject, new Vector3(feet.x, feet.y + 1.4f, HeroController.instance.transform.position.z), Quaternion.identity);
				gameObject.transform.localScale = Vector3.one;
				Focus focus = gameObject.AddComponent<Focus>();
				focus.lines = gameObject.transform.Find("Lines Anim")?.GetComponent<tk2dSpriteAnimator>();
				focus.burst = gameObject.transform.Find("Heal Anim")?.GetComponent<tk2dSpriteAnimator>();
				focus.dust = gameObject.GetComponentsInChildren<ParticleSystem>(includeInactive: true);
				focus.hum = gameObject.GetComponentInChildren<AudioSource>(includeInactive: true);
				gameObject.SetActive(value: true);
				if ((bool)focus.lines)
				{
					focus.lines.gameObject.SetActive(value: true);
					focus.lines.GetComponent<Renderer>().enabled = true;
					focus.lines.Play("Focus Effect");
				}
				ParticleSystem[] array = focus.dust;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Play();
				}
				if ((bool)focus.hum)
				{
					focus.hum.gameObject.SetActive(value: true);
					AudioSource component = HeroController.instance.GetComponent<AudioSource>();
					if ((object)component != null && (bool)component)
					{
						focus.hum.outputAudioMixerGroup = component.outputAudioMixerGroup;
					}
					focus.hum.loop = true;
					focus.hum.Play();
				}
				return focus;
			}
		}
		return null;
	}

	public void Healed()
	{
		Play(healed, 1f);
		if ((bool)burst)
		{
			burst.gameObject.SetActive(value: false);
			burst.gameObject.SetActive(value: true);
			burst.PlayFromFrame(0);
		}
	}

	public static void HealedPlain()
	{
		Look();
		Play(healed, 1f);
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
			hum.Stop();
		}
		ParticleSystem[] array = dust;
		foreach (ParticleSystem particleSystem in array)
		{
			if ((bool)particleSystem)
			{
				particleSystem.Stop();
			}
		}
		if ((bool)lines)
		{
			lines.Play("Focus Effect End");
		}
	}

	private void Update()
	{
		if (!(ending < 0f))
		{
			ending += Time.deltaTime;
			if ((bool)lines && !lines.Playing)
			{
				lines.GetComponent<Renderer>().enabled = false;
			}
			if (ending > 1.5f)
			{
				UnityEngine.Object.Destroy(gameObject);
			}
		}
	}
}
