using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CrossBosses;

internal static class Doubles
{
	private static readonly List<Renderer> hidden = new List<Renderer>();

	private static tk2dSpriteAnimation? of;

	private static readonly HashSet<tk2dSpriteCollectionData> hers = new HashSet<tk2dSpriteCollectionData>();

	private static string told = "";

	private static IEnumerable<GameObject> Models(HeroController h)
	{
		return new GameObject[8] { h.spikeDeathPrefab, h.coalSpikeDeathPrefab, h.acidDeathPrefab, h.lavaDeathPrefab, h.coalDeathPrefab, h.zapDeathPrefab, h.sinkDeathPrefab, h.steamDeathPrefab }.Where((GameObject p) => p);
	}

	public static void Hide(tk2dSpriteAnimation her)
	{
		if (of != her)
		{
			of = her;
			hers.Clear();
			foreach (tk2dSpriteCollectionData item in (from f in her.clips.Where((tk2dSpriteAnimationClip c) => c.frames != null).SelectMany((tk2dSpriteAnimationClip c) => c.frames)
				select f.spriteCollection).Distinct())
			{
				if ((bool)item)
				{
					hers.Add(item);
				}
			}
		}
		foreach (GameObject item2 in Models(HeroController.instance))
		{
			foreach (GameObject item3 in item2.GetSpawned())
			{
				if (!item3 || !item3.activeInHierarchy)
				{
					continue;
				}
				if (told != item2.name)
				{
					told = item2.name;
					Game.Log.LogInfo(item2.name + ": " + string.Join(", ", item3.GetComponentsInChildren<Renderer>(includeInactive: true).Select((Renderer r) =>
					{
						string name = r.name;
						tk2dBaseSprite component2 = r.GetComponent<tk2dBaseSprite>();
						string text = name;
						string text2 = (((object)component2 != null && (bool)component2) ? (" (" + component2.Collection?.name + (hers.Contains(component2.Collection) ? ", hers" : "") + ")") : ((r is SpriteRenderer spriteRenderer && (bool)spriteRenderer.sprite) ? (" (" + spriteRenderer.sprite.name + ")") : ""));
						return text + text2;
					})));
				}
				tk2dBaseSprite[] componentsInChildren = item3.GetComponentsInChildren<tk2dBaseSprite>();
				foreach (tk2dBaseSprite tk2dBaseSprite2 in componentsInChildren)
				{
					if ((bool)tk2dBaseSprite2.Collection && hers.Contains(tk2dBaseSprite2.Collection))
					{
						Renderer component = tk2dBaseSprite2.GetComponent<Renderer>();
						if ((object)component != null && (bool)component && !component.forceRenderingOff)
						{
							component.forceRenderingOff = true;
							hidden.Add(component);
						}
					}
				}
			}
		}
	}

	public static void Show()
	{
		foreach (Renderer item in hidden)
		{
			if ((bool)item)
			{
				item.forceRenderingOff = false;
			}
		}
		hidden.Clear();
	}
}
