using GlobalEnums;
using HarmonyLib;
using UnityEngine;

namespace CrossBosses;

internal sealed class PvpHurtbox : MonoBehaviour
{
	public PvpFighter Owner = null!;
}

[HarmonyPatch(typeof(HealthManager), "OnStart")]
internal static class PvpHurtboxOnStartPatch
{
	private static bool Prefix(HealthManager __instance)
	{
		if (__instance != null && __instance.GetComponent<PvpHurtbox>() != null)
		{
			return false;
		}
		return true;
	}
}

[HarmonyPatch(typeof(HealthManager), "Hit")]
internal static class PvpHurtboxPatch
{
	private static bool Prefix(HealthManager __instance, HitInstance hitInstance)
	{
		if (!__instance)
		{
			return true;
		}
		PvpHurtbox hurtbox = __instance.GetComponent<PvpHurtbox>();
		if (!hurtbox || !hurtbox.Owner)
		{
			return true;
		}
		if (hitInstance.Source != null && hitInstance.Source.transform.IsChildOf(hurtbox.Owner.transform))
		{
			return false;
		}
		if (PvpManager.Coop)
		{
			return false;
		}
		__instance.hp = 99999;
		hurtbox.Owner.TakeHit(hitInstance.Source, hitInstance.Direction);
		return false;
	}
}

[HarmonyPatch(typeof(HeroController), "TakeDamage")]
internal static class CoopNoFriendlyFirePatch
{
	private static bool Prefix(GameObject go)
	{
		if (!PvpManager.Coop || !PvpManager.InMatch || go == null)
		{
			return true;
		}
		if (PvpManager.P2 != null && go.transform.IsChildOf(PvpManager.P2.transform))
		{
			return false;
		}
		if (go.GetComponentInParent<PvpMark>() != null
			|| go.GetComponentInParent<PvpFighter>() != null
			|| go.GetComponentInParent<HeroHit>() != null
			|| go.GetComponentInParent<AllyHit>() != null
			|| go.GetComponentInParent<AllyGuide>() != null
			|| go.GetComponentInParent<Shot>() != null
			|| go.GetComponentInParent<Shell>() != null)
		{
			return false;
		}
		return true;
	}
}

internal sealed class PvpFighter : MonoBehaviour
{
	public Shell Shell = null!;
	public Fighter Fighter = null!;
	public PvpInput Input = null!;
	public ArenaSpace Space;

	public int MaxMasks { get; private set; }
	public int Masks { get; private set; }
	public int Silk { get; private set; }
	public int MaxSilk => 18;
	public bool Dead { get; private set; }
	public string PvpClipHint { get; private set; } = "";
	public bool ShouldRenderSprite => Dead || Time.time >= invulnUntil || Time.time < recoilFreezeUntil || ((int)(Time.time * 16f) % 2 == 0);

	private float invulnUntil;
	private float recoilFreezeUntil;
	private float hitstunUntil;
	private float attackCooldownUntil;
	private float dashUntil;
	private float dashCooldownUntil;
	private float bindUntil;
	private int dashDir = 1;
	private bool airJumpAvailable = true;
	private bool wasOnGround = true;
	private float airPeakY;
	private GameObject? hurtboxObj;

	private const int TerrainMask = 256;

	private Vector3 CenterPos
	{
		get
		{
			float h = Shell != null ? (Shell.From.Whole + 1.0f) : 1.0f;
			return transform.position + new Vector3(0f, h * 0.5f, 0f);
		}
	}

	private Vector3 FeetPos => Shell != null ? (Vector3)Shell.PvpFeet : transform.position;

	public void Setup(Shell shell, Fighter fighter, PvpInput input, ArenaSpace space)
	{
		Shell = shell;
		Fighter = fighter;
		Input = input;
		Space = space;
		MaxMasks = Mathf.Max(1, PvpConfig.P2Masks.Value);
		Masks = MaxMasks;
		Silk = 9;
		Dead = false;
		PvpClipHint = "";
		wasOnGround = true;
		airPeakY = transform.position.y;

		foreach (DamageHero dh in GetComponentsInChildren<DamageHero>(true))
		{
			dh.damageDealt = 0;
			dh.enabled = false;
		}
		CreateHurtbox();
		Shell.PvpReveal();
	}

