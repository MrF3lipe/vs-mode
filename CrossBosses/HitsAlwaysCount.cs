using System;
using HarmonyLib;
using HutongGames.PlayMaker.Actions;

namespace CrossBosses;

[HarmonyPatch(typeof(SetBoxCollider2DSize), "SetDimensions")]
internal static class HitsAlwaysCount
{
	private static Exception? Finalizer(Exception? __exception)
	{
		if (!(__exception is NullReferenceException) || !KnightMod.Active)
		{
			return __exception;
		}
		return null;
	}
}
