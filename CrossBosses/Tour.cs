using System.Collections.Generic;
using UnityEngine;

namespace CrossBosses;

internal class Tour(Game game)
{
	public readonly Dictionary<string, int> Seen = new Dictionary<string, int>();

	public bool Running => false;

	public void Stop()
	{
	}

	public void Heard(string message, string trace, LogType type)
	{
	}
}
