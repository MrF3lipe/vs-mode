using BepInEx.Configuration;

namespace CrossBosses;

internal static class PvpConfig
{
	public static ConfigEntry<string> P2Fighter = null!;
	public static ConfigEntry<int> P1Masks = null!;
	public static ConfigEntry<int> P2Masks = null!;
	public static ConfigEntry<int> DamagePerHit = null!;
	public static ConfigEntry<bool> InfiniteSilk = null!;
	public static ConfigEntry<int> P2DeviceIndex = null!;
	public static ConfigEntry<bool> P2KeyboardFallback = null!;
	public static ConfigEntry<bool> SharedCamera = null!;
	public static ConfigEntry<float> CameraMaxZoom = null!;

	public static void Bind(ConfigFile c)
	{
		P2Fighter = c.Bind("LocalPvP", "P2Fighter", "Lace", "Last fighter key chosen for Player 2.");
		P1Masks = c.Bind("LocalPvP", "P1Masks", 10, "Starting masks for Player 1 in 2-Player mode.");
		P2Masks = c.Bind("LocalPvP", "P2Masks", 10, "Starting masks for Player 2 in 2-Player mode.");
		DamagePerHit = c.Bind("LocalPvP", "DamagePerHit", 1, "Masks lost per hit between players.");
		InfiniteSilk = c.Bind("LocalPvP", "InfiniteSilk", false, "Infinite silk for both players in 2-Player mode.");
		P2DeviceIndex = c.Bind("LocalPvP", "P2DeviceIndex", -1, "InControl device index for Player 2 (-1 = first connected controller).");
		P2KeyboardFallback = c.Bind("LocalPvP", "P2KeyboardFallback", true, "Allow Player 2 controls on the same keyboard.");
		SharedCamera = c.Bind("LocalPvP", "SharedCamera", true, "Center camera between Player 1 and Player 2 during 2-Player duels.");
		CameraMaxZoom = c.Bind("LocalPvP", "CameraMaxZoom", 1.45f, "Maximum camera zoom-out multiplier when players separate.");
	}
}
