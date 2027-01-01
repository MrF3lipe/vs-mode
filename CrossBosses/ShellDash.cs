using HarmonyLib;

namespace CrossBosses;

[HarmonyPatch(typeof(HeroController), "HeroDash")]
internal static class ShellDash
{
	private static void Postfix(bool startAlreadyDashing, bool ___dashingDown, ref float ___dash_timer)
	{
		if (!(!Shell.Worn | startAlreadyDashing | ___dashingDown))
		{
			___dash_timer = Shell.Worn.DashTime;
			Shell.Worn.Dashed();
		}
	}
}
