using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using BepInEx.Configuration;
using GlobalEnums;
using HarmonyLib;
using HutongGames.PlayMaker;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace CrossBosses;

internal class Guest
{
	internal class Who
	{
		public string Key = "";

		public string Body = "";

		public string[] With = Array.Empty<string>();

		public float Left;

		public float Right;

		public float Floor;

		public string[] Wake = Array.Empty<string>();

		public string Finale = "";

		public string Name => Game.Title(Key);
	}

	internal class Plan
	{
		public string First = "";

		public string Second = "";

		public string Host = "";

		public Who[] Guests = Array.Empty<Who>();

		public bool Neutral
		{
			get
			{
				if (Host != First)
				{
					return Host != Second;
				}
				return false;
			}
		}

		public string[] Both
		{
			get
			{
				if (Second == "")
				{
					return new string[1] { First };
				}
				return new string[2] { First, Second };
			}
		}

		public string Key => string.Join("+", Both.OrderBy((string k) => k, StringComparer.Ordinal));

		public string Title => string.Join(" and ", Both.Select(Game.Title));

		public bool Silksong
		{
			get
			{
				if (Neutral && Fights.Has(Host))
				{
					return Guests.All((Who g) => Native.Find(g.Key) != null);
				}
				return false;
			}
		}
	}

	private class Curtain : FsmStateAction
	{
		public Guest Of;

		public override void OnEnter()
		{
			FsmStateAction[] actions = State.Actions;
			foreach (FsmStateAction fsmStateAction in actions)
			{
				if (fsmStateAction != this)
				{
					fsmStateAction.Enabled = false;
				}
			}
			Of.Fall(Owner);
		}
	}

	public static readonly Who[] All = new Who[23]
	{
		W("GG_Hornet_1", "Hornet Boss 1", 15f, 37.5f, 27f, "!Hornet_Boss_1:WAKE !Hornet_Boss_1:WAKE !Hornet_Boss_1:WAKE"),
		W("GG_Hornet_2", "Hornet Boss 2", 15f, 37.5f, 27f, "!Hornet_Boss_2:WAKE !Hornet_Boss_2:WAKE !Hornet_Boss_2:WAKE"),
		W("GG_Broken_Vessel", "Infected Knight", 15.3f, 37.8f, 27f),
		W("GG_Lost_Kin", "Lost Kin", 15.2f, 37.7f, 27f, "!Lost_Kin:BATTLE_START !Lost_Kin:BATTLE_START !Lost_Kin:BATTLE_START"),
		W("GG_Hive_Knight", "Hive Knight", 57.7f, 80.9f, 26f, "!Hive_Knight:WAKE", "Droppers|Globs|Swarm Audio"),
		W("GG_Mage_Knight", "Mage Knight", 34.8f, 58.8f, 4f, "!Mage_Knight:WAKE !Mage_Knight:WAKE !Mage_Knight:WAKE"),
		W("GG_Traitor_Lord", "Mantis Traitor Lord", 20.5f, 59.5f, 28f),
		W("GG_Dung_Defender", "Dung Defender", 60.5f, 91.3f, 6f),
		W("GG_White_Defender", "White Defender", 60.1f, 91.6f, 6f, "!White_Defender:DUNG_START !White_Defender:DUNG_START !White_Defender:DUNG_START"),
		W("GG_Painter", "Sheo Boss", 32.1f, 60.6f, 4f, "", "Paint Splats"),
		W("GG_Sly", "Sly Boss", 31.8f, 61f, 4f),
		W("GG_Hollow_Knight", "HK Prime", 29.8f, 61.3f, 5f),
		W("GG_Grimm", "Grimm Boss", 69.6f, 102.6f, 5f, "", "Grimm Bats|Grimm Bow"),
		W("SS_Lace", "Lace Boss1", 82.5f, 105.8f, 6f, "!Lace_Boss1:ENTER !Lace_Boss1:ENTER !Lace_Boss1:ENTER"),
		W("SS_LaceintheCradle", "Lace Boss2 New", 40.5f, 67.5f, 99f, "!Lace_Boss2_New:BATTLE_START_REFIGHT"),
		W("SS_Phantom", "Phantom", 72.5f, 97f, 103f, "!Phantom:PHANTOM_START"),
		W("SS_SkarrsingerKarmelita", "Hunter Queen Boss", 134.5f, 163f, 18f, "!Hunter_Queen_Boss=Entry_Pos", "", "Heart Death"),
		W("SS_ShrineGuardianSeth", "Seth", 72.5f, 181f, 5f, "!Seth:WAKE !Seth:WAKE !Seth:WAKE"),
		W("SS_SecondSentinel", "Song Knight", 26f, 53f, 3f),
		W("SS_WatcherattheEdge", "Coral Warrior Grey", 108.3f, 173.5f, 6f, "!Coral_Warrior_Grey:WAKE"),
		W("SS_Pinstress", "Pinstress Boss", 22f, 49f, 87f, "!Pinstress_Boss:START_BATTLE"),
		W("SS_FirstSinner", "First Weaver", 24.2f, 52.8f, 8f, "!First_Weaver:REFIGHT_START"),
		W("SS_Widow", "Spinner Boss", 37.3f, 67.3f, 7f, "!Spinner_Boss:BATTLE_START", "", "Death Stagger")
	};

	private static readonly HashSet<string> Alone = new HashSet<string>
	{
		"GG_Radiance", "Dream_Final_Boss", "Room_Final_Boss_Core", "Room_Colosseum_Bronze", "GG_Mighty_Zote", "GG_Uumuu", "GG_Nosk_Hornet", "GG_Flukemarm", "GG_Oblobbles", "GG_Crystal_Guardian",
		"GG_Crystal_Guardian_2", "GG_Ghost_No_Eyes", "GG_Vengefly", "GG_Vengefly_V", "GG_Soul_Master", "GG_Soul_Tyrant", "SS_LastJudge", "SS_TormentedTrobbio", "SS_FourthChorus", "SS_RagingBeastfly",
		"SS_GroaltheGreat", "SS_AbershamtheInsatiable", "SS_Plasmalax", "SS_Plasmidia"
	};

