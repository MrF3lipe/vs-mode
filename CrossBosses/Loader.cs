using System;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using UnityEngine;
using UnitySceneRepacker;

namespace CrossBosses;

[BepInPlugin("vsmode", "VS Mode", "0.27.0")]
[BepInIncompatibility("local.crossbosses")]
[BepInDependency("io.github.jakobhellermann.unityscenerepacker", BepInDependency.DependencyFlags.HardDependency)]
[BepInProcess("Hollow Knight Silksong.exe")]
[BepInProcess("Hollow Knight Silksong")]
public class Loader : BaseUnityPlugin
{
	public static Loader Instance = null;

	public static ManualLogSource Log = null;

	private static readonly string[] Tk2dClasses = new string[7] { "tk2dSprite", "tk2dSpriteAnimator", "tk2dSpriteAnimation", "tk2dSpriteCollectionData", "tk2dSpriteCollection", "tk2dTileMap", "tk2dTileMapData" };

	public static ConfigFile Settings => Instance.Config;

	private void Awake()
	{
		Instance = this;
		Log = Logger;
		try
		{
			string[] tk2dClasses = Tk2dClasses;
			foreach (string text in tk2dClasses)
			{
				UnitySceneRepackerPlugin.RemapScript("Assembly-CSharp", text, "TeamCherry.TK2D", text);
			}
			UnitySceneRepackerPlugin.RemapScript("Assembly-CSharp", "SceneManager", "Assembly-CSharp", "CustomSceneManager");
			UnitySceneRepackerPlugin.RemapScript("Assembly-CSharp", "EnemyDeathEffectsUninfected", "Assembly-CSharp", "EnemyDeathEffects");
			tk2dClasses = new string[2] { "EnemyDreamnailReaction", "EnemyHitEffectsUninfected" };
			foreach (string script in tk2dClasses)
			{
				UnitySceneRepackerPlugin.RemapScript("Assembly-CSharp", script, typeof(IgnoredScript));
			}
		}
		catch (Exception arg)
		{
			Logger.LogError($"Script redirects failed, nothing from Hollow Knight can come: {arg}");
		}
		Game game = gameObject.AddComponent<Game>();
		try
		{
			game.Setup();
		}
		catch (Exception arg2)
		{
			Logger.LogError($"VS Mode couldn't start and stays off. Silksong itself is not affected. {arg2}");
			UnityEngine.Object.DestroyImmediate(game);
		}
	}
}
