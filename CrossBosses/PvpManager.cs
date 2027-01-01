using System;
using System.Collections.Generic;
using System.Linq;
using GlobalEnums;
using UnityEngine;

namespace CrossBosses;

internal static class PvpManager
{
	private static Game game = null!;
	private static readonly PvpInput p2Input = new PvpInput();
	private static List<Fighter> playableP2 = new List<Fighter>();
	private static int p2Index;
	private static bool panelOpen;
	private static float p1LastHitTime = -10f;
	private static ArenaSpace currentSpace;

	public static bool Enabled => PvpConfig.Enabled != null && PvpConfig.Enabled.Value;
	public static PvpFighter? P2 { get; private set; }
	public static bool InMatch { get; private set; }
	public static bool MatchEnded { get; private set; }
	public static string WinnerText { get; private set; } = "";

	public static Fighter P2FighterChoice
	{
		get
		{
			EnsureList();
			if (playableP2.Count == 0)
			{
				return Fighters.Lace;
			}
			p2Index = ((p2Index % playableP2.Count) + playableP2.Count) % playableP2.Count;
			return playableP2[p2Index];
		}
	}


	internal static bool CanBeP2(Fighter f)
	{
		if (f == null || f.Self == null)
		{
			return false;
		}
		if (f.Self is HallowCostume && !OldGame.Here)
		{
			return false;
		}
		return f.Here;
	}

	internal static IEnumerable<Fighter> P2LoadOrder()
	{
		EnsureList();
		var seen = new HashSet<Fighter>();
		Fighter chosen = P2FighterChoice;
		if (CanBeP2(chosen) && seen.Add(chosen))
		{
			yield return chosen;
		}
		if (CanBeP2(Fighters.Lace) && seen.Add(Fighters.Lace))
		{
			yield return Fighters.Lace;
		}
		foreach (Fighter f in playableP2)
		{
			if (CanBeP2(f) && seen.Add(f))
			{
				yield return f;
			}
		}
		if (Fighters.Hornet.Self != null && seen.Add(Fighters.Hornet))
		{
			yield return Fighters.Hornet;
		}
	}

	internal static Fighter? ReadyP2()
	{
		foreach (Fighter f in P2LoadOrder())
		{
			if (f.Self != null && f.Self.Ready)
			{
				return f;
			}
		}
		return null;
	}

	public static void Init(Game g)
	{
		game = g;
		EnsureList();
		SyncIndexFromConfig();
	}

	private static void EnsureList()
	{
		if (playableP2.Count > 0)
		{
			return;
		}
		playableP2 = Fighters.All.Where(CanBeP2).ToList();
		if (playableP2.Count == 0)
		{
			playableP2.Add(Fighters.Lace);
		}
	}

	private static void SyncIndexFromConfig()
	{
		EnsureList();
		string key = PvpConfig.P2Fighter?.Value ?? "Lace";
		int idx = playableP2.FindIndex((Fighter f) => f.Key == key);
		p2Index = (idx >= 0) ? idx : 0;
	}

	public static void CycleP2(int delta)
	{
		EnsureList();
		p2Index = ((p2Index + delta) % playableP2.Count + playableP2.Count) % playableP2.Count;
		PvpConfig.P2Fighter.Value = playableP2[p2Index].Key;
		Note.Say("PvP P2: " + playableP2[p2Index].Name, 2.5f);
	}

