using System.Linq;
using InControl;
using UnityEngine;

namespace CrossBosses;

internal static class Pad
{
	public static int X;

	public static int Y;

	public static int Page;

	public static bool Yes;

	public static bool No;

	public static bool Lot;

	internal static string Test = "";

	private static Vector2Int held;

	private static float next;

	public static void Look(bool quiet)
	{
		X = (Y = (Page = 0));
		Yes = (No = (Lot = false));
		InputHandler inputHandler = GameManager.instance.inputHandler;
		HeroActions heroActions = (inputHandler ? inputHandler.inputActions : null);
		Vector2Int vector2Int = new Vector2Int((On(KeyCode.RightArrow, heroActions?.Right) ? 1 : 0) - (On(KeyCode.LeftArrow, heroActions?.Left) ? 1 : 0), (On(KeyCode.DownArrow, heroActions?.Down) ? 1 : 0) - (On(KeyCode.UpArrow, heroActions?.Up) ? 1 : 0));
		if (vector2Int != held)
		{
			if (vector2Int.x != held.x)
			{
				X = vector2Int.x;
			}
			if (vector2Int.y != held.y)
			{
				Y = vector2Int.y;
			}
			held = vector2Int;
			next = Time.unscaledTime + 0.28f;
		}
		else if (vector2Int != Vector2Int.zero && Time.unscaledTime > next)
		{
			X = vector2Int.x;
			Y = vector2Int.y;
			next = Time.unscaledTime + 0.075f;
		}
		if (Test != "")
		{
			switch (Test)
			{
			case "left":
				X = -1;
				break;
			case "right":
				X = 1;
				break;
			case "up":
				Y = -1;
				break;
			case "down":
				Y = 1;
				break;
			case "page":
				Page = 1;
				break;
			case "yes":
				Yes = !quiet;
				break;
			case "no":
				No = !quiet;
				break;
			case "lot":
				Lot = !quiet;
				break;
			}
			Test = "";
		}
		else if (!quiet)
		{
			bool flag = Enumerable.Range(0, 5).Any((int b) => Input.GetMouseButton(b) || Input.GetMouseButtonUp(b));
			Platform.MenuActions menuActions = ((!((heroActions == null) | flag) && (bool)Platform.Current) ? Platform.Current.GetMenuAction(heroActions) : Platform.MenuActions.None);
			if (Input.GetKeyDown(KeyCode.R) || (heroActions != null && heroActions.MenuExtra.WasPressed))
			{
				Lot = true;
				return;
			}
			Yes = Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || menuActions == Platform.MenuActions.Submit;
			No = !Yes && (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Backspace) || menuActions == Platform.MenuActions.Cancel);
			Page = ((Input.GetKeyDown(KeyCode.Tab) || (heroActions != null && heroActions.PaneRight.WasPressed)) ? 1 : ((heroActions != null && heroActions.PaneLeft.WasPressed) ? (-1) : 0));
		}
		static bool On(KeyCode k, PlayerAction? p)
		{
			if (!Input.GetKey(k))
			{
				return p?.IsPressed ?? false;
			}
			return true;
		}
	}
}
