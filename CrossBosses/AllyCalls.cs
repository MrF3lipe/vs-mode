using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using BepInEx.Configuration;
using InControl;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CrossBosses;

internal class AllyCalls
{
	internal class Slot
	{
		public Ally Who;

		public AllyGuide? Out;

		public float Until;

		public float RestedAt;

		public float RestStart;

		public bool Resting
		{
			get
			{
				if (!Out)
				{
					return Time.time < RestedAt;
				}
				return false;
			}
		}
	}

	public const int Most = 3;

	public readonly List<Slot> Slots = new List<Slot>();

	public ConfigEntry<bool> WhenCalled;

	public ConfigEntry<float> Stay;

	public ConfigEntry<float> Rest;

	private ConfigEntry<string> picks;

	private readonly ConfigEntry<KeyboardShortcut>[] keys = new ConfigEntry<KeyboardShortcut>[3];

	private ArenaSpace space;

	private string room = "";

	private List<HealthManager> bosses = new List<HealthManager>();

	private int lastCalled = -1;

	private int lastCalled2 = -1;

	private readonly List<Slot> p2Slots = new List<Slot>();

	private string known = "?";

	private Fighter? knownFor;

	private List<Slot> team = new List<Slot>();

	internal static int Tested = -1;

	public List<Slot> Team
	{
		get
		{
			if (known == picks.Value && knownFor == Fighters.Chosen)
			{
				return team;
			}
			known = picks.Value;
			knownFor = Fighters.Chosen;
			return team = (from k in known.Split(',')
				select Slots.FirstOrDefault((Slot s) => s.Who.Setting == k.Trim()) into s
				where s?.Who.With(knownFor) ?? false
				select (s)).Distinct().Take(3).ToList();
		}
	}

	public string StayText
	{
		get
		{
			if (!WhenCalled.Value)
			{
				return "stays the whole fight";
			}
			return $"stays {Stay.Value:0} seconds";
		}
	}

	public bool Active => room != "";

	public void Bind(ConfigFile config, IEnumerable<Ally> everyone)
	{
		foreach (Ally item in everyone)
		{
			Slots.Add(new Slot
			{
				Who = item
			});
		}
		picks = config.Bind("Allies", "Team", "", string.Format("Who helps you, up to {0}, in the order of their keys: {1}.", 3, string.Join(", ", Slots.Select((Slot s) => s.Who.Setting))));
		for (int num = 0; num < 3; num++)
		{
			keys[num] = config.Bind("Controls", $"CallAlly{num + 1}", new KeyboardShortcut((KeyCode)(49 + num)), "Calls the " + (new string[3] { "first", "second", "third" })[num] + " member of your team during a fight.");
		}
		WhenCalled = config.Bind("Allies", "WhenCalled", defaultValue: true, "True: allies come for a short while when you call them. False: they fight the whole battle.");
		Stay = config.Bind("Allies", "StaySeconds", 10f, "How long a called ally stays.");
		Rest = config.Bind("Allies", "RestSeconds", 15f, "How long an ally must rest before you can call them again.");
	}

	public void Join(Slot s, int place)
	{
		List<Slot> list = Team.ToList();
		int num = list.IndexOf(s);
		if (place < 0 || place >= list.Count)
		{
			list.Remove(s);
			if (list.Count < 3)
			{
				list.Add(s);
			}
		}
		else
		{
			if (num >= 0)
			{
				list[num] = list[place];
			}
			list[place] = s;
		}
		Set(list);
	}

	public void Leave(Slot s)
	{
		Set(Team.Where((Slot x) => x != s));
	}

	public void Clear()
	{
		Set(Array.Empty<Slot>());
	}

	private void Set(IEnumerable<Slot> now)
	{
		picks.Value = string.Join(",", now.Select((Slot x) => x.Who.Setting));
	}

