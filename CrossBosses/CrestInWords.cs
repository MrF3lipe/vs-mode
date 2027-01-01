using HarmonyLib;

namespace CrossBosses;

[HarmonyPatch(typeof(InventoryToolCrest), "Description", MethodType.Getter)]
internal static class CrestInWords
{
	private static void Postfix(ref string __result)
	{
		if (!string.IsNullOrEmpty(__result))
		{
			__result += Gear.AboutCrest();
		}
	}
}
