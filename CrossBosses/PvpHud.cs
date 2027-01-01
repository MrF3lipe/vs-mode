using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace CrossBosses;

internal sealed class PvpHud : MonoBehaviour
{
	private static PvpHud? current;
	private static GameObject? staging;

	private PvpFighter? target;
	private bool usesSilk;

	// Native cloned masks
	private readonly List<MaskSlot> masks = new List<MaskSlot>();
	private int lastMasks = -1;

	// Native cloned Silk Spool (Silk fighters)
	private readonly List<SilkChunkSlot> silkChunks = new List<SilkChunkSlot>();
	private int lastSilk = -1;
	private bool lastSilkGlowing;

	// Native cloned Soul Orb (Soul fighters — exact clone of VS Mode Orb.cs)
	private Transform? orbRoot;
	private Vector3 orbHome;
	private Transform? orbLiquid;
	private tk2dBaseSprite? orbWater;
	private Renderer? orbWaterDrawn;
	private tk2dBaseSprite? orbEyes;
	private GameObject? orbFull;
	private GameObject? orbBurst;
	private Renderer? orbFlash;
	private ParticleSystem? orbGlitter;
	private Transform[] orbVessels = Array.Empty<Transform>();
	private readonly int[] orbParts = new int[3] { -1, -1, -1 };
	private float orbLevel = -1f;
	private float orbLight;
	private int orbHad = -1;

	private sealed class MaskSlot
	{
		public GameObject Root = null!;
		public tk2dSpriteAnimator? Anim;
		public Renderer? Rend;
		public ParticleSystem[] Particles = Array.Empty<ParticleSystem>();
		public GameObject[] Effects = Array.Empty<GameObject>();
		public string ClipIdle = "";
		public string ClipEmpty = "";
		public string ClipBreak = "";
		public string ClipRefill = "";
		public float BreakUntil = -1f;
		public float RefillUntil = -1f;
		public bool SettledEmpty;
		public bool SettledFull;
	}

	private sealed class SilkChunkSlot
	{
		public GameObject Root = null!;
		public tk2dSpriteAnimator? Anim;
		public Renderer? Rend;
		public string ClipIdle = "";
		public string ClipGlow = "";
		public string ClipUp = "";
		public string ClipDown = "";
	}

	public static void Reset()
	{
		DestroyHud();
	}

	public static void DestroyHud()
	{
		if ((bool)current)
		{
			UnityEngine.Object.Destroy(current.gameObject);
		}
		current = null;
	}

	public static void EnsureCreated()
	{
		if (!PvpManager.Enabled || !PvpManager.InMatch || PvpManager.P2 == null)
		{
			if ((bool)current)
			{
				DestroyHud();
			}
			return;
		}
		if ((bool)current && current.target == PvpManager.P2)
		{
			return;
		}

		GameCameras gc = GameCameras.SilentInstance;
		if (!gc || !gc.hudCanvasSlideOut || !gc.hudCanvasSlideOut.gameObject.activeInHierarchy)
		{
			return;
		}
		if (Mathf.Abs(gc.hudCanvasSlideOut.transform.lossyScale.x) < 0.2f)
		{
			return;
		}

		DestroyHud();
		try
		{
			Build(gc, PvpManager.P2);
		}
		catch (Exception ex)
		{
			Game.Log.LogError($"[LocalPvP] Native P2 HUD build failed: {ex}");
		}
	}

	private static Transform GetStaging()
	{
		if (!staging)
		{
			staging = new GameObject("PvpHudStaging");
			staging.SetActive(false);
			UnityEngine.Object.DontDestroyOnLoad(staging);
		}
		return staging.transform;
	}

	private static bool FighterUsesSilk(PvpFighter p2)
	{
		if (p2.Fighter != null && p2.Fighter.Soul == "Silk")
		{
			return true;
		}
		if (p2.Shell != null && (p2.Shell.Threads || p2.Shell.Binds))
		{
			return true;
		}
		return false;
	}

