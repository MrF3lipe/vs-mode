using System;
using System.Reflection;
using GlobalEnums;
using UnityEngine;

namespace CrossBosses;

internal static class PvpHud
{
	private static Texture2D? whiteTex;
	private static Texture2D? nativeFullMask;
	private static Texture2D? nativeEmptyMask;
	private static Texture2D? nativeCrestFrame;
	private static Texture2D? fallbackFullMask;
	private static Texture2D? fallbackEmptyMask;
	private static Texture2D? soulOrbRingTex;
	private static Texture2D? soulOrbFillTex;
	private static Material? liftMat;

	private static float nextProbe;
	private static int lastMasks = -1;
	private static float hurtUntil = -10f;
	private static float healUntil = -10f;

	private static void EnsureFallbacks()
	{
		if (whiteTex == null)
		{
			whiteTex = new Texture2D(1, 1, TextureFormat.RGBA32, false) { hideFlags = HideFlags.DontSave };
			whiteTex.SetPixel(0, 0, Color.white);
			whiteTex.Apply();
		}
		if (fallbackFullMask == null)
		{
			fallbackFullMask = BuildMaskTexture(new Color(0.95f, 0.94f, 0.91f, 1f), new Color(0.14f, 0.12f, 0.15f, 1f), filled: true);
		}
		if (fallbackEmptyMask == null)
		{
			fallbackEmptyMask = BuildMaskTexture(new Color(0.16f, 0.15f, 0.18f, 0.85f), new Color(0.45f, 0.43f, 0.46f, 0.8f), filled: false);
		}
		if (soulOrbRingTex == null)
		{
			soulOrbRingTex = BuildOrbTexture(ringOnly: true);
		}
		if (soulOrbFillTex == null)
		{
			soulOrbFillTex = BuildOrbTexture(ringOnly: false);
		}
	}

	private static void ProbeNativeSprites()
	{
		if (nativeFullMask != null && nativeEmptyMask != null && nativeCrestFrame != null)
		{
			return;
		}
		if (Time.unscaledTime < nextProbe)
		{
			return;
		}
		nextProbe = Time.unscaledTime + 1.0f;

		try
		{
			GameCameras? gc = GameCameras.SilentInstance;
			if (!gc || !gc.hudCanvasSlideOut) return;
			Transform root = gc.hudCanvasSlideOut.transform;

			if (nativeFullMask == null || nativeEmptyMask == null)
			{
				foreach (tk2dBaseSprite sp in root.GetComponentsInChildren<tk2dBaseSprite>(includeInactive: true))
				{
					if (!sp) continue;
					string n = sp.name.ToLowerInvariant();
					bool isHealth = n == "health" || n.StartsWith("health ", StringComparison.Ordinal) || n.StartsWith("health_", StringComparison.Ordinal);
					if (!isHealth) continue;
					if (sp.GetComponentInParent<BlueHealth>() != null) continue;

					tk2dSpriteAnimator anim = sp.GetComponent<tk2dSpriteAnimator>();
					if (nativeFullMask == null)
					{
						tk2dSpriteDefinition? def = FindClipDef(anim, "Idle", contains: true) ?? sp.GetCurrentSpriteDef();
						nativeFullMask = RasterizeDef(def, 96);
					}
					if (nativeEmptyMask == null)
					{
						tk2dSpriteDefinition? def = FindClipDef(anim, "empty", contains: true);
						nativeEmptyMask = RasterizeDef(def, 96);
					}
					if (nativeFullMask != null && nativeEmptyMask != null) break;
				}
			}

			if (nativeCrestFrame == null)
			{
				BindOrbHudFrame frame = root.GetComponentInChildren<BindOrbHudFrame>(includeInactive: true);
				if (frame != null)
				{
					tk2dSpriteAnimator anim = frame.GetComponent<tk2dSpriteAnimator>();
					tk2dSpriteDefinition? def = null;
					if (anim != null && anim.CurrentClip != null && anim.CurrentClip.frames != null && anim.CurrentClip.frames.Length > 0)
					{
						var f0 = anim.CurrentClip.frames[0];
						if (f0.spriteCollection != null && f0.spriteCollection.inst != null && f0.spriteId >= 0 && f0.spriteId < f0.spriteCollection.inst.spriteDefinitions.Length)
						{
							def = f0.spriteCollection.inst.spriteDefinitions[f0.spriteId];
						}
					}
					if (def == null)
					{
						tk2dBaseSprite bsp = frame.GetComponent<tk2dBaseSprite>();
						if (bsp != null) def = bsp.GetCurrentSpriteDef();
					}
					if (def == null && anim != null)
					{
						def = FindClipDef(anim, "Idle", contains: true);
					}
					nativeCrestFrame = RasterizeDef(def, 160);
				}
			}
		}
		catch (Exception ex)
		{
			Game.Log.LogWarning($"[LocalPvP] HUD sprite probe warning: {ex.Message}");
		}
	}

