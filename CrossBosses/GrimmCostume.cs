using UnityEngine;

namespace CrossBosses;

internal class GrimmCostume : HallowCostume
{
	public override string Name => "Grimm";

	protected override string Room => "GG_Grimm";

	protected override string Original => "Grimm Scene/Grimm Boss";

	protected override string Script => "Control";

	public override float Size => 0.85f;

	public override float Push => 0.5f;

	public override string Exit => "Tele Out";

	protected override (string, string)[] Throws { get; } = new (string, string)[3]
	{
		("Firebat 1", "Firebat"),
		("Fire Mid R", "Fireball"),
		("UP Explode", "Ember")
	};

	protected override (string, string, string, string)[] Extras { get; } = new (string, string, string, string)[3]
	{
		("Grimm Spike Holder", "Spike Control", "Grimm Spike", "Spike"),
		("GG_Grimm_Nightmare!Grimm Control/Nightmare Grimm Boss", "Control", "@Pillar,@G Dash,+Firebat 1", "Fire Pillar,Fire Trail,Great Bat"),
		("GG_Grimm_Nightmare!Grimm Control/Nightmare Grimm Boss", "", "=", "Nightmare King")
	};

	protected override string[] Hits { get; } = new string[6] { "Dash Spike", "Firebat", "Fireball", "Ember", "Spike", "Great Bat" };

	protected override string[] Leave { get; } = new string[27]
	{
		"Slash1", "Slash2", "Slash3", "Behind Range", "Bouncer", "Cast Box", "Roar Point", "Reform Sprite", "Death Burst", "Death Puff",
		"Death Explode", "Steam Pt", "Uppercut Range", "Loop Balloon", "Loop Bats", "Loop Drumroll", "Audio Scuttle", "Red Flash 1", "Red Flash 2", "Firebat/Impact",
		"Firebat/Hero Hurter", "Firebat/Spawn Flash", "Firebat/Flash Damage", "Great Bat/Impact", "Great Bat/Hero Hurter", "Great Bat/Spawn Flash", "Great Bat/Flash Damage"
	};

	protected override Shell Dress(GameObject body)
	{
		return body.AddComponent<Grimm>();
	}
}
