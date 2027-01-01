using UnityEngine;

namespace CrossBosses;

internal class HiveCostume : HallowCostume
{
	public override string Name => "Hive Knight";

	protected override string Room => "GG_Hive_Knight";

	protected override string Original => "Battle Scene/Hive Knight";

	protected override string Script => "Control";

	public override float Size => 0.85f;

	public override float Push => 0.8f;

	public override string Exit => "Tele Out 2";

	protected override (string, string, string, string)[] Extras { get; } = new (string, string, string, string)[2]
	{
		("Battle Scene/Globs", "Control", "Hive Knight Glob", "Glob"),
		("Battle Scene/Droppers", "", "Bee Dropper", "Bee")
	};

	protected override (string, float, string)[] Made { get; } = new (string, float, string)[1] { ("Stride", 10f, "Antic:1,Stab End:3,Stab End:4,Recover:1,Tele Out 1:1,Recover:2") };

	protected override string[] Hits { get; } = new string[5] { "Stab Hit", "Slash 1", "Slash 2", "Bee", "Glob/Stingers/Stinger" };

	protected override string[] Leave { get; } = new string[1] { "Stun Loop" };

	protected override Shell Dress(GameObject body)
	{
		return body.AddComponent<Hive>();
	}
}
