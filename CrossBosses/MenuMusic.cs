using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.Audio;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnitySceneRepacker;

namespace CrossBosses;

internal static class MenuMusic
{
	[HarmonyPatch(typeof(AudioManager), "ApplyMusicSnapshot", new Type[]
	{
		typeof(AudioMixerSnapshot),
		typeof(float),
		typeof(float),
		typeof(bool)
	})]
	private static class Audible
	{
		private static void Prefix(ref AudioMixerSnapshot snapshot)
		{
			if (Ours && (bool)snapshot && snapshot.name != "Normal")
			{
				AudioMixerSnapshot preset = Preset;
				if ((object)preset != null)
				{
					Game.Log.LogInfo("select screen: music level " + snapshot.name + " left out");
					snapshot = preset;
				}
			}
		}
	}

	[HarmonyPatch(typeof(AudioManager), "ApplyMusicCue")]
	private static class Instead
	{
		private static bool Prefix(ref MusicCue musicCue)
		{
			if (!musicCue || !Here || ((bool)cue && musicCue == cue))
			{
				return true;
			}
			kept = musicCue;
			if ((bool)cue)
			{
				musicCue = cue;
				return true;
			}
			return tried;
		}
	}

	private const string Package = "audiocuesstatic_assets_shared.bundle";

	private const string Track = "Assets/Audio/HornetMusic/Fleatopia Paired Back B.wav";

	private static MusicCue? cue;

	private static MusicCue? kept;

	private static bool tried;

	private static RepackedAssets? hall;

	private static AsyncOperationHandle<IList<IAssetBundleResource>> packages;

	private static AudioSource? resting;

	private static bool Here
	{
		get
		{
			if (Versus.On)
			{
				return Native.Current == Native.Bench;
			}
			return false;
		}
	}

	private static bool Ours
	{
		get
		{
			if (Here)
			{
				if (!cue)
				{
					return !tried;
				}
				return true;
			}
			return false;
		}
	}

	private static AudioMixerSnapshot? Preset => Traverse.Create(GameManager.instance.AudioManager).Field("musicMixer").GetValue<AudioMixer>()?.FindSnapshot("Normal");

	public static void Keep()
	{
		if (!GameManager.SilentInstance)
		{
			return;
		}
		AudioManager audioManager = GameManager.instance.AudioManager;
		if ((object)audioManager == null || !audioManager)
		{
			return;
		}
		if (!resting && Here)
		{
			AudioSource audioSource = Traverse.Create(audioManager).Field("musicSources").GetValue<AudioSource[]>()?.FirstOrDefault();
			if ((object)audioSource != null && (bool)audioSource)
			{
				resting = audioSource.transform.parent.Find("RestArea")?.GetComponent<AudioSource>();
			}
		}
		if ((bool)resting)
		{
			bool flag = Ours || (Versus.On && resting.mute && resting.isPlaying && resting.volume > 0.01f);
			if (resting.mute != flag)
			{
				resting.mute = flag;
				Game.Log.LogInfo("the resting place's own track is " + (flag ? "off" : "on again"));
			}
		}
		if (Here && (bool)cue && audioManager.CurrentMusicCue != cue)
		{
			audioManager.ApplyMusicCue(cue, 0f, 0f, applySnapshot: false);
			AudioMixerSnapshot preset = Preset;
			if ((object)preset != null)
			{
				audioManager.ApplyMusicSnapshot(preset, 0f, 0.6f);
			}
		}
	}

	public static IEnumerator Fetch()
	{
		if ((bool)cue || tried)
		{
			yield break;
		}
		if (OldGame.Here)
		{
			yield return Hall();
		}
		if (!cue)
		{
			yield return Fleas();
		}
		tried = true;
		if ((bool)cue)
		{
			AudioMixerSnapshot preset = Preset;
			if ((object)preset != null)
			{
				Traverse.Create(cue).Field("snapshot").SetValue(preset);
			}
		}
		Game.Log.LogInfo("music for the select screen: " + (cue ? cue.name : "the room's own"));
		if (!Here)
		{
			yield break;
		}
		AudioManager audioManager = GameManager.instance.AudioManager;
		MusicCue musicCue = (cue ? cue : kept);
		if ((object)musicCue != null && (bool)musicCue)
		{
			audioManager.ApplyMusicCue(musicCue, 0f, 0f, applySnapshot: false);
			AudioMixerSnapshot preset2 = Preset;
			if ((object)preset2 != null)
			{
				audioManager.ApplyMusicSnapshot(preset2, 0f, 0.6f);
			}
		}
	}

