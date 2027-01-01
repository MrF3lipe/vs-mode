using System;
using GlobalEnums;
using HarmonyLib;
using InControl;

namespace CrossBosses;

[HarmonyPatch(typeof(UIButtonSkins), "GetButtonSkinFor", new Type[] { typeof(HeroActionButton) })]
internal static class NameOfTheCrestKey
{
	private static void Prefix(ref HeroActionButton actionButton)
	{
		if (Versus.On && (bool)Platform.Current && GameManager.instance.inputHandler.lastActiveController != BindingSourceType.DeviceBindingSource)
		{
			if (actionButton == HeroActionButton.MENU_EXTRA)
			{
				actionButton = HeroActionButton.DASH;
			}
			else if (actionButton == HeroActionButton.MENU_SUPER)
			{
				actionButton = HeroActionButton.DREAM_NAIL;
			}
		}
	}
}
