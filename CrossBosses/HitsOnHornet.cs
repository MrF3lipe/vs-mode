using GlobalEnums;
using HarmonyLib;

namespace CrossBosses;

[HarmonyPatch(typeof(HeroController), "TakeDamage")]
internal static class HitsOnHornet
{
	private static void Prefix(ref int damageAmount, HazardType hazardType, ref DamagePropertyFlags damagePropertyFlags)
	{
		if (damageAmount <= 0 || Rules.Mode.Value == 1 || KnightMod.Active || !Game.Instance.Fighting)
		{
			return;
		}
		if ((damagePropertyFlags & DamagePropertyFlags.HazardDamageOverride) == 0)
		{
			int num;
			switch (hazardType)
			{
			case HazardType.SPIKES:
			case HazardType.ACID:
			case HazardType.COAL:
			case HazardType.ZAP:
			case HazardType.COAL_SPIKES:
				num = 1;
				break;
			case HazardType.LAVA:
			case HazardType.STEAM:
				num = 2;
				break;
			case HazardType.RESPAWN_PIT:
				num = 0;
				break;
			default:
				num = (((damagePropertyFlags & (DamagePropertyFlags.Flame | DamagePropertyFlags.Void)) != 0) ? 2 : damageAmount);
				break;
			}
			damageAmount = num;
		}
		damageAmount = Rules.Hit(damageAmount);
		damagePropertyFlags |= DamagePropertyFlags.HazardDamageOverride;
	}
}
