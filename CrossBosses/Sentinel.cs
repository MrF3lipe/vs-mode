using System.Collections.Generic;
using HutongGames.PlayMaker;
using UnityEngine;

namespace CrossBosses;

internal class Sentinel : RoomAlly
{
	protected override string Room => "Song_27";

	protected override string Original => "Song Knight BattleEncounter";

	public override string Name => "Second Sentinel";

	public override string Picture => "SS_SecondSentinel";

	public override string Line => "Dashes in with a long blade";

	public override string Setting => "SecondSentinel";

	public override float Haste => 0.35f;

	public override HashSet<string> Hasty { get; } = new HashSet<string>
	{
		"Jump Antic", "Dive Antic", "Dive Land", "DashStab Antic", "Stab End", "WindSlash Antic", "CS Jump Antic", "Rising Slash Antic", "Dash Slash End", "Land",
		"Land 2", "Recover", "Forward Antic", "Dash Land", "Back Dash Land"
	};

	public override HashSet<string> AttackStates { get; } = new HashSet<string>
	{
		"Jump Antic", "Jump Launch", "Jump Rise", "Jump Fall", "Dive Antic", "Dive", "DashStab Antic", "DashStab Dash", "Stab 1", "Stab 2",
		"WindSlash Antic", "WindSlash", "CS Jump Antic", "CS Antic", "CrossSlash 1", "CrossSlash Recoil", "Rising Slash Antic", "Rising Slash", "Dash Slash Antic", "Dash Slash 1",
		"Dash Slash 2", "Stab 3", "Stab 4"
	};

	public override HashSet<string> Counted { get; } = new HashSet<string> { "Dive", "Stab 1", "WindSlash", "CrossSlash 1", "Rising Slash", "Dash Slash 1", "Stab 3" };

	protected override void Tidy(GameObject copy)
	{
		Ally.Strip<PersistentBoolItem>(copy);
		Ally.Strip<PersistentIntItem>(copy);
		Ally.Strip<CameraLockArea>(copy);
		DamageHero[] componentsInChildren = copy.GetComponentsInChildren<DamageHero>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].damageDealt = 0;
		}
		DamageEnemies[] componentsInChildren2 = copy.GetComponentsInChildren<DamageEnemies>(includeInactive: true);
		foreach (DamageEnemies damageEnemies in componentsInChildren2)
		{
			if (!damageEnemies.multiHitter)
			{
				damageEnemies.damageDealt = 15;
			}
		}
	}

	public override GameObject Spawn(ArenaSpace space, float heroX, GameObject? target)
	{
		return Clone(Mathf.Clamp(heroX - 4f, space.Left + 2f, space.Right - 2f), space.Floor + 9f);
	}

	public override void Joined(PlayMakerFSM brain)
	{
		Ally.Skip(brain, "Ally Setup", "PlayerDataBoolTest");
		Ally.Skip(brain, "Ally Wake", "SetPlayerDataBool", "PlayerDataIntAdd");
		Ally.Skip(brain, "Ally Dormant", "CheckAlertRangeByName", "CheckOutOfCamera");
		Ally.Skip(brain, "Init", "PlayerDataBoolTest");
	}

	public override void Guide(AllyGuide self, GameObject? target)
	{
		FsmVariables fsmVariables = self.Brain.FsmVariables;
		string activeStateName = self.Brain.ActiveStateName;
		if (!self.Prepared)
		{
			bool flag;
			switch (activeStateName)
			{
			case "Ally Dormant":
				self.Brain.SetState("Ally Wake");
				return;
			case "Idle":
			case "Target Check":
			case "Move Choice":
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (!flag)
			{
				return;
			}
			GameObject value = fsmVariables.FindFsmGameObject("Target Cursor").Value;
			if ((object)value != null)
			{
				PlayMakerFSM[] components = value.GetComponents<PlayMakerFSM>();
				for (int i = 0; i < components.Length; i++)
				{
					components[i].enabled = false;
				}
			}
			self.Prepared = true;
			self.Brain.SetState("Jump Fall");
			return;
		}
		fsmVariables.FindFsmFloat("Idle Time").Value = (target ? 0.15f : 600f);
		if ((bool)target)
		{
			GameObject value2 = fsmVariables.FindFsmGameObject("Target Cursor").Value;
			if ((object)value2 != null)
			{
				value2.transform.position = target.transform.position;
			}
		}
	}
}
