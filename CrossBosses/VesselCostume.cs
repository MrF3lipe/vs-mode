using UnityEngine;

namespace CrossBosses;

internal class VesselCostume : HallowCostume
{
	public override string Name => "Pure Vessel";

	protected override string Room => "GG_Hollow_Knight";

	protected override string Original => "Battle Scene/HK Prime";

	protected override string Script => "Control";

	public override bool DrawnRight => true;

	public override float Size => 0.76f;

	public override float Push => 0.5f;

	public override string Exit => "Tele Out";

	protected override (string, float, string)[] Made { get; } = new (string, float, string)[1] { ("Run", 12f, "Recover:3,Recover:2,Dash Antic:0,Turn:0,Dash Antic:0,Recover:2") };

	protected override (string, string)[] Throws { get; } = new (string, string)[2]
	{
		("SmallShot LowHigh", "Dagger"),
		("Plume Gen", "Plume")
	};

	protected override string[] Hits { get; } = new string[7] { "Slashes/Slash1", "Slashes/Slash2", "Slashes/Slash3", "Slashes/Dash Stab", "Tendrils/T Hit", "Dagger", "Plume" };

	protected override string[] Leave { get; } = new string[11]
	{
		"Colliders", "DStab Range", "Wall Range", "Slash Range", "Above Range", "Dash Range", "Evade Range", "Black Wave", "Focus Hit", "Loop Rumble",
		"Intro Energy"
	};

	protected override Shell Dress(GameObject body)
	{
		return body.AddComponent<Vessel>();
	}
}