	public static void Update()
	{
		if (Input.GetKeyDown(KeyCode.F7))
		{
			panelOpen = !panelOpen;
			if (panelOpen && !Enabled)
			{
				PvpConfig.Enabled.Value = true;
			}
			Note.Say(Enabled ? "PvP Local: ACTIVO (F7 panel, F8 cambiar P2, F9 iniciar)" : "PvP Local: DESACTIVADO", 3f);
		}

		if (Input.GetKeyDown(KeyCode.F8))
		{
			CycleP2(1);
		}

		if (Input.GetKeyDown(KeyCode.F9))
		{
			if (MatchEnded && Game.InArena)
			{
				game.LeaveFight(same: true);
			}
			else if (Game.CanTravel())
			{
				PvpConfig.Enabled.Value = true;
				panelOpen = false;
				game.StartCoroutine(game.Begin());
			}
		}

		if (!InMatch)
		{
			return;
		}

		if (PvpConfig.InfiniteSilk.Value && PlayerData.instance != null)
		{
			if (PlayerData.instance.silk < 9)
			{
				PlayerData.instance.silk = 9;
			}
			if (P2 != null)
			{
				P2.AddSilk(18);
			}
		}

		if (!MatchEnded && HeroController.instance != null)
		{
			if (Defeat.Now || HeroController.instance.cState.dead || (PlayerData.instance != null && PlayerData.instance.health <= 0))
			{
				OnPlayer1Defeated();
			}
		}

		if (HeroController.instance != null && P2 != null)
		{
			PvpCamera.LateUpdate(HeroController.instance.transform, P2.transform, currentSpace);
		}
	}

	public static void OnArenaArrived(string room, ArenaSpace space)
	{
		if (!Enabled)
		{
			return;
		}
		CleanupP2();
		currentSpace = space;
		InMatch = true;
		MatchEnded = false;
		WinnerText = "";
		panelOpen = false;

		p2Input.AcquireDevice();

		HeroController hero = HeroController.instance;
		if (hero != null && space.Right > space.Left)
		{
			float p1x = Mathf.Lerp(space.Left, space.Right, 0.25f);
			hero.transform.position = new Vector3(p1x, space.Floor + 1.8f, hero.transform.position.z);
			hero.FaceRight();
			if (PlayerData.instance != null)
			{
				int p1m = Mathf.Max(1, PvpConfig.P1Masks.Value);
				PlayerData.instance.maxHealth = p1m;
				PlayerData.instance.maxHealthBase = p1m;
				PlayerData.instance.health = p1m;
				EventRegister.SendEvent(EventRegisterEvents.HealthUpdate, null);
			}
		}

		Fighter wanted = P2FighterChoice;
		Fighter? f2 = ReadyP2();
		if (f2 == null)
		{
			Game.Log.LogWarning($"[LocalPvP] P2 fighter {wanted.Name} costume not ready; loading a fallback.");
			game.StartCoroutine(SpawnWhenReady(room, space));
			return;
		}
		if (f2 != wanted)
		{
			Game.Log.LogWarning($"[LocalPvP] P2 fighter {wanted.Name} costume not ready; using {f2.Name}.");
		}
		SpawnP2(room, space, f2);
	}

	private static System.Collections.IEnumerator SpawnWhenReady(string room, ArenaSpace space)
	{
		float since = Time.unscaledTime;
		while (Time.unscaledTime - since < 8f && InMatch && P2 == null)
		{
			Fighter? ready = ReadyP2();
			if (ready != null)
			{
				SpawnP2(room, space, ready);
				yield break;
			}
			yield return null;
		}
		if (InMatch && P2 == null)
		{
			Game.Log.LogError("[LocalPvP] Could not spawn P2: no ready costume.");
			Note.Say("PvP: no se pudo cargar el luchador de P2.", 4f);
		}
	}

	private static void SpawnP2(string room, ArenaSpace space, Fighter f2)
	{
		Costume costume = f2.Self!;
		HeroController hero = HeroController.instance;
		float p1x = hero != null ? hero.transform.position.x : (space.Left + space.Right) * 0.5f;
		float p2x;
		if (space.Right - space.Left >= 6f)
		{
			p2x = Mathf.Lerp(space.Left, space.Right, 0.75f);
		}
		else
		{
			p2x = p1x + 5f;
			if (!HasFloor(p2x, space.Floor))
			{
				float left = p1x - 5f;
				if (HasFloor(left, space.Floor))
				{
					p2x = left;
				}
			}
		}
		float standY = space.Floor + 2.5f;
		RaycastHit2D groundHit = Physics2D.Raycast(new Vector2(p2x, space.Floor + 6f), Vector2.down, 16f, 256);
		if (groundHit)
		{
			standY = groundHit.point.y + 2.5f;
		}
		GameObject go = costume.Stand(f2, new Vector2(p2x, standY), right: false);
		UnityEngine.SceneManagement.Scene arena = UnityEngine.SceneManagement.SceneManager.GetSceneByName(room);
		if (arena.IsValid() && arena.isLoaded)
		{
			UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(go, arena);
		}
		Shell shell = go.GetComponent<Shell>();
		PvpFighter pf = go.AddComponent<PvpFighter>();
		shell.PvpOwner = pf;
		pf.Setup(shell, f2, p2Input, space);
		go.SetActive(true);
		foreach (Renderer renderer in go.GetComponentsInChildren<Renderer>(true))
		{
			if (renderer != null && renderer.gameObject.activeSelf)
			{
				renderer.enabled = true;
			}
		}
		P2 = pf;
		Renderer? skin = go.GetComponent<Renderer>();
		Game.Log.LogInfo($"[LocalPvP] Spawned P2 {f2.Name} at {(Vector2)go.transform.position} (wanted {p2x:F1}, floor {space.Floor:F1}) scene {go.scene.name} active {go.activeInHierarchy} renderer {(skin != null && skin.enabled)} masks {pf.MaxMasks}.");
		Note.Say($"PvP: {Fighters.Now.Name} vs {f2.Name} — ¡A pelear!", 3.5f);
	}

