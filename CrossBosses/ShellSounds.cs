using GlobalEnums;
using HarmonyLib;

namespace CrossBosses;

[HarmonyPatch(typeof(HeroAudioController), "PlaySound")]
internal static class ShellSounds
{
	private static bool Prefix(HeroSounds soundEffect)
	{
		if ((bool)Shell.Worn)
		{
			return !Shell.Worn.Instead(soundEffect);
		}
		return true;
	}
}
