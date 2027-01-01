using UnityEngine;

namespace CrossBosses;

internal class PinstressCostume : Costume
{
	public override string Name => "Pinstress";

	protected override string Room => Native.Exact("Peak_07");

	protected override string Original => "Pinstress Boss";

	protected override string Script => "Control";

	public override float Size => 0.85f;

	public override float Push => 0.9f;

	public override string Exit => "Tele Out";

	protected override (string, float, string)[] Made { get; } = new (string, float, string)[1] { ("Run", 12f, "Retreat Quick:1,Jump:3,Retreat Quick:2,Jump:4") };

	protected override (string, string)[] Throws { get; } = new (string, string)[2]
	{
		("Throw L", "Dart"),
		("CrossSlash", "Cross")
	};

	protected override string[] Hits { get; } = new string[5] { "Dash Hit", "Dash Hit G", "Dart", "Cross/Damager1", "Cross/Damager2" };

	protected override string[] Shaped { get; } = new string[1] { "Cross" };

	protected override string[] Leave { get; } = new string[16]
	{
		"Dash Hit/Grass Cutter", "Dash Hit G/Grass Cutter", "Block Tink", "Stun Damager", "Sleep Sprite", "Sit Sprite", "Sit Sprite Cache", "Hero Light", "Vignette Cutout Light", "Pt SnowHit",
		"Pt SnowHitFinal", "Aiming Cursor", "Charge Effect", "Throw Range", "Dash Range", "Evade Range"
	};

	protected override Shell Dress(GameObject body)
	{
		return body.AddComponent<Pinstress>();
	}
}
