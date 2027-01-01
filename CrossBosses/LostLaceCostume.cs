using UnityEngine;

namespace CrossBosses;

internal class LostLaceCostume : Costume
{
	public override string Name => "Lost Lace";

	protected override string Room => Native.Exact("Abyss_Cocoon");

	protected override string Original => "Lost Lace Boss";

	protected override string Script => "Control";

	protected override bool Held => true;

	public override bool DrawnRight => true;

	public override string Exit => "Dive In Ground";

	protected override (string, float, string)[] Made { get; } = new (string, float, string)[1] { ("Skip", 13f, "Forward Hop:1,Forward Hop:2,Forward Hop:3,Forward Hop:4") };

	protected override (string, string)[] Leaves { get; } = new (string, string)[3]
	{
		("Summon Tendril", "Tendril"),
		("Splash In", "Splash"),
		("Charge", "=Wake")
	};

	protected override (string, string)[] Throws { get; } = new (string, string)[1] { ("Vomit Fire", "Glob") };

	protected override string[] Hits { get; } = new string[5] { "Charge Hit", "Downstab Hit", "Combo Slash 1", "Combo Slash 2", "Glob" };

	protected override string[] Leave { get; } = new string[16]
	{
		"Combo Slash BodyCatcher", "Thwip Slash", "Catch Dummy", "Catch Targets", "NoThwip Range", "Evade Range", "Above Range", "DazedEffect Marker", "Abyss Vomit Attack", "Cross Slash Splash",
		"MultiHit", "MultiHit Air", "Circle Slash Mutli", "HeroLight", "Whip Attack A HeroLight", "Whip Attack G HeroLight"
	};

	protected override Shell Dress(GameObject body)
	{
		return body.AddComponent<LostLace>();
	}
}