	private void CreateHurtbox()
	{
		hurtboxObj = new GameObject("PvpHurtbox");
		hurtboxObj.layer = PvpManager.Coop ? 2 : 11; // Ignore Raycast in co-op so P1 cannot hit P2; Enemies layer in PvP
		hurtboxObj.transform.SetParent(transform, false);
		float full = Mathf.Max(0.25f, Shell.From.Full);
		hurtboxObj.transform.localPosition = new Vector3(0f, (Shell.From.Whole + 1.15f) / full, 0f);

		BoxCollider2D col = hurtboxObj.AddComponent<BoxCollider2D>();
		col.isTrigger = true;
		col.size = new Vector2(1.1f / full, 2.3f / full);

		HealthManager hm = hurtboxObj.AddComponent<HealthManager>();
		hm.hp = 99999;

		PvpHurtbox hb = hurtboxObj.AddComponent<PvpHurtbox>();
		hb.Owner = this;
	}

	private static void SpawnHeroVfx(GameObject? prefab, Vector3 pos, float facingDir = 0f, float autoDestroy = 1.8f)
	{
		if (prefab == null) return;
		try
		{
			GameObject fx = Instantiate(prefab, pos, Quaternion.identity);
			if (facingDir != 0f)
			{
				Vector3 ls = fx.transform.localScale;
				fx.transform.localScale = new Vector3(Mathf.Abs(ls.x) * (facingDir < 0f ? -1f : 1f), ls.y, ls.z);
			}
			fx.SetActive(true);
			foreach (ParticleSystem ps in fx.GetComponentsInChildren<ParticleSystem>(true))
			{
				ps.Play(true);
			}
			foreach (tk2dSpriteAnimator anim in fx.GetComponentsInChildren<tk2dSpriteAnimator>(true))
			{
				if (anim.DefaultClip != null) anim.PlayFromFrame(anim.DefaultClip, 0);
			}
			Destroy(fx, autoDestroy);
		}
		catch
		{
		}
	}

	private static void PlayHeroSound(HeroSounds sound)
	{
		try
		{
			HeroController hc = HeroController.SilentInstance;
			if (!hc) return;
			HeroAudioController audio = hc.GetComponent<HeroAudioController>();
			if ((bool)audio) audio.PlaySound(sound);
		}
		catch
		{
		}
	}

	private void TriggerWhiteFlash(bool heal = false)
	{
		try
		{
			SpriteFlash sf = GetComponent<SpriteFlash>();
			if ((bool)sf)
			{
				if (heal) sf.flashFocusHeal();
				else sf.flashWhiteQuick();
			}
		}
		catch
		{
		}
		Shell?.Flash();
	}

	public bool PaySilk(int cost)
	{
		if (PvpConfig.InfiniteSilk.Value || cost <= 0)
		{
			return true;
		}
		if (Silk >= cost)
		{
			Silk -= cost;
			return true;
		}
		return false;
	}

	public void AddSilk(int amount)
	{
		Silk = Mathf.Min(MaxSilk, Silk + amount);
	}

