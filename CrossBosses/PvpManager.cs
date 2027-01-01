using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GlobalEnums;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CrossBosses;

internal static class PvpManager
{
	private static Game game = null!;
	private static readonly PvpInput p2Input = new PvpInput();
	private static List<Fighter> playableP2 = new List<Fighter>();
	private static int p2Index;
	private static float p1LastHitTime = -10f;
	private static ArenaSpace currentSpace;
	private static Coroutine? endRoutine;

	public static bool Enabled { get; private set; }

	public static bool Coop { get; private set; }

	public static bool Duel => Enabled && !Coop;
	public static PvpFighter? P2 { get; private set; }
	public static bool InMatch { get; private set; }
	public static bool MatchEnded { get; private set; }
	public static bool P1Won { get; private set; }
	public static bool P1Down { get; private set; }
	public static string WinnerTitle { get; private set; } = "";
	public static string WinnerSub { get; private set; } = "";
	public static float EndedAt { get; private set; } = -99f;
	public static bool VictoryAsks { get; private set; }
	public static int VictoryPick { get; private set; }
	public static float VictoryLeft { get; private set; }
	public static float P2HealthTrail { get; private set; } = 1f;

	public static string MenuControlsHint => p2Input.MenuControlsHint;

	public static IReadOnlyList<Fighter> PlayableP2List
	{
		get
		{
			EnsureList();
			return playableP2;
		}
	}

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
		Enabled = false;
		EnsureList();
		SyncIndexFromConfig();
	}

	public static void SetTwoPlayers(bool on, bool coop = false)
	{
		Enabled = on;
		Coop = on && coop;
		if (on)
		{
			EnsureList();
			p2Input.AcquireDevice();
		}
		else
		{
			p2Input.ReleaseDevice();
		}
	}

	public static void SetP2Fighter(Fighter f)
	{
		EnsureList();
		int idx = playableP2.IndexOf(f);
		if (idx >= 0)
		{
			p2Index = idx;
			PvpConfig.P2Fighter.Value = f.Key;
		}
	}

	public static void BeginP2Menu()
	{
		p2Input.AcquireDevice();
		p2Input.ResetMenu();
	}

	public static void PollP2Menu(bool quiet, out int x, out int y, out bool yes, out bool no, out bool lot)
	{
		p2Input.PollMenu(quiet, out x, out y, out yes, out no, out lot);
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
		if (idx < 0)
		{
			idx = playableP2.IndexOf(Fighters.Lace);
		}
		p2Index = (idx >= 0) ? idx : 0;
	}

	public static void Update()
	{
		PvpBindings.ApplyP1IfNeeded();
		PvpHud.EnsureCreated();
		if (!InMatch)
		{
			return;
		}

		if (P2 != null)
		{
			float ratio = (P2.MaxMasks > 0) ? ((float)P2.Masks / P2.MaxMasks) : 0f;
			P2HealthTrail = (ratio > P2HealthTrail)
				? ratio
				: Mathf.MoveTowards(P2HealthTrail, ratio, Time.deltaTime * (0.12f + (P2HealthTrail - ratio) * 1.1f));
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
			bool p1Fallen = P1Down || Defeat.Now || HeroController.instance.cState.dead || (PlayerData.instance != null && PlayerData.instance.health <= 0);
			if (p1Fallen)
			{
				if (!Coop)
				{
					OnPlayer1Defeated();
				}
				else if (P2 == null || P2.Dead)
				{
					OnCoopBothDefeated();
				}
				else if (!P1Down)
				{
					OnPlayer1DownInCoop();
				}
			}
		}
		if (Coop && InMatch && !MatchEnded)
		{
			PvpManager.AimBosses();
			if (P2 != null)
			{
				P2.CheckBossContact();
			}
		}

		if (HeroController.instance != null && P2 != null)
		{
			if (Coop && P1Down && !P2.Dead)
			{
				PvpCamera.LateUpdate(P2.transform, P2.transform, currentSpace);
			}
			else if (Coop && P2.Dead && !P1Down)
			{
				PvpCamera.LateUpdate(HeroController.instance.transform, HeroController.instance.transform, currentSpace);
			}
			else
			{
				PvpCamera.LateUpdate(HeroController.instance.transform, P2.transform, currentSpace);
			}
		}
	}

	public static List<HealthManager> AllyTargets(List<HealthManager> bosses)
	{
		List<HealthManager> list = new List<HealthManager>();
		if (bosses != null)
		{
			list.AddRange(bosses);
		}
		if (Duel && P2 != null)
		{
			HealthManager? hm = P2.GetComponentInChildren<PvpHurtbox>()?.GetComponent<HealthManager>();
			if (hm != null)
			{
				list.Add(hm);
			}
		}
		return list;
	}

	public static void OnArenaArrived(string room, ArenaSpace space)
	{
		if (!Enabled)
		{
			return;
		}
		StopEndRoutine();
		CleanupP2();
		PvpHud.Reset();
		currentSpace = space;
		InMatch = true;
		MatchEnded = false;
		P1Won = false;
		P1Down = false;
		VictoryAsks = false;
		VictoryPick = 0;
		VictoryLeft = 10f;
		WinnerTitle = "";
		WinnerSub = "";
		EndedAt = -99f;
		P2HealthTrail = 1f;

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

	private static IEnumerator SpawnWhenReady(string room, ArenaSpace space)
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
		Scene arena = SceneManager.GetSceneByName(room);
		if (arena.IsValid() && arena.isLoaded)
		{
			SceneManager.MoveGameObjectToScene(go, arena);
		}
		Shell shell = go.GetComponent<Shell>();
		PvpFighter pf = go.AddComponent<PvpFighter>();
		shell.PvpOwner = pf;
		PvpSides.Mark(go, pf);
		pf.Setup(shell, f2, p2Input, space);
		go.SetActive(true);
		shell.PvpReveal();
		PvpHud.Reset();
		foreach (Renderer renderer in go.GetComponentsInChildren<Renderer>(true))
		{
			if (renderer != null && renderer.gameObject.activeSelf)
			{
				renderer.enabled = true;
			}
		}
		P2 = pf;
		P2HealthTrail = 1f;
		Renderer? skin = go.GetComponent<Renderer>();
		Game.Log.LogInfo($"[LocalPvP] Spawned P2 {f2.Name} at {(Vector2)go.transform.position} (wanted {p2x:F1}, floor {space.Floor:F1}) scene {go.scene.name} active {go.activeInHierarchy} renderer {(skin != null && skin.enabled)} masks {pf.MaxMasks}.");
	}

	private static bool HasFloor(float x, float floor)
	{
		RaycastHit2D hit = Physics2D.Raycast(new Vector2(x, floor + 2f), Vector2.down, 5f, 256);
		return hit && Mathf.Abs(hit.point.y - floor) < 1.2f;
	}

	public static void OnArenaLeft()
	{
		StopEndRoutine();
		RestoreP1AfterCoop();
		InMatch = false;
		MatchEnded = false;
		P1Won = false;
		P1Down = false;
		VictoryAsks = false;
		WinnerTitle = "";
		WinnerSub = "";
		CleanupP2();
		PvpCamera.Restore();
		if (!Enabled)
		{
			p2Input.ReleaseDevice();
		}
	}

	private static void StopEndRoutine()
	{
		if (endRoutine != null && game != null)
		{
			game.StopCoroutine(endRoutine);
			endRoutine = null;
		}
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
		if (Coop || !InMatch || MatchEnded || HeroController.instance == null)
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
		if (Coop)
		{
			bool p1Down = P1Down || Defeat.Now || (HeroController.instance != null && HeroController.instance.cState.dead) || (PlayerData.instance != null && PlayerData.instance.health <= 0);
			if (!p1Down)
			{
				Game.Log.LogInfo("[LocalPvP] Co-op: P2 fell, P1 still fighting.");
				return;
			}
			OnCoopBothDefeated();
			return;
		}
		MatchEnded = true;
		P1Won = !Coop;
		string p1Name = Fighters.Now.Name;
		string p2Name = P2 != null ? P2.Fighter.Name : P2FighterChoice.Name;
		WinnerTitle = Coop ? "Derrota" : "¡Gana Jugador 1!";
		WinnerSub = $"{p1Name} vence a {p2Name}";
		EndedAt = Time.unscaledTime;
		Game.Log.LogInfo($"[LocalPvP] {WinnerTitle} ({WinnerSub})");
		StopEndRoutine();
		endRoutine = game.StartCoroutine(P1VictoryRoutine());
	}

	public static void OnPlayer1Defeated()
	{
		if (MatchEnded)
		{
			return;
		}
		MatchEnded = true;
		P1Won = false;
		string p1Name = Fighters.Now.Name;
		string p2Name = P2 != null ? P2.Fighter.Name : P2FighterChoice.Name;
		WinnerTitle = "¡Gana Jugador 2!";
		WinnerSub = $"{p2Name} vence a {p1Name}";
		EndedAt = Time.unscaledTime;
		Game.Log.LogInfo($"[LocalPvP] {WinnerTitle} ({WinnerSub})");
	}

	private static IEnumerator P1VictoryRoutine()
	{
		GameManager? gm = GameManager.SilentInstance;
		PlayerData? pd = PlayerData.instance;
		bool prevPause = pd != null && pd.disablePause;
		bool prevInv = pd != null && pd.disableInventory;
		if (pd != null)
		{
			pd.disablePause = true;
			pd.disableInventory = true;
		}

		try
		{
			if (gm != null)
			{
				gm.StartCoroutine(gm.FreezeMoment(0f, 0.35f, 0.8f, 0.08f));
			}
			if (GameCameras.instance != null && GameCameras.instance.cameraShakeFSM != null)
			{
				GameCameras.instance.cameraShakeFSM.SendEvent("BigShake");
			}
			game.Music.Silence();
		}
		catch
		{
		}

		float told = Time.unscaledTime;
		VictoryPick = 0;
		VictoryLeft = 10f;
		VictoryAsks = true;
		p2Input.ResetMenu();

		while (InMatch && !game.Leaving && (gm == null || !gm.IsInSceneTransition))
		{
			float elapsed = Time.unscaledTime - told;
			VictoryLeft = 10f - elapsed;
			bool quiet = elapsed < 0.75f;
			Pad.Look(quiet);
			p2Input.PollMenu(quiet, out int p2x, out _, out bool p2yes, out bool p2no, out _);

			if (!quiet)
			{
				if (Pad.X != 0 || p2x != 0)
				{
					VictoryPick = 1 - VictoryPick;
					Paint.SoundMove();
				}
				if (Pad.Yes || p2yes)
				{
					Paint.SoundYes();
					break;
				}
				if (Pad.No || p2no)
				{
					VictoryPick = 1;
					Paint.SoundNo();
					break;
				}
			}

			if (elapsed > 10f)
			{
				break;
			}
			yield return null;
		}

		VictoryAsks = false;
		if (pd != null)
		{
			pd.disablePause = prevPause;
			pd.disableInventory = prevInv;
		}
		endRoutine = null;
		if (InMatch && !game.Leaving)
		{
			game.LeaveFight(same: VictoryPick == 0);
		}
	}

	private static Collider2D? disabledP1HeroBox;

	public static void OnPlayer1DownInCoop()
	{
		if (P1Down || !Coop || MatchEnded) return;
		P1Down = true;
		Game.Log.LogInfo("[LocalPvP] Co-op: P1 fell, P2 still fighting.");
		HeroController? hc = HeroController.SilentInstance;
		if (hc != null)
		{
			try
			{
				hc.cState.invulnerable = true;
				hc.RelinquishControl();
				Rigidbody2D? rb = hc.GetComponent<Rigidbody2D>();
				if (rb != null) rb.linearVelocity = Vector2.zero;
				HeroBox? hb = hc.GetComponentInChildren<HeroBox>(true);
				if (hb != null)
				{
					Collider2D? col = hb.GetComponent<Collider2D>();
					if (col != null) { disabledP1HeroBox = col; col.enabled = false; }
				}
				MeshRenderer? mr = hc.GetComponent<MeshRenderer>();
				if (mr != null) mr.enabled = false;
				if (Shell.Worn != null)
				{
					foreach (Renderer r in Shell.Worn.GetComponentsInChildren<Renderer>(true))
					{
						if (r != null) r.enabled = false;
					}
				}
			}
			catch (Exception ex)
			{
				Game.Log.LogWarning($"[LocalPvP] OnPlayer1DownInCoop error: {ex.Message}");
			}
		}
	}

	private static void RestoreP1AfterCoop()
	{
		if (!P1Down && disabledP1HeroBox == null) return;
		HeroController? hc = HeroController.SilentInstance;
		try
		{
			if (disabledP1HeroBox != null) { disabledP1HeroBox.enabled = true; disabledP1HeroBox = null; }
			if (hc != null)
			{
				hc.cState.invulnerable = false;
				hc.RegainControl();
				MeshRenderer? mr = hc.GetComponent<MeshRenderer>();
				if (mr != null && !Shell.Worn) mr.enabled = true;
				if (Shell.Worn != null)
				{
					foreach (Renderer r in Shell.Worn.GetComponentsInChildren<Renderer>(true))
					{
						if (r != null) r.enabled = true;
					}
				}
			}
		}
		catch {}
	}

	public static void OnCoopBothDefeated()
	{
		if (MatchEnded) return;
		MatchEnded = true;
		P1Won = false;
		WinnerTitle = "Derrota";
		WinnerSub = "Ambos jugadores han caído";
		EndedAt = Time.unscaledTime;
		Game.Log.LogInfo($"[LocalPvP] Co-op defeat ({WinnerSub})");
		StopEndRoutine();
		endRoutine = game.StartCoroutine(P1VictoryRoutine());
	}

	public static void OnCoopBossDefeated()
	{
		if (MatchEnded) return;
		MatchEnded = true;
		P1Won = true;
		string p1Name = Fighters.Now.Name;
		string p2Name = P2 != null ? P2.Fighter.Name : P2FighterChoice.Name;
		WinnerTitle = "¡Victoria!";
		WinnerSub = $"{p1Name} y {p2Name} vencen al jefe";
		EndedAt = Time.unscaledTime;
		Game.Log.LogInfo($"[LocalPvP] Co-op victory ({WinnerSub})");
		StopEndRoutine();
		endRoutine = game.StartCoroutine(P1VictoryRoutine());
	}

	private static float aimAt;

	internal static void AimBosses()
	{
		if (!Coop || P2 == null || HeroController.instance == null || Time.time < aimAt)
		{
			return;
		}
		aimAt = Time.time + 0.35f;
		bool p2Alive = !P2.Dead;
		bool p1Alive = !(P1Down || Defeat.Now || HeroController.instance.cState.dead || (PlayerData.instance != null && PlayerData.instance.health <= 0));
		foreach (HealthManager boss in UnityEngine.Object.FindObjectsByType<HealthManager>(FindObjectsSortMode.None))
		{
			if (boss == null || boss.GetComponent<PvpHurtbox>() != null || boss.hp <= 0)
			{
				continue;
			}
			GameObject pick = HeroController.instance.gameObject;
			if (p2Alive && !p1Alive)
			{
				pick = P2.gameObject;
			}
			else if (p2Alive && p1Alive)
			{
				float d1 = Vector2.Distance(boss.transform.position, HeroController.instance.transform.position);
				float d2 = Vector2.Distance(boss.transform.position, P2.transform.position);
				if (d2 < d1)
				{
					pick = P2.gameObject;
				}
			}
			foreach (PlayMakerFSM fsm in boss.GetComponents<PlayMakerFSM>())
			{
				HutongGames.PlayMaker.FsmGameObject heroObject = fsm.FsmVariables.FindFsmGameObject("Hero Object");
				if (heroObject != null)
				{
					heroObject.Value = pick;
				}
			}
		}
	}

}

