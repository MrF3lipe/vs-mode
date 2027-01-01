using InControl;
using UnityEngine;

namespace CrossBosses;

internal sealed class PvpInput
{
	private InputDevice? excludedDevice;
	private float attackBuffered = -10f;
	private float jumpBuffered = -10f;
	private float dashBuffered = -10f;
	private float quickSkillBuffered = -10f;
	private float skillBuffered = -10f;
	private float bindBuffered = -10f;

	private Vector2Int menuHeld;
	private float menuNext;

	private const float BufferWindow = 0.22f;

	public float MoveX { get; private set; }
	public bool Up { get; private set; }
	public bool Down { get; private set; }
	public bool JumpHeld { get; private set; }
	public bool JumpReleased { get; private set; }
	public bool AttackHeld { get; private set; }
	public bool QuickSkillHeld { get; private set; }
	public InputDevice? Device => excludedDevice;

	public bool HasController => excludedDevice != null && excludedDevice != InputDevice.Null && excludedDevice.IsAttached;

	public string MenuControlsHint
	{
		get
		{
			if (HasController && excludedDevice != null)
			{
				return $"P2 ({excludedDevice.Name}): Stick/Cruceta mover · A/X elegir · B volver · En pelea: A saltar, X atacar, B habilidad, RB/RT dash, Y curar";
			}
			return "P2 (Teclado o Mando): J/L/I/K mover · U o Shift der. elegir · En pelea: Shift der. saltar, U atacar, O dash, P hab., H hab. rápida, Y curar";
		}
	}

	public void AcquireDevice()
	{
		InputDevice? found = FindController();
		if (found == excludedDevice)
		{
			return;
		}
		ReleaseDevice();
		if (found != null)
		{
			excludedDevice = found;
			var actions = GameManager.instance?.inputHandler?.inputActions;
			if (actions != null && !actions.ExcludeDevices.Contains(found))
			{
				actions.ExcludeDevices.Add(found);
				Game.Log.LogInfo($"[LocalPvP] Assigned P2 controller '{found.Name}' and excluded it from P1 inputActions.");
			}
		}
	}

	public void ReleaseDevice()
	{
		if (excludedDevice != null)
		{
			var actions = GameManager.instance?.inputHandler?.inputActions;
			if (actions != null)
			{
				actions.ExcludeDevices.Remove(excludedDevice);
			}
			excludedDevice = null;
		}
		menuHeld = Vector2Int.zero;
	}

	public void ResetMenu()
	{
		menuHeld = Vector2Int.zero;
		menuNext = Time.unscaledTime + 0.25f;
	}

	private static InputDevice? FindController()
	{
		var devices = InputManager.Devices;
		if (devices == null || devices.Count == 0)
		{
			return null;
		}
		int idx = PvpConfig.P2DeviceIndex.Value;
		if (idx >= 0 && idx < devices.Count)
		{
			InputDevice d = devices[idx];
			if (d != null && d != InputDevice.Null && d.IsAttached)
			{
				return d;
			}
		}
		for (int i = 0; i < devices.Count; i++)
		{
			InputDevice d = devices[i];
			if (d != null && d != InputDevice.Null && d.IsAttached)
			{
				return d;
			}
		}
		return null;
	}

	public void PollMenu(bool quiet, out int x, out int y, out bool yes, out bool no, out bool lot)
	{
		AcquireDevice();
		x = 0;
		y = 0;
		yes = false;
		no = false;
		lot = false;

		InputDevice? d = excludedDevice;
		bool hasPad = d != null && d != InputDevice.Null && d.IsAttached;
		bool kb = PvpConfig.P2KeyboardFallback.Value;

		int dirX = 0;
		int dirY = 0;
		if (hasPad && d != null)
		{
			if (d.LeftStickX.Value > 0.45f || d.DPadRight.IsPressed) dirX = 1;
			else if (d.LeftStickX.Value < -0.45f || d.DPadLeft.IsPressed) dirX = -1;

			if (d.LeftStickY.Value < -0.45f || d.DPadDown.IsPressed) dirY = 1;
			else if (d.LeftStickY.Value > 0.45f || d.DPadUp.IsPressed) dirY = -1;
		}
		if (kb)
		{
			if (Input.GetKey(KeyCode.L) || Input.GetKey(KeyCode.Keypad6)) dirX = 1;
			else if (Input.GetKey(KeyCode.J) || Input.GetKey(KeyCode.Keypad4)) dirX = -1;

			if (Input.GetKey(KeyCode.K) || Input.GetKey(KeyCode.Keypad2)) dirY = 1;
			else if (Input.GetKey(KeyCode.I) || Input.GetKey(KeyCode.Keypad8)) dirY = -1;
		}

		Vector2Int v = new Vector2Int(dirX, dirY);
		if (v != menuHeld)
		{
			if (v.x != menuHeld.x) x = v.x;
			if (v.y != menuHeld.y) y = v.y;
			menuHeld = v;
			menuNext = Time.unscaledTime + 0.28f;
		}
		else if (v != Vector2Int.zero && Time.unscaledTime > menuNext)
		{
			x = v.x;
			y = v.y;
			menuNext = Time.unscaledTime + 0.075f;
		}

		if (quiet)
		{
			return;
		}

		if (hasPad && d != null)
		{
			if (d.Action1.WasPressed || d.Action3.WasPressed) yes = true;
			if (d.Action2.WasPressed) no = true;
			if (d.Action4.WasPressed) lot = true;
		}
		if (kb)
		{
			if (Input.GetKeyDown(KeyCode.U) || Input.GetKeyDown(KeyCode.RightShift) || Input.GetKeyDown(KeyCode.Keypad0) || Input.GetKeyDown(KeyCode.Keypad1))
			{
				yes = true;
			}
			if (Input.GetKeyDown(KeyCode.O) || Input.GetKeyDown(KeyCode.Keypad3))
			{
				no = true;
			}
		}
	}