	private static tk2dSpriteDefinition? FindClipDef(tk2dSpriteAnimator? anim, string part, bool contains)
	{
		if (anim == null || anim.Library == null || anim.Library.clips == null) return null;
		foreach (var clip in anim.Library.clips)
		{
			if (clip == null || string.IsNullOrEmpty(clip.name) || clip.frames == null || clip.frames.Length == 0) continue;
			bool match = contains
				? clip.name.IndexOf(part, StringComparison.OrdinalIgnoreCase) >= 0
				: string.Equals(clip.name, part, StringComparison.OrdinalIgnoreCase);
			if (!match) continue;
			var f0 = clip.frames[0];
			if (f0.spriteCollection == null || f0.spriteCollection.inst == null) continue;
			var defs = f0.spriteCollection.inst.spriteDefinitions;
			if (defs != null && f0.spriteId >= 0 && f0.spriteId < defs.Length)
			{
				return defs[f0.spriteId];
			}
		}
		return null;
	}

	private static Texture2D? RasterizeDef(tk2dSpriteDefinition? d, int maxDim)
	{
		if (d == null || d.positions == null || d.uvs == null || d.indices == null || d.indices.Length < 3) return null;
		Material? mat = d.materialInst ? d.materialInst : d.material;
		if (mat == null || mat.mainTexture == null) return null;

		float minX = float.MaxValue, minY = float.MaxValue, maxX = float.MinValue, maxY = float.MinValue;
		for (int i = 0; i < d.positions.Length; i++)
		{
			Vector3 p = d.positions[i];
			if (p.x < minX) minX = p.x;
			if (p.x > maxX) maxX = p.x;
			if (p.y < minY) minY = p.y;
			if (p.y > maxY) maxY = p.y;
		}
		float bw = maxX - minX;
		float bh = maxY - minY;
		if (bw <= 0.0001f || bh <= 0.0001f) return null;

		float aspect = bw / bh;
		int w = (aspect >= 1f) ? maxDim : Mathf.Max(8, Mathf.RoundToInt(maxDim * aspect));
		int h = (aspect >= 1f) ? Mathf.Max(8, Mathf.RoundToInt(maxDim / aspect)) : maxDim;

		if (liftMat == null)
		{
			Shader sh = Shader.Find("Sprites/Default") ?? Shader.Find("Unlit/Transparent");
			if (sh == null) return null;
			liftMat = new Material(sh) { hideFlags = HideFlags.DontSave };
		}

		RenderTexture rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32);
		RenderTexture prev = RenderTexture.active;
		try
		{
			RenderTexture.active = rt;
			GL.Clear(true, true, Color.clear);
			GL.PushMatrix();
			GL.LoadPixelMatrix(0f, w, h, 0f);
			liftMat.mainTexture = mat.mainTexture;
			liftMat.SetPass(0);
			GL.Begin(GL.TRIANGLES);
			GL.Color(Color.white);
			for (int i = 0; i < d.indices.Length; i++)
			{
				int idx = d.indices[i];
				GL.TexCoord(d.uvs[idx]);
				float vx = (d.positions[idx].x - minX) / bw * w;
				float vy = h - (d.positions[idx].y - minY) / bh * h;
				GL.Vertex3(vx, vy, 0f);
			}
			GL.End();
			GL.PopMatrix();

			Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
			{
				filterMode = FilterMode.Bilinear,
				wrapMode = TextureWrapMode.Clamp,
				hideFlags = HideFlags.DontSave
			};
			tex.ReadPixels(new Rect(0f, 0f, w, h), 0, 0);
			tex.Apply();
			return tex;
		}
		finally
		{
			RenderTexture.active = prev;
			RenderTexture.ReleaseTemporary(rt);
		}
	}

	private static Texture2D BuildMaskTexture(Color fill, Color border, bool filled)
	{
		const int w = 36;
		const int h = 44;
		var tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
		{
			filterMode = FilterMode.Bilinear,
			wrapMode = TextureWrapMode.Clamp,
			hideFlags = HideFlags.DontSave
		};
		float cx = w * 0.5f;
		float cy = h * 0.52f;
		float rx = w * 0.36f;
		float ry = h * 0.42f;
		for (int y = 0; y < h; y++)
		{
			for (int x = 0; x < w; x++)
			{
				float dx = (x - cx) / rx;
				float dy = (y - cy) / ry;
				float taper = (y < cy) ? (1f + (cy - y) / (h * 1.4f)) : 1f;
				float d = (dx * taper) * (dx * taper) + dy * dy;
				if (d <= 0.76f) tex.SetPixel(x, y, filled ? fill : new Color(fill.r, fill.g, fill.b, 0.35f));
				else if (d <= 1.0f) tex.SetPixel(x, y, border);
				else tex.SetPixel(x, y, Color.clear);
			}
		}
		tex.Apply();
		return tex;
	}

	private static Texture2D BuildOrbTexture(bool ringOnly)
	{
		const int size = 96;
		var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
		{
			filterMode = FilterMode.Bilinear,
			wrapMode = TextureWrapMode.Clamp,
			hideFlags = HideFlags.DontSave
		};
		float c = size * 0.5f;
		float rOuter = size * 0.46f;
		float rInner = size * 0.39f;
		for (int y = 0; y < size; y++)
		{
			for (int x = 0; x < size; x++)
			{
				float dist = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c));
				if (ringOnly)
				{
					if (dist <= rOuter && dist >= rInner)
						tex.SetPixel(x, y, new Color(0.92f, 0.91f, 0.88f, 0.95f));
					else if (dist < rInner)
						tex.SetPixel(x, y, new Color(0.05f, 0.06f, 0.09f, 0.78f));
					else
						tex.SetPixel(x, y, Color.clear);
				}
				else
				{
					if (dist <= rInner - 1.5f)
						tex.SetPixel(x, y, Color.white);
					else
						tex.SetPixel(x, y, Color.clear);
				}
			}
		}
		tex.Apply();
		return tex;
	}

	private static bool UsesSilkHud(PvpFighter p2)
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

	public static void Reset()
	{
		lastMasks = -1;
		hurtUntil = -10f;
		healUntil = -10f;
	}

	public static void Draw()
	{
		if (Event.current == null || Event.current.type != EventType.Repaint) return;
		if (!PvpManager.Enabled || !PvpManager.InMatch || PvpManager.P2 == null) return;
		if (GameManager.SilentInstance != null && GameManager.SilentInstance.isPaused) return;
		if (HudGlobalHide.IsHidden) return;

		PvpFighter p2 = PvpManager.P2;
		EnsureFallbacks();
		ProbeNativeSprites();

		if (lastMasks >= 0)
		{
			if (p2.Masks < lastMasks) hurtUntil = Time.unscaledTime + 0.35f;
			else if (p2.Masks > lastMasks) healUntil = Time.unscaledTime + 0.35f;
		}
		lastMasks = p2.Masks;

		float scale = Mathf.Clamp(Screen.height / 1080f, 0.55f, 2.2f);
		float marginX = 48f * scale;
		float marginY = 38f * scale;
		float rightEdge = Screen.width - marginX;
		float topEdge = marginY;

		bool usesSilk = UsesSilkHud(p2);
		bool hurtFlash = Time.unscaledTime < hurtUntil;
		bool healFlash = Time.unscaledTime < healUntil;

		Color savedColor = GUI.color;
		try
		{
			// 1. Far-right emblem: Mirrored native Crest/BindOrb frame (Silk fighters) OR Soul Vessel Orb (Soul fighters)
			float emblemW = 92f * scale;
			float emblemH = 92f * scale;
			float emblemX = rightEdge - emblemW;
			float emblemY = topEdge - 6f * scale;

			if (usesSilk)
			{
				Texture2D? crestTex = nativeCrestFrame;
				if (crestTex != null)
				{
					GUI.color = new Color(0f, 0f, 0f, 0.45f);
					GUI.DrawTextureWithTexCoords(
						new Rect(emblemX + 2f * scale, emblemY + 3f * scale, emblemW, emblemH),
						crestTex,
						new Rect(1f, 0f, -1f, 1f));

					GUI.color = p2.Dead ? new Color(0.6f, 0.6f, 0.65f, 0.75f) : Color.white;
					GUI.DrawTextureWithTexCoords(
						new Rect(emblemX, emblemY, emblemW, emblemH),
						crestTex,
						new Rect(1f, 0f, -1f, 1f));
				}
			}
			else
			{
				// Soul Vessel Orb (mirrors Hollow Knight / VS Mode Orb style for Soul fighters)
				float fillRatio = (p2.MaxSilk > 0) ? Mathf.Clamp01((float)p2.Silk / p2.MaxSilk) : 0f;
				bool canFocus = p2.Silk >= 3;
				if (soulOrbRingTex != null)
				{
					GUI.color = new Color(0f, 0f, 0f, 0.45f);
					GUI.DrawTexture(new Rect(emblemX + 2f * scale, emblemY + 3f * scale, emblemW, emblemH), soulOrbRingTex);
					GUI.color = p2.Dead ? new Color(0.55f, 0.55f, 0.6f, 0.75f) : Color.Lerp(Color.white, p2.Fighter.Colour, 0.25f);
					GUI.DrawTexture(new Rect(emblemX, emblemY, emblemW, emblemH), soulOrbRingTex);
				}
				if (soulOrbFillTex != null && fillRatio > 0.01f)
				{
					float fillH = emblemH * fillRatio;
					float fillY = emblemY + (emblemH - fillH);
					GUI.color = canFocus
						? new Color(1f, 0.99f, 0.96f, 0.95f)
						: Color.Lerp(new Color(0.75f, 0.80f, 0.88f, 0.85f), p2.Fighter.Colour, 0.25f);
					GUI.DrawTextureWithTexCoords(
						new Rect(emblemX, fillY, emblemW, fillH),
						soulOrbFillTex,
						new Rect(0f, 0f, 1f, fillRatio));
				}
			}

			// 2. Native Health Masks right-to-left beside the emblem (exact DualHudRenderer proportions)
			Texture2D fullMask = nativeFullMask ?? fallbackFullMask!;
			Texture2D emptyMask = nativeEmptyMask ?? fallbackEmptyMask!;
			int visibleRegular = Mathf.Min(p2.MaxMasks, 12);
			float maskW = 36f * scale;
			float maskH = 44f * scale;
			float maskStep = 33f * scale;
			float maskStartRight = emblemX - 8f * scale;
			float maskY = topEdge + 6f * scale;

			for (int i = 0; i < visibleRegular; i++)
			{
				float mx = maskStartRight - (i + 1) * maskStep;
				bool isFull = i < p2.Masks;
				Texture2D tex = isFull ? fullMask : emptyMask;

				GUI.color = new Color(0f, 0f, 0f, 0.42f);
				GUI.DrawTexture(new Rect(mx + 1.5f * scale, maskY + 2.5f * scale, maskW, maskH), tex, ScaleMode.ScaleToFit);

				Color tint = Color.white;
				if (p2.Dead) tint = new Color(0.55f, 0.55f, 0.60f, 0.65f);
				else if (hurtFlash && isFull) tint = new Color(1f, 0.62f, 0.62f, 1f);
				else if (healFlash && isFull) tint = new Color(1f, 0.98f, 0.80f, 1f);

				GUI.color = tint;
				GUI.DrawTexture(new Rect(mx, maskY, maskW, maskH), tex, ScaleMode.ScaleToFit);
			}

			// 3. Resource bar beneath masks (Silk Spool for Silk fighters; Soul Pips for Soul fighters)
			if (usesSilk)
			{
				int segments = Mathf.Clamp(p2.MaxSilk, 1, 18);
				int bindCost = 9;
				float spoolW = Mathf.Clamp(Mathf.Max(visibleRegular, 6) * maskStep, 180f * scale, 340f * scale);
				float spoolH = 11f * scale;
				float spoolX = maskStartRight - spoolW;
				float spoolY = maskY + maskH + 8f * scale;

				GUI.color = new Color(0.05f, 0.05f, 0.07f, 0.72f);
				GUI.DrawTexture(new Rect(spoolX - 2f * scale, spoolY - 2f * scale, spoolW + 4f * scale, spoolH + 4f * scale), whiteTex);

				GUI.color = new Color(0.55f, 0.53f, 0.50f, 0.55f);
				GUI.DrawTexture(new Rect(spoolX - 1f * scale, spoolY - 1f * scale, spoolW + 2f * scale, 1f * scale), whiteTex);
				GUI.DrawTexture(new Rect(spoolX - 1f * scale, spoolY + spoolH, spoolW + 2f * scale, 1f * scale), whiteTex);

				bool canBind = p2.Silk >= bindCost;
				Color silkColor = canBind ? new Color(1.0f, 0.99f, 0.93f, 1.0f) : new Color(0.84f, 0.84f, 0.82f, 0.92f);
				float gap = 2f * scale;
				float segW = (spoolW - gap * (segments - 1)) / segments;

				for (int s = 0; s < segments; s++)
				{
					float sx = maskStartRight - (s + 1) * segW - s * gap;
					bool filled = s < p2.Silk;
					GUI.color = filled ? silkColor : new Color(0.22f, 0.21f, 0.24f, 0.55f);
					GUI.DrawTexture(new Rect(sx, spoolY, segW, spoolH), whiteTex);

					if (s == bindCost - 1 && bindCost < segments)
					{
						GUI.color = canBind ? new Color(1f, 0.92f, 0.55f, 0.95f) : new Color(0.75f, 0.72f, 0.68f, 0.75f);
						GUI.DrawTexture(new Rect(sx - 1f * scale, spoolY - 3f * scale, 2f * scale, spoolH + 6f * scale), whiteTex);
					}
				}
			}
			else
			{
				// Soul fighters: 3 Soul focus vessels/pips right-to-left beneath the masks (3 soul = 1 focus)
				int pips = 6;
				float pipW = 28f * scale;
				float pipH = 9f * scale;
				float pipGap = 6f * scale;
				float pipY = maskY + maskH + 10f * scale;
				int filledPips = Mathf.Clamp(p2.Silk / 3, 0, pips);
				Color soulCol = Color.Lerp(new Color(0.95f, 0.97f, 1f, 0.96f), p2.Fighter.Colour, 0.2f);
				for (int i = 0; i < pips; i++)
				{
					float px = maskStartRight - (i + 1) * pipW - i * pipGap;
					GUI.color = new Color(0.05f, 0.05f, 0.07f, 0.7f);
					GUI.DrawTexture(new Rect(px - 1.5f * scale, pipY - 1.5f * scale, pipW + 3f * scale, pipH + 3f * scale), whiteTex);
					GUI.color = (i < filledPips) ? soulCol : new Color(0.24f, 0.25f, 0.30f, 0.55f);
					GUI.DrawTexture(new Rect(px, pipY, pipW, pipH), whiteTex);
				}
			}
		}
		finally
		{
			GUI.color = savedColor;
		}
	}
}