	private static bool HasFloor(float x, float floor)
	{
		RaycastHit2D hit = Physics2D.Raycast(new Vector2(x, floor + 2f), Vector2.down, 5f, 256);
		return hit && Mathf.Abs(hit.point.y - floor) < 1.2f;
	}

	public static void OnArenaLeft()
	{
		InMatch = false;
		MatchEnded = false;
		WinnerText = "";
		CleanupP2();
		PvpCamera.Restore();
		p2Input.ReleaseDevice();
	}

	private static void CleanupP2()
	{
		if (P2 != null)
		{
			UnityEngine.Object.Destroy(P2.gameObject);
			P2 = null;
		}
	}

	public static void HitPlayer1(GameObject by, float direction, PvpFighter attacker)
	{
		if (!InMatch || MatchEnded || HeroController.instance == null)
		{
			return;
		}
		if (Time.time - p1LastHitTime < 0.45f)
		{
			return;
		}
		p1LastHitTime = Time.time;
		CollisionSide side = (by.transform.position.x < HeroController.instance.transform.position.x) ? CollisionSide.left : CollisionSide.right;
		int dmg = Mathf.Max(1, PvpConfig.DamagePerHit.Value);
		HeroController.instance.TakeDamage(by, side, dmg, HazardType.ENEMY, DamagePropertyFlags.None, true);
		attacker.AddSilk(1);
	}

	public static void OnPlayer2Defeated()
	{
		if (MatchEnded)
		{
			return;
		}
		MatchEnded = true;
		WinnerText = $"¡Gana Jugador 1 ({Fighters.Now.Name})!";
		Game.Log.LogInfo("[LocalPvP] " + WinnerText);
	}

	public static void OnPlayer1Defeated()
	{
		if (MatchEnded)
		{
			return;
		}
		MatchEnded = true;
		string p2Name = P2 != null ? P2.Fighter.Name : P2FighterChoice.Name;
		WinnerText = $"¡Gana Jugador 2 ({p2Name})!";
		Game.Log.LogInfo("[LocalPvP] " + WinnerText);
	}

