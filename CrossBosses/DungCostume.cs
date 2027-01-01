using UnityEngine;

namespace CrossBosses;

internal class DungCostume : HallowCostume
{
	public override string Name => "Dung Defender";

	protected override string Room => "GG_Dung_Defender";

	protected override string Original => "Dung Defender";

	protected override string Script => "Dung Defender";

	public override bool DrawnRight => true;

	public override float Size => 0.85f;

	public override float Push => 0.5f;

	public override string Exit => "Roll";

	protected override (string, string)[] Throws { get; } = new (string, string)[2]
	{
		("Throw 1", "Ball"),
		("Erupt Out", "Small Ball")
	};

	protected override (string, string, string, string)[] Extras { get; } = new (string, string, string, string)[2]
	{
		("GG_White_Defender!White Defender/Slam Pillars", "", "Dung Pillar (1)", "Pillar"),
		("GG_White_Defender!White Defender", "", "=", "White Defender")
	};

	protected override (string, float, string)[] Made { get; } = new (string, float, string)[1] { ("Stride", 10f, "Antic:0,Dolphin Antic:1,Dolphin Antic:2,Antic:1,Throw Antic 1:1,Antic:2") };

	protected override string[] Hits { get; } = new string[3] { "Throw Swipe", "Ball", "Small Ball" };

	protected override string[] Leave { get; } = new string[4] { "Dung Small Point", "Dung Throw Point", "Evade Check", "Evade Range" };

	protected override Shell Dress(GameObject body)
	{
		return body.AddComponent<Dung>();
	}
}
