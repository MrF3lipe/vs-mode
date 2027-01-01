using System;
using System.Collections.Generic;
using BepInEx.Configuration;
using InControl;
using UnityEngine;

namespace CrossBosses;

internal enum P1Action
{
	Left,
	Right,
	Up,
	Down,
	Jump,
	Attack,
	Dash,
	Cast
}

internal enum P2Action
{
	Left,
	Right,
	Up,
	Down,
	Jump,
	Attack,
	Dash,
	Skill,
	QuickSkill,
	Bind
}

internal static class PvpBindings
{
	private static readonly Dictionary<P1Action, ConfigEntry<string>> p1Keys = new Dictionary<P1Action, ConfigEntry<string>>();
	private static readonly Dictionary<P2Action, ConfigEntry<KeyCode>> p2Keys = new Dictionary<P2Action, ConfigEntry<KeyCode>>();
	private static readonly Dictionary<P2Action, ConfigEntry<InputControlType>> p2Buttons = new Dictionary<P2Action, ConfigEntry<InputControlType>>();

	private static bool p1Applied;

	private static readonly (P1Action Action, string Label, string ConfigKey)[] P1Defs =
	{
		(P1Action.Left, "Izquierda", "P1_Left"),
		(P1Action.Right, "Derecha", "P1_Right"),
		(P1Action.Up, "Arriba", "P1_Up"),
		(P1Action.Down, "Abajo", "P1_Down"),
		(P1Action.Jump, "Saltar", "P1_Jump"),
		(P1Action.Attack, "Atacar", "P1_Attack"),
		(P1Action.Dash, "Dash", "P1_Dash"),
		(P1Action.Cast, "Habilidad / Curar", "P1_Cast"),
	};

	private static readonly (P2Action Action, string Label, string ConfigKey, KeyCode DefKey, InputControlType DefBtn)[] P2Defs =
	{
		(P2Action.Left, "Izquierda", "P2_Left", KeyCode.J, InputControlType.DPadLeft),
		(P2Action.Right, "Derecha", "P2_Right", KeyCode.L, InputControlType.DPadRight),
		(P2Action.Up, "Arriba", "P2_Up", KeyCode.I, InputControlType.DPadUp),
		(P2Action.Down, "Abajo", "P2_Down", KeyCode.K, InputControlType.DPadDown),
		(P2Action.Jump, "Saltar", "P2_Jump", KeyCode.RightShift, InputControlType.Action1),
		(P2Action.Attack, "Atacar", "P2_Attack", KeyCode.U, InputControlType.Action3),
		(P2Action.Dash, "Dash", "P2_Dash", KeyCode.O, InputControlType.RightTrigger),
		(P2Action.Skill, "Habilidad", "P2_Skill", KeyCode.P, InputControlType.Action2),
		(P2Action.QuickSkill, "Hab. rápida", "P2_QuickSkill", KeyCode.H, InputControlType.LeftBumper),
		(P2Action.Bind, "Curar", "P2_Bind", KeyCode.Y, InputControlType.Action4),
	};

	private static readonly InputControlType[] CaptureButtons =
	{
		InputControlType.Action1,
		InputControlType.Action2,
		InputControlType.Action3,
		InputControlType.Action4,
		InputControlType.LeftBumper,
		InputControlType.RightBumper,
		InputControlType.LeftTrigger,
		InputControlType.RightTrigger,
		InputControlType.DPadLeft,
		InputControlType.DPadRight,
		InputControlType.DPadUp,
		InputControlType.DPadDown,
	};

	public static (P1Action Action, string Label)[] AllP1
	{
		get
		{
			var arr = new (P1Action, string)[P1Defs.Length];
			for (int i = 0; i < P1Defs.Length; i++) arr[i] = (P1Defs[i].Action, P1Defs[i].Label);
			return arr;
		}
	}

	public static (P2Action Action, string Label)[] AllP2
	{
		get
		{
			var arr = new (P2Action, string)[P2Defs.Length];
			for (int i = 0; i < P2Defs.Length; i++) arr[i] = (P2Defs[i].Action, P2Defs[i].Label);
			return arr;
		}
	}

