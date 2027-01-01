using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CrossBosses;

internal class Orb : MonoBehaviour
{
	private const float Bottom = -0.59f;

	private const float Each = 0.18810001f;

	private static Orb? now;

	private static GameObject? off;

	private static readonly Dictionary<Transform, Vector3> away = new Dictionary<Transform, Vector3>();

	public static float Drained;

	private Transform? liquid;

	private tk2dBaseSprite? water;

	private tk2dBaseSprite? eyes;

	private Renderer? waterDrawn;

	private Renderer? flash;

	private GameObject? full;

	private GameObject? burst;

	private ParticleSystem? glitter;

	private Transform[] vessels = Array.Empty<Transform>();

	private float level = -1f;

	private float light;

	private float shaken;

	private int had = -1;

	private Vector3 home;

	private readonly int[] parts = new int[3] { -1, -1, -1 };

	private static bool plain;

	public static bool Here
	{
		get
		{
			GameObject screen = KnightMod.Screen;
			if ((object)screen != null)
			{
				return screen.transform.Find("Soul Orb");
			}
			return false;
		}
	}

	public static void Update()
	{
		bool flag = (bool)Shell.Worn && !KnightMod.Active && (bool)GameCameras.instance && (bool)GameCameras.instance.hudCanvasSlideOut;
		bool flag2 = flag && Shell.Worn.Threads;
		if (flag2 != plain)
		{
			plain = flag2;
			Close();
			if (flag2)
			{
				Aside(GameCameras.instance.hudCanvasSlideOut.transform, "Tool Icons", "Extras");
			}
		}
		if (flag2 || flag == (bool)now)
		{
			return;
		}
		if (!flag)
		{
			if ((bool)now)
			{
				UnityEngine.Object.Destroy(now.gameObject);
			}
			now = null;
			foreach (var (transform, localPosition) in away.Select((KeyValuePair<Transform, Vector3> a) => (Key: a.Key, Value: a.Value)))
			{
				if ((bool)transform)
				{
					transform.localPosition = localPosition;
				}
			}
			away.Clear();
			return;
		}
		try
		{
			Make(GameCameras.instance.hudCanvasSlideOut.transform);
		}
		catch (Exception arg)
		{
			Game.Log.LogError($"The vessel of soul: {arg}");
		}
	}

	private static void Aside(Transform canvas, params string[] all)
	{
		foreach (string n in all)
		{
			Transform transform = canvas.Find(n);
			if ((object)transform != null && !away.ContainsKey(transform))
			{
				away[transform] = transform.localPosition;
				transform.localPosition += new Vector3(0f, 200f, 0f);
			}
		}
	}

	public static void Close()
	{
		if ((bool)now)
		{
			UnityEngine.Object.Destroy(now.gameObject);
		}
		now = null;
		foreach (KeyValuePair<Transform, Vector3> item in away)
		{
			if ((bool)item.Key)
			{
				item.Key.localPosition = item.Value;
			}
		}
		away.Clear();
		if ((bool)off)
		{
			UnityEngine.Object.Destroy(off);
		}
	}

	private static void Make(Transform canvas)
	{
		Aside(canvas, "Thread", "Tool Icons", "Extras");
		if (!off)
		{
			off = new GameObject("CrossBosses parts");
			off.SetActive(value: false);
			UnityEngine.Object.DontDestroyOnLoad(off);
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(KnightMod.Screen.transform.Find("Soul Orb").gameObject, off.transform);
		gameObject.name = "Soul Orb";
		PlayMakerFSM[] componentsInChildren = gameObject.GetComponentsInChildren<PlayMakerFSM>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			UnityEngine.Object.DestroyImmediate(componentsInChildren[i]);
		}
		MonoBehaviour[] componentsInChildren2 = gameObject.GetComponentsInChildren<MonoBehaviour>(includeInactive: true);
		foreach (MonoBehaviour monoBehaviour in componentsInChildren2)
		{
			bool flag = monoBehaviour;
			if (flag)
			{
				string text = monoBehaviour.GetType().Name;
				bool flag2 = ((text == "EventRegister" || text == "DeactivateAfter2dtkAnimation") ? true : false);
				flag = flag2;
			}
			if (flag)
			{
				UnityEngine.Object.DestroyImmediate(monoBehaviour);
			}
		}
		string[] array = new string[5] { "Soul Orb Break Effect", "Limiter Burst", "Binding Cap", "Binding Cap Full", "Vessels/Vessel 4" };
		foreach (string n in array)
		{
			Transform transform = gameObject.transform.Find(n);
			if ((object)transform != null)
			{
				UnityEngine.Object.DestroyImmediate(transform.gameObject);
			}
		}
		now = gameObject.AddComponent<Orb>();
		now.Find();
		gameObject.transform.SetParent(canvas, worldPositionStays: false);
		now.home = gameObject.transform.localPosition;
		gameObject.SetActive(value: true);
		Drained = 0f;
	}

