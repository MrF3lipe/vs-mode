using System.Linq;
using HarmonyLib;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using UnityEngine;

namespace CrossBosses;

[HarmonyPatch(typeof(SetFsmGameObject), "OnEnter")]
internal static class FaceTheRoar
{
	private static void Prefix(SetFsmGameObject __instance)
	{
		if (__instance.variableName?.Value != "Roar Object")
		{
			return;
		}
		GameObject gameObject = __instance.setValue?.Value;
		if ((object)gameObject == null || !gameObject || !GameManager.SilentInstance || !HeroController.SilentInstance)
		{
			return;
		}
		if (KnightMod.Active)
		{
			GameObject hero = KnightMod.Hero;
			if ((object)hero != null && (bool)hero)
			{
				PlayMakerFSM playMakerFSM = hero.GetComponents<PlayMakerFSM>().FirstOrDefault((PlayMakerFSM f) => f.FsmName == "Roar Lock");
				if ((object)playMakerFSM != null)
				{
					FsmGameObject fsmGameObject = playMakerFSM.FsmVariables.FindFsmGameObject("Roar Object");
					if (fsmGameObject != null)
					{
						fsmGameObject.Value = gameObject;
					}
				}
			}
		}
		Vector3 position = gameObject.transform.position;
		Transform transform = GameManager.instance.gameCams.transform.Find("Roar Wave Emitter");
		if ((bool)transform)
		{
			transform.position = new Vector3(position.x, position.y, 0f);
		}
		PlayMakerFSM playMakerFSM2 = HeroController.instance.GetComponents<PlayMakerFSM>().FirstOrDefault((PlayMakerFSM f) => f.FsmName == "Roar and Wound States");
		if ((object)playMakerFSM2 == null)
		{
			return;
		}
		FsmGameObject fsmGameObject2 = playMakerFSM2.FsmVariables.FindFsmGameObject("Roar Wave Emitter");
		if (fsmGameObject2 != null)
		{
			GameObject value = fsmGameObject2.Value;
			if ((object)value != null && (bool)value && (!transform || value != transform.gameObject))
			{
				Game.Log.LogInfo("the wave is " + value.name);
				value.transform.position = new Vector3(position.x, position.y, value.transform.position.z);
			}
		}
	}
}
