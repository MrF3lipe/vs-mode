using UnityEngine;

namespace CrossBosses;

internal class KarmelitaCostume : Costume
{
	public override string Name => "Karmelita";

	protected override string Room => Native.Exact("Memory_Ant_Queen");

	protected override string Original => "Hunter Queen Boss";

	protected override string Script => "Control";

	public override float Size => 0.85f;

	public override float Push => 0.8f;

	public override string Stance => "Movement 1";

	public override string Rest => "Movement";

	public override string Exit => "Launch";

	protected override (string, string)[] Throws { get; } = new (string, string)[1] { ("Throw L", "Sickle") };

	protected override (string, string)[] Leaves { get; } = new (string, string)[1] { ("Spear Slam", "Spears") };

	protected override (string, float, string)[] Made { get; } = new (string, float, string)[1] { ("Flip", 18f, "Launch:1,Air Throw Fall:3,Jump:1,Air Throw Fall:0,Air Throw Fall:1,Air Throw Fall:2") };

	protected override (string, string, string)[] Called { get; } = new (string, string, string)[2]
	{
		("Wave 1/Bone Hunter", "Hunter", "DashSlashHit,AirDash Stab Hit"),
		("Wave 2/Bone Hunter Fly", "Flyer", "Downthrust Collider")
	};

	protected override string[] Hits { get; } = new string[9] { "Slash 1", "Slash 2", "SpinSlash 1", "SpinSlash 2", "SpinSlash 3", "BallSlash", "BallSlash Launch", "Throw Slash", "Sickle" };

	protected override string[] Leave { get; } = new string[15]
	{
		"Rethrow Slash", "Air Slash 1", "Air Slash 2", "Above Range", "Evade Range", "Spin Terrain Collider", "Terrain Detector", "Spear Grinder", "HeroLight", "Movement 1 Collider",
		"Movement 4 Collider", "Movement 5 Collider", "DazedEffect Marker", "Audio Loop BG Dance", "Audio Loop Sickles"
	};

	protected override Shell Dress(GameObject body)
	{
		return body.AddComponent<Karmelita>();
	}
}
