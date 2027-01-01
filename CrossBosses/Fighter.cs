using System;
using System.Collections.Generic;
using UnityEngine;

namespace CrossBosses;

internal class Fighter
{
	public string Key = "";

	public string Name = "";

	public string Line = "";

	public string Blade = "";

	public string Gear = "";

	private string own = "";

	public Color Colour;

	public Func<bool>? Asks;

	public Func<tk2dSpriteAnimator?> Body = () => (tk2dSpriteAnimator?)null;

	public Costume? Wear;

	public Costume? Double;

	public string Picture = "";

	public float Pictured = 1f;

	public bool Slumped;

	public string Cheer = "";

	public bool Floats;

	public string Helps = "";

	public SecondLook? Second;

	private readonly Dictionary<string, tk2dSpriteAnimationClip?> clips = new Dictionary<string, tk2dSpriteAnimationClip>();

	public string Soul
	{
		get
		{
			if (!(own == "Soul") || this == Fighters.Knight || Orb.Here)
			{
				return own;
			}
			return "Silk";
		}
		set
		{
			own = value;
		}
	}

	public bool Here
	{
		get
		{
			Func<bool>? asks = Asks;
			if (asks == null)
			{
				if (Wear is HallowCostume)
				{
					return OldGame.Here;
				}
				return true;
			}
			return asks();
		}
	}

	public Costume? Self => Double ?? Wear;

	public bool Comes
	{
		get
		{
			if (Helps != "")
			{
				if (Self is HallowCostume)
				{
					return OldGame.Here;
				}
				return true;
			}
			return false;
		}
	}

	public tk2dSpriteAnimationClip? Clip(string name)
	{
		if (clips.TryGetValue(name, out tk2dSpriteAnimationClip value))
		{
			return value;
		}
		tk2dSpriteAnimator tk2dSpriteAnimator2 = Body();
		if ((object)tk2dSpriteAnimator2 == null || !tk2dSpriteAnimator2 || !tk2dSpriteAnimator2.Library)
		{
			return null;
		}
		return clips[name] = tk2dSpriteAnimator2.Library.GetClipByName(name);
	}
}