	private void Find()
	{
		liquid = Part("SoulOrb_fill/Liquid");
		if ((bool)liquid)
		{
			water = liquid.GetComponent<tk2dBaseSprite>();
			waterDrawn = liquid.GetComponent<Renderer>();
		}
		eyes = Part("Eyes")?.GetComponent<tk2dBaseSprite>();
		full = Part("Orb Full")?.gameObject;
		burst = Part("Burst Anim")?.gameObject;
		flash = Part("White Flash")?.GetComponent<Renderer>();
		glitter = Part("Can Heal Particles")?.GetComponent<ParticleSystem>();
		if ((bool)full)
		{
			SpriteRenderer spriteRenderer = full.transform.Find("Pulse Sprite")?.GetComponent<SpriteRenderer>();
			if ((object)spriteRenderer != null && (bool)spriteRenderer)
			{
				spriteRenderer.sprite = full.GetComponent<SpriteRenderer>().sprite;
			}
		}
		vessels = (from i in new int[3] { 1, 2, 3 }
			select Part("Vessels/Vessel " + i) into t
			where t
			select t).ToArray();
		ParticleSystem[] componentsInChildren = GetComponentsInChildren<ParticleSystem>(includeInactive: true);
		foreach (ParticleSystem obj in componentsInChildren)
		{
			ParticleSystem.EmissionModule emission = obj.emission;
			if (obj != glitter)
			{
				emission.enabled = false;
			}
			obj.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmittingAndClear);
		}
		if ((bool)full)
		{
			full.SetActive(value: false);
		}
		if ((bool)burst)
		{
			burst.SetActive(value: false);
		}
		if ((bool)flash)
		{
			flash.enabled = false;
		}
		Transform? Part(string path)
		{
			return transform.Find(path);
		}
	}

	private void Start()
	{
		tk2dSpriteAnimator tk2dSpriteAnimator2 = transform.Find("HUD_frame")?.GetComponent<tk2dSpriteAnimator>();
		if ((object)tk2dSpriteAnimator2 != null && (bool)tk2dSpriteAnimator2)
		{
			tk2dSpriteAnimator2.GetComponent<Renderer>().enabled = true;
			tk2dSpriteAnimator2.Play("HUD Frame Idle");
		}
	}

	public static void Refuse()
	{
		if ((bool)now)
		{
			now.shaken = 0.28f;
		}
		else if (plain)
		{
			EventRegister.SendEvent("BIND FAILED NOT ENOUGH");
		}
	}

	private void LateUpdate()
	{
		PlayerData instance = PlayerData.instance;
		if (instance == null)
		{
			return;
		}
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		float num = Mathf.Clamp((float)Mathf.Min(instance.silk, 9) - ((instance.silk <= 9) ? Drained : 0f), 0f, 9f);
		level = ((level < 0f) ? num : Mathf.MoveTowards(level, num, unscaledDeltaTime * Mathf.Max(5f, Mathf.Abs(num - level) * 9f)));
		if ((bool)liquid)
		{
			Vector3 localPosition = liquid.localPosition;
			liquid.localPosition = new Vector3(localPosition.x, -0.59f + level * 0.18810001f, localPosition.z);
		}
		if ((bool)waterDrawn)
		{
			waterDrawn.enabled = level > 0.05f;
		}
		int num2 = Gear.Price(4);
		bool flag = instance.silk >= num2;
		if ((bool)water)
		{
			water.color = Color.Lerp(water.color, flag ? Color.white : new Color(0.62f, 0.62f, 0.68f), unscaledDeltaTime * 8f);
		}
		if ((bool)eyes)
		{
			Color color = eyes.color;
			color.a = Mathf.MoveTowards(color.a, (instance.silk >= Gear.Price(6)) ? 1 : 0, unscaledDeltaTime * 4f);
			eyes.color = color;
		}
		if ((bool)full)
		{
			bool flag2 = level >= 8.95f;
			if (full.activeSelf != flag2)
			{
				full.SetActive(flag2);
			}
		}
		if (had >= 0 && instance.silk > had)
		{
			light = 1f;
			if ((had < num2) & flag)
			{
				if ((bool)glitter)
				{
					glitter.Play();
				}
				if ((bool)burst)
				{
					burst.SetActive(value: true);
					burst.GetComponent<tk2dSpriteAnimator>()?.PlayFromFrame(0);
				}
				Focus.Ready();
			}
		}
		had = instance.silk;
		if ((bool)burst && burst.activeSelf)
		{
			tk2dSpriteAnimator component = burst.GetComponent<tk2dSpriteAnimator>();
			if ((object)component != null && !component.Playing)
			{
				burst.SetActive(value: false);
			}
		}
		light = Mathf.MoveTowards(light, 0f, unscaledDeltaTime * 4f);
		if (flash is SpriteRenderer spriteRenderer)
		{
			spriteRenderer.enabled = light > 0f;
			spriteRenderer.color = new Color(1f, 1f, 1f, light * 0.55f);
		}
		for (int i = 0; i < vessels.Length; i++)
		{
			Vessel(i, instance);
		}
		shaken = Mathf.Max(0f, shaken - unscaledDeltaTime);
		transform.localPosition = home + new Vector3((shaken > 0f) ? (Mathf.Sin(shaken * 70f) * 0.09f * (shaken / 0.28f)) : 0f, 0f, 0f);
	}

	private void Vessel(int i, PlayerData pd)
	{
		Transform transform = vessels[i];
		bool flag = pd.CurrentSilkMaxBasic > 9 + i * 3;
		int num = (flag ? Mathf.Clamp(pd.silk - 9 - i * 3, 0, 3) : (-1));
		float num2 = ((num == 3) ? 1f : 0.8f);
		transform.localScale = Vector3.MoveTowards(transform.localScale, new Vector3(num2, num2, 1f), Time.unscaledDeltaTime * 2f);
		if (parts[i] != num)
		{
			bool flag2 = num > parts[i];
			parts[i] = num;
			Renderer component = transform.GetComponent<Renderer>();
			if ((object)component != null)
			{
				component.enabled = flag;
			}
			if (flag)
			{
				transform.GetComponent<tk2dSpriteAnimator>()?.Play(num switch
				{
					0 => flag2 ? "V_Empty" : "V_DownToEmpty", 
					1 => flag2 ? "V_UpToQuarter" : "V_DownToQuarter", 
					2 => flag2 ? "V_UpTo3Quarter" : "V_DownTo3Quarter", 
					_ => flag2 ? "V_UpToFull" : "V_Full", 
				});
			}
		}
	}
}