	public static void Draw()
	{
		// In-match P2 HUD (top-right)
		if (InMatch && P2 != null)
		{
			float w = 270f;
			float x = Screen.width - w - 18f;
			float y = 18f;
			GUI.Box(new Rect(x, y, w, 92f), "");
			GUI.Label(new Rect(x + 10f, y + 6f, w - 20f, 22f), $"<b>P2: {P2.Fighter.Name}</b>");
			string hearts = new string('♥', Mathf.Min(P2.Masks, 20)) + new string('♡', Mathf.Max(0, Mathf.Min(P2.MaxMasks, 20) - Mathf.Min(P2.Masks, 20)));
			GUI.Label(new Rect(x + 10f, y + 28f, w - 20f, 22f), $"Vida: {P2.Masks}/{P2.MaxMasks}  {hearts}");
			GUI.Label(new Rect(x + 10f, y + 48f, w - 20f, 20f), PvpConfig.InfiniteSilk.Value ? "Seda: ∞" : $"Seda: {P2.Silk}/{P2.MaxSilk}");
			GUI.Label(new Rect(x + 10f, y + 68f, w - 20f, 20f), $"Entrada: {p2Input.DeviceLabel}");
		}

		// Winner banner
		if (InMatch && MatchEnded)
		{
			float bw = 380f;
			float bh = 120f;
			float bx = (Screen.width - bw) * 0.5f;
			float by = 80f;
			GUI.Box(new Rect(bx, by, bw, bh), "");
			GUI.Label(new Rect(bx + 16f, by + 16f, bw - 32f, 34f), $"<size=20><b>{WinnerText}</b></size>");
			if (GUI.Button(new Rect(bx + 20f, by + 64f, 160f, 36f), "Revancha (F9)"))
			{
				game.LeaveFight(same: true);
			}
			if (GUI.Button(new Rect(bx + 200f, by + 64f, 160f, 36f), "Salir"))
			{
				game.ReturnHome("pvp ended");
			}
		}

		// Config panel (F7)
		if (!panelOpen)
		{
			return;
		}
		float pw = 360f;
		float ph = 310f;
		float px = 20f;
		float py = 20f;
		GUI.Box(new Rect(px, py, pw, ph), "VS Mode · PvP Local (F7 cerrar)");

		float row = py + 32f;
		if (GUI.Button(new Rect(px + 14f, row, pw - 28f, 28f), Enabled ? "PvP Local: ACTIVADO" : "PvP Local: DESACTIVADO"))
		{
			PvpConfig.Enabled.Value = !Enabled;
		}
		row += 36f;

		GUI.Label(new Rect(px + 14f, row + 4f, 120f, 24f), "Luchador P2:");
		if (GUI.Button(new Rect(px + 130f, row, 32f, 26f), "<")) CycleP2(-1);
		GUI.Label(new Rect(px + 168f, row + 4f, 134f, 24f), P2FighterChoice.Name);
		if (GUI.Button(new Rect(px + 310f, row, 32f, 26f), ">")) CycleP2(1);
		row += 34f;

		GUI.Label(new Rect(px + 14f, row + 4f, 140f, 24f), $"Máscaras P1: {PvpConfig.P1Masks.Value}");
		if (GUI.Button(new Rect(px + 160f, row, 32f, 24f), "-")) PvpConfig.P1Masks.Value = Mathf.Max(1, PvpConfig.P1Masks.Value - 1);
		if (GUI.Button(new Rect(px + 196f, row, 32f, 24f), "+")) PvpConfig.P1Masks.Value = Mathf.Min(30, PvpConfig.P1Masks.Value + 1);
		row += 30f;

		GUI.Label(new Rect(px + 14f, row + 4f, 140f, 24f), $"Máscaras P2: {PvpConfig.P2Masks.Value}");
		if (GUI.Button(new Rect(px + 160f, row, 32f, 24f), "-")) PvpConfig.P2Masks.Value = Mathf.Max(1, PvpConfig.P2Masks.Value - 1);
		if (GUI.Button(new Rect(px + 196f, row, 32f, 24f), "+")) PvpConfig.P2Masks.Value = Mathf.Min(30, PvpConfig.P2Masks.Value + 1);
		row += 32f;

		if (GUI.Button(new Rect(px + 14f, row, pw - 28f, 26f), PvpConfig.InfiniteSilk.Value ? "Seda infinita: SÍ" : "Seda infinita: NO"))
		{
			PvpConfig.InfiniteSilk.Value = !PvpConfig.InfiniteSilk.Value;
		}
		row += 34f;

		GUI.Label(new Rect(px + 14f, row, pw - 28f, 40f), $"Entrada P2: {p2Input.DeviceLabel}");
		row += 42f;

		if (GUI.Button(new Rect(px + 14f, row, pw - 28f, 34f), "Iniciar duelo PvP ahora (F9)"))
		{
			PvpConfig.Enabled.Value = true;
			panelOpen = false;
			if (Game.CanTravel())
			{
				game.StartCoroutine(game.Begin());
			}
			else
			{
				Note.Say("Ponte de pie en la sala de espera para iniciar el duelo.", 3f);
			}
		}
	}
}
