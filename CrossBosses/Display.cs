using System.Collections.Generic;
using System.Linq;
using HutongGames.PlayMaker;
using UnityEngine;

namespace CrossBosses;

internal static class Display
{
	private static readonly Dictionary<int, Vector3> homes = new Dictionary<int, Vector3>();

	private static float next;

	private static float since;

	private static int tries;

	private static int id;

	private static Transform? mask;

	public static void Again()
	{
		tries = 0;
	}

	public static void Update()
	{
		float unscaledTime = Time.unscaledTime;
		if (unscaledTime < next)
		{
			return;
		}
		next = unscaledTime + 0.25f;
		if (!Quiet())
		{
			since = unscaledTime;
		}
		else
		{
			if (unscaledTime - since < 1f || tries >= 4)
			{
				return;
			}
			PlayMakerFSM hudCanvasSlideOut = GameCameras.instance.hudCanvasSlideOut;
			PlayMakerFSM playMakerFSM = (KnightMod.Active ? KnightMod.Masks : null);
			if ((bool)playMakerFSM && (bool)hudCanvasSlideOut && Stands(hudCanvasSlideOut))
			{
				hudCanvasSlideOut.SendEvent("OUT INSTANT");
			}
			PlayMakerFSM playMakerFSM2 = (playMakerFSM ? playMakerFSM : hudCanvasSlideOut);
			if (!playMakerFSM2)
			{
				return;
			}
			bool activeInHierarchy = playMakerFSM2.gameObject.activeInHierarchy;
			bool num = activeInHierarchy && Stands(playMakerFSM2) && Seen(playMakerFSM2);
			FsmVector3 fsmVector = playMakerFSM2.FsmVariables.FindFsmVector3("Start Position");
			int instanceID = playMakerFSM2.GetInstanceID();
			if (num)
			{
				if (fsmVector != null)
				{
					homes[instanceID] = fsmVector.Value;
				}
				tries = 0;
				return;
			}
			since = unscaledTime + 1f;
			tries++;
			Game.Log.LogWarning(string.Format("no masks on screen for {0}: {1}at '{2}', place {3}, home {4}, size {5:F2}, first mask {6}. Bringing them in ({7})", Fighters.Now.Name, activeInHierarchy ? "" : "switched off, ", playMakerFSM2.ActiveStateName, (Vector2)playMakerFSM2.transform.position, (fsmVector == null) ? "?" : ((Vector2)fsmVector.Value/*cast due to constrained. prefix*/).ToString(), playMakerFSM2.transform.localScale.x, mask ? ((Vector2)mask.position/*cast due to constrained. prefix*/).ToString() : "missing", tries));
			if (!activeInHierarchy)
			{
				playMakerFSM2.gameObject.SetActive(value: true);
			}
			if (fsmVector != null && Stands(playMakerFSM2))
			{
				FsmVector3 fsmVector2 = playMakerFSM2.FsmVariables.FindFsmVector3("Off position");
				if (fsmVector2 != null)
				{
					Vector3 vector = fsmVector2.Value - fsmVector.Value;
					bool flag = homes.TryGetValue(instanceID, out var value);
					if (!flag)
					{
						value = fsmVector.Value - vector;
					}
					if (flag || ((bool)mask && InView(mask.position - vector)))
					{
						fsmVector.Value = value;
						fsmVector2.Value = value + vector;
					}
				}
			}
			playMakerFSM2.SetState("Come In");
			PlayMakerFSM.BroadcastEvent("CHARM INDICATOR CHECK");
		}
	}

	private static bool Stands(PlayMakerFSM set)
	{
		string activeStateName = set.ActiveStateName;
		if (activeStateName == "Idle" || activeStateName == "In")
		{
			return true;
		}
		return false;
	}

	private static bool Seen(PlayMakerFSM set)
	{
		if (id != set.GetInstanceID() || !mask)
		{
			id = set.GetInstanceID();
			mask = set.GetComponentsInChildren<Transform>(includeInactive: true).FirstOrDefault((Transform t) => t.name == "Health 1");
		}
		if (!mask)
		{
			return true;
		}
		float x = set.transform.lossyScale.x;
		if (x < 0.2f && x > -0.2f)
		{
			return false;
		}
		return InView(mask.position);
	}

	private static bool InView(Vector3 place)
	{
		Camera hudCamera = GameCameras.instance.hudCamera;
		if (!hudCamera || !hudCamera.isActiveAndEnabled)
		{
			return true;
		}
		Vector3 vector = hudCamera.WorldToViewportPoint(place);
		float x = vector.x;
		if (x > -0.02f && x < 1.02f)
		{
			x = vector.y;
			if (x > -0.02f)
			{
				return x < 1.02f;
			}
			return false;
		}
		return false;
	}

	private static bool Quiet()
	{
		GameManager silentInstance = GameManager.SilentInstance;
		HeroController silentInstance2 = HeroController.SilentInstance;
		if (!Game.InArena || Defeat.Now || !silentInstance || !silentInstance2 || !GameCameras.instance || PlayerData.instance.isInventoryOpen)
		{
			return false;
		}
		if (Game.Instance.Arrived != "" && silentInstance.IsGameplayScene() && !silentInstance.IsInSceneTransition && !silentInstance.isPaused && !Game.Instance.Choosing)
		{
			if (!KnightMod.Active)
			{
				return silentInstance2.acceptingInput;
			}
			return KnightMod.AcceptsInput;
		}
		return false;
	}
}