	private static IEnumerator Hall()
	{
		RepackedAsset wanted;
		try
		{
			hall = UnitySceneRepackerPlugin.RepackedAssets(OldGame.Folder, "cb_menu_music");
			wanted = hall.Request("GG_Atrium", "_SceneManager");
			hall.Prepare();
		}
		catch (Exception ex)
		{
			Game.Log.LogWarning("no music from Godhome: " + ex.Message);
			yield break;
		}
		Traverse state = Traverse.Create(hall).Field("processing");
		float since = Time.realtimeSinceStartup;
		while (Time.realtimeSinceStartup - since < 20f && !Traverse.Create(state.GetValue()).Property("IsDone").GetValue<bool>())
		{
			yield return null;
		}
		AsyncOperationHandle<GameObject> load = wanted.Load();
		yield return load;
		if (load.Status != AsyncOperationStatus.Succeeded)
		{
			Game.Log.LogWarning("no music from Godhome: " + load.OperationException?.Message);
			yield break;
		}
		CustomSceneManager component = load.Result.GetComponent<CustomSceneManager>();
		if ((object)component != null && (bool)component)
		{
			MusicCue its = Traverse.Create(component).Field("musicCue").GetValue<MusicCue>();
			if ((object)its != null && (bool)its && Enumerable.Range(0, 6).Any((int i) => its.GetChannelInfo((MusicChannels)i)?.IsEnabled ?? false))
			{
				cue = its;
				yield break;
			}
		}
		Game.Log.LogWarning("Godhome's hall has no music of its own");
	}

	private static IEnumerator Fleas()
	{
		IResourceLocation resourceLocation = (from l in Addressables.ResourceLocators.SelectMany((IResourceLocator l) => l.AllLocations)
			where l.HasDependencies && l.Dependencies.Any(Its)
			orderby l.Dependencies.Count
			select l).FirstOrDefault();
		if (resourceLocation == null)
		{
			Game.Log.LogWarning("Fleatopia's music isn't in the game's catalogue");
			yield break;
		}
		packages = Addressables.ResourceManager.ProvideResources<IAssetBundleResource>(resourceLocation.Dependencies.Where(Its).ToList());
		yield return packages;
		if (packages.Status != AsyncOperationStatus.Succeeded)
		{
			Game.Log.LogWarning("no music from Fleatopia: " + packages.OperationException?.Message);
			yield break;
		}
		AssetBundle assetBundle = packages.Result.Select((IAssetBundleResource p) => p?.GetAssetBundle()).FirstOrDefault((AssetBundle b) => (bool)b && b.Contains("Assets/Audio/HornetMusic/Fleatopia Paired Back B.wav"));
		if ((object)assetBundle == null)
		{
			Game.Log.LogWarning("Fleatopia's music isn't in its package");
			yield break;
		}
		AssetBundleRequest request = assetBundle.LoadAssetAsync<AudioClip>("Assets/Audio/HornetMusic/Fleatopia Paired Back B.wav");
		yield return request;
		if (!(request.asset is AudioClip audioClip) || !audioClip)
		{
			Game.Log.LogWarning("Fleatopia's music couldn't be read");
			yield break;
		}
		MusicCue musicCue = ScriptableObject.CreateInstance<MusicCue>();
		musicCue.name = "Fleatopia";
		UnityEngine.Object.DontDestroyOnLoad(musicCue);
		MusicCue.MusicChannelInfo[] array = (from _ in Enumerable.Range(0, 6)
			select new MusicCue.MusicChannelInfo()).ToArray();
		Traverse.Create(array[0]).Field("clip").SetValue(audioClip);
		Traverse.Create(musicCue).Field("channelInfos").SetValue(array);
		cue = musicCue;
		static bool Its(IResourceLocation d)
		{
			if (!d.InternalId.Replace('\\', '/').EndsWith("audiocuesstatic_assets_shared.bundle", StringComparison.OrdinalIgnoreCase))
			{
				return d.PrimaryKey?.EndsWith("audiocuesstatic_assets_shared.bundle", StringComparison.OrdinalIgnoreCase) ?? false;
			}
			return true;
		}
	}
}
