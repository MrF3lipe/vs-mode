using UnityEngine;

namespace CrossBosses;

internal class KhannCostume : Costume
{
	public override string Name => "Khann";

	protected override string Room => Native.Exact("Memory_Coral_Tower");

	protected override string Original => "Coral King";

	protected override (string, float, string)[] Made { get; } = new (string, float, string)[1] { ("Run", 13f, "Hop F:1,Hop F:2,Hop F:3,Hop F:4,Hop F:5") };

	protected override string Script => "Control";

	public override bool DrawnRight => true;

	public override float Size => 0.85f;

	public override float Push => 0.5f;

	protected override (string, string, float)[] Copies { get; } = new (string, string, float)[1] { ("Death Spear", "Coral", 0.6f) };

	protected override (string, Vector2, string)[] Along { get; } = new (string, Vector2, string)[1] { ("Long Spear/Coral_spear_long R", RoomAlly.Itself, "Great Spear") };

	protected override (string, string, string)[] Called { get; } = new (string, string, string)[2]
	{
		("Wave 2a/Coral Warrior", "Warrior", "F Slash 1,F Slash 2"),
		("Wave 11/Coral Brawler", "Brute", "")
	};

	protected override string[] Hits { get; } = new string[5] { "Jab Hit", "AirJab Hit", "Uppercut Hit", "CrossChop Hit", "Coral" };

	protected override string[] Leave { get; } = new string[12]
	{
		"Coral/Slam Effect (1)", "Death Spear", "DazedEffect Marker", "Pt DeathAntic", "Death Fx", "Hornet Dummy", "Heart Attach Point", "Blood Stream", "Blood Particle", "Pull Crack",
		"Blood Burst", "Hero Light"
	};

	protected override Shell Dress(GameObject body)
	{
		return body.AddComponent<Khann>();
	}
}
