using HarmonyLib;

namespace CrossBosses;

[HarmonyPatch(typeof(GameManager), "ReturnToMainMenu")]
internal static class QuitDuringTrip
{
	private static void Prefix()
	{
		Game.Instance.QuitToMenu();
	}
}
