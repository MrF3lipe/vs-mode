using UnityEngine;

namespace CrossBosses;

internal class SentinelCostume : Costume
{
	public override string Name => "Second Sentinel";

	protected override string Room => Native.Exact("Hang_17b");

	protected override string Original => "Song Knight";

	protected override string Script => "Control";

	public override float Size => 0.85f;

	public override float Push => 0.8f;

	public override string Stance => "Battle Idle";

	protected override (string, float, string)[] Made { get; } = new (string, float, string)[1] { ("Run", 13f, "Dash Forward:0,Dive Skid:4,Dash Forward:3,Dive Skid:3") };

	protected override (string, string)[] Throws { get; } = new (string, string)[2]
	{
		("WindSlash", "Wave"),
		("CrossSlash Recoil", "Cross")
	};

	protected override string[] Hits { get; } = new string[11]
	{
		"ComboSlash 1", "ComboSlash 2", "DashStab Hit 1", "DashStab Hit 2", "Dive Hit", "Rising Slash", "WindSlash Hit", "RapidSlash Collider", "Wave", "Cross/Damager1",
		"Cross/Damager2"
	};

	protected override string[] Shaped { get; } = new string[1] { "Cross" };

	protected override string[] Leave { get; } = new string[13]
	{
		"Song_Knight_Light", "DashStop Range", "Parry Range", "Alert Range", "Wake Range", "Arena Range", "Terrain Detector", "Meet NPC", "Catch Markers", "Catch Dummy",
		"DazedEffect Marker", "Step Ray Pt", "Centre Ray"
	};

	protected override Shell Dress(GameObject body)
	{
		return body.AddComponent<Second>();
	}
}
