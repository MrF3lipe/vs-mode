using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CrossBosses;

internal static class Conversions
{
	private static readonly Dictionary<string, string> Labels = new Dictionary<string, string>
	{
		["GeoCounter"] = "Boss",
		["Nail Beam"] = "Boss Attack",
		["Dream Plant"] = "Extra Tag",
		["Set Extrapolate"] = "Spell Vulnerable",
		["Soul Vessels"] = "Acid",
		["Relic Get Msg"] = "Water Surface",
		["Wall Breaker"] = "WindyGrass"
	};

	private static readonly HashSet<string> Rooted = new HashSet<string> { "Fluke Mother" };

	private static readonly HashSet<string> NeverUp = new HashSet<string> { "Hornet Boss 1", "Hornet Boss 2", "Lancer", "Mage Knight" };

	public static void Apply(List<GameObject> all)
	{
		int num = 0;
		foreach (GameObject item in all)
		{
			if (Labels.TryGetValue(item.tag, out string value))
			{
				item.tag = value;
				num++;
			}
		}
		foreach (Recoil item2 in from g in all
			select g.GetComponent<Recoil>() into r
			where r
			select r)
		{
			if (Rooted.Contains(item2.name))
			{
				item2.FreezeInPlace = true;
			}
			if (NeverUp.Contains(item2.name))
			{
				item2.IsUpBlocked = true;
			}
		}
		Game.Log.LogInfo($"corrected {num} labels");
	}
}
