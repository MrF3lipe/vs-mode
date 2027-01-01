using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using UnityEngine;

namespace CrossBosses;

internal abstract class Costume : RoomAlly
{
	public readonly Dictionary<string, List<AudioEvent[]>> Sounds = new Dictionary<string, List<AudioEvent[]>>();

	public readonly Dictionary<string, RandomAudioClipTable> Voices = new Dictionary<string, RandomAudioClipTable>();

	private float feet;

	private tk2dSpriteAnimation? cousin;

	private readonly List<string> hired = new List<string>();

	private static readonly string[] Useful = new string[8] { "tk2dSprite", "tk2dSpriteAnimator", "SpriteFlash", "DeactivateAfter2dtkAnimation", "DeactivateAfterDelay", "KeepWorldScalePositive", "SetParticleScale", "AudioSourceGamePause" };

	public override string Setting => Name;

	public override string Picture => "";

	public override string Line => "";

	public override HashSet<string> Hasty { get; } = new HashSet<string>();

	public override HashSet<string> AttackStates { get; } = new HashSet<string>();

	public tk2dSpriteAnimator? Animator
	{
		get
		{
			if (!Copy)
			{
				return null;
			}
			return Copy.GetComponent<tk2dSpriteAnimator>();
		}
	}

	protected abstract string Script { get; }

	protected abstract string[] Hits { get; }

	protected abstract string[] Leave { get; }

	public virtual bool DrawnRight => false;

	public virtual float Size => 1f;

	public virtual float Push => 1f;

	public virtual float Stands => 0f;

	public virtual string Stance => "Idle";

	public virtual string Rest => Stance;

	public override string Exit => "Jump";

	public virtual float Full => 1f;

	protected virtual (string Step, string Name)[] Throws => Array.Empty<(string, string)>();

	protected virtual string[] Shaped => Array.Empty<string>();

	protected virtual (string Step, string Name)[] Leaves => Array.Empty<(string, string)>();

	protected virtual (string Part, string Name, float Radius)[] Copies => Array.Empty<(string, string, float)>();

	protected virtual bool Held => false;

	protected virtual (string Name, float Fps, string Pictures)[] Made => Array.Empty<(string, float, string)>();

	public virtual bool Home => false;

	public float Feet => feet;

	public float Whole => feet / Size * Full;

	public bool Fetching { get; private set; }

	public Anatomy? Own { get; private set; }

	public tk2dSpriteAnimation? Other { get; private set; }

	protected virtual (string Name, string Instead)[] Lacks => Array.Empty<(string, string)>();

	public override GameObject Spawn(ArenaSpace space, float heroX, GameObject? target)
	{
		throw new NotSupportedException();
	}

	public override void Guide(AllyGuide self, GameObject? target)
	{
	}

	protected abstract Shell Dress(GameObject body);

	public override IEnumerator Load(Transform shelf)
	{
		Fetching = true;
		try
		{
			yield return Fetch(shelf);
		}
		finally
		{
			Fetching = false;
		}
	}

	protected virtual IEnumerator Fetch(Transform shelf)
	{
		return base.Load(shelf);
	}

	protected override void Hear(PlayMakerFSM script)
	{
		Listen(script);
	}

	protected override void Meet(GameObject? found)
	{
		object obj;
		if ((bool)found)
		{
			tk2dSpriteAnimator component = found.GetComponent<tk2dSpriteAnimator>();
			if ((object)component != null && (bool)component)
			{
				obj = component.Library;
				goto IL_0024;
			}
		}
		obj = null;
		goto IL_0024;
		IL_0024:
		cousin = (tk2dSpriteAnimation?)obj;
	}

	protected override void Finish(Transform shelf)
	{
		if ((bool)cousin)
		{
			Double(cousin, shelf);
		}
		cousin = null;
	}

