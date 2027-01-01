using System;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CrossBosses;

internal class StandIn : MonoBehaviour
{
	private const string Hearts = "Memory Heart Death";

	private static readonly int Amount = Shader.PropertyToID("_FlashAmount");

	private static readonly int Tint = Shader.PropertyToID("_FlashColor");

	private Renderer own;

	private Renderer copy;

	private MaterialPropertyBlock block;

	private Vector3 off;

	private Vector3 size;

	private bool turned;

	private bool white;

	internal static void Prepare(Scene scene)
	{
		GameObject[] rootGameObjects = scene.GetRootGameObjects();
		for (int i = 0; i < rootGameObjects.Length; i++)
		{
			tk2dSprite[] componentsInChildren = rootGameObjects[i].GetComponentsInChildren<tk2dSprite>(includeInactive: true);
			foreach (tk2dSprite tk2dSprite2 in componentsInChildren)
			{
				if (tk2dSprite2.name.StartsWith("Hornet") && tk2dSprite2.name.IndexOf("dummy", StringComparison.OrdinalIgnoreCase) > 0)
				{
					Take(tk2dSprite2.gameObject);
				}
			}
		}
		if (scene.name.IndexOf("memory", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return;
		}
		foreach (Transform item in (from t in Resources.FindObjectsOfTypeAll<Transform>()
			where t.name == "Memory Heart Death"
			select t).ToList())
		{
			Transform transform = item.Find("Hornet");
			if ((object)transform != null)
			{
				Take(transform.gameObject);
			}
		}
	}

	private static void Take(GameObject hers)
	{
		if ((bool)hers.GetComponent<Renderer>() && !hers.GetComponent<StandIn>())
		{
			hers.AddComponent<StandIn>();
		}
	}

	private void OnEnable()
	{
		if ((bool)copy)
		{
			UnityEngine.Object.Destroy(copy.gameObject);
		}
		own = GetComponent<Renderer>();
		own.forceRenderingOff = false;
		GameObject hero = KnightMod.Hero;
		tk2dSpriteAnimator tk2dSpriteAnimator2;
		if ((bool)Shell.Worn)
		{
			tk2dSpriteAnimator2 = Shell.Worn.Picture;
		}
		else
		{
			tk2dSpriteAnimator2 = (KnightMod.Active ? KnightMod.Animator : null);
		}
		if (!tk2dSpriteAnimator2 || !hero)
		{
			return;
		}
		MeshFilter component = tk2dSpriteAnimator2.GetComponent<MeshFilter>();
		if ((object)component == null || !component.sharedMesh)
		{
			return;
		}
		MeshRenderer component2 = tk2dSpriteAnimator2.GetComponent<MeshRenderer>();
		if ((object)component2 != null && (bool)component2.sharedMaterial)
		{
			white = own is SpriteRenderer;
			if (block == null)
			{
				block = new MaterialPropertyBlock();
			}
			GameObject gameObject = new GameObject("Cross Bosses stand-in");
			SceneManager.MoveGameObjectToScene(gameObject, base.gameObject.scene);
			Mesh mesh = UnityEngine.Object.Instantiate(component.sharedMesh);
			gameObject.AddComponent<MeshFilter>().mesh = mesh;
			Material source;
			if (white && (bool)HeroController.SilentInstance)
			{
				source = HeroController.SilentInstance.GetComponent<MeshRenderer>().sharedMaterial;
			}
			else
			{
				source = (white ? component2.sharedMaterial : own.sharedMaterial);
			}
			copy = gameObject.AddComponent<MeshRenderer>();
			copy.material = new Material(source)
			{
				mainTexture = component2.sharedMaterial.mainTexture
			};
			gameObject.layer = base.gameObject.layer;
			own.forceRenderingOff = true;
			turned = (Shell.Worn ? Shell.Worn.Rightward : KnightMod.FacingRight);
			size = tk2dSpriteAnimator2.transform.lossyScale;
			off = (white ? Vector3.Scale(-mesh.bounds.center, size) : (tk2dSpriteAnimator2.transform.position - hero.transform.position));
			LateUpdate();
		}
	}

	private void LateUpdate()
	{
		if ((bool)copy)
		{
			float num = (((white ? (transform.lossyScale.x > 0f) : (transform.lossyScale.x < 0f)) == turned) ? 1 : (-1));
			copy.transform.SetPositionAndRotation((white ? own.bounds.center : transform.position) + new Vector3(off.x * num, off.y, white ? 0f : off.z), transform.rotation);
			copy.transform.localScale = new Vector3(size.x * num, size.y, size.z);
			copy.enabled = own.enabled;
			copy.sortingLayerID = own.sortingLayerID;
			copy.sortingOrder = own.sortingOrder;
			if (white)
			{
				copy.GetPropertyBlock(block);
				Color color = ((SpriteRenderer)own).color;
				block.SetFloat(Amount, 1f);
				block.SetColor(Tint, color);
				copy.enabled &= color.a > 0.05f;
			}
			else
			{
				own.GetPropertyBlock(block);
			}
			copy.SetPropertyBlock(block);
		}
	}

	private void OnDisable()
	{
		if ((bool)copy)
		{
			copy.enabled = false;
		}
	}

	private void OnDestroy()
	{
		if ((bool)copy)
		{
			UnityEngine.Object.Destroy(copy.gameObject);
		}
	}
}
