using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CrossBosses;

internal sealed class Halo : MonoBehaviour
{
	private static readonly int Amount = Shader.PropertyToID("_FlashAmount");

	private static readonly int Tint = Shader.PropertyToID("_FlashColor");

	private static readonly (float Far, int Many, float Strong)[] Rings = new (float, int, float)[3]
	{
		(0.07f, 10, 0.075f),
		(0.17f, 14, 0.045f),
		(0.3f, 18, 0.028f)
	};

	private MeshFilter shape;

	private MeshRenderer skin;

	private readonly List<(MeshFilter Shape, MeshRenderer Skin)> all = new List<(MeshFilter, MeshRenderer)>();

	private readonly Dictionary<Texture, Material[]> inks = new Dictionary<Texture, Material[]>();

	private Color colour;

	private Transform holder;

	public static void Give(GameObject body, Color? colour)
	{
		Halo halo = body.GetComponent<Halo>();
		if (colour.HasValue)
		{
			Color valueOrDefault = colour.GetValueOrDefault();
			if (!halo)
			{
				halo = body.AddComponent<Halo>();
			}
			if (!(halo.colour == valueOrDefault))
			{
				halo.colour = valueOrDefault;
				halo.Clear();
			}
		}
		else if ((bool)halo)
		{
			UnityEngine.Object.Destroy(halo);
		}
	}

	private void Awake()
	{
		shape = GetComponent<MeshFilter>();
		skin = GetComponent<MeshRenderer>();
		holder = new GameObject("Halo")
		{
			layer = base.gameObject.layer
		}.transform;
		holder.SetParent(transform, worldPositionStays: false);
		for (int i = 0; i < Rings.Length; i++)
		{
			for (int j = 0; j < Rings[i].Many; j++)
			{
				float f = ((float)j + (float)i * 0.5f) * MathF.PI * 2f / (float)Rings[i].Many;
				GameObject gameObject = new GameObject("Light " + i)
				{
					layer = base.gameObject.layer
				};
				gameObject.transform.SetParent(holder, worldPositionStays: false);
				gameObject.transform.localPosition = new Vector3(Mathf.Cos(f), Mathf.Sin(f), 0f) * Rings[i].Far + Vector3.forward * 0.002f;
				all.Add((gameObject.AddComponent<MeshFilter>(), gameObject.AddComponent<MeshRenderer>()));
			}
		}
	}

	private void Clear()
	{
		foreach (Material item in inks.Values.SelectMany((Material[] m) => m))
		{
			UnityEngine.Object.Destroy(item);
		}
		inks.Clear();
	}

	private void LateUpdate()
	{
		bool flag = skin.enabled && (bool)skin.sharedMaterial && (bool)skin.sharedMaterial.mainTexture && (bool)shape.sharedMesh;
		if (holder.gameObject.activeSelf != flag)
		{
			holder.gameObject.SetActive(flag);
		}
		if (!flag)
		{
			return;
		}
		Texture mainTexture = skin.sharedMaterial.mainTexture;
		if (!inks.TryGetValue(mainTexture, out Material[] value))
		{
			value = (inks[mainTexture] = Rings.Select(((float Far, int Many, float Strong) r) =>
			{
				Material material = new Material(skin.sharedMaterial);
				material.hideFlags = HideFlags.DontSave;
				material.color = new Color(1f, 1f, 1f, r.Strong);
				material.SetFloat(Amount, 1f);
				material.SetColor(Tint, colour);
				return material;
			}).ToArray());
		}
		int num = 0;
		for (int num2 = 0; num2 < Rings.Length; num2++)
		{
			int num3 = 0;
			while (num3 < Rings[num2].Many)
			{
				var (meshFilter, meshRenderer) = all[num];
				if (meshFilter.sharedMesh != shape.sharedMesh)
				{
					meshFilter.sharedMesh = shape.sharedMesh;
				}
				if (meshRenderer.sharedMaterial != value[num2])
				{
					meshRenderer.sharedMaterial = value[num2];
				}
				meshRenderer.sortingLayerID = skin.sortingLayerID;
				meshRenderer.sortingOrder = skin.sortingOrder;
				num3++;
				num++;
			}
		}
	}

	private void OnDestroy()
	{
		Clear();
		if ((bool)holder)
		{
			UnityEngine.Object.Destroy(holder.gameObject);
		}
	}
}