	protected override void Tidy(GameObject copy)
	{
		Own = Anatomy.Read(copy);
		EnemyHitEffectsRegular component = copy.GetComponent<EnemyHitEffectsRegular>();
		if ((object)component != null && (bool)component)
		{
			HitFeel.Offer(component.Profile);
		}
		if (!(Script == ""))
		{
			PlayMakerFSM playMakerFSM = Ally.Brain(copy, Script);
			if ((object)playMakerFSM != null)
			{
				Listen(playMakerFSM);
			}
			else
			{
				Game.Log.LogWarning(Name + " has no script " + Script + ", so no sounds");
			}
		}
		if (Made.Length != 0)
		{
			Compose(copy.GetComponent<tk2dSpriteAnimator>(), copy.transform.parent);
		}
		BoxCollider2D boxCollider2D = copy.GetComponents<BoxCollider2D>().FirstOrDefault((BoxCollider2D b) => !b.isTrigger) ?? copy.GetComponent<BoxCollider2D>();
		feet = Size * (Lowest(copy.GetComponent<tk2dSpriteAnimator>(), Stance) ?? (boxCollider2D ? (boxCollider2D.offset.y - boxCollider2D.size.y / 2f) : copy.GetComponent<tk2dSprite>().GetBounds().min.y));
		(string, string)[] throws = Throws;
		for (int num = 0; num < throws.Length; num++)
		{
			var (step, name) = throws[num];
			Bring(copy, step, name);
		}
		throws = Leaves;
		for (int num = 0; num < throws.Length; num++)
		{
			(string, string) tuple2 = throws[num];
			string item = tuple2.Item1;
			string item2 = tuple2.Item2;
			int num2 = item.IndexOf('>');
			if (num2 < 0)
			{
				Fetch(copy, item, item2);
				continue;
			}
			PlayMakerFSM playMakerFSM2 = copy.transform.Find(item.Substring(0, num2))?.GetComponent<PlayMakerFSM>();
			if ((object)playMakerFSM2 != null && (bool)playMakerFSM2)
			{
				playMakerFSM2.Fsm.InitData();
				Fetch(copy, item.Substring(num2 + 1), item2, playMakerFSM2);
			}
		}
		(string, string, float)[] copies = Copies;
		for (int num = 0; num < copies.Length; num++)
		{
			(string, string, float) tuple3 = copies[num];
			string item3 = tuple3.Item1;
			string item4 = tuple3.Item2;
			float item5 = tuple3.Item3;
			Transform transform = copy.transform.Find(item3);
			if ((object)transform == null)
			{
				Game.Log.LogWarning(Name + " has no part " + item3);
				continue;
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(transform.gameObject, copy.transform);
			gameObject.name = item4;
			gameObject.SetActive(value: false);
			gameObject.transform.localPosition = Vector3.zero;
			Collider2D[] componentsInChildren = gameObject.GetComponentsInChildren<Collider2D>(includeInactive: true);
			for (int num3 = 0; num3 < componentsInChildren.Length; num3++)
			{
				UnityEngine.Object.DestroyImmediate(componentsInChildren[num3]);
			}
			MonoBehaviour[] components = gameObject.GetComponents<MonoBehaviour>();
			foreach (MonoBehaviour monoBehaviour in components)
			{
				if ((bool)monoBehaviour && monoBehaviour.GetType().Name.StartsWith("DeactivateAfter"))
				{
					UnityEngine.Object.DestroyImmediate(monoBehaviour);
				}
			}
			Rigidbody2D component2 = gameObject.GetComponent<Rigidbody2D>();
			if ((object)component2 == null || !component2)
			{
				gameObject.AddComponent<Rigidbody2D>();
			}
			CircleCollider2D circleCollider2D = gameObject.AddComponent<CircleCollider2D>();
			circleCollider2D.isTrigger = true;
			circleCollider2D.radius = item5;
		}
		string[] leave = Leave;
		foreach (string n in leave)
		{
			Transform transform2 = copy.transform.Find(n);
			if ((object)transform2 != null)
			{
				UnityEngine.Object.DestroyImmediate(transform2.gameObject);
			}
		}
		Transform[] componentsInChildren2 = copy.GetComponentsInChildren<Transform>(includeInactive: true);
		foreach (Transform transform3 in componentsInChildren2)
		{
			Bare(transform3.gameObject, transform3 == copy.transform);
		}
		AudioSource[] componentsInChildren3 = copy.GetComponentsInChildren<AudioSource>(includeInactive: true);
		for (int num = 0; num < componentsInChildren3.Length; num++)
		{
			componentsInChildren3[num].playOnAwake = false;
		}
		foreach (string item6 in Hits.Concat(hired).Distinct())
		{
			Transform transform4 = copy.transform.Find(item6);
			if ((object)transform4 != null)
			{
				transform4.gameObject.layer = 17;
				transform4.gameObject.SetActive(value: false);
				transform4.gameObject.AddComponent<HeroHit>().Nail = true;
				Collider2D[] componentsInChildren = transform4.GetComponents<Collider2D>();
				foreach (Collider2D obj in componentsInChildren)
				{
					obj.isTrigger = true;
					obj.enabled = true;
				}
			}
			else
			{
				Game.Log.LogWarning(Name + " has no part " + item6);
			}
		}
		copy.layer = 9;
		copy.tag = "Untagged";
		copy.transform.localScale = Vector3.one;
		copy.transform.rotation = Quaternion.identity;
		Game.Log.LogInfo($"{Name} copied: feet {feet:F2}, {Sounds.Count} sounds, {Voices.Count} voices, {copy.GetComponentsInChildren<Component>(includeInactive: true).Length} parts");
	}

	protected void Double(tk2dSpriteAnimation from, Transform shelf)
	{
		tk2dSpriteAnimation tk2dSpriteAnimation2 = UnityEngine.Object.Instantiate(from, shelf);
		tk2dSpriteAnimation2.name = Name + " second";
		Compose(tk2dSpriteAnimation2);
		List<tk2dSpriteAnimationClip> list = tk2dSpriteAnimation2.clips.ToList();
		tk2dSpriteAnimation library = Copy.GetComponent<tk2dSpriteAnimator>().Library;
		List<string> list2 = new List<string>();
		tk2dSpriteAnimationClip[] clips = library.clips;
		foreach (tk2dSpriteAnimationClip c in clips)
		{
			if (c != null && !string.IsNullOrEmpty(c.name) && !list.Any((tk2dSpriteAnimationClip o) => o != null && o.name == c.name))
			{
				string other = Lacks.FirstOrDefault(((string Name, string Instead) l) => l.Name == c.name).Instead ?? "";
				tk2dSpriteAnimationClip tk2dSpriteAnimationClip2 = list.FirstOrDefault((tk2dSpriteAnimationClip o) => o != null && o.name == other);
				if (tk2dSpriteAnimationClip2 != null)
				{
					list.Add(new tk2dSpriteAnimationClip
					{
						name = c.name,
						fps = c.fps,
						frames = tk2dSpriteAnimationClip2.frames,
						wrapMode = tk2dSpriteAnimationClip2.wrapMode,
						loopStart = tk2dSpriteAnimationClip2.loopStart
					});
				}
				else
				{
					list.Add(c);
					list2.Add(c.name);
				}
			}
		}
		tk2dSpriteAnimation2.clips = list.ToArray();
		Other = tk2dSpriteAnimation2;
		Game.Log.LogInfo(string.Format("{0} has a second version with {1} movements{2}", Name, list.Count, (list2.Count > 0) ? ("; still drawn the old way: " + string.Join(", ", list2)) : ""));
	}

	private void Compose(tk2dSpriteAnimator look, Transform shelf)
	{
		tk2dSpriteAnimation tk2dSpriteAnimation2 = UnityEngine.Object.Instantiate(look.Library, shelf);
		tk2dSpriteAnimation2.name = Name + " moves";
		Compose(tk2dSpriteAnimation2);
		look.Library = tk2dSpriteAnimation2;
	}

	private void Compose(tk2dSpriteAnimation list)
	{
		List<tk2dSpriteAnimationClip> list2 = list.clips.ToList();
		(string, float, string)[] made = Made;
		for (int i = 0; i < made.Length; i++)
		{
			(string, float, string) tuple = made[i];
			string item = tuple.Item1;
			float item2 = tuple.Item2;
			tk2dSpriteAnimationFrame[] array = (from f in (from p in tuple.Item3.Split(',')
					select p.Trim().Split(':')).Select((string[] p) =>
				{
					tk2dSpriteAnimationClip? tk2dSpriteAnimationClip2 = list.clips.FirstOrDefault((tk2dSpriteAnimationClip c) => c != null && c.name == p[0]);
					return (tk2dSpriteAnimationClip2 == null) ? null : tk2dSpriteAnimationClip2.frames[int.Parse(p[1])];
				})
				where f != null
				select f).Select((tk2dSpriteAnimationFrame f) =>
			{
				tk2dSpriteAnimationFrame tk2dSpriteAnimationFrame2 = new tk2dSpriteAnimationFrame();
				tk2dSpriteAnimationFrame2.CopyFrom(f);
				tk2dSpriteAnimationFrame2.triggerEvent = false;
				return tk2dSpriteAnimationFrame2;
			}).ToArray();
			if (array.Length == 0)
			{
				Game.Log.LogWarning(Name + ": nothing to make " + item + " from");
				continue;
			}
			list2.Add(new tk2dSpriteAnimationClip
			{
				name = item,
				fps = item2,
				frames = array,
				wrapMode = tk2dSpriteAnimationClip.WrapMode.Loop
			});
		}
		list.clips = list2.ToArray();
	}

	protected static GameObject? Model(PlayMakerFSM? brain, string step)
	{
		GameObject? gameObject = brain?.Fsm.GetState(step)?.Actions.Select((FsmStateAction a) =>
		{
			GameObject result = ((!(a is SpawnObjectFromGlobalPool { gameObject: var gameObject2 })) ? ((!(a is FlingObjectsFromGlobalPoolTime { gameObject: var gameObject3 })) ? ((!(a is FlingObjectsFromGlobalPool { gameObject: var gameObject4 })) ? ((!(a is SpawnObjectFromGlobalPoolOverTime { gameObject: var gameObject5 })) ? null : gameObject5?.Value) : gameObject4?.Value) : gameObject3?.Value) : gameObject2?.Value);
			return result;
		}).FirstOrDefault((GameObject g) => g);
		if ((object)gameObject == null)
		{
			if ((object)brain == null)
			{
				return null;
			}
			FsmState state = brain.Fsm.GetState(step);
			if (state == null)
			{
				return null;
			}
			gameObject = (from a in state.Actions.OfType<SetGameObject>()
				select a.gameObject?.Value).FirstOrDefault((GameObject g) => g);
		}
		return gameObject;
	}

	private void Fetch(GameObject copy, string step, string name, PlayMakerFSM? by = null)
	{
		bool flag = name[0] == '=';
		name = name.TrimStart('=');
		GameObject gameObject = Model(by ? by : Ally.Brain(copy, Script), step);
		if (!flag && (bool)gameObject && gameObject.transform.childCount > 9 && !gameObject.transform.GetChild(0).GetComponent<ParticleSystem>())
		{
			gameObject = gameObject.transform.GetChild(0).gameObject;
		}
		if (!gameObject)
		{
			Game.Log.LogWarning(Name + " leaves nothing in " + step);
			return;
		}
		GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject, copy.transform);
		gameObject2.name = name;
		gameObject2.SetActive(value: false);
		gameObject2.transform.localPosition = Vector3.zero;
		if (Held)
		{
			PlayMakerFSM[] components = gameObject2.GetComponents<PlayMakerFSM>();
			foreach (PlayMakerFSM brain in components)
			{
				Listen(brain, name + ":");
			}
		}
		Game.Log.LogInfo(Name + " leaves " + gameObject.name + ":\n" + string.Join("\n", from t in gameObject2.GetComponentsInChildren<Transform>(includeInactive: true)
			select string.Format("    {0}/{1} {2}at {3:F2},{4:F2} x{5:F2}: ", t.parent?.name, t.name, t.gameObject.activeSelf ? "" : "off ", t.localPosition.x, t.localPosition.y, t.localScale.x) + string.Join("+", (from c in t.GetComponents<Component>().Skip(1)
				where c
				select c).Select((Component c) =>
			{
				string result = ((!(c is Animator animator) || !animator.runtimeAnimatorController) ? ((!(c is tk2dSpriteAnimator tk2dSpriteAnimator2) || !tk2dSpriteAnimator2.Library) ? c.GetType().Name : ("animator(" + tk2dSpriteAnimator2.DefaultClip?.name + ")")) : ("Animator(" + string.Join("|", animator.runtimeAnimatorController.animationClips.Select((AnimationClip k) => $"{k.name} {k.length:F2}")) + ")"));
				return result;
			}))));
		Collider2D[] componentsInChildren = gameObject2.GetComponentsInChildren<Collider2D>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			UnityEngine.Object.DestroyImmediate(componentsInChildren[i]);
		}
	}

	protected void Borrow(GameObject copy, PlayMakerFSM by, string steps, string names)
	{
		by.Fsm.InitData();
		string[] array = names.Split(',');
		int num = 0;
		string[] array2 = steps.Split(',');
		foreach (string text in array2)
		{
			if (text[0] == '+')
			{
				Bring(copy, text.Substring(1), array[num++], by);
			}
			else
			{
				Fetch(copy, text.Substring(1), array[num++], by);
			}
		}
	}

	private void Bring(GameObject copy, string step, string name, PlayMakerFSM? by = null)
	{
		GameObject gameObject = Model(by ? by : Ally.Brain(copy, Script), step);
		if (!gameObject)
		{
			Game.Log.LogWarning(Name + " throws nothing in " + step);
			return;
		}
		GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject, copy.transform);
		gameObject2.name = name;
		gameObject2.SetActive(value: false);
		gameObject2.transform.localPosition = Vector3.zero;
		gameObject2.transform.localRotation = Quaternion.identity;
		PlayMakerFSM[] components = gameObject2.GetComponents<PlayMakerFSM>();
		foreach (PlayMakerFSM brain in components)
		{
			Listen(brain, name + ":");
		}
		bool flag = Enumerable.Contains(Shaped, name);
		Collider2D[] componentsInChildren = gameObject2.GetComponentsInChildren<Collider2D>(includeInactive: true);
		foreach (Collider2D collider2D in componentsInChildren)
		{
			if (!flag || collider2D.transform == gameObject2.transform)
			{
				UnityEngine.Object.DestroyImmediate(collider2D);
			}
		}
		Rigidbody2D component = gameObject2.GetComponent<Rigidbody2D>();
		if ((object)component == null || !component)
		{
			gameObject2.AddComponent<Rigidbody2D>();
		}
		if (!flag)
		{
			CircleCollider2D circleCollider2D = gameObject2.AddComponent<CircleCollider2D>();
			circleCollider2D.isTrigger = true;
			circleCollider2D.radius = 0.8f;
		}
		tk2dSpriteAnimator component2 = gameObject2.GetComponent<tk2dSpriteAnimator>();
		if ((object)component2 != null && (bool)component2)
		{
			tk2dSpriteAnimationClip defaultClip = component2.DefaultClip;
			if (defaultClip != null && defaultClip.fps > 0f)
			{
				Game.Log.LogInfo(string.Format("{0}'s {1} begins with \"{2}\": {3} pictures, {4}, {5:F2} s before it goes round; there are {6}", Name, name, defaultClip.name, defaultClip.frames.Length, defaultClip.wrapMode, (defaultClip.wrapMode == tk2dSpriteAnimationClip.WrapMode.LoopSection) ? ((float)defaultClip.loopStart / defaultClip.fps) : 0f, string.Join(", ", (from c in component2.Library.clips.Where((tk2dSpriteAnimationClip c) =>
					{
						if (c != null)
						{
							tk2dSpriteAnimationFrame[] frames = c.frames;
							if (frames != null)
							{
								return frames.Length > 0;
							}
							return false;
						}
						return false;
					})
					select c.name).Take(16))));
			}
		}
		Game.Log.LogInfo(Name + " throws " + gameObject.name + ": " + string.Join(", ", from t in gameObject2.GetComponentsInChildren<Transform>(includeInactive: true)
			select t.name + ":" + string.Join("+", from c in t.GetComponents<Component>().Skip(1)
				where c
				select c.GetType().Name)));
	}

	internal static float? Lowest(tk2dSpriteAnimator? look, string stance = "Idle")
	{
		if ((bool)look && (bool)look.Library)
		{
			tk2dSpriteAnimationClip clipByName = look.Library.GetClipByName(stance);
			if (clipByName != null)
			{
				tk2dSpriteAnimationFrame[] frames = clipByName.frames;
				if (frames != null && frames.Length > 0)
				{
					tk2dSpriteCollectionData spriteCollection = frames[0].spriteCollection;
					if ((object)spriteCollection != null && (bool)spriteCollection)
					{
						tk2dSpriteCollectionData inst = spriteCollection.inst;
						if ((object)inst != null && (bool)inst)
						{
							tk2dSpriteDefinition tk2dSpriteDefinition2 = inst.spriteDefinitions[frames[0].spriteId];
							if (tk2dSpriteDefinition2 != null)
							{
								Vector3[] positions = tk2dSpriteDefinition2.positions;
								if (positions != null && positions.Length > 0)
								{
									return positions.Min((Vector3 p) => p.y);
								}
							}
							return null;
						}
					}
				}
			}
		}
		return null;
	}

	protected void Listen(PlayMakerFSM brain, string under = "", bool live = false)
	{
		try
		{
			if (!live)
			{
				brain.Fsm.InitData();
			}
			FsmState[] states = brain.Fsm.States;
			foreach (FsmState fsmState in states)
			{
				FsmStateAction[] actions = fsmState.Actions;
				foreach (FsmStateAction fsmStateAction in actions)
				{
					if (fsmStateAction.Enabled)
					{
						if (fsmStateAction is AudioPlayerOneShotSingle { audioClip: { Value: AudioClip value } } audioPlayerOneShotSingle)
						{
							Note(fsmState.Name, audioPlayerOneShotSingle.pitchMin?.Value ?? 1f, audioPlayerOneShotSingle.pitchMax?.Value ?? 1f, audioPlayerOneShotSingle.volume?.Value ?? 1f, new AudioClip[1] { value });
						}
						else if (fsmStateAction is AudioPlaySimple { oneShotClip: { Value: AudioClip value2 } } audioPlaySimple)
						{
							Note(fsmState.Name, 1f, 1f, audioPlaySimple.volume?.Value ?? 1f, new AudioClip[1] { value2 });
						}
						else if (fsmStateAction is AudioPlayerOneShot { audioClips: { } audioClips } audioPlayerOneShot)
						{
							Note(fsmState.Name, audioPlayerOneShot.pitchMin?.Value ?? 1f, audioPlayerOneShot.pitchMax?.Value ?? 1f, audioPlayerOneShot.volume?.Value ?? 1f, audioClips);
						}
						else if (fsmStateAction is AudioPlayRandom { audioClips: { } audioClips2 } audioPlayRandom)
						{
							Note(fsmState.Name, audioPlayRandom.pitchMin?.Value ?? 1f, audioPlayRandom.pitchMax?.Value ?? 1f, 1f, audioClips2);
						}
						else if (fsmStateAction is PlayAudioEventRandom { audioClips: { Values: { } values } } playAudioEventRandom)
						{
							Note(fsmState.Name, playAudioEventRandom.pitchMin?.Value ?? 1f, playAudioEventRandom.pitchMax?.Value ?? 1f, playAudioEventRandom.volume?.Value ?? 1f, values.OfType<AudioClip>().ToArray());
						}
						else if (fsmStateAction is PlayAudioEvent { audioClip: { Value: AudioClip value3 } } playAudioEvent)
						{
							Note(fsmState.Name, playAudioEvent.pitchMin?.Value ?? 1f, playAudioEvent.pitchMax?.Value ?? 1f, playAudioEvent.volume?.Value ?? 1f, new AudioClip[1] { value3 });
						}
						else if (Held && fsmStateAction is AudioPlay { oneShotClip: { Value: AudioClip value4 } } audioPlay)
						{
							Note(fsmState.Name, 1f, 1f, audioPlay.volume?.Value ?? 1f, new AudioClip[1] { value4 });
						}
						else if (fsmStateAction is PlayRandomAudioClipTable { Table: { Value: RandomAudioClipTable value5 } })
						{
							Voices[under + fsmState.Name] = value5;
						}
						else if (fsmStateAction is PlayRandomAudioClipTableV2 { Table: { Value: RandomAudioClipTable value6 } })
						{
							Voices[under + fsmState.Name] = value6;
						}
						else if (fsmStateAction is PlayRandomAudioClipTableV3 { Table: { Value: RandomAudioClipTable value7 } })
						{
							Voices[under + fsmState.Name] = value7;
						}
						else if (fsmStateAction is AudioPlayRandomVoiceFromTable { audioClipTable: { } audioClipTable } && (bool)audioClipTable)
						{
							Voices[fsmState.Name] = audioClipTable;
						}
						else if (fsmStateAction is AudioPlayRandomVoiceFromTableV2 { audioClipTable: { Value: RandomAudioClipTable value8 } })
						{
							Voices[fsmState.Name] = value8;
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			Game.Log.LogWarning(Name + "'s sounds: " + ex.Message);
		}
		void Note(string step, float low, float high, float loud, AudioClip[] clips)
		{
			clips = clips.Where((AudioClip c) => c).ToArray();
			if (clips.Length != 0)
			{
				step = under + step;
				if (!Sounds.TryGetValue(step, out List<AudioEvent[]> value9))
				{
					value9 = (Sounds[step] = new List<AudioEvent[]>());
				}
				value9.Add(clips.Select((AudioClip c) => new AudioEvent
				{
					Clip = c,
					PitchMin = ((low > 0f) ? low : 1f),
					PitchMax = ((high > 0f) ? high : 1f),
					Volume = ((loud > 0f) ? loud : 1f)
				}).ToArray());
			}
		}
	}

	protected override void Hire(GameObject copy, GameObject model, string name, string hits)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(model, copy.transform);
		gameObject.SetActive(value: false);
		gameObject.name = name;
		Transform own = gameObject.transform;
		own.localPosition = Vector3.zero;
		own.localRotation = Quaternion.identity;
		own.localScale = new Vector3(Mathf.Abs(own.localScale.x), Mathf.Abs(own.localScale.y), 1f);
		PlayMakerFSM[] components = gameObject.GetComponents<PlayMakerFSM>();
		foreach (PlayMakerFSM brain in components)
		{
			Listen(brain, name + ":");
		}
		string[] keep = hits.Split(',');
		foreach (Transform item in (from t in gameObject.GetComponentsInChildren<Transform>(includeInactive: true)
			where t != own
			select t).ToList())
		{
			if ((bool)item && !Strikes(item) && (item.name.StartsWith("Corpse ") || ((bool)item.GetComponent<Collider2D>() && !item.GetComponentInChildren<Renderer>(includeInactive: true))))
			{
				UnityEngine.Object.DestroyImmediate(item.gameObject);
			}
		}
		Transform[] componentsInChildren = gameObject.GetComponentsInChildren<Transform>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Bare(componentsInChildren[i].gameObject, root: false);
		}
		Collider2D[] componentsInChildren2 = gameObject.GetComponentsInChildren<Collider2D>(includeInactive: true);
		foreach (Collider2D collider2D in componentsInChildren2)
		{
			if (!Strikes(collider2D.transform))
			{
				UnityEngine.Object.DestroyImmediate(collider2D);
			}
		}
		Rigidbody2D component = gameObject.GetComponent<Rigidbody2D>();
		if ((object)component != null && (bool)component)
		{
			UnityEngine.Object.DestroyImmediate(component);
		}
		if (Enumerable.Contains(keep, "."))
		{
			CircleCollider2D circleCollider2D = gameObject.AddComponent<CircleCollider2D>();
			circleCollider2D.isTrigger = true;
			circleCollider2D.radius = 0.9f;
			hired.Add(name);
		}
		hired.AddRange(from k in keep
			where k != "."
			select name + "/" + k);
		Game.Log.LogInfo(Name + " can call " + name + ": " + string.Join(", ", from k in Sounds.Keys.Concat(Voices.Keys.Select((string k) => "~" + k))
			where k.TrimStart('~').StartsWith(name + ":")
			select k.Replace(name + ":", "")) + "; parts " + string.Join(", ", from Transform t in own
			select t.name));
		bool Strikes(Transform t)
		{
			if (t.parent == own)
			{
				return Enumerable.Contains(keep, t.name);
			}
			return false;
		}
	}

	private static void Bare(GameObject go, bool root)
	{
		for (int i = 0; i < 6; i++)
		{
			List<MonoBehaviour> list = (from monoBehaviour in go.GetComponents<MonoBehaviour>()
				where (bool)monoBehaviour && !Enumerable.Contains(Useful, monoBehaviour.GetType().Name)
				select monoBehaviour).ToList();
			if (list.Count == 0)
			{
				break;
			}
			foreach (MonoBehaviour c in list)
			{
				if (!list.Any((MonoBehaviour o) => (bool)o && o != c && o.GetType().GetCustomAttributes(typeof(RequireComponent), inherit: true).Cast<RequireComponent>()
					.Any((RequireComponent r) => new Type[3] { r.m_Type0, r.m_Type1, r.m_Type2 }.Any((Type t) => t != null && t.IsInstanceOfType(c)))))
				{
					UnityEngine.Object.DestroyImmediate(c);
				}
			}
		}
		if (!root)
		{
			return;
		}
		Collider2D[] components = go.GetComponents<Collider2D>();
		foreach (Collider2D collider2D in components)
		{
			UnityEngine.Object.DestroyImmediate(collider2D);
			if ((bool)collider2D)
			{
				collider2D.enabled = false;
				collider2D.isTrigger = true;
				Game.Log.LogWarning(go.name + " keeps a " + collider2D.GetType().Name + ", held by " + string.Join(", ", from o in go.GetComponents<Component>()
					where o
					select o.GetType().Name));
			}
		}
		Rigidbody2D component = go.GetComponent<Rigidbody2D>();
		if ((object)component != null)
		{
			UnityEngine.Object.DestroyImmediate(component);
		}
	}

	public void Wear(Fighter who)
	{
		if (!Ready || !HeroController.SilentInstance || ((bool)Shell.Worn && Shell.Worn.Who == who))
		{
			return;
		}
		Shell.TakeOff();
		Transform transform = HeroController.instance.transform;
		BoxCollider2D component = transform.GetComponent<BoxCollider2D>();
		GameObject gameObject = UnityEngine.Object.Instantiate(Copy, transform);
		gameObject.name = "Cross Bosses " + Name;
		float num = component.offset.y - component.size.y / 2f;
		float? num2 = Lowest(transform.GetComponent<tk2dSpriteAnimator>());
		if (num2.HasValue)
		{
			float valueOrDefault = num2.GetValueOrDefault();
			if (Mathf.Abs(valueOrDefault - num) < 0.3f)
			{
				num = valueOrDefault;
			}
		}
		gameObject.transform.localPosition = new Vector3(0f, num - feet, 0f);
		gameObject.transform.localRotation = Quaternion.identity;
		gameObject.transform.localScale = new Vector3(DrawnRight ? (0f - Size) : Size, Size, 1f);
		gameObject.SetActive(value: true);
		Shell shell = Dress(gameObject);
		shell.Who = who;
		shell.From = this;
		Shell.PutOn(shell);
		Game.Log.LogInfo($"the player is now {who.Name}, {gameObject.transform.localPosition.y:F2} above Hornet's middle: floor {num:F2}, feet {feet:F2}");
	}

	public GameObject Stand(Fighter who, Vector2 floor, bool right)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(Copy, new Vector3(floor.x, floor.y - Whole, 0.004f), Quaternion.identity);
		gameObject.SetActive(value: false);
		gameObject.name = "Cross Bosses helper " + Name;
		Shell shell = Dress(gameObject);
		shell.Who = who;
		shell.From = this;
		shell.Alone = true;
		shell.Turned = right;
		return gameObject;
	}

	public void Drop()
	{
		if ((bool)Shell.Worn && Shell.Worn.From == this)
		{
			Shell.TakeOff();
		}
		if ((bool)Copy)
		{
			UnityEngine.Object.Destroy(Copy);
		}
		Copy = null;
		Release();
	}
}
