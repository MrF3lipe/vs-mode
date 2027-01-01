using System.Collections.Generic;
using UnityEngine;

namespace CrossBosses;

internal class Shakra : RoomAlly
{
	protected override string Room => "Greymoor_08";

	protected override string Original => "Mapper StandGuard NPC";

	public override string Name => "Shakra";

	public override string Picture => "SS_Shakra";

	public override string Line => "Throws her rings and stomps on opponents from above";

	public override string Setting => "Shakra";

	public override bool StaysOnGround => false;

	public override float Haste => 0.35f;

	public override HashSet<string> Hasty { get; } = new HashSet<string> { "Throw Antic", "Throw", "Stomp Antic", "Ground Antic", "Air Antic", "Tele Out", "Stomp Land" };

	public override HashSet<string> AttackStates { get; } = new HashSet<string> { "Throw Antic", "Throw", "Stomp Antic", "Stomp" };

	protected override void Tidy(GameObject copy)
	{
		Ally.Strip<PersistentIntItem>(copy);
		Ally.Strip<HeroPerformanceSingReaction>(copy);
		Ally.Strip<ShopOwner>(copy);
		Ally.Strip<PlayMakerNPC>(copy);
		Ally.Strip<CameraLockArea>(copy);
		PlayMakerFSM playMakerFSM = Ally.Brain(copy, "Dialogue");
		if ((object)playMakerFSM != null)
		{
			Object.DestroyImmediate(playMakerFSM);
		}
	}

	public override GameObject Spawn(ArenaSpace space, float heroX, GameObject? target)
	{
		float y = Copy.GetComponent<tk2dSprite>().GetBounds().min.y;
		GameObject go = Clone(Mathf.Clamp(heroX - 3f, space.Left + 2f, space.Right - 2f), space.Floor - y);
		go.GetComponent<MeshRenderer>().enabled = false;
		Cover("Enemy Range", go.transform.position.x, go.transform.position.y, 100f, 60f);
		Cover("Tele Range", space.Centre, space.Floor + 6.5f, space.Right - space.Left - 2f, 5f);
		Game.Log.LogInfo($"Shakra placed at {(Vector2)go.transform.position}, feet {y:F2} below centre");
		return go;
		void Cover(string child, float x, float y2, float w, float h)
		{
			BoxCollider2D boxCollider2D = go.transform.Find(child)?.GetComponent<BoxCollider2D>();
			if ((bool)boxCollider2D)
			{
				boxCollider2D.transform.position = new Vector3(x, y2, 0f);
				boxCollider2D.offset = Vector2.zero;
				boxCollider2D.size = new Vector2(w, h);
			}
		}
	}

	public override void Joined(PlayMakerFSM brain)
	{
		Ally.Skip(brain, "Battle Cry Start", "EnableBehaviour");
		Ally.Skip(brain, "Reset", "EnableBehaviour");
		Ally.Shorten(brain, "Tele In", 0.18f, 0.3f);
		Ally.Shorten(brain, "Land Home", 0.4f, 0.4f);
	}

	public override void Guide(AllyGuide self, GameObject? target)
	{
		self.Brain.FsmVariables.FindFsmGameObject("Target Enemy").Value = target;
		string activeStateName = self.Brain.ActiveStateName;
		bool flag = activeStateName == "Idle" || activeStateName.StartsWith("Battle Cry");
		if (!self.Prepared)
		{
			if (flag)
			{
				self.Prepared = true;
				self.Brain.SetState("Mapper Enter");
			}
		}
		else if ((bool)target & flag)
		{
			self.Brain.SetState("Target Enemy");
		}
	}
}
