using UnityEngine;

namespace CrossBosses;

internal class SheoCostume : HallowCostume
{
	public override string Name => "Sheo";

	protected override string Room => "GG_Painter";

	protected override string Original => "Battle Scene/Sheo Boss";

	protected override (string, float, string)[] Made { get; } = new (string, float, string)[1] { ("Run", 10f, "Dash Antic:0,Dash:0,Dash:1,Dash Recover:0") };

	protected override string Script => "nailmaster_sheo";

	public override float Size => 0.85f;

	public override float Push => 0.5f;

	protected override (string, string)[] Throws { get; } = new (string, string)[2]
	{
		("S 3", "Blue"),
		("RedShot L", "Red")
	};

	protected override string[] Hits { get; } = new string[9] { "S1", "GS1", "GS2", "GS3", "Stab Effect/Hit1", "Stab Effect/Hit2", "Stomp Effects/Damager", "Blue", "Red" };

	protected override string[] Leave { get; } = new string[13]
	{
		"Evade Range", "White Wave", "Paint Point 1", "Paint Point 2", "RedShot Points", "Painter Blue", "Painter Red", "Painter Pink", "Painter Y1", "Painter Y2",
		"Painter Y3", "Painter Y4", "Pt Stun"
	};

	protected override Shell Dress(GameObject body)
	{
		return body.AddComponent<Sheo>();
	}
}
