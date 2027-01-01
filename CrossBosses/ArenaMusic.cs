using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

namespace CrossBosses;

internal class ArenaMusic
{
	private readonly Dictionary<string, MusicCue> cues = new Dictionary<string, MusicCue>();

	private readonly HashSet<MusicCue> played = new HashSet<MusicCue>();

	private MusicCue? homeCue;

	private MusicCue? roomCue;

	private AudioMixerSnapshot? homeSnapshot;

	private AtmosCue? homeAmbience;

	private static AudioManager Player => GameManager.instance.AudioManager;

	private static AudioMixerSnapshot? Preset(string name)
	{
		return Traverse.Create(Player).Field("musicMixer").GetValue<AudioMixer>()?.FindSnapshot(name);
	}

	public void Remember()
	{
		homeCue = Player.CurrentMusicCue;
		homeSnapshot = Traverse.Create(Player).Field("currentMusicSnapshot").GetValue<AudioMixerSnapshot>();
		homeAmbience = Player.CurrentAtmosCue;
		played.Clear();
		roomCue = null;
		cues.Clear();
	}

	public void TakeFrom(CustomSceneManager manager)
	{
		Traverse traverse = Traverse.Create(manager);
		roomCue = traverse.Field("musicCue").GetValue<MusicCue>();
		traverse.Field("musicCue").SetValue(null);
		traverse.Field("musicSnapshot").SetValue(null);
		Player.StopAndClearMusic();
		Player.StopAndClearAtmos();
		Game.Log.LogInfo("room music: " + (roomCue ? roomCue.name : "none"));
	}

	public void PlayRoomTrack()
	{
		if ((bool)roomCue)
		{
			Play(roomCue, 0f, 0f);
		}
	}

	public void Prepare(PlayMakerFSM throne)
	{
		FsmState[] states = throne.Fsm.States;
		foreach (FsmState fsmState in states)
		{
			foreach (FsmStateAction item in fsmState.Actions.Where((FsmStateAction a) => a.GetType().Name == "ApplyMusicCue"))
			{
				if (Traverse.Create(item).Field("musicCue").GetValue<FsmObject>()?.Value is MusicCue value)
				{
					cues[fsmState.Name] = value;
				}
			}
		}
		Game.Log.LogInfo("music found: " + string.Join(", ", cues.Select((KeyValuePair<string, MusicCue> c) => c.Key + "=" + c.Value.name)));
	}

	public static MusicCue? Theme(Scene room, GameObject boss)
	{
		List<MusicCue> list = new List<MusicCue>();
		foreach (PlayMakerFSM item in from f in room.GetRootGameObjects().SelectMany((GameObject r) => r.GetComponentsInChildren<PlayMakerFSM>(includeInactive: true))
			orderby (!(f.gameObject == boss)) ? 1 : 0
			select f)
		{
			foreach (FsmStateAction item2 in item.Fsm.States.SelectMany((FsmState s) => s.Actions))
			{
				if (item2 is ApplyMusicCue { musicCue: var musicCue } && musicCue?.Value is MusicCue musicCue2 && (bool)musicCue2)
				{
					list.Add(musicCue2);
				}
			}
		}
		foreach (BattleScene item3 in room.GetRootGameObjects().SelectMany((GameObject r) => r.GetComponentsInChildren<BattleScene>(includeInactive: true)))
		{
			if ((bool)item3.musicCueStart)
			{
				list.Insert(0, item3.musicCueStart);
			}
		}
		list = list.Distinct().ToList();
		Game.Log.LogInfo("music in " + room.name + ": " + string.Join(", ", list.Select((MusicCue c) => c.name)));
		return list.FirstOrDefault((MusicCue c) => !c.name.Contains("None") && !c.name.Contains("Silent") && !c.name.Contains("End"));
	}

	public void Prepare(GameObject boss)
	{
		PlayMakerFSM[] components = boss.GetComponents<PlayMakerFSM>();
		foreach (PlayMakerFSM throne in components)
		{
			Prepare(throne);
		}
	}

	public bool PlayTheme()
	{
		MusicCue musicCue = Guest.Here.Select((Guest g) => g.Theme).FirstOrDefault((MusicCue t) => t);
		if ((object)musicCue == null)
		{
			return false;
		}
		Play(musicCue, 0f, 0f);
		return true;
	}

	public void PlayOwn()
	{
		if (!PlayTheme())
		{
			MusicCue musicCue = cues.Values.FirstOrDefault((MusicCue c) => !c.name.Contains("None"));
			if ((object)musicCue != null)
			{
				Play(musicCue, 0f, 0f);
			}
			else
			{
				PlayRoomTrack();
			}
		}
	}

	public void Play(string state)
	{
		if (cues.TryGetValue(state, out MusicCue value))
		{
			Play(value, 0f, 0f);
		}
		else
		{
			Game.Log.LogWarning("no music for " + state);
		}
	}

	public void Play(MusicCue cue, float delay, float fade)
	{
		AudioMixerSnapshot audioMixerSnapshot = Preset("Normal");
		if ((object)audioMixerSnapshot != null)
		{
			Traverse.Create(cue).Field("snapshot").SetValue(audioMixerSnapshot);
			Player.ApplyMusicCue(cue, delay, fade, applySnapshot: false);
			Player.ApplyMusicSnapshot(audioMixerSnapshot, delay, 0.25f);
		}
		if (played.Add(cue))
		{
			Game.Log.LogInfo("music: " + cue.name);
		}
	}

	public void Open()
	{
		AudioMixerSnapshot audioMixerSnapshot = Preset("Normal");
		if ((object)audioMixerSnapshot != null)
		{
			Player.ApplyMusicSnapshot(audioMixerSnapshot, 0f, 0.25f);
		}
	}

	public void Change(AudioMixerSnapshot wanted, float fade)
	{
		if ((bool)wanted.audioMixer && wanted.audioMixer.name.Contains("Music"))
		{
			bool flag = wanted.name.Contains("Silent") || wanted.name.Contains("Off") || wanted.name.Contains("None");
			AudioMixerSnapshot audioMixerSnapshot = Preset(wanted.name) ?? Preset(flag ? "Silent" : "Normal");
			if ((object)audioMixerSnapshot != null)
			{
				Player.ApplyMusicSnapshot(audioMixerSnapshot, 0f, fade);
			}
		}
	}

	public void Silence()
	{
		AudioMixerSnapshot audioMixerSnapshot = Preset("Silent");
		if ((object)audioMixerSnapshot != null)
		{
			Player.ApplyMusicSnapshot(audioMixerSnapshot, 0f, 0.5f);
		}
	}

	public void Restore()
	{
		if ((bool)homeCue && (!Player.CurrentMusicCue || played.Contains(Player.CurrentMusicCue)))
		{
			Player.ApplyMusicCue(homeCue, 0f, 0f, applySnapshot: false);
		}
		if ((bool)homeSnapshot)
		{
			Player.ApplyMusicSnapshot(homeSnapshot, 0f, 1f);
		}
		if ((bool)homeAmbience && !Player.CurrentAtmosCue)
		{
			Player.ApplyAtmosCue(homeAmbience, 1f);
		}
	}
}