	public void Poll()
	{
		AcquireDevice();
		float now = Time.unscaledTime;
		InputDevice? d = excludedDevice;
		bool hasPad = d != null && d != InputDevice.Null && d.IsAttached;
		bool kb = PvpConfig.P2KeyboardFallback.Value;

		float mx = 0f;
		bool up = false;
		bool down = false;
		bool jumpDown = false;
		bool jumpHeld = false;
		bool jumpUp = false;
		bool attackDown = false;
		bool attackHeld = false;
		bool dashDown = false;
		bool quickDown = false;
		bool quickHeld = false;
		bool skillDown = false;
		bool bindDown = false;

		if (hasPad && d != null)
		{
			float sx = d.LeftStickX.Value;
			if (Mathf.Abs(sx) > 0.25f)
			{
				mx = Mathf.Sign(sx);
			}
			else if (d.DPadLeft.IsPressed)
			{
				mx = -1f;
			}
			else if (d.DPadRight.IsPressed)
			{
				mx = 1f;
			}

			up = d.LeftStickY.Value > 0.45f || d.DPadUp.IsPressed;
			down = d.LeftStickY.Value < -0.45f || d.DPadDown.IsPressed;

			jumpDown |= d.Action1.WasPressed;
			jumpHeld |= d.Action1.IsPressed;
			jumpUp |= d.Action1.WasReleased;

			attackDown |= d.Action3.WasPressed;
			attackHeld |= d.Action3.IsPressed;

			dashDown |= d.RightTrigger.WasPressed || d.RightBumper.WasPressed;
			quickDown |= d.LeftBumper.WasPressed || d.LeftTrigger.WasPressed;
			quickHeld |= d.LeftBumper.IsPressed || d.LeftTrigger.IsPressed;

			skillDown |= d.Action2.WasPressed;
			bindDown |= d.Action4.WasPressed;
		}

		if (kb)
		{
			if (Input.GetKey(KeyCode.J) || Input.GetKey(KeyCode.Keypad4)) mx = -1f;
			else if (Input.GetKey(KeyCode.L) || Input.GetKey(KeyCode.Keypad6)) mx = 1f;

			up |= Input.GetKey(KeyCode.I) || Input.GetKey(KeyCode.Keypad8);
			down |= Input.GetKey(KeyCode.K) || Input.GetKey(KeyCode.Keypad2);

			jumpDown |= Input.GetKeyDown(KeyCode.RightShift) || Input.GetKeyDown(KeyCode.Keypad0);
			jumpHeld |= Input.GetKey(KeyCode.RightShift) || Input.GetKey(KeyCode.Keypad0);
			jumpUp |= Input.GetKeyUp(KeyCode.RightShift) || Input.GetKeyUp(KeyCode.Keypad0);

			attackDown |= Input.GetKeyDown(KeyCode.U) || Input.GetKeyDown(KeyCode.Keypad1);
			attackHeld |= Input.GetKey(KeyCode.U) || Input.GetKey(KeyCode.Keypad1);

			dashDown |= Input.GetKeyDown(KeyCode.O) || Input.GetKeyDown(KeyCode.Keypad3);
			quickDown |= Input.GetKeyDown(KeyCode.H) || Input.GetKeyDown(KeyCode.Keypad7);
			quickHeld |= Input.GetKey(KeyCode.H) || Input.GetKey(KeyCode.Keypad7);

			skillDown |= Input.GetKeyDown(KeyCode.P) || Input.GetKeyDown(KeyCode.Keypad9);
			bindDown |= Input.GetKeyDown(KeyCode.Y) || Input.GetKeyDown(KeyCode.Keypad5);
		}

		MoveX = mx;
		Up = up;
		Down = down;
		JumpHeld = jumpHeld;
		JumpReleased = jumpUp;
		AttackHeld = attackHeld;
		QuickSkillHeld = quickHeld;

		if (jumpDown) jumpBuffered = now;
		if (attackDown) attackBuffered = now;
		if (dashDown) dashBuffered = now;
		if (quickDown) quickSkillBuffered = now;
		if (skillDown) skillBuffered = now;
		if (bindDown) bindBuffered = now;
	}

	private static bool Consume(ref float stamp)
	{
		if (Time.unscaledTime - stamp <= BufferWindow)
		{
			stamp = -10f;
			return true;
		}
		return false;
	}

	public bool ConsumeJump() => Consume(ref jumpBuffered);
	public bool ConsumeAttack() => Consume(ref attackBuffered);
	public bool ConsumeDash() => Consume(ref dashBuffered);
	public bool ConsumeQuickSkill() => Consume(ref quickSkillBuffered);
	public bool ConsumeSkill() => Consume(ref skillBuffered);
	public bool ConsumeBind() => Consume(ref bindBuffered);
}
