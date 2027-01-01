using System.Collections.Generic;
using System.Linq;
using HutongGames.PlayMaker;
using UnityEngine;

namespace CrossBosses;

internal class StuckWatch
{
	private class Boss
	{
		public HealthManager Body;

		public PlayMakerFSM? Brain;

		public string State = "";

		public float Since;

		public bool Told;

		public Vector3 Place;
	}

	public static readonly List<string> Notes = new List<string>();

	private readonly List<Boss> bosses = new List<Boss>();

	private readonly List<HealthManager> all;

	public StuckWatch(List<HealthManager> all)
	{
		Notes.Clear();
		this.all = all;
	}

	public void Look()
	{
		if (bosses.Count < all.Count)
		{
			foreach (HealthManager item in all.Where((HealthManager n) => (bool)n && bosses.All((Boss b) => b.Body != n)).ToList())
			{
				bosses.Add(new Boss
				{
					Body = item,
					Brain = (from f in item.GetComponents<PlayMakerFSM>()
						orderby f.FsmStates.Length descending
						select f).FirstOrDefault(),
					Since = Time.time
				});
			}
		}
		foreach (Boss boss in bosses)
		{
			if (!boss.Body || !boss.Brain || !boss.Body.gameObject.activeInHierarchy)
			{
				continue;
			}
			string activeStateName = boss.Brain.ActiveStateName;
			Vector3 position = boss.Body.transform.position;
			if (activeStateName != boss.State || (position - boss.Place).sqrMagnitude > 0.25f)
			{
				boss.State = activeStateName;
				boss.Since = Time.time;
				boss.Told = false;
				boss.Place = position;
			}
			else if (!boss.Told && !(Time.time - boss.Since < 7f))
			{
				boss.Told = true;
				FsmState activeState = boss.Brain.Fsm.ActiveState;
				tk2dSpriteAnimator component = boss.Body.GetComponent<tk2dSpriteAnimator>();
				string text = ((activeState == null) ? "nothing" : string.Join(", ", from a in activeState.Actions
					where a.Enabled && !a.Finished
					select a.GetType().Name));
				string text2 = string.Format("{0} still in '{1}' after 7s, waiting for: {2}; animation {3}, {4} health", boss.Body.name, activeStateName, (text == "") ? "an event" : text, ((bool)component && component.CurrentClip != null) ? (component.CurrentClip.name + (component.Playing ? " playing" : " stopped")) : "none", boss.Body.hp);
				Notes.Add(text2);
				Game.Log.LogInfo("stuck? " + text2);
			}
		}
	}
}