	public void TakeHit(GameObject? source, float direction, int damageOverride = -1)
	{
		if (Dead || Time.time < invulnUntil || PvpManager.MatchEnded)
		{
			return;
		}
		int dmg = PvpManager.Coop
			? Mathf.Clamp(damageOverride > 0 ? damageOverride : 1, 1, 2)
			: Mathf.Max(1, PvpConfig.DamagePerHit.Value);
		Masks = Mathf.Max(0, Masks - dmg);
		recoilFreezeUntil = Time.time + 0.08f;
		hitstunUntil = Time.time + 0.24f;
		invulnUntil = Time.time + (PvpManager.Coop ? 1.3f : 0.55f);
		dashUntil = 0f;
		bindUntil = 0f;

		if (Shell.Moving)
		{
			Shell.RunPvpStop();
		}

		float pushDir = 0f;
		if (source != null)
		{
			pushDir = Mathf.Sign(transform.position.x - source.transform.position.x);
		}
		if (pushDir == 0f)
		{
			pushDir = (direction > 90f && direction < 270f) ? -1f : 1f;
		}

		HeroControllerStates s = Shell.PvpState;
		s.dashing = false;
		s.recoilFrozen = true;
		s.recoiling = true;
		s.invulnerable = true;
		PvpClipHint = "Recoil";

		Shell.PvpSpeed(pushDir * 13.5f, 8.5f);
		TriggerWhiteFlash(heal: false);

		HeroController hc = HeroController.SilentInstance;
		if ((bool)hc)
		{
			GameObject? hitFx = (dmg >= 2 && hc.takeHitDoubleEffectPrefab != null)
				? hc.takeHitDoubleEffectPrefab
				: hc.takeHitSingleEffectPrefab;
			SpawnHeroVfx(hitFx, CenterPos, pushDir, 1.5f);
			if (!PvpManager.Coop)
			{
				hc.AddSilk(1, false);
			}
		}

		PlayHeroSound(HeroSounds.TAKE_HIT);
		Shell.PvpCry();

		try
		{
			GameManager.SilentInstance?.FreezeMoment(FreezeMomentTypes.HeroDamageShort);
		}
		catch
		{
		}

		if (Masks <= 0)
		{
			Dead = true;
			s.dead = true;
			PvpClipHint = "Death";
			Shell.PvpSpeed(pushDir * 9f, 6f);
			if (hurtboxObj != null) hurtboxObj.SetActive(false);
			if ((bool)hc)
			{
				SpawnHeroVfx(hc.takeHitDoubleEffectPrefab ?? hc.takeHitSingleEffectPrefab, CenterPos, 0f, 1.8f);
				hc.deathAudioTable?.SpawnAndPlayOneShot(CenterPos);
			}
			if (PvpManager.Coop)
			{
				foreach (Renderer rend in GetComponentsInChildren<Renderer>(true))
				{
					if (rend != null) rend.enabled = false;
				}
			}
			PvpManager.OnPlayer2Defeated();
		}
	}

