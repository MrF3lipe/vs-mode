using UnityEngine;

namespace CrossBosses;

internal class PhantomCostume : Costume
{
	public override string Name => "Phantom";

	protected override string Room => Native.Exact("Organ_01");

	protected override string Original => "Phantom";

	protected override string Script => "Control";

	protected override string[] Hits { get; } = new string[8] { "Hit Stab 1", "Hit Stab 2", "Hit GDash", "Hit ADash", "Hit ParryStab", "Catch Hit Stab", "Pin Projectile", "Dragoon Blast/hero damager" };

	protected override string[] Leave { get; } = new string[7] { "A Throw Range", "Parry Swipe/phantom_parry_triple_character/Hero_Damager_Pin", "Parry Swipe/phantom_parry_triple_character/Body_Collider", "Death Flash", "Death Pt", "Death Pt Flipped", "DazedEffect Marker" };

	protected override (string, Vector2, string)[] Along { get; } = new (string, Vector2, string)[3]
	{
		("Boss Scene/Fog Column Antic", new Vector2(77.52f, 103f), "Steam Antic"),
		("Boss Scene/Fog Column FG", new Vector2(77.52f, 103f), "Steam"),
		("Boss Scene/Fog Column BG", new Vector2(84f, 103f), "Steam Back")
	};

	protected override string Conductor => "Boss Scene";

	protected override Shell Dress(GameObject body)
	{
		return body.AddComponent<Phantom>();
	}
}