	private static readonly Dictionary<string, ArenaSpace> Floors = new Dictionary<string, ArenaSpace>
	{
		["SS_MossMothers"] = new ArenaSpace(2.2f, 37.4f, 19f, 31f),
		["SS_Voltvyrm"] = new ArenaSpace(158.2f, 194.2f, 23f, 35f),
		["SS_LostGarmond"] = new ArenaSpace(13.2f, 50.7f, 60f, 72f),
		["SS_PlasmifiedZango"] = new ArenaSpace(8.5f, 39.3f, 6f, 18f),
		["SS_ForebrothersSignisandGron"] = new ArenaSpace(16.6f, 67.6f, 6f, 18f),
		["GG_Brooding_Mawlek"] = new ArenaSpace(49.3f, 74f, 3f, 15f),
		["SS_BellBeast"] = new ArenaSpace(68.5f, 103.5f, 2f, 14f)
	};

	public static ConfigEntry<string> Second = null;

	private static ConfigEntry<float> share = null;

	public static readonly List<Guest> Here = new List<Guest>();

	public readonly Who Is_;

	private string arena = "";

	private bool failed;

	private float gone;

	private Scene scene;

	private AsyncOperationHandle<SceneInstance> hold;

	private GameObject root;

	private readonly List<GameObject> copies = new List<GameObject>();

	private readonly Dictionary<GameObject, Vector2> corners = new Dictionary<GameObject, Vector2>();

	private readonly HashSet<HealthManager> silent = new HashSet<HealthManager>();

	public static string Middle
	{
		get
		{
			if (!Game.Offers("GG_Hollow_Knight"))
			{
				return "SS_LaceintheCradle";
			}
			return "GG_Hollow_Knight";
		}
	}

	public static Plan Now { get; private set; } = new Plan();

	public static float Share
	{
		get
		{
			if (!(Now.Second == ""))
			{
				return Portion;
			}
			return 1f;
		}
	}

	public static float Portion => share.Value;

	public static bool Holds => Here.Any((Guest g) => !g.failed && !g.Down);

	public static bool Beaten
	{
		get
		{
			if (Here.Count > 0)
			{
				return !Holds;
			}
			return false;
		}
	}

	public static bool Empty
	{
		get
		{
			if (Here.Count > 0)
			{
				return Here.All((Guest g) => g.failed);
			}
			return false;
		}
	}

	public HealthManager? Body { get; private set; }

	public bool Down { get; private set; }

	public bool Entered { get; private set; }

	public MusicCue? Theme { get; private set; }

	public static string Opening { get; private set; } = "";

