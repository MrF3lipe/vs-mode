using UnityEngine;

namespace CrossBosses;

internal class QuirrelCostume : HallowCostume
{
	public override string Name => "Quirrel";

	protected override string Room => "Fungus3_archive_02_boss";

	protected override string Original => "Mega Jellyfish/Quirrel Land";

	protected override string Script => "Watch";

	public override string Stance => "Wait";

	public override string Exit => "Off";

	protected override (string, float, string)[] Made { get; } = new (string, float, string)[2]
	{
		("Wait", 10f, "Quirrel Watch:4,Quirrel Watch:5,Quirrel Watch:6,Quirrel Watch:7,Quirrel Watch:8,Quirrel Watch:9,Quirrel Watch:10,Quirrel Watch:11,Quirrel Watch:12,Quirrel Watch:13"),
		("Off", 12f, "Quirrel Leave:7,Quirrel Leave:8")
	};

	protected override (string, string, string, string)[] Extras { get; } = new (string, string, string, string)[1] { ("Mega Jellyfish", "Mega Jellyfish", "", "") };

	protected override string[] Hits { get; } = new string[0];

	protected override string[] Leave { get; } = new string[0];

	protected override Shell Dress(GameObject body)
	{
		return body.AddComponent<Quirrel>();
	}
}
