using UnityEngine;

namespace CrossBosses;

internal class MasterCostume : HallowCostume
{
	public override string Name => "Soul Master";

	protected override string Room => "GG_Soul_Master";

	protected override string Original => "Mage Lord";

	protected override string Script => "Mage Lord";

	public override bool DrawnRight => true;

	public override float Size => 0.92f;

	public override float Push => 0.6f;

	public override string Exit => "Tele Out Quick";

	protected override (string, string)[] Throws { get; } = new (string, string)[2]
	{
		("Shot", "Orb"),
		("Quake Waves", "Wave")
	};

	protected override (string, string)[] Leaves { get; } = new (string, string)[1] { ("Wave>Right", "Spurt") };

	protected override (string, float, string)[] Made { get; } = new (string, float, string)[2]
	{
		("Drift", 12f, "Idle:0,Idle:1,Idle:2,Idle:3,Idle:4,Idle:5"),
		("Whirl", 24f, "Stun Start 1:1,Stun Start 1:2,Stun Start 1:3")
	};

	protected override (string, string, string)[] Called { get; } = new (string, string, string)[2]
	{
		("Ruins1_30!Mage (1)", "Twister", ""),
		("Ruins1_30!Mage Balloon (1)", "Folly", ".")
	};

	protected override string[] Hits { get; } = new string[3] { "Quake Hit", "Orb", "Wave" };

	protected override string[] Leave { get; } = new string[10] { "Tele Out Anim", "Appear Flash", "Orb Spinner", "Quake Box", "Head Box", "Wound Box", "Weak Particles", "Start Range", "CameraLockArea B", "Silhouette" };

	protected override Shell Dress(GameObject body)
	{
		return body.AddComponent<Master>();
	}
}