	public static void Bind(ConfigFile c)
	{
		p1Keys.Clear();
		p2Keys.Clear();
		p2Buttons.Clear();
		foreach (var d in P1Defs)
		{
			p1Keys[d.Action] = c.Bind("ControlsP1", d.ConfigKey, "", $"Custom key or button for P1 {d.Label} (empty = game default).");
		}
		foreach (var d in P2Defs)
		{
			p2Keys[d.Action] = c.Bind("ControlsP2", d.ConfigKey + "_Key", d.DefKey, $"Keyboard key for P2 {d.Label}.");
			p2Buttons[d.Action] = c.Bind("ControlsP2", d.ConfigKey + "_Pad", d.DefBtn, $"Controller button for P2 {d.Label}.");
		}
	}

	public static KeyCode GetP2Key(P2Action a) => p2Keys.TryGetValue(a, out var e) ? e.Value : KeyCode.None;
	public static InputControlType GetP2Button(P2Action a) => p2Buttons.TryGetValue(a, out var e) ? e.Value : InputControlType.None;

	public static void SetP2Key(P2Action a, KeyCode key)
	{
		if (p2Keys.TryGetValue(a, out var e)) e.Value = key;
	}

	public static void SetP2Button(P2Action a, InputControlType btn)
	{
		if (p2Buttons.TryGetValue(a, out var e)) e.Value = btn;
	}

	public static void ResetP2()
	{
		foreach (var d in P2Defs)
		{
			if (p2Keys.TryGetValue(d.Action, out var ek)) ek.Value = d.DefKey;
			if (p2Buttons.TryGetValue(d.Action, out var eb)) eb.Value = d.DefBtn;
		}
	}

	public static void ApplyP1IfNeeded()
	{
		if (p1Applied) return;
		var actions = GameManager.SilentInstance?.inputHandler?.inputActions;
		if (actions == null) return;
		p1Applied = true;
		foreach (var d in P1Defs)
		{
			string saved = p1Keys[d.Action].Value;
			if (string.IsNullOrEmpty(saved)) continue;
			ApplySavedP1(actions, d.Action, saved);
		}
	}

	private static PlayerAction? GetHeroAction(HeroActions actions, P1Action a) => a switch
	{
		P1Action.Left => actions.Left,
		P1Action.Right => actions.Right,
		P1Action.Up => actions.Up,
		P1Action.Down => actions.Down,
		P1Action.Jump => actions.Jump,
		P1Action.Attack => actions.Attack,
		P1Action.Dash => actions.Dash,
		P1Action.Cast => actions.Cast,
		_ => null,
	};

	private static void ApplySavedP1(HeroActions actions, P1Action a, string saved)
	{
		PlayerAction? pa = GetHeroAction(actions, a);
		if (pa == null) return;
		if (saved.StartsWith("Key:") && Enum.TryParse(saved.Substring(4), out KeyCode kc))
		{
			ApplyP1KeyToAction(pa, kc);
		}
		else if (saved.StartsWith("Pad:") && Enum.TryParse(saved.Substring(4), out InputControlType btn))
		{
			ApplyP1ButtonToAction(pa, btn);
		}
	}

	private static void ApplyP1KeyToAction(PlayerAction pa, KeyCode kc)
	{
		if (!TryKeyCodeToInControl(kc, out Key icKey)) return;
		var existing = new List<BindingSource>(pa.Bindings);
		foreach (var b in existing)
		{
			if (b is KeyBindingSource) pa.RemoveBinding(b);
		}
		pa.AddBinding(new KeyBindingSource(icKey));
	}

	private static void ApplyP1ButtonToAction(PlayerAction pa, InputControlType btn)
	{
		var existing = new List<BindingSource>(pa.Bindings);
		foreach (var b in existing)
		{
			if (b is DeviceBindingSource) pa.RemoveBinding(b);
		}
		pa.AddBinding(new DeviceBindingSource(btn));
	}

	public static bool SetP1Key(P1Action a, KeyCode kc)
	{
		if (!TryKeyCodeToInControl(kc, out _)) return false;
		p1Keys[a].Value = "Key:" + kc;
		var actions = GameManager.SilentInstance?.inputHandler?.inputActions;
		if (actions != null)
		{
			var pa = GetHeroAction(actions, a);
			if (pa != null) ApplyP1KeyToAction(pa, kc);
		}
		return true;
	}

