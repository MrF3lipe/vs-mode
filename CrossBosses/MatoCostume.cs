using UnityEngine;

namespace CrossBosses;

internal class MatoCostume : HallowCostume
{
	public override string Name => "Mato";

	protected override string Room => "GG_Nailmasters";

	protected override string Original => "Brothers/Mato";

	protected override string Script => "nailmaster";

	public override float Size => 0.85f;

	public override float Push => 0.5f;

	protected override (string, float, string)[] Made { get; } = new (string, float, string)[2]
	{
		("Run", 10f, "Dash Antic:0,Dash:0,Combo Antic2:1,Dash:1"),
		("Wheel", 20f, "JA Antic:1,JA Antic:2")
	};

	protected override (string, string, string, string)[] Extras { get; } = new (string, string, string, string)[1] { ("Brothers/Oro", "", ".", "Oro") };

	protected override string[] Hits { get; } = new string[9] { "S1", "S2", "S3", "S4", "Dash Slash", "Oro/S1", "Oro/S2", "Oro/S3", "Oro/S4" };

	protected override string[] Leave { get; } = new string[13]
	{
		"Evade Range", "Cyclone Tink", "White Wave", "Block Tink", "Lines", "Oro/Evade Range", "Oro/Cyclone Tink", "Oro/Cyclone Slash", "Oro/Cyclone Break", "Oro/Dash Slash",
		"Oro/White Wave", "Oro/Block Tink", "Oro/Lines"
	};

	protected override void Tidy(GameObject copy)
	{
		Transform transform = copy.transform.Find("Oro");
		if ((object)transform != null)
		{
			PlayMakerFSM playMakerFSM = Ally.Brain(transform.gameObject, Script);
			if ((object)playMakerFSM != null)
			{
				Listen(playMakerFSM, "Oro:");
			}
			Collider2D[] components = transform.GetComponents<Collider2D>();
			for (int i = 0; i < components.Length; i++)
			{
				Object.DestroyImmediate(components[i]);
			}
			Rigidbody2D component = transform.GetComponent<Rigidbody2D>();
			if ((object)component != null && (bool)component)
			{
				Object.DestroyImmediate(component);
			}
		}
		Transform transform2 = copy.transform.Find("Cyclone Slash");
		if ((object)transform2 != null)
		{
			Collider2D[] components = transform2.GetComponents<Collider2D>();
			for (int i = 0; i < components.Length; i++)
			{
				Object.DestroyImmediate(components[i]);
			}
		}
		base.Tidy(copy);
	}

	protected override Shell Dress(GameObject body)
	{
		return body.AddComponent<Mato>();
	}
}