	public int Pressed()
	{
		if (Tested >= 0)
		{
			int tested = Tested;
			Tested = -1;
			return tested;
		}
		for (int i = 0; i < 3; i++)
		{
			if (Input.GetKeyDown(keys[i].Value.MainKey))
			{
				return i;
			}
		}
		return -1;
	}

	public string KeyOf(int place)
	{
		return keys[place].Value.MainKey.ToString().Replace("Alpha", "");
	}

	public void Begin(string arena, ArenaSpace ground, List<HealthManager> foes)
	{
		room = arena;
		space = ground;
		bosses = foes;
		lastCalled = -1;
		foreach (Slot slot in Slots)
		{
			slot.Out = null;
			slot.Until = (slot.RestedAt = (slot.RestStart = 0f));
		}
		if (WhenCalled.Value)
		{
			return;
		}
		foreach (Slot item in Team.Where((Slot s) => s.Who.Ready))
		{
			Bring(item, float.PositiveInfinity);
		}
	}

	public void End()
	{
		room = "";
	}

	public void Update()
	{
		if (room == "" || !WhenCalled.Value || Time.timeScale == 0f)
		{
			return;
		}
		foreach (Slot slot2 in Slots.Concat(p2Slots))
		{
			if ((bool)slot2.Out && (Time.time > slot2.Until + 1.5f || (Time.time > slot2.Until && !slot2.Out.Attacking)))
			{
				SendAway(slot2);
			}
		}
		List<Slot> team = Team;
		for (int i = 0; i < team.Count; i++)
		{
			if (Input.GetKeyDown(keys[i].Value.MainKey))
			{
				Call(team[i], false);
				return;
			}
		}
		if (PvpManager.Enabled)
		{
			List<Slot> team2 = P2Team();
			KeyCode[] p2keys = { KeyCode.Keypad7, KeyCode.Keypad8, KeyCode.Keypad9 };
			for (int i = 0; i < team2.Count && i < p2keys.Length; i++)
			{
				if (Input.GetKeyDown(p2keys[i]))
				{
					Call(team2[i], true);
					return;
				}
			}
		}
		if (team.Count != 0 && InputManager.ActiveDevice.LeftStickButton.WasPressed)
		{
			Slot slot = (from num in Enumerable.Range(1, team.Count)
				select team[(lastCalled + num + team.Count) % team.Count]).FirstOrDefault((Slot s) => !s.Out && !s.Resting);
			if (slot != null)
			{
				Call(slot, false);
			}
		}
	}

	internal void CallNumber(int n)
	{
		if (Active && n >= 1 && n <= Team.Count)
		{
			Call(Team[n - 1], false);
		}
	}

	private List<Slot> P2Team()
	{
		if (p2Slots.Count == 0)
		{
			foreach (Slot slot in Slots)
			{
				p2Slots.Add(new Slot { Who = slot.Who });
			}
		}
		List<Slot> mine = new List<Slot>();
		foreach (Slot chosen in Team)
		{
			Slot? copy = p2Slots.FirstOrDefault((Slot s) => s.Who == chosen.Who);
			if (copy != null)
			{
				mine.Add(copy);
			}
		}
		return mine;
	}

	private void Call(Slot s, bool fromP2)
	{
		if (!s.Out && !s.Resting && s.Who.Ready)
		{
			if (fromP2)
			{
				lastCalled2 = P2Team().IndexOf(s);
			}
			else
			{
				lastCalled = Team.IndexOf(s);
			}
			Bring(s, Time.time + Stay.Value, fromP2);
		}
	}

