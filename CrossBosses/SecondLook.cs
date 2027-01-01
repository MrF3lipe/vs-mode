using System;
using System.Linq;
using UnityEngine;

namespace CrossBosses;

internal sealed class SecondLook
{
	public string Version = "";

	public string[] Also = Array.Empty<string>();

	public float Hue;

	public float Third;

	public Color? Glow;

	public Color? Dim;

	internal bool[] Taken(string name, Guest.Plan now, bool home)
	{
		bool[] array = new bool[3];
		if (home)
		{
			array[0] = true;
		}
		string[] both = now.Both;
		foreach (string text in both)
		{
			if (!(text == ""))
			{
				if (text == Version)
				{
					array[1] = true;
				}
				else if (Enumerable.Contains(Also, text) || Game.Title(text).Contains(name))
				{
					array[0] = true;
				}
			}
		}
		return array;
	}
}
