using UnityEngine;

namespace CrossBosses;

internal class WatcherCostume : Costume
{
	public override string Name => "Watcher at the Edge";

	protected override string Room => Native.Exact("Coral_39");

	protected override string Original => "Coral Warrior Grey";

	protected override string Script => "Control";

	public override float Size => 0.85f;

	protected override string[] Hits { get; } = new string[13]
	{
		"ComboSlash Hit 1", "ComboSlash Hit 2", "ComboSlash Hit 3", "ComboSlash Hit 4", "ComboSlash Hit 5", "ComboSlash Hit 6", "ComboSlash Hit 7", "ComboSlash Hit 8", "ComboSlash Hit 9", "ComboSlash Hit 10",
		"Uppercut Hit 1", "Uppercut Hit 2", "Uppercut Hit 3"
	};

	protected override string[] Leave { get; } = new string[20]
	{
		"F Slash 1", "F Slash 2", "F Slash 3", "OH Slash 1", "OH Slash 2", "OH Slash 3", "Close Range", "Far Range", "Pt Sleep Dust Old", "Pt Sleep Dust",
		"WakeAntic Effects", "Battle Range", "Death Sword", "Sleep Tinker", "DazedEffect Marker", "Stun Collider", "Body Damager", "sand_burst_effect_out/damager", "sand_burst_effect_in/damager", "sand_burst_effect_uppercut/damager"
	};

	protected override void Tidy(GameObject copy)
	{
		base.Tidy(copy);
		foreach (Transform item in copy.transform)
		{
			if (item.name.StartsWith("sand_burst"))
			{
				item.gameObject.SetActive(value: false);
			}
		}
	}

	protected override Shell Dress(GameObject body)
	{
		return body.AddComponent<Watcher>();
	}
}
