using BepInEx.Configuration;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CrossBosses;

internal static class Sizes
{
	private static ConfigEntry<float> knight;

	private static ConfigEntry<bool> low;

	private static Transform? box;

	private static Vector3 size;

	private static Vector3 place;

	private static bool ducked;

	public static bool Silksong { get; private set; }

	public static void Bind(ConfigFile c)
	{
		knight = c.Bind("Balance", "KnightSizeBesideHornet", 1.15f, new ConfigDescription("How big the Knight is in Silksong's fights. 1 is his usual size.", new AcceptableValueRange<float>(1f, 1.6f)));
		low = c.Bind("Balance", "LowerTargetInHollowKnight", defaultValue: true, "In Hollow Knight's fights, Hornet can't be hit at the very top, as those bosses expect somebody smaller.");
	}

	public static void Update()
	{
		Native.Fight current = Native.Current;
		bool flag = (Silksong = (current != null && current != Native.Bench && SceneManager.GetSceneByName(Native.Exact(current.Room)).isLoaded) || (Game.InHk && Guest.Now.Silksong));
		KnightMod.Fit(flag ? knight.Value : 1f);
		Duck(low.Value && !KnightMod.Active && !Shell.Worn && Game.InHk && Native.Current == null && !flag);
	}

	private static void Duck(bool on)
	{
		if (!box)
		{
			HeroController silentInstance = HeroController.SilentInstance;
			if (!silentInstance || !silentInstance.heroBox)
			{
				return;
			}
			box = silentInstance.heroBox.transform;
			size = box.localScale;
			place = box.localPosition;
			ducked = false;
		}
		if (on != ducked)
		{
			ducked = on;
			box.localScale = (on ? new Vector3(size.x, size.y * 0.744f, size.z) : size);
			box.localPosition = (on ? (place + Vector3.down * 0.277f) : place);
		}
	}

	public static void Close()
	{
		if ((bool)box)
		{
			Duck(on: false);
		}
	}
}
