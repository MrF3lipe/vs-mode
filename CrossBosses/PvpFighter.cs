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
		__instance.hp = 99999;
		hurtbox.Owner.TakeHit(hitInstance.Source, hitInstance.Direction);
		return false;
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
	public bool ShouldRenderSprite => Dead || Time.time >= invulnUntil || ((int)(Time.time * 16f) % 2 == 0);

	private float invulnUntil;
	private float hitstunUntil;
	private float attackCooldownUntil;
	private float dashUntil;
	private float dashCooldownUntil;
	private float bindUntil;
	private int dashDir = 1;
	private bool airJumpAvailable = true;
	private GameObject? hurtboxObj;
	private MeshRenderer? meshRenderer;

	private const int TerrainMask = 256;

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
		meshRenderer = GetComponent<MeshRenderer>();

		CreateHurtbox();
		Shell.PvpReveal();
	}

	private void CreateHurtbox()
	{
		hurtboxObj = new GameObject("PvpHurtbox");
		hurtboxObj.layer = 11; // Enemies layer so P1's needle & HeroHit detect P2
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

	public void TakeHit(GameObject? source, float direction)
	{
		if (Dead || Time.time < invulnUntil || PvpManager.MatchEnded)
		{
			return;
		}
		int dmg = Mathf.Max(1, PvpConfig.DamagePerHit.Value);
		Masks = Mathf.Max(0, Masks - dmg);
		invulnUntil = Time.time + 0.45f;
		hitstunUntil = Time.time + 0.16f;
		dashUntil = 0f;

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
		Shell.PvpSpeed(pushDir * 11f, 7f);
		Shell.Flash();

		if (HeroController.instance != null)
		{
			HeroController.instance.AddSilk(1, false);
		}

		if (Masks <= 0)
		{
			Dead = true;
			Shell.PvpSpeed(pushDir * 8f, 5f);
			PvpManager.OnPlayer2Defeated();
		}
	}

	public void TickShell()
	{
		if (!Shell || !Shell.PvpBody)
		{
			return;
		}



		if (Dead || PvpManager.MatchEnded || GameManager.instance.isPaused)
		{
			Shell.PvpSpeed(0f, Shell.PvpBody.linearVelocity.y);
			return;
		}

		Input.Poll();

		Rigidbody2D body = Shell.PvpBody;
		HeroControllerStates s = Shell.PvpState;
		Vector2 feet = Shell.PvpFeet;
		s.onGround = body.linearVelocity.y < 0.5f && (bool)Physics2D.OverlapBox(feet + Vector2.down * 0.28f, new Vector2(0.6f, 0.14f), 0f, TerrainMask);
		if (s.onGround)
		{
			airJumpAvailable = true;
		}

		ClampToArena();

		if (Time.time < hitstunUntil || Time.time < bindUntil)
		{
			s.dashing = false;
			return;
		}

		// Active dash
		if (Time.time < dashUntil)
		{
			s.dashing = true;
			body.gravityScale = 0f;
			Shell.PvpSpeed(dashDir * 27f, 0f);
			return;
		}
		else if (s.dashing)
		{
			s.dashing = false;
			if (!Shell.PvpHolding)
			{
				body.gravityScale = 0.79f;
			}
		}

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
			}
			else if (airJumpAvailable)
			{
				airJumpAvailable = false;
				Shell.PvpSpeed(body.linearVelocity.x, 17.5f);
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
			body.gravityScale = 0f;
			Shell.PvpSpeed(dashDir * 27f, 0f);
			return;
		}

		// Bind / Heal
		if (s.onGround && Masks < MaxMasks && Input.ConsumeBind() && PaySilk(9))
		{
			Masks = Mathf.Min(MaxMasks, Masks + 2);
			bindUntil = Time.time + 0.45f;
			Shell.PvpSpeed(0f, 0f);
			Shell.Flash();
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
}
