using UnityEngine;

namespace CrossBosses;

internal class TraitorCostume : HallowCostume
{
	public override string Name => "Traitor Lord";

	protected override string Room => "GG_Traitor_Lord";

	protected override string Original => "Battle Scene/Wave 3/Mantis Traitor Lord";

	protected override string Script => "Mantis";

	public override bool DrawnRight => true;

	public override float Size => 0.88f;

	public override float Push => 0.5f;

	protected override (string, string)[] Throws { get; } = new (string, string)[2]
	{
		("Sickle Throw", "Sickle"),
		("Waves", "Wave")
	};

	protected override string[] Shaped { get; } = new string[1] { "Wave" };

	protected override (string, string, string, string)[] Extras { get; } = new (string, string, string, string)[1] { ("Fungus3_23_boss!Battle Scene/Wave 2/Mantis Heavy (1)", "", ".", "Guard") };

	protected override string[] Hits { get; } = new string[5] { "Slash Forward", "Sickle", "Wave", "Guard/Slash Forward", "Guard/Slash Up" };

	protected override string[] Leave { get; } = new string[23]
	{
		"Above Range", "Back Range", "Front Range", "Slash Up", "Eye Steam 1", "Eye Steam 2", "Head Box", "Walk Range", "Jump Check", "Emerge Dust",
		"Enter Box", "Roar Point", "Attack Box", "Death Scene", "Sickle Point", "Stab FX Point", "Wave Hitter", "Guard/Above Range", "Guard/Back Range", "Guard/Front Range",
		"Guard/Head Box", "Guard/Walk Range", "Guard/Jump Check"
	};

	protected override void Tidy(GameObject copy)
	{
		Transform transform = copy.transform.Find("Guard");
		if ((object)transform != null)
		{
			PlayMakerFSM playMakerFSM = Ally.Brain(transform.gameObject, Script);
			if ((object)playMakerFSM != null)
			{
				Listen(playMakerFSM, "Guard:");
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
		base.Tidy(copy);
		Transform transform2 = copy.transform.Find("Wave");
		if ((object)transform2 != null)
		{
			Collider2D[] components = transform2.GetComponentsInChildren<Collider2D>(includeInactive: true);
			foreach (Collider2D obj in components)
			{
				obj.gameObject.layer = 17;
				obj.isTrigger = true;
				obj.enabled = true;
			}
		}
	}

	protected override Shell Dress(GameObject body)
	{
		return body.AddComponent<Traitor>();
	}
}
