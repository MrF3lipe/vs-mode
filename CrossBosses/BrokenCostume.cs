using UnityEngine;

namespace CrossBosses;

internal class BrokenCostume : HallowCostume
{
	public override string Name => "Broken Vessel";

	protected override string Room => "GG_Broken_Vessel";

	protected override string Original => "Infected Knight";

	protected override string Script => "IK Control";

	public override bool DrawnRight => true;

	public override float Size => 1f;

	protected override (string, string)[] Throws { get; } = new (string, string)[1] { ("Dstab Land", "Blob") };

	protected override (string, string, string)[] Called { get; } = new (string, string, string)[1] { ("Abyss_19!Parasite Balloon (1)", "Balloon", ".") };

	protected override string[] Hits { get; } = new string[2] { "Dash Slash Hit", "Blob" };

	protected override string[] Leave { get; } = new string[10] { "Summon Grass", "Corpse Inspect", "Dstab Range", "Shadow", "Dash Range", "Evade Range", "Ohead Range", "Evade Check", "Rewake Range", "Stun Hitbox" };

	protected override Shell Dress(GameObject body)
	{
		return body.AddComponent<Broken>();
	}
}
