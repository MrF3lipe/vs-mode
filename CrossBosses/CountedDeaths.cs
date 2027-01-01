using System.Linq;
using HarmonyLib;
using HutongGames.PlayMaker;
using UnityEngine;

namespace CrossBosses;

[HarmonyPatch(typeof(HealthManager), "SendDeathEvent")]
internal static class CountedDeaths
{
	private static readonly AccessTools.FieldRef<HealthManager, GameObject> Battle = AccessTools.FieldRefAccess<HealthManager, GameObject>("battleScene");

	private static readonly AccessTools.FieldRef<HealthManager, bool> Counted = AccessTools.FieldRefAccess<HealthManager, bool>("notifiedBattleScene");

	private static void Postfix(HealthManager __instance)
	{
		Count(__instance);
	}

	internal static void Count(HealthManager who)
	{
		GameObject gameObject = Battle(who);
		if ((bool)gameObject && !Counted(who) && who.GetIsDead() && Game.InHk && !Game.IsMantis(gameObject.scene.name))
		{
			FsmInt fsmInt = gameObject.GetComponents<PlayMakerFSM>().FirstOrDefault((PlayMakerFSM f) => f.FsmName == "Battle Control")?.FsmVariables.FindFsmInt("Battle Enemies");
			if (fsmInt != null)
			{
				Counted(who) = true;
				fsmInt.Value--;
				Game.Log.LogInfo($"{who.name} is down, {fsmInt.Value} left in this battle");
			}
		}
	}
}