	private void Bring(Slot s, float until, bool fromP2 = false)
	{
		Scene sceneByName = SceneManager.GetSceneByName(room);
		if (!sceneByName.isLoaded || !HeroController.instance)
		{
			return;
		}
		if (!s.Who.Ready)
		{
			s.RestedAt = Time.time + 5f;
			s.RestStart = Time.time;
			Note.Say(s.Who.Name + " couldn't come this time", 2f);
			return;
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		try
		{
			GameObject gameObject = s.Who.Spawn(space, HeroController.instance.transform.position.x, AllyGuide.Nearest(bosses, HeroController.instance.transform.position.x));
			SceneManager.MoveGameObjectToScene(gameObject.transform.root.gameObject, sceneByName);
			AllyGuide allyGuide = gameObject.AddComponent<AllyGuide>();
			allyGuide.Who = s.Who;
			allyGuide.Space = space;
			allyGuide.Bosses = bosses;
			allyGuide.Brain = gameObject.GetComponents<PlayMakerFSM>().FirstOrDefault((PlayMakerFSM f) =>
			{
				string fsmName = f.FsmName;
				return (fsmName == "Attack Enemies" || fsmName == "Control") ? true : false;
			});
			gameObject.SetActive(value: true);
			if (fromP2 && PvpManager.P2 != null)
			{
				PvpSides.Mark(gameObject.transform.root.gameObject, PvpManager.P2);
				foreach (AllyHit hit in gameObject.GetComponentsInChildren<AllyHit>(true))
				{
					hit.FromP2 = true;
				}
			}
			s.Who.Joined(allyGuide.Brain);
			s.Out = allyGuide;
			s.Until = until;
			Game.Log.LogInfo($"{s.Who.Name} joined at {(Vector2)gameObject.transform.position}, took {stopwatch.ElapsedMilliseconds} ms");
		}
		catch (Exception arg)
		{
			Game.Log.LogError($"{s.Who.Name} couldn't join: {arg}");
			s.RestedAt = Time.time + 5f;
			s.RestStart = Time.time;
		}
	}

	private void SendAway(Slot s)
	{
		AllyGuide allyGuide = s.Out;
		s.Out = null;
		s.RestStart = Time.time;
		s.RestedAt = Time.time + Rest.Value;
		Game.Log.LogInfo($"{s.Who.Name} left after {allyGuide.Attacks} attacks");
		allyGuide.StartCoroutine(allyGuide.Depart());
	}

	public void Draw()
	{
		if (room == "" || !WhenCalled.Value || Event.current.type != EventType.Repaint)
		{
			return;
		}
		float num = 75f;
		float num2 = 330f;
		List<Slot> list = Team;
		int num3 = 0;
		while (num3 < list.Count)
		{
			Slot slot = list[num3];
			bool flag = slot.Who.Ready && !slot.Out && !slot.Resting;
			float num4;
			if ((bool)slot.Out)
			{
				num4 = 1f;
			}
			else
			{
				num4 = (flag ? 0.92f : 0.38f);
			}
			float value;
			if ((bool)slot.Out)
			{
				value = (slot.Until - Time.time) / Stay.Value;
			}
			else
			{
				value = (slot.Resting ? ((Time.time - slot.RestStart) / Mathf.Max(0.1f, slot.RestedAt - slot.RestStart)) : 1f);
			}
			if ((bool)slot.Out)
			{
				Paint.Piece("light_effect_v02", num, num2, 0.39240506f, new Color(1f, 1f, 1f, 0.5f));
			}
			Paint.Dot(num, num2, 31f, new Color(0.02f, 0.02f, 0.035f, 0.9f));
			Paint.Disc(slot.Who.Picture, num, num2, 30.070002f, new Color(num4, num4, num4, 1f), mirror: true);
			Paint.Hoop(num, num2, 63f, 2.4f, new Color(1f, 1f, 1f, 0.22f));
			float x = num;
			float y = num2;
			Color c;
			if ((bool)slot.Out)
			{
				c = SelectScreen.Red;
			}
			else
			{
				c = (flag ? SelectScreen.Gold : SelectScreen.Plain_);
			}
			Paint.Hoop(x, y, 63f, 2.4f, c, Mathf.Clamp01(value));
			SelectScreen.Number(num, num2 + 31f, KeyOf(num3), (flag || (bool)slot.Out) ? 1f : 0.5f);
			num3++;
			num2 += 88f;
		}
	}
}
