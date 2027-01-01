using UnityEngine;

namespace CrossBosses;

internal sealed class Dyed : MonoBehaviour
{
	private static readonly int Turn = Shader.PropertyToID("_HueShift");

	private static Shader? able;

	public float Hue;

	private tk2dSprite sprite;

	private Renderer skin;

	private float on;

	private Material? met;

	public static void Give(GameObject body, float hue)
	{
		tk2dSprite[] componentsInChildren = body.GetComponentsInChildren<tk2dSprite>(includeInactive: true);
		foreach (tk2dSprite tk2dSprite2 in componentsInChildren)
		{
			Dyed dyed = tk2dSprite2.GetComponent<Dyed>();
			if (!dyed)
			{
				if (hue == 0f)
				{
					continue;
				}
				dyed = tk2dSprite2.gameObject.AddComponent<Dyed>();
			}
			dyed.Hue = hue;
		}
	}

	private void OnEnable()
	{
		sprite = GetComponent<tk2dSprite>();
		skin = GetComponent<Renderer>();
		on = 0f;
		LateUpdate();
	}

	private void LateUpdate()
	{
		if (!sprite || !sprite.Collection)
		{
			return;
		}
		if (on != Hue)
		{
			on = Hue;
			if (Hue == 0f)
			{
				sprite.DisableKeyword("CAN_HUESHIFT");
			}
			else
			{
				sprite.EnableKeyword("CAN_HUESHIFT");
			}
			sprite.SetFloat(Turn, Hue);
		}
		if (Hue == 0f)
		{
			return;
		}
		Material sharedMaterial = skin.sharedMaterial;
		if ((object)sharedMaterial == null || !sharedMaterial || met == sharedMaterial)
		{
			return;
		}
		met = sharedMaterial;
		object obj;
		if (!able)
		{
			if ((bool)HeroController.SilentInstance)
			{
				Shader shader = HeroController.SilentInstance.GetComponent<MeshRenderer>().sharedMaterial.shader;
				if ((object)shader != null && shader.name.EndsWith("ColorFlash"))
				{
					obj = shader;
					goto IL_00ff;
				}
			}
			obj = null;
			goto IL_00ff;
		}
		goto IL_0104;
		IL_00ff:
		able = (Shader?)obj;
		goto IL_0104;
		IL_0104:
		if ((bool)able && !(sharedMaterial.shader == able) && !(sharedMaterial.shader.name != able.name))
		{
			sharedMaterial.shader = able;
			sharedMaterial.EnableKeyword("CAN_HUESHIFT");
			sharedMaterial.SetFloat(Turn, Hue);
		}
	}
}
