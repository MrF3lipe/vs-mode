using UnityEngine;

namespace CrossBosses;

internal class ShakraCostume : Costume
{
	public override string Name => "Shakra";

	protected override string Room => Native.Exact("Greymoor_08_mapper");

	protected override string Original => "Mapper Spar NPC";

	protected override string Script => "Attack Enemies";

	public override bool DrawnRight => true;

	public override float Size => 0.85f;

	public override float Push => 0.8f;

	public override string Stance => "Guard Idle";

	protected override (string, string)[] Throws { get; } = new (string, string)[1] { ("Throw 2", "Ring") };

	protected override (string, float, string)[] Made { get; } = new (string, float, string)[1] { ("Stride", 11f, "Block 1:0,Charge Leave:2,Charge Leave:3,Block 1:0,Block 1:2,Charge Leave:3") };

	protected override string[] Hits { get; } = new string[3] { "ChargePunch Collider/Body Damager", "Stomp Collider/Body Damager", "Ring" };

	protected override string[] Leave { get; } = new string[32]
	{
		"Prompt Marker", "Enter Detector", "Exit Detector", "Vignette Cutout", "Enemy Range", "Tele Marker", "Tele Range", "Ring Point 1", "HeroLight", "Start Marker",
		"Talk Detector", "Tele Range Hero", "Body Collider", "ChargeAntic Collider", "ChargeThrow Collider", "ChargeThrow Punch Collider", "ChargeLeave Collider", "Charge Collider/Charge Collider (1)", "Tele Range Hero Low", "Stomp Blast/damager",
		"Stand Collider", "Tele Range Stomp", "Unalert Range", "DazedEffect Marker", "Stun Stagger Collider", "Stun Fall Collider", "Stun Collider", "Defeat Fall Collider", "Defeat Land Collider", "Punch Blast/damager",
		"Ring Point B", "Audio Loop Voice"
	};

	protected override Shell Dress(GameObject body)
	{
		return body.AddComponent<Mapper>();
	}
}