	public void TickShell()
	{
		if (!Shell || !Shell.PvpBody)
		{
			return;
		}

		HeroControllerStates s = Shell.PvpState;
		s.dead = Dead;
		s.invulnerable = Time.time < invulnUntil;
		s.recoilFrozen = Time.time < recoilFreezeUntil;
		s.recoiling = Time.time < hitstunUntil;

		if (Dead || PvpManager.MatchEnded || GameManager.instance.isPaused)
		{
			Shell.PvpSpeed(0f, Shell.PvpBody.linearVelocity.y);
			return;
		}

		Input.Poll();

		Rigidbody2D body = Shell.PvpBody;
		Vector2 feet = Shell.PvpFeet;
		bool grounded = body.linearVelocity.y < 0.5f && (bool)Physics2D.OverlapBox(feet + Vector2.down * 0.28f, new Vector2(0.6f, 0.14f), 0f, TerrainMask);
		s.onGround = grounded;

		HeroController hc = HeroController.SilentInstance;
		if (grounded)
		{
			airJumpAvailable = true;
			if (!wasOnGround)
			{
				bool hardLand = (airPeakY - transform.position.y) > 9f;
				if ((bool)hc)
				{
					SpawnHeroVfx(hardLand ? (hc.hardLandingEffectPrefab ?? hc.softLandingEffectPrefab) : hc.softLandingEffectPrefab, FeetPos, 0f, 1.2f);
				}
				if (!Shell.PvpSound("Land"))
				{
					PlayHeroSound(hardLand ? HeroSounds.HARD_LANDING : HeroSounds.SOFT_LANDING);
				}
			}
			airPeakY = transform.position.y;
		}
		else
		{
			if (transform.position.y > airPeakY) airPeakY = transform.position.y;
		}
		wasOnGround = grounded;

		ClampToArena();

		if (Time.time < hitstunUntil)
		{
			s.dashing = false;
			PvpClipHint = "Recoil";
			return;
		}

		if (Time.time < bindUntil)
		{
			s.dashing = false;
			PvpClipHint = s.onGround ? "BindCharge Ground" : "BindCharge Air";
			return;
		}

		// Active dash
		if (Time.time < dashUntil)
		{
			s.dashing = true;
			PvpClipHint = s.onGround ? "Dash" : "Air Dash";
			body.gravityScale = 0f;
			Shell.PvpSpeed(dashDir * 27f, 0f);
			return;
		}
		else if (s.dashing)
		{
			s.dashing = false;
			PvpClipHint = "";
			if (!Shell.PvpHolding)
			{
				body.gravityScale = 0.79f;
			}
		}

		PvpClipHint = "";

		// If a fighter skill coroutine is currently controlling the body, don't override physics
		if (Shell.Moving)
		{
			return;
		}

		body.gravityScale = 0.79f;

		// Horizontal movement
		float moveX = Input.MoveX;
		float moveSpeed = Mathf.Clamp(Shell.PvpPace > 1f ? Shell.PvpPace : 10.5f, 8.5f, 13.5f);
		if (Mathf.Abs(moveX) > 0.1f)
		{
			Shell.PvpFace(moveX);
			Shell.PvpSpeed(moveX * moveSpeed, body.linearVelocity.y);
		}
		else
		{
			Shell.PvpSpeed(0f, body.linearVelocity.y);
		}

		// Jump & double jump
		if (Input.ConsumeJump())
		{
			if (s.onGround)
			{
				Shell.PvpSpeed(body.linearVelocity.x, 19.5f);
				s.onGround = false;
				wasOnGround = false;
				if ((bool)hc) SpawnHeroVfx(hc.jumpEffectPrefab != null ? hc.jumpEffectPrefab.gameObject : null, FeetPos, 0f, 1.2f);
				if (!Shell.PvpSound("Jump")) PlayHeroSound(HeroSounds.JUMP);
			}
			else if (airJumpAvailable)
			{
				airJumpAvailable = false;
				Shell.PvpSpeed(body.linearVelocity.x, 17.5f);
				if ((bool)hc)
				{
					SpawnHeroVfx(hc.doubleJumpEffectPrefab != null ? hc.doubleJumpEffectPrefab : (hc.jumpEffectPrefab != null ? hc.jumpEffectPrefab.gameObject : null), FeetPos, 0f, 1.2f);
					if (hc.doubleJumpClip != null) AudioSource.PlayClipAtPoint(hc.doubleJumpClip, CenterPos, 0.85f);
					else PlayHeroSound(HeroSounds.JUMP);
				}
			}
		}
		else if (Input.JumpReleased && body.linearVelocity.y > 6f)
		{
			Shell.PvpSpeed(body.linearVelocity.x, body.linearVelocity.y * 0.48f);
		}

		// Dash
		if (Time.time >= dashCooldownUntil && Input.ConsumeDash())
		{
			dashDir = Mathf.Abs(moveX) > 0.1f ? (moveX > 0f ? 1 : -1) : (s.facingRight ? 1 : -1);
			Shell.PvpFace(dashDir);
			dashUntil = Time.time + 0.16f;
			dashCooldownUntil = Time.time + 0.55f;
			s.dashing = true;
			PvpClipHint = s.onGround ? "Dash" : "Air Dash";
			body.gravityScale = 0f;
			Shell.PvpSpeed(dashDir * 27f, 0f);

			if ((bool)hc)
			{
				SpawnHeroVfx(hc.dashBurstPrefab, CenterPos, dashDir, 1.2f);
				if (!s.onGround && hc.airDashEffect != null)
				{
					SpawnHeroVfx(hc.airDashEffect, CenterPos, dashDir, 1.2f);
				}
				else if (hc.dashParticles != null)
				{
					SpawnHeroVfx(hc.dashParticles.gameObject, CenterPos, dashDir, 1.2f);
				}
			}
			if (!Shell.PvpSound("Evade") && !Shell.PvpSound("Dash"))
			{
				PlayHeroSound(HeroSounds.DASH);
			}
			return;
		}

		// Bind / Heal (Soul fighters: 3 soul -> 1 mask Focus; Silk fighters: 9 silk -> 3 masks Bind)
		bool isSilk = (Fighter != null && Fighter.Soul == "Silk") || (Shell != null && (Shell.Threads || Shell.Binds));
		int healCost = isSilk ? 9 : 3;
		int healAmt = isSilk ? 3 : 1;
		if ((s.onGround || isSilk) && Masks < MaxMasks && Input.ConsumeBind() && PaySilk(healCost))
		{
			Masks = Mathf.Min(MaxMasks, Masks + healAmt);
			bindUntil = Time.time + (isSilk ? 0.55f : 0.45f);
			PvpClipHint = "BindCharge Ground";
			Shell.PvpSpeed(0f, 0f);
			TriggerWhiteFlash(heal: true);
			if ((bool)hc)
			{
				SpawnHeroVfx(hc.canBindEffect, CenterPos, 0f, 1.6f);
			}
			Shell.PvpSound("Bind");
			return;
		}

		// Skills (QuickSkill / SilkSkill via fighter's own Skills() -> Pick())
		try
		{
			Shell.RunPvpSkills();
			if (Shell.Moving)
			{
				return;
			}
		}
		catch (System.Exception ex)
		{
			Game.Log.LogWarning($"[LocalPvP] P2 ({Fighter.Name}) skill error: {ex.Message}");
		}

		// Basic Attack
		if (Time.time >= attackCooldownUntil && Input.ConsumeAttack())
		{
			AttackDirection dir = AttackDirection.normal;
			if (Input.Up) dir = AttackDirection.upward;
			else if (Input.Down && !s.onGround) dir = AttackDirection.downward;
			attackCooldownUntil = Time.time + 0.28f;
			try
			{
				Shell.RunPvpAttack(dir);
			}
			catch (System.Exception ex)
			{
				Game.Log.LogWarning($"[LocalPvP] P2 ({Fighter.Name}) attack error: {ex.Message}");
			}
		}
	}

