using System.Linq;
using UnityEngine;

namespace CrossBosses;

internal class TrobbioCostume : Costume
{
	public override string Name => "Trobbio";

	protected override string Room => Native.Exact("Library_13");

	protected override string Original => "Trobbio";

	protected override string Script => "Control";

	public override bool DrawnRight => true;

	public override float Size => 0.92f;

	public override float Push => 0.9f;

	protected override (string, float, string)[] Made { get; } = new (string, float, string)[2]
	{
		("Tornado Whirl", 18f, "Tornado:4,Tornado:5,Tornado:6,Tornado:7"),
		("Somersault", 18f, "Attack Throw Air:3,Attack Throw Air:4,Attack Throw Air:5,Attack Throw Air:6")
	};

	protected override (string, Vector2, string)[] Along { get; } = new (string, Vector2, string)[2]
	{
		("Bursts/Burst A", new Vector2(61.8f, 12.8f), "Stage Fire"),
		("Flare Glitter/Flare Glitter 1", new Vector2(63.31f, 15.5f), "Stage Light")
	};

	protected override (string, string)[] Throws { get; } = new (string, string)[2]
	{
		("Throw", "Bomb"),
		("Tornado Shoot", "Twister")
	};

	protected override string Cousin => "Tormented Trobbio";

	protected override (string, string)[] Lacks { get; } = new (string, string)[3]
	{
		("Land Quick", "Quick Land"),
		("Pose Victory", "Pose 2"),
		("Stun", "Stun Land")
	};

	protected override string[] Hits { get; } = new string[3] { "Tornado Damager", "Bomb", "Twister" };

	protected override string[] Leave { get; } = new string[18]
	{
		"Stage Fire/Burst A/Example", "Trobbio_dazzle_flash/Damager", "Damage Collider", "Floor Bouncer", "DazedEffect Marker", "Pickup Spot", "Fake Death Sprite", "FakeDeath Range", "FakeDeath ExitRange", "Flinch Detector",
		"Evade Range", "Evade Tornado Range", "Terrain Saver", "Tornado Event Sender", "Stun Hurtbox", "Smoke Trapdoor Loop", "Death Fireworks Loop", "Pt IdleGlitter"
	};

	protected override void Tidy(GameObject copy)
	{
		base.Tidy(copy);
		Animator[] componentsInChildren = copy.GetComponentsInChildren<Animator>(includeInactive: true);
		foreach (Animator animator in componentsInChildren)
		{
			Game.Log.LogInfo(animator.name + " moves: " + (animator.runtimeAnimatorController ? string.Join(", ", animator.runtimeAnimatorController.animationClips.Select((AnimationClip c) => $"{c.name} {c.length:0.00}")) : "none"));
		}
	}

	protected override Shell Dress(GameObject body)
	{
		return body.AddComponent<Trobbio>();
	}
}