	private static Who W(string key, string body, float left, float right, float floor, string wake = "", string with = "", string finale = "")
	{
		Who who = new Who();
		who.Finale = finale;
		who.Key = key;
		who.Body = body;
		who.Left = left;
		who.Right = right;
		who.Floor = floor;
		who.Wake = wake.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
		who.With = with.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries);
		return who;
	}

	public static bool Fits(string host)
	{
		if (!Alone.Contains(host))
		{
			Native.Fight fight = Native.Find(host);
			if (fight != null)
			{
				return fight.Stay >= 4f;
			}
			return true;
		}
		return false;
	}

	public static void Bind(ConfigFile c)
	{
		Second = c.Bind("Fight", "SecondOpponent", "", "Who joins the chosen opponent. Empty for nobody. One of: " + string.Join(", ", All.Select((Who w) => w.Key)));
		share = c.Bind("Balance", "HealthOfTwo", 0.7f, "How much of their health each of two opponents has.");
	}

	private static Who? One(string key)
	{
		return All.FirstOrDefault((Who w) => w.Key == key);
	}

	public static bool Can(string first, string second)
	{
		if (first != second && first != "")
		{
			return Arrange(first, second).Second != "";
		}
		return false;
	}

	public static bool Travels(string key)
	{
		return One(key) != null;
	}

	public static Plan Arrange(string first, string second, string arena = "")
	{
		if (first == second || first == Native.Bench.Key)
		{
			second = "";
		}
		Who who = One(first);
		Who who2 = One(second);
		if (arena != "" && arena != first && who != null && Game.Offers(arena))
		{
			if (arena == second)
			{
				if (Fits(second))
				{
					Plan plan = new Plan();
					plan.First = first;
					plan.Second = second;
					plan.Host = second;
					plan.Guests = new Who[1] { who };
					return plan;
				}
			}
			else if ((second == "" || who2 != null) && Arenas.All.Any(((string Key, string Name) p) => p.Key == arena))
			{
				Plan plan = new Plan();
				plan.First = first;
				plan.Second = second;
				plan.Host = arena;
				plan.Guests = ((!(second == "")) ? new Who[2] { who, who2 } : new Who[1] { who });
				return plan;
			}
		}
		if (second != "")
		{
			if (who2 != null && Fits(first))
			{
				Plan plan = new Plan();
				plan.First = first;
				plan.Second = second;
				plan.Host = first;
				plan.Guests = new Who[1] { who2 };
				return plan;
			}
			if (who != null && Fits(second))
			{
				Plan plan = new Plan();
				plan.First = first;
				plan.Second = second;
				plan.Host = second;
				plan.Guests = new Who[1] { who };
				return plan;
			}
			if (who != null && who2 != null)
			{
				Plan plan = new Plan();
				plan.First = first;
				plan.Second = second;
				plan.Host = Middle;
				plan.Guests = new Who[2] { who, who2 };
				return plan;
			}
		}
		return new Plan
		{
			First = first,
			Host = first
		};
	}

	public static void Set(Plan plan)
	{
		Now = plan;
	}

	public static Guest? Of(GameObject? thing)
	{
		if (!thing)
		{
			return null;
		}
		return Here.FirstOrDefault((Guest g) => g.scene.IsValid() && thing.scene == g.scene);
	}

	public static bool Is(GameObject? thing)
	{
		if (Here.Count > 0)
		{
			return Of(thing) != null;
		}
		return false;
	}

	private Guest(Who who)
	{
		Is_ = who;
	}

	public static void Invite(string host, string room)
	{
		Leave();
		if (Now.Host != host)
		{
			return;
		}
		Who[] guests = Now.Guests;
		foreach (Who who in guests)
		{
			Guest g = new Guest(who)
			{
				arena = room
			};
			Here.Add(g);
			Game.Instance.StartCoroutine(Game.Safely(g.Come(host), (Exception e) =>
			{
				Game.Log.LogError($"{who.Name} can't come: {e}");
				g.failed = true;
				if (Here.Contains(g))
				{
					Note.Say(who.Name + " can't come this time. See the log.", 4f);
				}
			}));
		}
	}

	private IEnumerator Come(string host)
	{
		float began = Time.realtimeSinceStartup;
		while (SceneManager.GetActiveScene().name != arena && Time.realtimeSinceStartup - began < 5f && Here.Contains(this))
		{
			yield return null;
		}
		yield return Open(Is_.Key, (AsyncOperationHandle<SceneInstance> h, Scene s) =>
		{
			hold = h;
			scene = s;
		});
		if (!Here.Contains(this))
		{
			Close();
			yield break;
		}
		Pick();
		Game.Log.LogInfo($"{Is_.Name} fetched in {Time.realtimeSinceStartup - began:F1}s");
		began = Time.realtimeSinceStartup;
		while (Game.Instance.Arrived != host)
		{
			if (!Here.Contains(this))
			{
				yield break;
			}
			yield return null;
		}
		ArenaSpace all = Game.Instance.Ground;
		HeroController player = HeroController.instance;
		if (!Now.Neutral || Native.Find(host) == null)
		{
			if (Floors.TryGetValue(host, out var value))
			{
				all = value;
			}
			else
			{
				Native.Fight there = Native.Find(host);
				if (there != null)
				{
					float t = Time.time;
					while (Time.time - t < 3f && (Time.time - t < 0.8f || !player.cState.onGround))
					{
						yield return null;
					}
					if (Here.Contains(this) && player.cState.onGround)
					{
						ArenaSpace arenaSpace = Game.Measure(Native.Exact(there.Room), player.transform.position);
						if (arenaSpace.Right - arenaSpace.Left > 15f)
						{
							all = arenaSpace;
						}
					}
				}
			}
		}
		ArenaSpace ground = Near(all);
		while (Here.Contains(this) && (player.transform.position.x < ground.Left - 4f || player.transform.position.x > ground.Right + 4f || Mathf.Abs(player.transform.position.y - ground.Floor) > 14f))
		{
			yield return null;
		}
		if (!Here.Contains(this))
		{
			yield break;
		}
		Enter(ground);
		Game.Log.LogInfo($"{Is_.Name} enters {Time.realtimeSinceStartup - began:F1}s later at {(Vector2)Body.transform.position}, {Body.hp} health");
		float signal = Time.time + 0.6f;
		float above = 0f;
		int health = Body.hp;
		int sent = 0;
		float outside = 0f;
		RaycastHit2D raycastHit2D = Physics2D.Raycast(new Vector2(Mathf.Clamp(Body.transform.position.x, ground.Left + 1f, ground.Right - 1f), ground.Floor + 2f), Vector2.up, 40f, 256);
		float roof = (raycastHit2D ? raycastHit2D.point.y : float.PositiveInfinity);
		while (Here.Contains(this) && !Down)
		{
			yield return null;
			if (sent < Is_.Wake.Length && Time.time > signal)
			{
				signal = Time.time + 1f;
				Native.Signal(Is_.Wake[sent++]);
			}
			if ((bool)Body)
			{
				Rigidbody2D component = Body.GetComponent<Rigidbody2D>();
				if ((object)component != null && component.bodyType == RigidbodyType2D.Dynamic && component.linearVelocity.sqrMagnitude < 0.01f && component.position.y > roof)
				{
					above += Time.deltaTime;
					if (above > 0.15f)
					{
						above = 0f;
						Game.Log.LogInfo($"{Is_.Name} was on the roof, {component.position}");
						Body.transform.position = new Vector3(component.position.x, roof - 2.5f, Body.transform.position.z);
					}
					goto IL_0624;
				}
			}
			above = 0f;
			goto IL_0624;
			IL_0624:
			if ((bool)Body)
			{
				Rigidbody2D component2 = Body.GetComponent<Rigidbody2D>();
				if ((object)component2 != null && component2.bodyType == RigidbodyType2D.Dynamic && component2.gravityScale > 0f && Body.GetComponents<Collider2D>().Any((Collider2D c) => c.enabled && !c.isTrigger) && (component2.position.y < all.Floor - 1.5f || ((component2.position.x < all.Left - 0.3f || component2.position.x > all.Right + 0.3f) && !Physics2D.Raycast(component2.position, Vector2.down, component2.position.y - all.Floor + 2f, 256))))
				{
					outside += Time.deltaTime;
					if (outside > 0.12f)
					{
						outside = 0f;
						Vector3 vector = new Vector3(Mathf.Clamp(component2.position.x, all.Left + 0.8f, all.Right - 0.8f), Mathf.Max(component2.position.y, all.Floor + 2f), Body.transform.position.z);
						Game.Log.LogInfo($"{Is_.Name} was off the ground at {component2.position}, back to {(Vector2)vector}");
						Body.transform.position = vector;
						component2.linearVelocity = new Vector2(0f, Mathf.Min(0f, component2.linearVelocity.y));
					}
					goto IL_0852;
				}
			}
			outside = 0f;
			goto IL_0852;
			IL_0852:
			if ((bool)Body && Body.hp > health + 20)
			{
				Body.hp = Mathf.Max(1, Mathf.RoundToInt((float)Body.hp * Game.Instance.BossHealth * share.Value));
				Stage.Corrected.Add(Body);
			}
			if ((bool)Body)
			{
				health = Body.hp;
			}
			Hush();
			bool flag = !Body || Body.hp <= 0;
			gone = (flag ? (gone + Time.deltaTime) : 0f);
			if (!Body || Body.GetIsDead() || gone > (float)((Is_.Key == "GG_Sly") ? 8 : 4) || (gone > 3f && !Body.gameObject.activeInHierarchy))
			{
				Down = true;
				Game.Log.LogInfo(Is_.Name + " is down");
			}
		}
	}

	private void Fall(GameObject what)
	{
		Down = true;
		Game.Log.LogInfo(Is_.Name + " falls without the rest of the story");
		Game.Instance.StartCoroutine(Go());
		IEnumerator Go()
		{
			if ((bool)Body)
			{
				EnemyDeathEffects component = Body.GetComponent<EnemyDeathEffects>();
				if ((object)component != null && (bool)component)
				{
					try
					{
						Traverse.Create(component).Method("EmitEffects", new Type[1] { typeof(GameObject) }, new object[1]).GetValue();
					}
					catch (Exception ex)
					{
						Game.Log.LogWarning("no effects for " + Is_.Name + ": " + ex.Message);
					}
				}
			}
			if ((bool)GameCameras.instance && (bool)GameCameras.instance.cameraShakeFSM)
			{
				GameCameras.instance.cameraShakeFSM.SendEvent("EnemyKillShake");
			}
			GameManager.instance.FreezeMoment(FreezeMomentTypes.EnemyDeathShort);
			GameObject[] array = new GameObject[2]
			{
				what,
				Body ? Body.gameObject : null
			};
			foreach (GameObject gameObject in array)
			{
				if ((bool)gameObject)
				{
					PlayMakerFSM[] components = gameObject.GetComponents<PlayMakerFSM>();
					for (int j = 0; j < components.Length; j++)
					{
						components[j].enabled = false;
					}
					Collider2D[] componentsInChildren = gameObject.GetComponentsInChildren<Collider2D>();
					for (int j = 0; j < componentsInChildren.Length; j++)
					{
						componentsInChildren[j].enabled = false;
					}
					Rigidbody2D component2 = gameObject.GetComponent<Rigidbody2D>();
					if ((object)component2 != null && (bool)component2)
					{
						component2.linearVelocity = Vector2.zero;
						component2.gravityScale = 0f;
					}
				}
			}
			tk2dBaseSprite drawn = what.GetComponent<tk2dBaseSprite>();
			for (float t = 0f; t < 0.8f; t += Time.deltaTime)
			{
				if (!what)
				{
					break;
				}
				if ((bool)drawn && t > 0.4f)
				{
					drawn.color = new Color(1f, 1f, 1f, 1f - (t - 0.4f) / 0.4f);
				}
				yield return null;
			}
			if ((bool)what)
			{
				what.SetActive(value: false);
			}
			if ((bool)Body)
			{
				Body.gameObject.SetActive(value: false);
			}
		}
	}

	private void Hush()
	{
		foreach (HealthManager boss in Game.Instance.Bosses)
		{
			if ((!boss || boss.hp <= 0) && silent.Add(boss))
			{
				Game.Instance.StartCoroutine(Later());
			}
		}
		silent.RemoveWhere((HealthManager b) => (bool)b && b.hp > 0);
		IEnumerator Later()
		{
			yield return new WaitForSeconds(0.4f);
			HeroController silentInstance = HeroController.SilentInstance;
			if ((bool)silentInstance && Here.Contains(this))
			{
				FSMUtility.SendEventToGameObject(silentInstance.gameObject, "ROAR EXIT");
				if (KnightMod.Active && (bool)KnightMod.Hero)
				{
					FSMUtility.SendEventToGameObject(KnightMod.Hero, "ROAR EXIT");
				}
			}
		}
	}

	private IEnumerator Trace()
	{
		Dictionary<PlayMakerFSM, string> last = new Dictionary<PlayMakerFSM, string>();
		float fell = -1f;
		HeroController hero = HeroController.instance;
		bool free = true;
		while (Here.Contains(this))
		{
			yield return null;
			if ((bool)Body && Body.hp > 0 && !Body.GetIsDead())
			{
				fell = -1f;
				continue;
			}
			if (fell < 0f)
			{
				fell = Time.time;
			}
			if (Time.time - fell > 14f)
			{
				break;
			}
			PlayMakerFSM[] array = UnityEngine.Object.FindObjectsByType<PlayMakerFSM>(FindObjectsSortMode.None);
			foreach (PlayMakerFSM playMakerFSM in array)
			{
				if (playMakerFSM.FsmStates.Length > 3 && (playMakerFSM.gameObject.scene == scene || playMakerFSM.name.Contains("orpse")) && (!last.TryGetValue(playMakerFSM, out string value) || value != playMakerFSM.ActiveStateName))
				{
					last[playMakerFSM] = playMakerFSM.ActiveStateName;
					Remote.Note($"    fallen {Time.time - fell:F1}s {playMakerFSM.name}/{playMakerFSM.FsmName} [{playMakerFSM.ActiveStateName}] in {playMakerFSM.gameObject.scene.name}");
				}
			}
			if (hero.acceptingInput == free)
			{
				continue;
			}
			free = !free;
			Remote.Note(string.Format("    fallen {0:F1}s: the hero is {1}, {2}", Time.time - fell, free ? "free" : "held", string.Join(" ", from f in hero.GetComponents<PlayMakerFSM>().Where((PlayMakerFSM f) =>
				{
					bool flag;
					switch (f.ActiveStateName)
					{
					case "Idle":
					case "Inactive":
					case "Init":
						flag = true;
						break;
					default:
						flag = false;
						break;
					}
					return !flag;
				})
				select f.FsmName + ":" + f.ActiveStateName)));
		}
	}

	private void Pick()
	{
		List<Transform> all = scene.GetRootGameObjects().SelectMany((GameObject r) => r.GetComponentsInChildren<Transform>(includeInactive: true)).ToList();
		Transform transform = all.FirstOrDefault((Transform t) => t.name == Is_.Body && (bool)t.GetComponent<HealthManager>()) ?? throw new Exception("no " + Is_.Body + " in " + scene.name);
		root = new GameObject("Cross Bosses guest");
		root.SetActive(value: false);
		SceneManager.MoveGameObjectToScene(root, scene);
		if (AccessTools.Field(typeof(PlayMakerUnity2d), "fsmProxy").GetValue(null) is PlayMakerFSM playMakerFSM && (bool)playMakerFSM && playMakerFSM.gameObject.scene == scene)
		{
			playMakerFSM.transform.SetParent(root.transform, worldPositionStays: true);
		}
		List<Transform?> list = Is_.With.Select((string n) => all.FirstOrDefault((Transform t) => t.name == n)).Prepend(transform).ToList();
		List<Transform> list2 = Marks((from t in list
			where t
			select (t)).ToList());
		if (list2.Count > 0)
		{
			Game.Log.LogInfo(Is_.Name + " brings the marks " + string.Join(", ", list2.Select((Transform m) => $"{m.name} {(Vector2)m.position}")));
		}
		foreach (Transform item in list.Concat(list2))
		{
			if (!item)
			{
				Game.Log.LogWarning(Is_.Name + " comes without something");
				continue;
			}
			if ((bool)item.parent)
			{
				ConstrainPosition component = item.GetComponent<ConstrainPosition>();
				if ((object)component != null && component.localSpace)
				{
					Vector3 position = item.parent.position;
					component.xMin += position.x;
					component.xMax += position.x;
					component.yMin += position.y;
					component.yMax += position.y;
					component.localSpace = false;
				}
			}
			corners[item.gameObject] = (item.parent ? ((Vector2)item.parent.position) : Vector2.zero);
			item.SetParent(root.transform, worldPositionStays: true);
		}
		Theme = ArenaMusic.Theme(scene, transform.gameObject);
		transform.gameObject.SetActive(value: true);
		PlayMakerFSM playMakerFSM2 = (from f in transform.GetComponents<PlayMakerFSM>()
			orderby f.FsmStates.Length descending
			select f).FirstOrDefault();
		if ((object)playMakerFSM2 != null && !playMakerFSM2.enabled)
		{
			playMakerFSM2.enabled = true;
			Game.Log.LogInfo(Is_.Name + "'s script was off");
		}
		bool flag = Fights.Has(scene.name);
		GameObject[] rootGameObjects = scene.GetRootGameObjects();
		foreach (GameObject gameObject in rootGameObjects)
		{
			if (gameObject != root && (!flag || Native.Current == null || !gameObject.GetComponent<BossSceneController>()))
			{
				UnityEngine.Object.Destroy(gameObject);
			}
		}
		if (flag)
		{
			if (Native.Current != null)
			{
				BossSceneController bossSceneController = (from r in scene.GetRootGameObjects()
					select r.GetComponent<BossSceneController>()).FirstOrDefault((BossSceneController b) => b);
				if ((object)bossSceneController != null)
				{
					BossSceneController.Instance = bossSceneController;
				}
			}
			Conversions.Apply((from t in root.GetComponentsInChildren<Transform>(includeInactive: true)
				select t.gameObject).ToList());
			Blanks.Fill(scene);
		}
		foreach (GameObject item2 in (from h in root.GetComponentsInChildren<HealthManager>(includeInactive: true)
			select h.gameObject).Distinct().ToList())
		{
			Game.Instance.Ready(item2, flag);
		}
		if (Is_.Finale != "")
		{
			foreach (FsmState item3 in from s in root.GetComponentsInChildren<PlayMakerFSM>(includeInactive: true).SelectMany((PlayMakerFSM f) => f.FsmStates)
				where s.Name == Is_.Finale
				select s)
			{
				item3.Actions = item3.Actions.Prepend(new Curtain
				{
					Of = this
				}).ToArray();
			}
		}
		Body = transform.GetComponent<HealthManager>();
		Body.OnDeath += () =>
		{
			if (!Down)
			{
				Game.Log.LogInfo(Is_.Name + " defeated");
			}
			Down = true;
		};
	}

	private static List<Transform> Marks(List<Transform> taken)
	{
		List<Transform> found = new List<Transform>();
		if ((bool)taken[0].parent)
		{
			foreach (Transform item in taken[0].parent)
			{
				Add(item);
			}
		}
		foreach (PlayMakerFSM item2 in taken.SelectMany((Transform t) => t.GetComponentsInChildren<PlayMakerFSM>(includeInactive: true)))
		{
			try
			{
				FsmGameObject[] gameObjectVariables = item2.FsmVariables.GameObjectVariables;
				for (int num = 0; num < gameObjectVariables.Length; num++)
				{
					Look(gameObjectVariables[num]);
				}
				foreach (FsmStateAction item3 in from a in item2.FsmStates.SelectMany((FsmState s) => s.Actions)
					where a != null
					select a)
				{
					FieldInfo[] fields = item3.GetType().GetFields();
					foreach (FieldInfo fieldInfo in fields)
					{
						if (fieldInfo.FieldType == typeof(FsmGameObject) || fieldInfo.FieldType == typeof(FsmOwnerDefault))
						{
							Look(fieldInfo.GetValue(item3));
						}
					}
				}
			}
			catch (Exception ex)
			{
				Game.Log.LogWarning(item2.name + "/" + item2.FsmName + " can't be searched for marks: " + ex.Message);
			}
		}
		return found;
		void Add(Transform? t)
		{
			if ((bool)t && t.childCount == 0 && t.gameObject.scene == taken[0].gameObject.scene && t.GetComponents<Component>().Length == 1 && !taken.Any((Transform own) => t.IsChildOf(own)) && !found.Contains(t))
			{
				found.Add(t);
			}
		}
		void Look(object? value)
		{
			if (value is FsmGameObject { Value: { } value2 } && (bool)value2)
			{
				Add(value2.transform);
			}
			else if (value is FsmOwnerDefault { OwnerOption: OwnerDefaultOption.SpecifyGameObject, GameObject: { } gameObject } && (bool)gameObject.Value)
			{
				Add(gameObject.Value.transform);
			}
		}
	}

	public static ArenaSpace Trim(string host, ArenaSpace all, Vector2 hero)
	{
		if (Floors.TryGetValue(host, out var value))
		{
			return value;
		}
		Who who = All.FirstOrDefault((Who w) => w.Key == host);
		if (who != null && hero.x > who.Left && hero.x < who.Right)
		{
			return new ArenaSpace(Mathf.Max(all.Left, who.Left), Mathf.Min(all.Right, who.Right), all.Floor, all.Top);
		}
		if (all.Right - all.Left <= 44f)
		{
			return all;
		}
		float num = Mathf.Clamp(hero.x, all.Left + 22f, all.Right - 22f);
		return new ArenaSpace(num - 22f, num + 22f, all.Floor, all.Top);
	}

	private static ArenaSpace Near(ArenaSpace all)
	{
		HeroController instance = HeroController.instance;
		if (all.Right - all.Left <= 36f || !instance)
		{
			return all;
		}
		HealthManager healthManager = Game.Instance.Bosses.FirstOrDefault((HealthManager b) => (bool)b && !Is(b.gameObject) && b.transform.position.x > all.Left && b.transform.position.x < all.Right);
		float num = instance.transform.position.x;
		if ((bool)healthManager)
		{
			num = (num + healthManager.transform.position.x) / 2f;
		}
		num = Mathf.Clamp(num, all.Left + 18f, all.Right - 18f);
		return new ArenaSpace(num - 18f, num + 18f, all.Floor, all.Top);
	}

	private void Enter(ArenaSpace here)
	{
		float stretch = (here.Right - here.Left) / (Is_.Right - Is_.Left);
		Places places = new Places((from t in root.GetComponentsInChildren<Transform>(includeInactive: true)
			select t.gameObject).ToList(), corners);
		int num = places.Move(X, Y, InX, InY);
		int num2 = 0;
		foreach (IGrouping<GameObject, (FsmGameObject, string)> item in (from s in places.Spawned
			where (bool)s.Slot.Value && !s.Slot.Value.scene.IsValid()
			group s by s.Slot.Value).ToList())
		{
			if (new Places(from t in item.Key.GetComponentsInChildren<Transform>(includeInactive: true)
				select t.gameObject).Count == 0)
			{
				continue;
			}
			Transform transform = root.transform.Find("Shelf") ?? new GameObject("Shelf").transform;
			transform.gameObject.SetActive(value: false);
			transform.SetParent(root.transform, worldPositionStays: false);
			GameObject gameObject = UnityEngine.Object.Instantiate(item.Key, transform);
			gameObject.name = item.Key.name;
			new Places(from t in gameObject.GetComponentsInChildren<Transform>(includeInactive: true)
				select t.gameObject).Move(X, Y, InX, InY);
			foreach (var item2 in item)
			{
				item2.Item1.Value = gameObject;
			}
			copies.Add(gameObject);
			num2++;
		}
		foreach (Transform item3 in root.transform)
		{
			if (item3.name != "Shelf")
			{
				item3.position = new Vector3(InX(item3.position.x) ? X(item3.position.x) : (item3.position.x - (Is_.Left + Is_.Right) / 2f + here.Centre), Y(item3.position.y), item3.position.z);
			}
		}
		Body.hp = Mathf.Max(1, Mathf.RoundToInt((float)Body.hp * Game.Instance.BossHealth * share.Value));
		Game.Log.LogInfo($"{Is_.Name}: {num} places moved, {num2} things changed; from {Is_.Left} to {Is_.Right} at {Is_.Floor} into {here.Left:F1} to {here.Right:F1} at {here.Floor:F1}");
		root.SetActive(value: true);
		Entered = true;
		Game.Instance.Bosses.Add(Body);
		bool InX(float x)
		{
			if (x > Is_.Left - 7f)
			{
				return x < Is_.Right + 7f;
			}
			return false;
		}
		bool InY(float y)
		{
			if (y > Is_.Floor - 11f)
			{
				return y < Is_.Floor + 40f;
			}
			return false;
		}
		float X(float x)
		{
			return here.Left + (x - Is_.Left) * stretch;
		}
		float Y(float y)
		{
			return y - Is_.Floor + here.Floor;
		}
	}

	public static void Moved(string room)
	{
		if (Here.Count > 0 && room != Opening && !room.StartsWith(Here[0].arena, StringComparison.OrdinalIgnoreCase))
		{
			Leave();
		}
	}

	public static void Steady()
	{
		if (Here.Count != 0 && !Here.All((Guest g) => g.scene != SceneManager.GetActiveScene()))
		{
			Scene sceneByName = SceneManager.GetSceneByName(Here[0].arena);
			if (sceneByName.isLoaded)
			{
				Game.Log.LogInfo(SceneManager.GetActiveScene().name + " had become the active room instead of " + sceneByName.name);
				SceneManager.SetActiveScene(sceneByName);
			}
		}
	}

	public static void Leave()
	{
		List<Guest> list = Here.ToList();
		Here.Clear();
		foreach (Guest item in list)
		{
			item.Close();
		}
	}

	private void Close()
	{
		foreach (GameObject copy in copies)
		{
			if ((bool)copy)
			{
				ObjectPool.DestroyPooled(copy);
			}
		}
		copies.Clear();
		if (!this.scene.IsValid() || !this.scene.isLoaded)
		{
			return;
		}
		Scene scene = this.scene;
		AsyncOperationHandle<SceneInstance> h = hold;
		AsyncOperation asyncOperation = SceneManager.UnloadSceneAsync(scene);
		if (asyncOperation == null)
		{
			return;
		}
		asyncOperation.completed += (AsyncOperation _) =>
		{
			if (h.IsValid())
			{
				Addressables.Release(h);
			}
		};
	}

	internal static IEnumerator Open(string key, Action<AsyncOperationHandle<SceneInstance>, Scene> then)
	{
		Native.Fight native = Native.Find(key);
		string room = ((native == null) ? key : Native.Exact(native.Room));
		_ = BossSceneController.Instance;
		_ = BossSceneController.SetupEvent;
		FieldInfo post = AccessTools.Field(typeof(PlayMakerUnity2d), "fsmProxy");
		_ = post.GetValue(null) is PlayMakerFSM;
		if (native == null)
		{
			yield return Game.Instance.PrepareRoom(room);
		}
		while (Opening != "")
		{
			yield return null;
		}
		BossSceneController boss = BossSceneController.Instance;
		BossSceneController.SetupEventDelegate setup = BossSceneController.SetupEvent;
		PlayMakerFSM mine = post.GetValue(null) as PlayMakerFSM;
		Opening = room;
		BossSceneController.SetupEvent = null;
		bool extras = SceneAdditiveLoadConditional.LoadInSequence;
		SceneAdditiveLoadConditional.LoadInSequence = false;
		RoomAlly.RoomOpen = true;
		RoomLoaded.Told += Quiet;
		AsyncOperationHandle<SceneInstance> load;
		try
		{
			load = ((native == null) ? Addressables.LoadSceneAsync(Game.Instance.Where(room), LoadSceneMode.Additive, SceneReleaseMode.OnlyReleaseSceneOnHandleRelease) : Addressables.LoadSceneAsync("Scenes/" + room, LoadSceneMode.Additive, SceneReleaseMode.OnlyReleaseSceneOnHandleRelease));
			yield return load;
		}
		finally
		{
			RoomLoaded.Told -= Quiet;
			if (extras)
			{
				SceneAdditiveLoadConditional.LoadInSequence = true;
			}
			RoomAlly.RoomOpen = false;
			Opening = "";
			if ((bool)boss)
			{
				BossSceneController.Instance = boss;
			}
			if (setup != null)
			{
				BossSceneController.SetupEvent = setup;
			}
			if ((bool)mine)
			{
				post.SetValue(null, mine);
			}
		}
		if (load.Status != AsyncOperationStatus.Succeeded)
		{
			throw new Exception("the room didn't load", load.OperationException);
		}
		then(load, load.Result.Scene);
		void Quiet(Scene s, LoadSceneMode mode)
		{
			if (!(s.name != room) && mode == LoadSceneMode.Additive)
			{
				GameObject[] rootGameObjects = s.GetRootGameObjects();
				foreach (BossSceneController item in rootGameObjects.SelectMany((GameObject r) => r.GetComponentsInChildren<BossSceneController>(includeInactive: true)))
				{
					Traverse.Create(item).Field("restoreBindingsOnDestroy").SetValue(false);
				}
				GameObject[] array = rootGameObjects;
				for (int num = 0; num < array.Length; num++)
				{
					array[num].SetActive(value: false);
				}
			}
		}
	}

	internal static IEnumerator Scan(string key, string folder)
	{
		AsyncOperationHandle<SceneInstance> hold = default;
		Scene scene = default;
		float began = Time.realtimeSinceStartup;
		yield return Open(key, (AsyncOperationHandle<SceneInstance> h, Scene s) =>
		{
			hold = h;
			scene = s;
		});
		float num = Time.realtimeSinceStartup - began;
		List<string> list = new List<string>();
		List<GameObject> list2 = (from t in scene.GetRootGameObjects().SelectMany((GameObject r) => r.GetComponentsInChildren<Transform>(includeInactive: true))
			select t.gameObject).ToList();
		List<GameObject> bosses = list2.Where((GameObject g) => g.GetComponent<HealthManager>()).ToList();
		list.Add($"{key}: opened in {num:F1}s, {list2.Count} things");
		list.Add("roots: " + string.Join(", ", from r in scene.GetRootGameObjects()
			select r.name));
		foreach (GameObject item in bosses)
		{
			list.Add(string.Format("boss {0} {1} at {2}, scripts {3}, body {4}", Path_(item.transform), item.GetComponent<HealthManager>().hp, (Vector2)item.transform.position, string.Join(", ", from f in item.GetComponents<PlayMakerFSM>()
				select f.FsmName + "(" + f.Fsm.StartState + ")"), item.GetComponent<Collider2D>()?.bounds.size));
		}
		foreach (GameObject item2 in list2.Where((GameObject g) => g.GetComponents<PlayMakerFSM>().Length != 0 && !bosses.Contains(g)))
		{
			list.Add(string.Format("scripted {0}{1} at {2}: {3}", Path_(item2.transform), item2.activeSelf ? "" : " (off)", (Vector2)item2.transform.position, string.Join(", ", from f in item2.GetComponents<PlayMakerFSM>()
				select f.FsmName)));
		}
		foreach (GameObject b in bosses.Where((GameObject gameObject4) => !bosses.Any((GameObject o) => o != gameObject4 && gameObject4.transform.IsChildOf(o.transform))))
		{
			Places places = new Places(from t in b.GetComponentsInChildren<Transform>(includeInactive: true)
				select t.gameObject);
			list.Add($"\n---- {Path_(b.transform)}: {places.Count} places");
			list.AddRange(places.Report());
			PlayMakerFSM[] components = b.GetComponents<PlayMakerFSM>();
			foreach (PlayMakerFSM playMakerFSM in components)
			{
				list.Add("steps of " + playMakerFSM.FsmName + ", " + (playMakerFSM.enabled ? "on" : "OFF") + ", global " + string.Join(", ", playMakerFSM.FsmGlobalTransitions.Select((FsmTransition g) => g.EventName + ":" + g.ToState)));
				if (playMakerFSM.FsmStates.Length <= 25)
				{
					continue;
				}
				list.AddRange(playMakerFSM.FsmStates.Select((FsmState s) => "    [" + s.Name + "] " + string.Join(", ", s.Transitions.Select((FsmTransition g) => g.EventName + ":" + g.ToState))));
			}
			components = b.GetComponentsInChildren<PlayMakerFSM>(includeInactive: true);
			foreach (PlayMakerFSM playMakerFSM2 in components)
			{
				List<string> list3 = (from v in playMakerFSM2.FsmVariables.GameObjectVariables
					where (bool)v.Value && v.Value.scene == scene && !v.Value.transform.IsChildOf(b.transform)
					select "$" + v.Name + " = " + Path_(v.Value.transform)).ToList();
				FsmState[] fsmStates = playMakerFSM2.FsmStates;
				foreach (FsmState fsmState in fsmStates)
				{
					FsmStateAction[] actions = fsmState.Actions;
					foreach (FsmStateAction fsmStateAction in actions)
					{
						if (fsmStateAction == null)
						{
							continue;
						}
						FieldInfo[] fields = fsmStateAction.GetType().GetFields();
						foreach (FieldInfo fieldInfo in fields)
						{
							object value = fieldInfo.GetValue(fsmStateAction);
							GameObject gameObject;
							if (!(value is FsmGameObject fsmGameObject))
							{
								if (value is FsmOwnerDefault fsmOwnerDefault)
								{
									if (fsmOwnerDefault.OwnerOption != OwnerDefaultOption.SpecifyGameObject)
									{
										goto IL_06b9;
									}
									gameObject = fsmOwnerDefault.GameObject?.Value;
								}
								else
								{
									if (!(value is FsmEventTarget { gameObject: var gameObject2 }))
									{
										goto IL_06b9;
									}
									gameObject = gameObject2?.GameObject?.Value;
								}
							}
							else
							{
								gameObject = fsmGameObject.Value;
							}
							goto IL_06bc;
							IL_06b9:
							gameObject = null;
							goto IL_06bc;
							IL_06bc:
							GameObject gameObject3 = gameObject;
							if ((bool)gameObject3 && gameObject3.scene == scene && !gameObject3.transform.IsChildOf(b.transform))
							{
								list3.Add("[" + fsmState.Name + "] " + fsmStateAction.GetType().Name + "." + fieldInfo.Name + " = " + Path_(gameObject3.transform));
							}
							if (fsmStateAction.GetType().Name == "FindGameObject" && fieldInfo.Name == "objectName")
							{
								list3.Add("[" + fsmState.Name + "] looks for " + (fieldInfo.GetValue(fsmStateAction) as FsmString)?.Value);
							}
						}
					}
				}
				foreach (string item3 in list3.Distinct())
				{
					list.Add("outside " + playMakerFSM2.name + "/" + playMakerFSM2.FsmName + ": " + item3);
				}
			}
			foreach (var (fsmGameObject2, text) in places.Spawned)
			{
				if (!fsmGameObject2.Value || !(fsmGameObject2.Value.scene != scene))
				{
					continue;
				}
				List<string> list4 = new Places(from t in fsmGameObject2.Value.GetComponentsInChildren<Transform>(includeInactive: true)
					select t.gameObject).Report().Where((string l) =>
				{
					char c = l[0];
					return (c == 'X' || c == 'Y' || c == 'b') ? true : false;
				}).ToList();
				if (list4.Count > 0)
				{
					list.Add("brings " + fsmGameObject2.Value.name + " (" + text + "):");
					list.AddRange(list4.Select((string l) => "    " + l));
				}
			}
		}
		File.WriteAllLines(Path.Combine(folder, "scan_" + key + ".txt"), list);
		Game.Log.LogInfo($"scanned {key}: {bosses.Count} bosses, {num:F1}s");
		yield return SceneManager.UnloadSceneAsync(scene);
		if (hold.IsValid())
		{
			Addressables.Release(hold);
		}
		static string Path_(Transform t)
		{
			if (!t.parent)
			{
				return t.name;
			}
			return Path_(t.parent) + "/" + t.name;
		}
	}
}
