using UnityEngine;

namespace CrossBosses;

internal class LaceCostume : Costume
{
	public override string Name => "Lace";

	protected override string Room => Native.Exact("Song_Tower_01");

	protected override string Original => "Lace Boss2 New";

	protected override string Script => "Control";

	public override bool DrawnRight => true;

	public override string Exit => "Jump Away";

	protected override (string, string)[] Leaves { get; } = new (string, string)[1] { ("B Slash 1", "Ring") };

	protected override (string, float, string)[] Made { get; } = new (string, float, string)[1] { ("Skip", 13f, "Forward Hop:1,Forward Hop:2,Forward Hop:3,Forward Hop:4") };

	protected override string[] Hits { get; } = new string[8] { "Charge Hit", "Downstab Hit", "MultiHit", "MultiHit Air", "Combo Slash 1", "Combo Slash 2", "Circle Slash Mutli", "Cross Slash/hero damager" };

	protected override string[] Leave { get; } = new string[12]
	{
		"Cross Slash/Hornet Hit", "Cross Slash/lace collider", "Cross Slash Repeat - NOT USED", "Combo Slash BodyCatcher", "Thwip Slash", "Catch Dummy", "Catch Targets", "NoThwip Range", "Evade Range", "Above Range",
		"DazedEffect Marker", "CrossSlash Energy"
	};

	protected override Shell Dress(GameObject body)
	{
		return body.AddComponent<Lace>();
	}
}