	private void ClampToArena()
	{
		Vector3 pos = transform.position;
		bool changed = false;
		if (Space.Right - Space.Left >= 6f)
		{
			float minX = Space.Left + 1.0f;
			float maxX = Space.Right - 1.0f;
			if (pos.x < minX) { pos.x = minX; changed = true; }
			if (pos.x > maxX) { pos.x = maxX; changed = true; }
		}
		if (pos.y < Space.Floor - 8f)
		{
			pos.y = Space.Floor + 3f;
			Shell.PvpSpeed(0f, 0f);
			changed = true;
		}
		if (changed)
		{
			transform.position = pos;
		}
	}

	private void OnDestroy()
	{
		if (hurtboxObj != null)
		{
			Destroy(hurtboxObj);
		}
	}

	public void CheckBossContact()
	{
		if (Dead || !PvpManager.Coop || hurtboxObj == null || Time.time < invulnUntil || PvpManager.MatchEnded)
		{
			return;
		}
		Collider2D box = hurtboxObj.GetComponent<Collider2D>();
		if (box == null)
		{
			return;
		}
		HeroController? hc = HeroController.SilentInstance;
		Collider2D[] hits = Physics2D.OverlapBoxAll(box.bounds.center, box.bounds.size, 0f);
		foreach (Collider2D hit in hits)
		{
			if (hit == null || !hit.enabled || !hit.gameObject.activeInHierarchy) continue;
			if (hit.transform.IsChildOf(transform) || hit.GetComponentInParent<PvpMark>() != null) continue;
			if (hc != null && hit.transform.IsChildOf(hc.transform)) continue;
			if (hit.GetComponent<HeroHit>() != null || hit.GetComponentInParent<HeroHit>() != null) continue;
			if (hit.GetComponent<AllyHit>() != null || hit.GetComponentInParent<AllyHit>() != null) continue;
			DamageHero damager = hit.GetComponent<DamageHero>() ?? hit.GetComponentInParent<DamageHero>();
			if (damager != null && damager.isActiveAndEnabled && damager.damageDealt > 0)
			{
				if (damager.transform.IsChildOf(transform) || damager.GetComponentInParent<PvpMark>() != null || damager.GetComponentInParent<AllyGuide>() != null) continue;
				if (hc != null && damager.transform.IsChildOf(hc.transform)) continue;
				TakeHit(damager.gameObject, 0f, damager.damageDealt);
				return;
			}
		}
	}

}
