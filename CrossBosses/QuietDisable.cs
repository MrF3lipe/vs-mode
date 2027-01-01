using HarmonyLib;
using HutongGames.PlayMaker;

namespace CrossBosses;

[HarmonyPatch(typeof(PlayMakerFSM), "OnDisable")]
internal static class QuietDisable
{
	private static readonly AccessTools.FieldRef<Fsm, bool> DisableSent = AccessTools.FieldRefAccess<Fsm, bool>("disableSent");

	private static void Prefix(PlayMakerFSM __instance)
	{
		Fsm fsm = __instance.Fsm;
		if (fsm == null || fsm.Started)
		{
			return;
		}
		if (KnightMod.His(fsm))
		{
			DisableSent(fsm) = true;
			return;
		}
		bool flag = RoomAlly.RoomOpen || Fights.Has(__instance.gameObject.scene.name);
		if (flag || Game.InArena)
		{
			AllyGuide componentInParent = __instance.GetComponentInParent<AllyGuide>(includeInactive: true);
			bool flag3;
			if ((bool)componentInParent)
			{
				Ally who = componentInParent.Who;
				bool flag2 = ((who is Cloth || who is YoungHornet) ? true : false);
				flag3 = !flag2;
			}
			else
			{
				flag3 = !flag;
			}
			if (!flag3)
			{
				DisableSent(fsm) = true;
			}
		}
	}
}