	public static void SetP1Button(P1Action a, InputControlType btn)
	{
		p1Keys[a].Value = "Pad:" + btn;
		var actions = GameManager.SilentInstance?.inputHandler?.inputActions;
		if (actions != null)
		{
			var pa = GetHeroAction(actions, a);
			if (pa != null) ApplyP1ButtonToAction(pa, btn);
		}
	}

	public static void ResetP1()
	{
		foreach (var d in P1Defs)
		{
			p1Keys[d.Action].Value = "";
		}
		var ih = GameManager.SilentInstance?.inputHandler;
		if (ih != null && ih.inputActions != null)
		{
			ih.inputActions.Reset();
		}
	}

	public static string DisplayP1(P1Action a)
	{
		string saved = p1Keys.TryGetValue(a, out var e) ? e.Value : "";
		if (saved.StartsWith("Key:") && Enum.TryParse(saved.Substring(4), out KeyCode kc))
		{
			return NiceKey(kc);
		}
		if (saved.StartsWith("Pad:") && Enum.TryParse(saved.Substring(4), out InputControlType btn))
		{
			return NiceButton(btn);
		}
		var actions = GameManager.SilentInstance?.inputHandler?.inputActions;
		if (actions != null)
		{
			var pa = GetHeroAction(actions, a);
			if (pa != null)
			{
				foreach (var b in pa.Bindings)
				{
					if (b is KeyBindingSource kb) return kb.Name;
				}
				foreach (var b in pa.Bindings)
				{
					if (b is DeviceBindingSource db) return NiceButton(db.Control);
				}
			}
		}
		return "Por defecto";
	}

	public static string DisplayP2(P2Action a)
	{
		return NiceKey(GetP2Key(a)) + "  /  " + NiceButton(GetP2Button(a));
	}

	public static bool PollCapture(out KeyCode key, out InputControlType button, out bool cancelled)
	{
		key = KeyCode.None;
		button = InputControlType.None;
		cancelled = false;

		if (Input.GetKeyDown(KeyCode.Escape))
		{
			cancelled = true;
			return true;
		}

		// Check keyboard keys
		foreach (KeyCode kc in CaptureKeys)
		{
			if (Input.GetKeyDown(kc))
			{
				key = kc;
				return true;
			}
		}

		// Check connected controllers
		var devices = InputManager.Devices;
		if (devices != null)
		{
			for (int i = 0; i < devices.Count; i++)
			{
				var d = devices[i];
				if (d == null || d == InputDevice.Null || !d.IsAttached) continue;
				foreach (var bt in CaptureButtons)
				{
					var ctrl = d.GetControl(bt);
					if (ctrl != null && ctrl.WasPressed)
					{
						button = bt;
						return true;
					}
				}
			}
		}
		return false;
	}

	public static string NiceKey(KeyCode k) => k switch
	{
		KeyCode.RightShift => "Shift der.",
		KeyCode.LeftShift => "Shift izq.",
		KeyCode.RightControl => "Ctrl der.",
		KeyCode.LeftControl => "Ctrl izq.",
		KeyCode.RightAlt => "Alt der.",
		KeyCode.LeftAlt => "Alt izq.",
		KeyCode.Space => "Espacio",
		KeyCode.Return => "Enter",
		KeyCode.LeftArrow => "←",
		KeyCode.RightArrow => "→",
		KeyCode.UpArrow => "↑",
		KeyCode.DownArrow => "↓",
		KeyCode.Keypad0 => "Num 0",
		KeyCode.Keypad1 => "Num 1",
		KeyCode.Keypad2 => "Num 2",
		KeyCode.Keypad3 => "Num 3",
		KeyCode.Keypad4 => "Num 4",
		KeyCode.Keypad5 => "Num 5",
		KeyCode.Keypad6 => "Num 6",
		KeyCode.Keypad7 => "Num 7",
		KeyCode.Keypad8 => "Num 8",
		KeyCode.Keypad9 => "Num 9",
		_ => k.ToString(),
	};

