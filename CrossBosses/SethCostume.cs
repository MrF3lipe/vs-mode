using UnityEngine;

namespace CrossBosses;

internal class SethCostume : Costume
{
	public override string Name => "Seth";

	protected override string Room => Native.Exact("Shellwood_22");

	protected override string Original => "Seth";

	protected override string Script => "Control";

	public override float Size => 0.92f;

	public override float Push => 0.8f;

	protected override string[] Hits { get; } = new string[16]
	{
		"Slash Hit 1", "Slash Hit 2", "Slash Hit 3", "Slash Hit 4", "Slash Hit 5", "Slash Hit 6", "FadeSlash Hit 1", "FadeSlash Hit 2", "FadeSlash Hit 3", "FadeSlash Hit 4",
		"FadeSlash Hit 5", "FadeSlash Hit 6", "Stab Hit 1", "Stab Hit 2", "Shield Projectile", "Stomp Blast/damager"
	};

	protected override string[] Leave { get; } = new string[28]
	{
		"Dive Range", "Body Damager", "Shield Collider", "Shield Collider U", "Above Range", "Block F Range", "Hero Light", "Vignette Cutout Light", "Throw Range", "Slash Range",
		"Close Range", "Rest Items", "DazedEffect Marker", "Wake Range", "Roar Range", "Dive Damager", "NPC", "Pt Speak", "Escape Range", "Meet Range",
		"Battle Range", "Collider Stab Antic", "Collider Stun Ground", "Catch Target Combo Slash", "Catch Dummy", "Shield Projectile/Breaker", "Stomp Blast/ring_main_antic", "Stomp Blast/Audio Player Antic"
	};

	protected override Shell Dress(GameObject body)
	{
		return body.AddComponent<Seth>();
	}
}
