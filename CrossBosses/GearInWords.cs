using HarmonyLib;

namespace CrossBosses;

[HarmonyPatch(typeof(InventoryItemTool), "Description", MethodType.Getter)]
internal static class GearInWords
{
	private static void Postfix(InventoryItemTool __instance, ref string __result)
	{
		if (__result != "")
		{
			ToolItem itemData = __instance.ItemData;
			if ((object)itemData != null && (bool)itemData)
			{
				__result += Gear.About(itemData);
			}
		}
	}
}