	public static string NiceButton(InputControlType b) => b switch
	{
		InputControlType.Action1 => "A",
		InputControlType.Action2 => "B",
		InputControlType.Action3 => "X",
		InputControlType.Action4 => "Y",
		InputControlType.LeftBumper => "LB",
		InputControlType.RightBumper => "RB",
		InputControlType.LeftTrigger => "LT",
		InputControlType.RightTrigger => "RT",
		InputControlType.DPadLeft => "Cruceta ←",
		InputControlType.DPadRight => "Cruceta →",
		InputControlType.DPadUp => "Cruceta ↑",
		InputControlType.DPadDown => "Cruceta ↓",
		_ => b.ToString(),
	};

	private static readonly KeyCode[] CaptureKeys = BuildCaptureKeys();

	private static KeyCode[] BuildCaptureKeys()
	{
		var list = new List<KeyCode>();
		for (KeyCode k = KeyCode.A; k <= KeyCode.Z; k++) list.Add(k);
		for (KeyCode k = KeyCode.Alpha0; k <= KeyCode.Alpha9; k++) list.Add(k);
		for (KeyCode k = KeyCode.Keypad0; k <= KeyCode.Keypad9; k++) list.Add(k);
		list.AddRange(new[]
		{
			KeyCode.Space, KeyCode.Tab, KeyCode.Backspace,
			KeyCode.LeftShift, KeyCode.RightShift,
			KeyCode.LeftControl, KeyCode.RightControl,
			KeyCode.LeftAlt, KeyCode.RightAlt,
			KeyCode.UpArrow, KeyCode.DownArrow, KeyCode.LeftArrow, KeyCode.RightArrow,
			KeyCode.Comma, KeyCode.Period, KeyCode.Slash, KeyCode.Semicolon, KeyCode.Quote,
			KeyCode.LeftBracket, KeyCode.RightBracket, KeyCode.Minus, KeyCode.Equals,
		});
		return list.ToArray();
	}

	private static bool TryKeyCodeToInControl(KeyCode kc, out Key key)
	{
		if (kc >= KeyCode.A && kc <= KeyCode.Z)
		{
			key = Key.A + (kc - KeyCode.A);
			return true;
		}
		if (kc >= KeyCode.Alpha0 && kc <= KeyCode.Alpha9)
		{
			key = Key.Key0 + (kc - KeyCode.Alpha0);
			return true;
		}
		if (kc >= KeyCode.Keypad0 && kc <= KeyCode.Keypad9)
		{
			key = Key.Pad0 + (kc - KeyCode.Keypad0);
			return true;
		}
		switch (kc)
		{
			case KeyCode.Space: key = Key.Space; return true;
			case KeyCode.Tab: key = Key.Tab; return true;
			case KeyCode.Backspace: key = Key.Backspace; return true;
			case KeyCode.LeftShift: key = Key.LeftShift; return true;
			case KeyCode.RightShift: key = Key.RightShift; return true;
			case KeyCode.LeftControl: key = Key.LeftControl; return true;
			case KeyCode.RightControl: key = Key.RightControl; return true;
			case KeyCode.LeftAlt: key = Key.LeftAlt; return true;
			case KeyCode.RightAlt: key = Key.RightAlt; return true;
			case KeyCode.UpArrow: key = Key.UpArrow; return true;
			case KeyCode.DownArrow: key = Key.DownArrow; return true;
			case KeyCode.LeftArrow: key = Key.LeftArrow; return true;
			case KeyCode.RightArrow: key = Key.RightArrow; return true;
			case KeyCode.Comma: key = Key.Comma; return true;
			case KeyCode.Period: key = Key.Period; return true;
			case KeyCode.Slash: key = Key.Slash; return true;
			case KeyCode.Semicolon: key = Key.Semicolon; return true;
			case KeyCode.Quote: key = Key.Quote; return true;
			case KeyCode.LeftBracket: key = Key.LeftBracket; return true;
			case KeyCode.RightBracket: key = Key.RightBracket; return true;
			case KeyCode.Minus: key = Key.Minus; return true;
			case KeyCode.Equals: key = Key.Equals; return true;
			default: key = Key.None; return false;
		}
	}
}
