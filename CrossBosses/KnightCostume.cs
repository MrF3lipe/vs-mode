using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CrossBosses;

internal class KnightCostume : HallowCostume
{
	private static readonly HashSet<string> Keeps = new HashSet<string>
	{
		"Attacks/Slash", "Attacks/AltSlash", "Attacks/UpSlash", "Attacks/DownSlash", "Attacks/Great Slash", "Spells/Q Flash Start", "Spells/Q Flash Slam", "Spells/Q Slam 2", "Spells/Q Trail 2", "Spells/Q Pillar",
		"Spells/Scr Heads 2", "Spells/Scr Base 2", "Effects/SD Charge", "Effects/SD Bling", "Effects/SD Trail", "Effects/SD Burst", "Effects/Dash Burst", "Effects/Shadow Burst", "Effects/NA Charge", "Effects/Double J Wings",
		"Effects/Dust Plume", "Effects/Burst Rocks"
	};

	public override string Name => "The Knight";

	protected override string Room => "Knight_Pickup";

	protected override string Original => "Knight";

	protected override string Script => "Spell Control";

	protected override bool Held => true;

	public override float Full => 1.15f;

	public override string Exit => "SD Dash";

	protected override string[] Hits { get; } = new string[11]
	{
		"Attacks/Slash", "Attacks/AltSlash", "Attacks/UpSlash", "Attacks/DownSlash", "Attacks/Great Slash", "Spells/Q Slam 2/Hit L", "Spells/Q Slam 2/Hit R", "Spells/Scr Heads 2/Hit L", "Spells/Scr Heads 2/Hit R", "Spells/Scr Heads 2/Hit U",
		"Shade Soul"
	};

	protected override string[] Leave { get; } = new string[0];

	protected override (string Step, string Name)[] Leaves { get; } = new (string, string)[1] { ("Fireball 2", "Cast") };

	public override Vector2 Off(float side)
	{
		return new Vector2(side * 42f, 0f);
	}

	protected override Shell Dress(GameObject body)
	{
		return body.AddComponent<KnightAlly>();
	}

	protected override void Tidy(GameObject copy)
	{
		Transform transform = copy.transform.Find("Sounds");
		if ((object)transform != null)
		{
			AudioSource[] componentsInChildren = transform.GetComponentsInChildren<AudioSource>(includeInactive: true);
			foreach (AudioSource audioSource in componentsInChildren)
			{
				Heard(audioSource.name, audioSource);
			}
		}
		string[] array = new string[5] { "Slash", "AltSlash", "UpSlash", "DownSlash", "Great Slash" };
		foreach (string text in array)
		{
			Heard(text, copy.transform.Find("Attacks/" + text)?.GetComponent<AudioSource>());
		}
		foreach (Transform item in copy.transform.Cast<Transform>().ToList())
		{
			bool flag;
			switch (item.name)
			{
			case "Attacks":
			case "Spells":
			case "Effects":
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (!flag)
			{
				Object.DestroyImmediate(item.gameObject);
				continue;
			}
			foreach (Transform item2 in item.Cast<Transform>().ToList())
			{
				if (!Keeps.Contains(item.name + "/" + item2.name))
				{
					Object.DestroyImmediate(item2.gameObject);
					continue;
				}
				item2.gameObject.SetActive(value: false);
				if (!(item.name == "Attacks"))
				{
					continue;
				}
				foreach (Transform item3 in item2.Cast<Transform>().ToList())
				{
					Object.DestroyImmediate(item3.gameObject);
				}
			}
		}
		PlayMakerFSM playMakerFSM = Costume.Model(Ally.Brain(copy, Script), "Fireball 2")?.GetComponent<PlayMakerFSM>();
		if ((object)playMakerFSM != null && (bool)playMakerFSM)
		{
			Listen(playMakerFSM, "Cast:");
			Borrow(copy, playMakerFSM, "+Cast Right", "Shade Soul");
		}
		else
		{
			Game.Log.LogWarning("the Knight comes without Shade Soul");
		}
		base.Tidy(copy);
		void Heard(string name, AudioSource? by)
		{
			if ((bool)by && (bool)by.clip)
			{
				Sounds[name] = new List<AudioEvent[]> { new AudioEvent[1]
				{
					new AudioEvent
					{
						Clip = by.clip,
						PitchMin = by.pitch,
						PitchMax = by.pitch,
						Volume = by.volume
					}
				} };
			}
		}
	}
}
