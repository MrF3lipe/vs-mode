using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CrossBosses;

internal class Friend : Ally
{
	private readonly Fighter who;

	public Fighter Who => who;

	public override string Name => who.Name;

	public override string Setting => who.Key;

	public override string Picture => SelectScreen.Picture(who);

	public override string Line => who.Helps;

	public override bool Ready => who.Self.Ready;

	public override HashSet<string> Hasty { get; } = new HashSet<string>();

	public override HashSet<string> AttackStates { get; } = new HashSet<string> { "Move" };

	public override HashSet<string> Counted { get; } = new HashSet<string> { "Move" };

	public override string Exit => who.Self.Exit;

	public Friend(Fighter who)
	{
		this.who = who;
	}

	public override void Tile(Rect box, Color tint)
	{
		Paint.Cut(box, Fighters.Face(who), tint, mirror: true, 1.15f, 0.2f, -0.02f);
	}

	public override bool With(Fighter player)
	{
		return player != who;
	}

	public override void Draw(Rect box, Color tint)
	{
		Fighters.Draw(box, who, tint);
	}

	public override Vector2 Off(float side)
	{
		return who.Self.Off(side);
	}

	public override string Doing(AllyGuide self)
	{
		Shell component = self.GetComponent<Shell>();
		if ((object)component == null || !component.Moving)
		{
			return "";
		}
		return "Move";
	}

	public override IEnumerator Load(Transform shelf)
	{
		Costume wear = who.Self;
		if (wear.Fetching)
		{
			float since = Time.unscaledTime;
			while (wear.Fetching && Time.unscaledTime - since < 40f)
			{
				yield return null;
			}
		}
		if (!wear.Ready)
		{
			yield return wear.Load(shelf);
		}
	}

	public override GameObject Spawn(ArenaSpace space, float heroX, GameObject? target)
	{
		float num = (((bool)target && target.transform.position.x < heroX) ? 1 : (-1));
		float x = Mathf.Clamp(heroX + num * 2.5f, space.Left + 1.5f, space.Right - 1.5f);
		return who.Self.Stand(who, new Vector2(x, space.Floor + 7f), num < 0f);
	}

	public override void Guide(AllyGuide self, GameObject? target)
	{
		self.Prepared = true;
		self.GetComponent<Shell>()?.Aim(target);
	}
}
