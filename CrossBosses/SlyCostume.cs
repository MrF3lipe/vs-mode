using UnityEngine;

namespace CrossBosses;

internal class SlyCostume : HallowCostume
{
	public override string Name => "Sly";

	protected override string Room => "GG_Sly";

	protected override string Original => "Battle Scene/Sly Boss";

	protected override string Script => "Control";

	public override float Size => 1f;

	public override float Stands => 2.1f;

	protected override (string, string, string, string)[] Extras { get; } = new (string, string, string, string)[1] { ("Battle Scene/Stun Nail", "", ".", "Nail") };

	protected override string[] Hits { get; } = new string[10] { "S1", "S2", "S3", "S4", "GS1", "GS2", "DS1", "Spin Tink", "Shockwave", "Thrown" };

	protected override string[] Leave { get; } = new string[7] { "Behind Range", "Cyclone Tink", "Cyclone Phys", "Run Loop", "Nail Catch", "White Wave", "Nail" };

	protected override (string, string, float)[] Copies { get; } = new (string, string, float)[1] { ("Nail", "Thrown", 1.4f) };

	protected override Shell Dress(GameObject body)
	{
		return body.AddComponent<Sly>();
	}
}
