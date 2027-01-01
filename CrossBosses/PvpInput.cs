using System.Collections.Generic;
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

	private const float BufferWindow = 0.22f;

	public float MoveX { get; private set; }
	public bool Up { get; private set; }
	public bool Down { get; private set; }
	public bool JumpHeld { get; private set; }
	public bool JumpReleased { get; private set; }
	public bool AttackHeld { get; private set; }
	public bool QuickSkillHeld { get; private set; }
	public InputDevice? Device => excludedDevice;

	public string DeviceLabel
	{
		get
		{
			if (excludedDevice != null && excludedDevice != InputDevice.Null && excludedDevice.IsAttached)
			{
				return excludedDevice.Name + (PvpConfig.P2KeyboardFallback.Value ? " + Teclado P2" : "");
			}
			return PvpConfig.P2KeyboardFallback.Value ? "Teclado P2 (J/L, RShift, U/O/P/H/Y)" : "Sin mando conectado";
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
