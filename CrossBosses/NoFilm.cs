using HarmonyLib;
using HutongGames.PlayMaker.Actions;

namespace CrossBosses;

[HarmonyPatch(typeof(StartCinematic), "OnEnter")]
internal static class NoFilm
{
	private static bool Prefix(StartCinematic __instance)
	{
		if (!Game.InArena)
		{
			return true;
		}
		Game.Log.LogWarning(__instance.Owner.name + " wanted to show a film");
		__instance.Finish();
		PlayerData.instance.disablePause = false;
		Game.Instance.ReturnHome("the story would have gone on");
		return false;
	}
}