	private static void Build(GameCameras gc, PvpFighter p2)
	{
		Transform hudCanvas = gc.hudCanvasSlideOut.transform;
		float centerLocalX = 0f;
		if ((bool)gc.hudCamera)
		{
			float dist = Mathf.Abs(hudCanvas.position.z - gc.hudCamera.transform.position.z);
			Vector3 centerWorld = gc.hudCamera.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, dist));
			centerLocalX = hudCanvas.InverseTransformPoint(centerWorld).x;
		}

		GameObject root = new GameObject("PvpP2HudRoot");
		root.layer = hudCanvas.gameObject.layer;
		root.transform.SetParent(hudCanvas, worldPositionStays: false);
		root.transform.localPosition = new Vector3(2f * centerLocalX, 0f, 0f);
		root.transform.localRotation = Quaternion.identity;
		root.transform.localScale = new Vector3(-1f, 1f, 1f);

		PvpHud hud = root.AddComponent<PvpHud>();
		hud.target = p2;
		hud.usesSilk = FighterUsesSilk(p2);

		hud.CloneNativeHealth(hudCanvas, p2);
		if (hud.usesSilk)
		{
			hud.CloneNativeSilkHud(hudCanvas, p2);
		}
		else
		{
			if (!hud.CloneNativeSoulOrb(p2))
			{
				hud.CloneNativeSilkHud(hudCanvas, p2);
			}
		}

		// Un-mirror any text components inside the mirrored HUD so text/numbers read normally
		foreach (Component comp in root.GetComponentsInChildren<Component>(includeInactive: true))
		{
			if (comp != null && comp.GetType().Name.Contains("TextMeshPro"))
			{
				Vector3 s = comp.transform.localScale;
				comp.transform.localScale = new Vector3(-Mathf.Abs(s.x), s.y, s.z);
			}
		}
		foreach (TextMesh tm in root.GetComponentsInChildren<TextMesh>(includeInactive: true))
		{
			Vector3 s = tm.transform.localScale;
			tm.transform.localScale = new Vector3(-Mathf.Abs(s.x), s.y, s.z);
		}

		current = hud;
		Game.Log.LogInfo($"[LocalPvP] Built native cloned P2 HUD for {p2.Fighter?.Name} (silk={hud.usesSilk}, masks={hud.masks.Count}, chunks={hud.silkChunks.Count}, soulOrb={hud.orbRoot != null}, centerLocalX={centerLocalX:0.00}).");
	}

	private static void StripP1Behaviours(GameObject go)
	{
		foreach (PlayMakerFSM fsm in go.GetComponentsInChildren<PlayMakerFSM>(includeInactive: true))
		{
			UnityEngine.Object.DestroyImmediate(fsm);
		}
		foreach (Animator anim in go.GetComponentsInChildren<Animator>(includeInactive: true))
		{
			anim.enabled = false;
		}
		foreach (tk2dSpriteAnimator ta in go.GetComponentsInChildren<tk2dSpriteAnimator>(includeInactive: true))
		{
			ta.playAutomatically = false;
			ta.Stop();
		}
		foreach (ParticleSystem ps in go.GetComponentsInChildren<ParticleSystem>(includeInactive: true))
		{
			var main = ps.main;
			main.playOnAwake = false;
			ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
		}
		foreach (MonoBehaviour mb in go.GetComponentsInChildren<MonoBehaviour>(includeInactive: true))
		{
			if (!mb) continue;
			if (mb is tk2dBaseSprite || mb is tk2dSpriteAnimator || mb.GetType().Name.Contains("TextMeshPro") || mb is PvpHud)
			{
				continue;
			}
			string typeName = mb.GetType().Name;
			if (typeName == "EventRegister" || typeName == "DeactivateAfter2dtkAnimation"
				|| typeName == "SilkSpool" || typeName == "SilkChunk"
				|| typeName == "BindOrbHudFrame" || typeName == "HudScalePositioner"
				|| typeName == "HudGlobalHide" || typeName == "ToolHudIcon"
				|| typeName == "RadialHudIcon" || typeName == "DeliveryHudIcon"
				|| typeName == "Orb" || typeName.Contains("Health") || typeName.Contains("Hud"))
			{
				UnityEngine.Object.DestroyImmediate(mb);
			}
		}
	}

	private static string PickClip(tk2dSpriteAnimator? anim, params string[] candidates)
	{
		if (!anim || !anim.Library) return "";
		foreach (string c in candidates)
		{
			if (anim.GetClipByName(c) != null) return c;
		}
		// Case-insensitive substring fallback
		var clips = anim.Library.clips;
		if (clips != null)
		{
			foreach (string c in candidates)
			{
				var match = clips.FirstOrDefault(cl => cl != null && !string.IsNullOrEmpty(cl.name) && cl.name.IndexOf(c, StringComparison.OrdinalIgnoreCase) >= 0);
				if (match != null) return match.name;
			}
		}
		return "";
	}

	private void CloneNativeHealth(Transform hudCanvas, PvpFighter p2)
	{
		Transform? healthOrig = hudCanvas.Find("Health");
		if (healthOrig == null)
		{
			foreach (Transform child in hudCanvas)
			{
				if (child.Find("Health 1") != null)
				{
					healthOrig = child;
					break;
				}
			}
		}
		if (healthOrig == null)
		{
			Game.Log.LogWarning("[LocalPvP] Could not locate native Health HUD under hudCanvasSlideOut.");
			return;
		}

		GameObject clone = UnityEngine.Object.Instantiate(healthOrig.gameObject, GetStaging());
		clone.name = "P2 Health";
		StripP1Behaviours(clone);

		// Collect indexed Health 1..N children
		var indexed = new List<(int idx, Transform tr)>();
		foreach (Transform child in clone.transform)
		{
			if (child.name.StartsWith("Health ", StringComparison.OrdinalIgnoreCase)
				&& int.TryParse(child.name.Substring(7).Trim(), out int idx))
			{
				indexed.Add((idx, child));
			}
			else if (child.name.IndexOf("Blue", StringComparison.OrdinalIgnoreCase) >= 0
				|| child.name.IndexOf("Lifeblood", StringComparison.OrdinalIgnoreCase) >= 0
				|| child.name.IndexOf("Hive", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				child.gameObject.SetActive(false);
			}
		}
		indexed.Sort((a, b) => a.idx.CompareTo(b.idx));

		if (indexed.Count == 0)
		{
			foreach (Transform child in clone.GetComponentsInChildren<Transform>(true))
			{
				if (child != clone.transform && child.name.StartsWith("Health ", StringComparison.OrdinalIgnoreCase)
					&& int.TryParse(child.name.Substring(7).Trim(), out int idx))
				{
					indexed.Add((idx, child));
				}
			}
			indexed.Sort((a, b) => a.idx.CompareTo(b.idx));
		}

		if (indexed.Count >= 1 && p2.MaxMasks > indexed.Count)
		{
			Vector3 step = indexed.Count >= 2
				? (indexed[indexed.Count - 1].tr.localPosition - indexed[indexed.Count - 2].tr.localPosition)
				: new Vector3(0.94f, 0f, 0f);
			if (step.sqrMagnitude < 0.01f)
			{
				step = new Vector3(0.94f, 0f, 0f);
			}
			Transform template = indexed[indexed.Count - 1].tr;
			Transform parentForExtra = template.parent != null ? template.parent : clone.transform;
			while (indexed.Count < p2.MaxMasks)
			{
				int nextIdx = indexed.Count + 1;
				GameObject extra = UnityEngine.Object.Instantiate(template.gameObject, parentForExtra);
				extra.name = $"Health {nextIdx}";
				extra.transform.localPosition = indexed[indexed.Count - 1].tr.localPosition + step;
				indexed.Add((nextIdx, extra.transform));
			}
		}

		clone.transform.SetParent(transform, worldPositionStays: false);
		clone.transform.localPosition = healthOrig.localPosition;
		clone.transform.localRotation = healthOrig.localRotation;
		clone.transform.localScale = healthOrig.localScale;
		clone.SetActive(true);

		for (int i = 0; i < indexed.Count; i++)
		{
			Transform slotTr = indexed[i].tr;
			tk2dSpriteAnimator? anim = slotTr.GetComponent<tk2dSpriteAnimator>() ?? slotTr.GetComponentInChildren<tk2dSpriteAnimator>(true);
			Renderer? rend = anim ? anim.GetComponent<Renderer>() : slotTr.GetComponentInChildren<Renderer>(true);
			var slot = new MaskSlot
			{
				Root = slotTr.gameObject,
				Anim = anim,
				Rend = rend,
				Particles = slotTr.GetComponentsInChildren<ParticleSystem>(true),
				ClipIdle = PickClip(anim, "Health Idle", "Idle", "Full", "idle"),
				ClipEmpty = PickClip(anim, "Health Empty", "Empty", "empty", "Broken"),
				ClipBreak = PickClip(anim, "Health Break", "Break", "Hurt", "Lose"),
				ClipRefill = PickClip(anim, "Health Refill", "Refill", "Heal"),
			};
			if (i == 0 && anim != null && anim.Library != null && anim.Library.clips != null)
			{
				string clipNames = string.Join(",", anim.Library.clips.Where(c => c != null).Select(c => c.name).Take(12));
				Game.Log.LogInfo($"[LocalPvP] Native mask clips: [{clipNames}] -> idle='{slot.ClipIdle}' empty='{slot.ClipEmpty}' break='{slot.ClipBreak}' refill='{slot.ClipRefill}'");
			}
			slot.Effects = CollectMaskEffects(slotTr, anim);
			if (i == 0)
			{
				LogMaskSetup(slot);
			}
			masks.Add(slot);
		}
	}

	private static GameObject[] CollectMaskEffects(Transform slotTr, tk2dSpriteAnimator? anim)
	{
		var effects = new List<GameObject>();
		foreach (Transform child in slotTr.GetComponentsInChildren<Transform>(true))
		{
			if (child == slotTr) continue;
			if (anim != null && child == anim.transform) continue;
			string n = child.name;
			bool named = n.IndexOf("break", StringComparison.OrdinalIgnoreCase) >= 0
				|| n.IndexOf("splash", StringComparison.OrdinalIgnoreCase) >= 0
				|| n.IndexOf("particle", StringComparison.OrdinalIgnoreCase) >= 0
				|| n.IndexOf("effect", StringComparison.OrdinalIgnoreCase) >= 0
				|| n.IndexOf("spatter", StringComparison.OrdinalIgnoreCase) >= 0
				|| n.IndexOf("damage", StringComparison.OrdinalIgnoreCase) >= 0
				|| n.IndexOf("hit", StringComparison.OrdinalIgnoreCase) >= 0;
			bool particle = child.GetComponent<ParticleSystem>() != null;
			if (named || particle)
			{
				effects.Add(child.gameObject);
			}
		}
		return effects.ToArray();
	}

	private static void LogMaskSetup(MaskSlot slot)
	{
		string wraps = "";
		if (slot.Anim != null && slot.Anim.Library != null)
		{
			string Desc(string name)
			{
				if (string.IsNullOrEmpty(name)) return name + ":missing";
				tk2dSpriteAnimationClip? c = slot.Anim.GetClipByName(name);
				if (c == null) return name + ":missing";
				return $"{name}:{c.wrapMode}/{c.frames.Length}f/{c.fps:0}fps";
			}
			wraps = string.Join(" ", Desc(slot.ClipIdle), Desc(slot.ClipEmpty), Desc(slot.ClipBreak), Desc(slot.ClipRefill));
		}
		var kids = new List<string>();
		foreach (Transform child in slot.Root.GetComponentsInChildren<Transform>(true))
		{
			if (child == slot.Root.transform) continue;
			kids.Add(child.name + (child.gameObject.activeSelf ? "" : "(off)"));
		}
		Game.Log.LogInfo($"[LocalPvP] Mask setup {wraps} particles={slot.Particles.Length} effects={slot.Effects.Length} children=[{string.Join(",", kids)}]");
	}

	private static T? ReadField<T>(object obj, string fieldName)
	{
		FieldInfo? fi = obj.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
		if (fi == null) return default;
		object? val = fi.GetValue(obj);
		return val is T t ? t : default;
	}

	private void CloneNativeSilkHud(Transform hudCanvas, PvpFighter p2)
	{
		Transform? threadOrig = hudCanvas.Find("Thread");
		if (threadOrig == null)
		{
			BindOrbHudFrame liveFrame = hudCanvas.GetComponentInChildren<BindOrbHudFrame>(true);
			if ((bool)liveFrame)
			{
				Transform t = liveFrame.transform;
				while (t.parent != null && t.parent != hudCanvas) t = t.parent;
				threadOrig = t;
			}
		}
		if (threadOrig == null)
		{
			Game.Log.LogWarning("[LocalPvP] Could not locate native Thread/BindOrb HUD under hudCanvasSlideOut.");
			return;
		}

		// Record live BindOrb frame clip before cloning
		string liveFrameClip = "";
		BindOrbHudFrame liveOrb = threadOrig.GetComponentInChildren<BindOrbHudFrame>(true);
		if ((bool)liveOrb)
		{
			tk2dSpriteAnimator frameAnim = liveOrb.GetComponent<tk2dSpriteAnimator>() ?? liveOrb.GetComponentInChildren<tk2dSpriteAnimator>(true);
			if ((bool)frameAnim && frameAnim.CurrentClip != null)
			{
				liveFrameClip = frameAnim.CurrentClip.name;
			}
		}

		GameObject clone = UnityEngine.Object.Instantiate(threadOrig.gameObject, GetStaging());
		clone.name = "P2 Thread";

		// Extract SilkSpool layout fields BEFORE stripping SilkSpool component
		SilkSpool? spoolComp = clone.GetComponentInChildren<SilkSpool>(true);
		float firstX = 0f;
		float distX = 0.25f;
		Transform? chunkParent = null;
		SilkChunk? chunkPrefab = null;
		Transform? capR = null;
		Transform? bindNotch = null;
		GameObject? activeParent = null;
		GameObject? brokenParent = null;
		GameObject? cursedParent = null;

		if (spoolComp != null)
		{
			firstX = spoolComp.firstChunk_x;
			distX = spoolComp.chunkDistance_x;
			chunkParent = ReadField<Transform>(spoolComp, "chunkParent");
			chunkPrefab = ReadField<SilkChunk>(spoolComp, "silkChunkPrefab");
			capR = ReadField<Transform>(spoolComp, "capR");
			bindNotch = ReadField<Transform>(spoolComp, "bindNotch");
			activeParent = ReadField<GameObject>(spoolComp, "activeParent");
			brokenParent = ReadField<GameObject>(spoolComp, "brokenParent");
			cursedParent = ReadField<GameObject>(spoolComp, "cursedParent");
		}

		BindOrbHudFrame? clonedOrb = clone.GetComponentInChildren<BindOrbHudFrame>(true);
		tk2dSpriteAnimator? clonedFrameAnim = clonedOrb
			? (clonedOrb.GetComponent<tk2dSpriteAnimator>() ?? clonedOrb.GetComponentInChildren<tk2dSpriteAnimator>(true))
			: null;

		StripP1Behaviours(clone);

		if (activeParent != null) activeParent.SetActive(true);
		if (brokenParent != null) brokenParent.SetActive(false);
		if (cursedParent != null) cursedParent.SetActive(false);

		// Rebuild native SilkChunks under chunkParent for P2's MaxSilk
		if (chunkParent != null)
		{
			// Remove any cloned P1 chunks first
			var existing = new List<GameObject>();
			foreach (Transform c in chunkParent) existing.Add(c.gameObject);
			GameObject? templateChunk = chunkPrefab != null ? chunkPrefab.gameObject : (existing.Count > 0 ? existing[0] : null);

			if (templateChunk != null)
			{
				GameObject cleanTemplate = UnityEngine.Object.Instantiate(templateChunk, GetStaging());
				StripP1Behaviours(cleanTemplate);

				foreach (GameObject old in existing)
				{
					UnityEngine.Object.DestroyImmediate(old);
				}

				int total = Mathf.Max(9, p2.MaxSilk);
				for (int i = 0; i < total; i++)
				{
					GameObject ch = UnityEngine.Object.Instantiate(cleanTemplate, chunkParent);
					ch.name = $"P2 SilkChunk {i + 1}";
					ch.transform.localPosition = new Vector3(firstX + i * distX, 0f, 0f);
					ch.transform.localRotation = Quaternion.identity;
					ch.SetActive(true);

					tk2dSpriteAnimator? anim = ch.GetComponent<tk2dSpriteAnimator>() ?? ch.GetComponentInChildren<tk2dSpriteAnimator>(true);
					Renderer? rend = anim ? anim.GetComponent<Renderer>() : ch.GetComponentInChildren<Renderer>(true);
					var slot = new SilkChunkSlot
					{
						Root = ch,
						Anim = anim,
						Rend = rend,
						ClipIdle = PickClip(anim, "SilkChunk Idle 1", "SilkChunk Idle 2", "SilkChunk Idle 3", "Silk Idle", "Idle"),
						ClipGlow = PickClip(anim, "SilkChunk Glow 1", "SilkChunk Glow 2", "SilkChunk Glow 3", "Silk Glow", "Idle Glow"),
						ClipUp = PickClip(anim, "SilkChunk Up1", "SilkChunk Up2", "SilkChunk Up3", "Silk Up"),
						ClipDown = PickClip(anim, "SilkChunk Down1", "SilkChunk Down2", "SilkChunk Down3", "Silk Down"),
					};
					if (i == 0 && anim != null && anim.Library != null && anim.Library.clips != null)
					{
						string cNames = string.Join(",", anim.Library.clips.Where(c => c != null).Select(c => c.name).Take(12));
						Game.Log.LogInfo($"[LocalPvP] Native silk chunk clips: [{cNames}] -> idle='{slot.ClipIdle}' glow='{slot.ClipGlow}' up='{slot.ClipUp}' down='{slot.ClipDown}'");
					}
					silkChunks.Add(slot);
				}
				UnityEngine.Object.DestroyImmediate(cleanTemplate);

				if (capR != null)
				{
					Vector3 p = capR.localPosition;
					capR.localPosition = new Vector3(firstX + total * distX, p.y, p.z);
				}
				if (bindNotch != null)
				{
					Vector3 p = bindNotch.localPosition;
					bindNotch.localPosition = new Vector3(firstX + 9 * distX, p.y, p.z);
				}
			}
		}

		// Compensate if VS Mode Orb.cs shifted P1's Thread +200 Y because P1 is a Soul fighter
		Vector3 threadPos = threadOrig.localPosition;
		if (threadPos.y > 50f)
		{
			threadPos.y -= 200f;
		}

		clone.transform.SetParent(transform, worldPositionStays: false);
		clone.transform.localPosition = threadPos;
		clone.transform.localRotation = threadOrig.localRotation;
		clone.transform.localScale = threadOrig.localScale;
		clone.SetActive(true);

		if (clonedFrameAnim != null)
		{
			Renderer? r = clonedFrameAnim.GetComponent<Renderer>();
			if (r != null) r.enabled = true;
			string clipToPlay = (!string.IsNullOrEmpty(liveFrameClip) && liveFrameClip.IndexOf("Idle", StringComparison.OrdinalIgnoreCase) >= 0)
				? liveFrameClip
				: PickClip(clonedFrameAnim, "Default Idle", "Hunter Idle", "Idle");
			if (!string.IsNullOrEmpty(clipToPlay))
			{
				clonedFrameAnim.Play(clipToPlay);
			}
		}
	}

	private bool CloneNativeSoulOrb(PvpFighter p2)
	{
		GameObject? screen = KnightMod.Screen;
		Transform? soulOrbOrig = screen != null ? screen.transform.Find("Soul Orb") : null;
		if (soulOrbOrig == null)
		{
			return false;
		}

		GameObject clone = UnityEngine.Object.Instantiate(soulOrbOrig.gameObject, GetStaging());
		clone.name = "P2 Soul Orb";
		StripP1Behaviours(clone);

		string[] remove = new string[] { "Soul Orb Break Effect", "Limiter Burst", "Binding Cap", "Binding Cap Full", "Vessels/Vessel 4" };
		foreach (string path in remove)
		{
			Transform? t = clone.transform.Find(path);
			if (t != null)
			{
				UnityEngine.Object.DestroyImmediate(t.gameObject);
			}
		}

		clone.transform.SetParent(transform, worldPositionStays: false);
		orbRoot = clone.transform;
		orbHome = orbRoot.localPosition;

		orbLiquid = orbRoot.Find("SoulOrb_fill/Liquid");
		if ((bool)orbLiquid)
		{
			orbWater = orbLiquid.GetComponent<tk2dBaseSprite>();
			orbWaterDrawn = orbLiquid.GetComponent<Renderer>();
		}
		orbEyes = orbRoot.Find("Eyes")?.GetComponent<tk2dBaseSprite>();
		orbFull = orbRoot.Find("Orb Full")?.gameObject;
		orbBurst = orbRoot.Find("Burst Anim")?.gameObject;
		orbFlash = orbRoot.Find("White Flash")?.GetComponent<Renderer>();
		orbGlitter = orbRoot.Find("Can Heal Particles")?.GetComponent<ParticleSystem>();

		if ((bool)orbFull)
		{
			SpriteRenderer? pulse = orbFull.transform.Find("Pulse Sprite")?.GetComponent<SpriteRenderer>();
			SpriteRenderer? fullSr = orbFull.GetComponent<SpriteRenderer>();
			if (pulse != null && fullSr != null)
			{
				pulse.sprite = fullSr.sprite;
			}
			orbFull.SetActive(false);
		}
		if ((bool)orbBurst) orbBurst.SetActive(false);
		if ((bool)orbFlash) orbFlash.enabled = false;

		orbVessels = new[] { 1, 2, 3 }
			.Select(i => orbRoot.Find("Vessels/Vessel " + i))
			.Where(t => t != null)
			.Cast<Transform>()
			.ToArray();

		foreach (ParticleSystem ps in clone.GetComponentsInChildren<ParticleSystem>(true))
		{
			var em = ps.emission;
			if (ps != orbGlitter) em.enabled = false;
			ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
		}

		clone.SetActive(true);
		tk2dSpriteAnimator? frameAnim = orbRoot.Find("HUD_frame")?.GetComponent<tk2dSpriteAnimator>();
		if (frameAnim != null)
		{
			Renderer? r = frameAnim.GetComponent<Renderer>();
			if (r != null) r.enabled = true;
			frameAnim.Play("HUD Frame Idle");
		}
		return true;
	}

	private void SyncMirrorPosition()
	{
		GameCameras gc = GameCameras.SilentInstance;
		if (!gc || !gc.hudCamera || transform.parent == null) return;
		Transform hudCanvas = transform.parent;
		if (Mathf.Abs(hudCanvas.lossyScale.x) < 0.2f) return;
		float dist = Mathf.Abs(hudCanvas.position.z - gc.hudCamera.transform.position.z);
		Vector3 centerWorld = gc.hudCamera.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, dist));
		float centerLocalX = hudCanvas.InverseTransformPoint(centerWorld).x;
		if (!float.IsNaN(centerLocalX) && !float.IsInfinity(centerLocalX))
		{
			transform.localPosition = new Vector3(2f * centerLocalX, 0f, 0f);
		}
	}

	private void LateUpdate()
	{
		if (target == null || !PvpManager.Enabled || !PvpManager.InMatch)
		{
			DestroyHud();
			return;
		}
		SyncMirrorPosition();
		UpdateMasks(target);
		if (usesSilk || orbRoot == null)
		{
			UpdateSilkSpool(target);
		}
		else
		{
			UpdateSoulOrb(target);
		}
	}

	private void UpdateMasks(PvpFighter p2)
	{
		int cur = Mathf.Clamp(p2.Masks, 0, masks.Count);
		int max = Mathf.Clamp(p2.MaxMasks, 1, masks.Count);

		for (int i = 0; i < masks.Count; i++)
		{
			bool visible = i < max;
			if (masks[i].Root.activeSelf != visible)
			{
				masks[i].Root.SetActive(visible);
			}
		}

		bool first = lastMasks < 0;
		bool changed = cur != lastMasks;
		float now = Time.unscaledTime;

		for (int i = 0; i < max; i++)
		{
			MaskSlot slot = masks[i];
			bool isFull = i < cur;

			if (changed && !first && cur < lastMasks && i >= cur && i < lastMasks)
			{
				BeginMaskBreak(slot, now);
				continue;
			}
			if (changed && !first && cur > lastMasks && i >= lastMasks && i < cur)
			{
				BeginMaskRefill(slot, now);
				continue;
			}

			if (slot.BreakUntil >= 0f)
			{
				if (now < slot.BreakUntil && !isFull)
				{
					continue;
				}
				SettleEmpty(slot);
				continue;
			}
			if (slot.RefillUntil >= 0f)
			{
				if (now < slot.RefillUntil && isFull)
				{
					continue;
				}
				SettleFull(slot);
				continue;
			}

			if (isFull)
			{
				if (!slot.SettledFull || first || changed)
				{
					SettleFull(slot);
				}
			}
			else if (!slot.SettledEmpty || first || changed || EffectsStillOn(slot))
			{
				SettleEmpty(slot);
			}
		}
		lastMasks = cur;
	}

	private static bool EffectsStillOn(MaskSlot slot)
	{
		foreach (ParticleSystem ps in slot.Particles)
		{
			if ((bool)ps && (ps.isPlaying || ps.particleCount > 0)) return true;
		}
		foreach (GameObject fx in slot.Effects)
		{
			if ((bool)fx && fx.activeSelf) return true;
		}
		return false;
	}

	private static void BeginMaskBreak(MaskSlot slot, float now)
	{
		slot.SettledEmpty = false;
		slot.SettledFull = false;
		slot.RefillUntil = -1f;
		SetEffectsActive(slot, true);
		if (slot.Rend != null) slot.Rend.enabled = true;
		float duration = 0.45f;
		if (slot.Anim != null && !string.IsNullOrEmpty(slot.ClipBreak))
		{
			slot.Anim.AnimationCompleted = null;
			tk2dSpriteAnimationClip? clip = slot.Anim.GetClipByName(slot.ClipBreak);
			if (clip != null && clip.frames != null && clip.frames.Length > 0 && clip.fps > 0f)
			{
				duration = Mathf.Clamp(clip.frames.Length / clip.fps, 0.12f, 1.2f);
			}
			slot.Anim.PlayFromFrame(slot.ClipBreak, 0);
		}
		foreach (ParticleSystem ps in slot.Particles)
		{
			if (!(bool)ps) continue;
			var main = ps.main;
			main.loop = false;
			ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
			ps.Play(true);
		}
		slot.BreakUntil = now + duration;
	}

	private static void BeginMaskRefill(MaskSlot slot, float now)
	{
		slot.SettledEmpty = false;
		slot.SettledFull = false;
		slot.BreakUntil = -1f;
		StopMaskEffects(slot);
		if (slot.Rend != null) slot.Rend.enabled = true;
		float duration = 0.4f;
		if (slot.Anim != null && !string.IsNullOrEmpty(slot.ClipRefill))
		{
			slot.Anim.AnimationCompleted = null;
			tk2dSpriteAnimationClip? clip = slot.Anim.GetClipByName(slot.ClipRefill);
			if (clip != null && clip.frames != null && clip.frames.Length > 0 && clip.fps > 0f)
			{
				duration = Mathf.Clamp(clip.frames.Length / clip.fps, 0.12f, 1.2f);
			}
			slot.Anim.PlayFromFrame(slot.ClipRefill, 0);
			slot.RefillUntil = now + duration;
		}
		else
		{
			SettleFull(slot);
		}
	}

	private static void SettleEmpty(MaskSlot slot)
	{
		slot.BreakUntil = -1f;
		slot.RefillUntil = -1f;
		slot.SettledFull = false;
		StopMaskEffects(slot);
		ShowClipFrame(slot, slot.ClipEmpty, lastFrame: true, filledFallback: false);
		slot.SettledEmpty = true;
	}

	private static void SettleFull(MaskSlot slot)
	{
		slot.BreakUntil = -1f;
		slot.RefillUntil = -1f;
		slot.SettledEmpty = false;
		StopMaskEffects(slot);
		ShowClipFrame(slot, slot.ClipIdle, lastFrame: false, filledFallback: true);
		slot.SettledFull = true;
	}

	private static void SetEffectsActive(MaskSlot slot, bool active)
	{
		foreach (GameObject fx in slot.Effects)
		{
			if ((bool)fx && fx.activeSelf != active) fx.SetActive(active);
		}
	}

	private static void StopMaskEffects(MaskSlot slot)
	{
		foreach (ParticleSystem ps in slot.Particles)
		{
			if (!(bool)ps) continue;
			ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
		}
		SetEffectsActive(slot, false);
	}

	private static void ShowClipFrame(MaskSlot slot, string clipName, bool lastFrame, bool filledFallback)
	{
		if (slot.Rend != null) slot.Rend.enabled = true;
		if (slot.Anim != null && !string.IsNullOrEmpty(clipName))
		{
			slot.Anim.AnimationCompleted = null;
			tk2dSpriteAnimationClip? clip = slot.Anim.GetClipByName(clipName);
			if (clip != null && clip.frames != null && clip.frames.Length > 0)
			{
				int frame = lastFrame ? clip.frames.Length - 1 : 0;
				slot.Anim.PlayFromFrame(clip, frame);
				slot.Anim.Stop();
				tk2dSpriteAnimationFrame f = clip.frames[frame];
				slot.Anim.SetSprite(f.spriteCollection, f.spriteId);
			}
			else
			{
				slot.Anim.Play(clipName);
				slot.Anim.Stop();
			}
		}
		else if (slot.Rend != null)
		{
			slot.Rend.enabled = filledFallback;
		}
	}

	private void UpdateSilkSpool(PvpFighter p2)
	{
		if (silkChunks.Count == 0) return;
		int cur = Mathf.Clamp(p2.Silk, 0, silkChunks.Count);
		bool glowing = cur >= 9;
		if (cur == lastSilk && glowing == lastSilkGlowing) return;

		bool first = lastSilk < 0;
		for (int i = 0; i < silkChunks.Count; i++)
		{
			SilkChunkSlot slot = silkChunks[i];
			bool filled = i < cur;
			string steadyClip = glowing && !string.IsNullOrEmpty(slot.ClipGlow) ? slot.ClipGlow : slot.ClipIdle;

			if (first)
			{
				if (slot.Rend != null) slot.Rend.enabled = filled;
				if (filled && slot.Anim != null && !string.IsNullOrEmpty(steadyClip))
				{
					slot.Anim.Play(steadyClip);
				}
			}
			else if (filled && i >= lastSilk)
			{
				if (slot.Rend != null) slot.Rend.enabled = true;
				if (slot.Anim != null && !string.IsNullOrEmpty(slot.ClipUp))
				{
					string next = steadyClip;
					slot.Anim.AnimationCompleted = (a, c) =>
					{
						a.AnimationCompleted = null;
						if (!string.IsNullOrEmpty(next)) a.Play(next);
					};
					slot.Anim.PlayFromFrame(slot.ClipUp, 0);
				}
				else if (slot.Anim != null && !string.IsNullOrEmpty(steadyClip))
				{
					slot.Anim.Play(steadyClip);
				}
			}
			else if (!filled && i < lastSilk)
			{
				if (slot.Anim != null && !string.IsNullOrEmpty(slot.ClipDown))
				{
					slot.Anim.AnimationCompleted = (a, c) =>
					{
						a.AnimationCompleted = null;
						if (slot.Rend != null) slot.Rend.enabled = false;
					};
					slot.Anim.PlayFromFrame(slot.ClipDown, 0);
				}
				else if (slot.Rend != null)
				{
					slot.Rend.enabled = false;
				}
			}
			else if (filled && glowing != lastSilkGlowing)
			{
				if (slot.Anim != null && !string.IsNullOrEmpty(steadyClip))
				{
					slot.Anim.Play(steadyClip);
				}
			}
		}
		lastSilk = cur;
		lastSilkGlowing = glowing;
	}

	private void UpdateSoulOrb(PvpFighter p2)
	{
		float dt = Time.unscaledDeltaTime;
		int silk = p2.Silk;
		int maxSilk = p2.MaxSilk;

		float targetLevel = Mathf.Clamp(Mathf.Min(silk, 9), 0f, 9f);
		orbLevel = (orbLevel < 0f)
			? targetLevel
			: Mathf.MoveTowards(orbLevel, targetLevel, dt * Mathf.Max(5f, Mathf.Abs(targetLevel - orbLevel) * 9f));

		if ((bool)orbLiquid)
		{
			Vector3 lp = orbLiquid.localPosition;
			orbLiquid.localPosition = new Vector3(lp.x, -0.59f + orbLevel * 0.18810001f, lp.z);
		}
		if ((bool)orbWaterDrawn)
		{
			orbWaterDrawn.enabled = orbLevel > 0.05f;
		}
		bool canCast = silk >= 4;
		if ((bool)orbWater)
		{
			orbWater.color = Color.Lerp(orbWater.color, canCast ? Color.white : new Color(0.62f, 0.62f, 0.68f), dt * 8f);
		}
		if ((bool)orbEyes)
		{
			Color c = orbEyes.color;
			c.a = Mathf.MoveTowards(c.a, (silk >= 6) ? 1f : 0f, dt * 4f);
			orbEyes.color = c;
		}
		if ((bool)orbFull)
		{
			bool isFull = orbLevel >= 8.95f;
			if (orbFull.activeSelf != isFull) orbFull.SetActive(isFull);
		}
		if (orbHad >= 0 && silk > orbHad)
		{
			orbLight = 1f;
			if (orbHad < 4 && canCast)
			{
				if ((bool)orbGlitter) orbGlitter.Play();
				if ((bool)orbBurst)
				{
					orbBurst.SetActive(true);
					orbBurst.GetComponent<tk2dSpriteAnimator>()?.PlayFromFrame(0);
				}
			}
		}
		orbHad = silk;

		if ((bool)orbBurst && orbBurst.activeSelf)
		{
			tk2dSpriteAnimator? anim = orbBurst.GetComponent<tk2dSpriteAnimator>();
			if (anim != null && !anim.Playing) orbBurst.SetActive(false);
		}
		orbLight = Mathf.MoveTowards(orbLight, 0f, dt * 4f);
		if (orbFlash is SpriteRenderer sr)
		{
			sr.enabled = orbLight > 0f;
			sr.color = new Color(1f, 1f, 1f, orbLight * 0.55f);
		}

		for (int i = 0; i < orbVessels.Length; i++)
		{
			Transform v = orbVessels[i];
			bool hasVessel = maxSilk > 9 + i * 3;
			int fill = hasVessel ? Mathf.Clamp(silk - 9 - i * 3, 0, 3) : -1;
			float targetScale = (fill == 3) ? 1f : 0.8f;
			v.localScale = Vector3.MoveTowards(v.localScale, new Vector3(targetScale, targetScale, 1f), dt * 2f);
			if (orbParts[i] != fill)
			{
				bool gained = fill > orbParts[i];
				orbParts[i] = fill;
				Renderer? vr = v.GetComponent<Renderer>();
				if (vr != null) vr.enabled = hasVessel;
				if (hasVessel)
				{
					v.GetComponent<tk2dSpriteAnimator>()?.Play(fill switch
					{
						0 => gained ? "V_Empty" : "V_DownToEmpty",
						1 => gained ? "V_UpToQuarter" : "V_DownToQuarter",
						2 => gained ? "V_UpTo3Quarter" : "V_DownTo3Quarter",
						_ => gained ? "V_UpToFull" : "V_Full",
					});
				}
			}
		}
	}
}
