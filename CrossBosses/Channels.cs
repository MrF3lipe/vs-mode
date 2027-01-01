using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using UnityEngine;
using UnityEngine.Audio;

namespace CrossBosses;

internal static class Channels
{
	private static AudioMixer? top;

	private static readonly Dictionary<AudioMixerGroup, AudioMixerGroup?> moves = new Dictionary<AudioMixerGroup, AudioMixerGroup>();

	private static readonly Dictionary<string, AudioMixerGroup> ours = new Dictionary<string, AudioMixerGroup>();

	private static AudioMixer Last(AudioMixer m)
	{
		for (int i = 0; i < 12; i++)
		{
			AudioMixerGroup outputAudioMixerGroup = m.outputAudioMixerGroup;
			if ((object)outputAudioMixerGroup == null || !outputAudioMixerGroup)
			{
				break;
			}
			m = outputAudioMixerGroup.audioMixer;
		}
		return m;
	}

	private static bool Ours(AudioMixer m)
	{
		return Last(m) == top;
	}

	public static void Join(string after)
	{
		if (!top)
		{
			AudioMixer audioMixer = (from s in Resources.FindObjectsOfTypeAll<MenuAudioSlider>()
				select Traverse.Create(s).Field("masterMixer").GetValue<AudioMixer>()).FirstOrDefault((AudioMixer m) => m);
			top = (((object)audioMixer != null && (bool)audioMixer) ? Last(audioMixer) : null);
			moves.Clear();
			ours.Clear();
		}
		if (!top)
		{
			Game.Log.LogWarning("Silksong's sound channels weren't found");
			return;
		}
		foreach (AudioMixerGroup item in (from p in moves
			where !p.Key
			select p.Key).ToList())
		{
			moves.Remove(item);
		}
		if (ours.Count == 0 || ours.Values.Any((AudioMixerGroup g) => !g))
		{
			ours.Clear();
			foreach (AudioMixer item2 in Resources.FindObjectsOfTypeAll<AudioMixer>().Where(Ours))
			{
				AudioMixerGroup[] array = item2.FindMatchingGroups("");
				foreach (AudioMixerGroup audioMixerGroup in array)
				{
					ours[item2.name + "/" + audioMixerGroup.name] = audioMixerGroup;
				}
			}
		}
		int num2 = 0;
		HashSet<string> hashSet = new HashSet<string>();
		AudioSource[] array2 = Resources.FindObjectsOfTypeAll<AudioSource>();
		foreach (AudioSource audioSource in array2)
		{
			AudioMixerGroup outputAudioMixerGroup = audioSource.outputAudioMixerGroup;
			if (!outputAudioMixerGroup)
			{
				continue;
			}
			if (!moves.TryGetValue(outputAudioMixerGroup, out AudioMixerGroup value))
			{
				AudioMixer audioMixer2 = outputAudioMixerGroup.audioMixer;
				if (Ours(audioMixer2))
				{
					value = null;
				}
				else if (!ours.TryGetValue(audioMixer2.name + "/" + outputAudioMixerGroup.name, out value) && !ours.TryGetValue(audioMixer2.name + "/Master", out value))
				{
					value = null;
					hashSet.Add(audioMixer2.name + "/" + outputAudioMixerGroup.name);
				}
				moves[outputAudioMixerGroup] = value;
			}
			if ((bool)value)
			{
				audioSource.outputAudioMixerGroup = value;
				num2++;
			}
		}
		if (num2 > 0 || hashSet.Count > 0)
		{
			Game.Log.LogInfo(string.Format("{0} sounds moved to Silksong's channels after {1}{2}", num2, after, (hashSet.Count > 0) ? (", without a place: " + string.Join(", ", hashSet)) : ""));
		}
	}
}
