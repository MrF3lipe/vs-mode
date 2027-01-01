using System.Collections;
using HarmonyLib;
using UnityEngine;

namespace CrossBosses;

[HarmonyPatch(typeof(InventoryPaneList), "BeginPane")]
internal static class KnightsPage
{
	private static void Postfix(InventoryPane __result)
	{
		if (KnightMod.Active && (bool)__result && __result.name == "Tools")
		{
			Game.Instance.StartCoroutine(Turn(__result));
		}
	}

	private static IEnumerator Turn(InventoryPane page)
	{
		yield return new WaitForSecondsRealtime(0.35f);
		if ((bool)page && page.IsPaneActive && page.gameObject.activeInHierarchy)
		{
			KnightMod.ShowCharms();
		}
	}
}
