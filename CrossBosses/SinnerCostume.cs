using UnityEngine;

namespace CrossBosses;

internal class SinnerCostume : Costume
{
	public override string Name => "First Sinner";

	protected override string Room => Native.Exact("Slab_10b");

	protected override string Original => "First Weaver";

	protected override string Script => "Control";

	public override float Size => 0.85f;

	public override float Push => 0.5f;

	protected override (string, string)[] Leaves { get; } = new (string, string)[1] { ("Bomb Cast", "Bomb") };

	protected override (string, string, float)[] Copies { get; } = new (string, string, float)[1] { ("Cast Silk Flat", "Pin", 0.55f) };

	protected override (string, Vector2, string)[] Along { get; } = new (string, Vector2, string)[2]
	{
		("FW Pin Projectile (3)/Thread", RoomAlly.Itself, "Thread"),
		("First Weaver Blast (1)/Blast", RoomAlly.Itself, "Silk Burst")
	};

	protected override string[] Hits { get; } = new string[6] { "Slash Hit 1", "Slash Hit 2", "Slash Hit 3", "Slash Hit 4", "Slice Effect", "Pin" };

	protected override string[] Leave { get; } = new string[21]
	{
		"Head Idle", "Head Charge", "Head Cast", "Head Bind", "Audio Loop Bind", "Cast Hurtbox", "Stun Hurtbox", "Evade Range", "NoCharge Range", "Ray Pt",
		"Intro Wave", "Pt IntroWave", "Audio Loop IntroRumble", "DazedEffect Marker", "Hornet Dummy", "Pt BindStab", "Death Bind Flash", "Death Effects", "Pt BindStabFinal", "Death Steam Audio",
		"WeaverLight"
	};

	protected override Shell Dress(GameObject body)
	{
		return body.AddComponent<Sinner>();
	}
}
