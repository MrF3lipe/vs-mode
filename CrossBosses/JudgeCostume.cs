using UnityEngine;

namespace CrossBosses;

internal class JudgeCostume : Costume
{
	public override string Name => "Last Judge";

	protected override string Room => Native.Exact("Coral_Judge_Arena");

	protected override string Original => "Last Judge";

	protected override string Script => "Control";

	protected override bool Held => true;

	public override float Size => 0.72f;

	public override float Push => 0.45f;

	protected override (string, float, string)[] Made { get; } = new (string, float, string)[1] { ("Run", 12f, "Evade Antic:1,Dash:0,Dash:1,Dash:2,Dash Land:0") };

	protected override (string, string)[] Leaves { get; } = new (string, string)[2]
	{
		("L Flame L", "Front"),
		("Charge", "Column")
	};

	protected override (string, string)[] Throws { get; } = new (string, string)[1] { ("Stomp Flames", "Wave") };

	protected override (string, string, string)[] Called { get; } = new (string, string, string)[1] { ("Coral_12!Coral Judge (1)", "Judge", "JumpSwipe Hit 1,JumpSwipe Hit 2,Swipe Hit 1,Swipe Hit 2") };

	protected override string[] Hits { get; } = new string[2] { "Swing Attack Flame/Hit Circle", "Wave" };

	protected override string[] Leave { get; } = new string[13]
	{
		"Land Effect/Tile Smasher", "Land Effect/Breakable Smasher", "Censer Slam/Tile Smasher", "Throw Collider", "Charge Collider", "Close Range", "Far Range", "Dash Stop Range", "DazedEffect Marker", "Judge_Light",
		"Roar Glow/Damager", "Stomp Flame", "Pt Antic"
	};

	protected override Shell Dress(GameObject body)
	{
		return body.AddComponent<Judge>();
	}
}
