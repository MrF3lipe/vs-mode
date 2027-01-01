using System;
using HarmonyLib;
using UnityEngine.SceneManagement;

namespace CrossBosses;

[HarmonyPatch(typeof(SceneManager), "Internal_SceneLoaded")]
internal static class RoomLoaded
{
	public static event Action<Scene, LoadSceneMode>? Told;

	private static void Finalizer(Scene scene, LoadSceneMode mode)
	{
		if (Told == null)
		{
			return;
		}
		Delegate[] invocationList = Told.GetInvocationList();
		for (int i = 0; i < invocationList.Length; i++)
		{
			Action<Scene, LoadSceneMode> action = (Action<Scene, LoadSceneMode>)invocationList[i];
			try
			{
				action(scene, mode);
			}
			catch (Exception arg)
			{
				Game.Log.LogError($"After {scene.name} was loaded: {arg}");
			}
		}
	}
}
