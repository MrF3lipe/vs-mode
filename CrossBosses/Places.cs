using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using UnityEngine;

namespace CrossBosses;

internal class Places
{
	internal enum Axis
	{
		None,
		X,
		Y
	}

	private class Kind
	{
		public Kind? Up;

		public Axis Is;

		public bool Mixed;

		public string Why = "";

		public readonly List<Number> Numbers = new List<Number>();
	}

	private class Number
	{
		public Func<float> Get;

		public Action<float> Set;

		public string Where = "";
	}

	private readonly Dictionary<string, Kind> named = new Dictionary<string, Kind>();

	private readonly Dictionary<object, Kind> plain = new Dictionary<object, Kind>();

	private readonly List<Kind> all = new List<Kind>();

	private readonly List<(Kind A, Kind B, Kind To, bool Minus, bool PlainA, bool PlainB)> sums = new List<(Kind, Kind, Kind, bool, bool, bool)>();

	private readonly List<PlayMakerFSM> scripts;

	private readonly List<GameObject> objects;

	public readonly List<(FsmGameObject Slot, string Where)> Spawned = new List<(FsmGameObject, string)>();

	public readonly List<string> Doubts = new List<string>();

	private readonly Dictionary<GameObject, Vector2> corners;

	private static readonly Dictionary<Type, Dictionary<string, FieldInfo>> Fields = new Dictionary<Type, Dictionary<string, FieldInfo>>();

	public int Count => all.Where((Kind k) => k.Up == null && k.Is != Axis.None).Sum((Kind k) => Enumerable.Count(k.Numbers, (Number n) => n.Get() != 0f));

	public Places(IEnumerable<GameObject> things, Dictionary<GameObject, Vector2>? from = null)
	{
		corners = from ?? new Dictionary<GameObject, Vector2>();
		objects = things.Where((GameObject g) => g).ToList();
		scripts = (from f in objects.SelectMany((GameObject g) => g.GetComponents<PlayMakerFSM>())
			where (bool)f && f.Fsm != null
			select f).ToList();
		foreach (PlayMakerFSM script in scripts)
		{
			try
			{
				Read(script);
			}
			catch (Exception ex)
			{
				Doubts.Add(script.name + "/" + script.FsmName + " can't be read: " + ex.Message);
			}
		}
		bool flag = true;
		while (flag)
		{
			flag = false;
			foreach (var sum in sums)
			{
				Kind item = sum.A;
				Kind item2 = sum.B;
				Kind item3 = sum.To;
				bool item4 = sum.Minus;
				bool item5 = sum.PlainA;
				bool item6 = sum.PlainB;
				Axis axis = Top(item).Is;
				Axis axis2 = Top(item2).Is;
				Axis axis3 = Top(item3).Is;
				if (!item4)
				{
					if (axis != Axis.None && axis2 == Axis.None && axis3 == Axis.None)
					{
						flag |= Mark(item3, axis, "a sum");
					}
					else if (axis2 != Axis.None && axis == Axis.None && axis3 == Axis.None)
					{
						flag |= Mark(item3, axis2, "a sum");
					}
					else if (axis3 != Axis.None && axis == Axis.None && axis2 == Axis.None && item5 != item6)
					{
						flag |= Mark(item5 ? item2 : item, axis3, "a sum");
					}
				}
				else if ((axis != Axis.None && axis2 == Axis.None && axis3 == Axis.None) & item6)
				{
					flag |= Mark(item3, axis, "a difference");
				}
				else if (axis3 != Axis.None && axis == Axis.None && axis2 == Axis.None)
				{
					flag |= Mark(item, axis3, "a difference");
				}
				else if (axis2 != Axis.None && axis == Axis.None && !item5)
				{
					flag |= Mark(item, axis2, "a distance");
				}
			}
		}
	}

	private static Kind Top(Kind k)
	{
		while (k.Up != null)
		{
			k = k.Up;
		}
		return k;
	}

	private Kind New()
	{
		Kind kind = new Kind();
		all.Add(kind);
		return kind;
	}

	private bool Mark(Kind? k, Axis axis, string why)
	{
		if (k == null)
		{
			return false;
		}
		k = Top(k);
		if (k.Is == axis)
		{
			return false;
		}
		if (k.Is != Axis.None)
		{
			k.Mixed = true;
			return false;
		}
		k.Is = axis;
		k.Why = why;
		return true;
	}

	private void Join(params Kind?[] some)
	{
		Kind kind = null;
		foreach (Kind kind2 in some)
		{
			if (kind2 == null)
			{
				continue;
			}
			Kind kind3 = Top(kind2);
			if (kind == null)
			{
				kind = kind3;
			}
			else
			{
				if (kind3 == kind)
				{
					continue;
				}
				if (kind3.Is != Axis.None && kind.Is != Axis.None && kind3.Is != kind.Is)
				{
					kind.Mixed = true;
					kind3.Mixed = true;
					continue;
				}
				if (kind.Is == Axis.None)
				{
					kind.Is = kind3.Is;
					kind.Why = kind3.Why;
				}
				kind.Mixed |= kind3.Mixed;
				kind.Numbers.AddRange(kind3.Numbers);
				kind3.Numbers.Clear();
				kind3.Up = kind;
			}
		}
	}

	private Kind? Of(PlayMakerFSM s, FsmFloat? f, string where)
	{
		if (f == null || f.IsNone)
		{
			return null;
		}
		if (!string.IsNullOrEmpty(f.Name))
		{
			return Named(s, f.Name);
		}
		if (!plain.TryGetValue(f, out Kind value))
		{
			value = (plain[f] = New());
			value.Numbers.Add(new Number
			{
				Get = () => f.Value,
				Set = (float v) =>
				{
					f.Value = v;
				},
				Where = where
			});
		}
		return value;
	}

	private Kind Named(PlayMakerFSM s, string name, string part = "")
	{
		string key = s.GetInstanceID() + "|" + name + part;
		if (named.TryGetValue(key, out Kind value))
		{
			return value;
		}
		value = (named[key] = New());
		if (part == "")
		{
			FsmFloat v = s.FsmVariables.FindFsmFloat(name);
			if (v != null)
			{
				value.Numbers.Add(new Number
				{
					Get = () => v.Value,
					Set = (float x) =>
					{
						v.Value = x;
					},
					Where = s.name + "/" + s.FsmName + " $" + name
				});
			}
		}
		else
		{
			FsmVector3 three = s.FsmVariables.FindFsmVector3(name);
			if (three != null)
			{
				value.Numbers.Add(new Number
				{
					Get = () => (!(part == ".x")) ? three.Value.y : three.Value.x,
					Set = (float x) =>
					{
						Vector3 value2 = three.Value;
						if (part == ".x")
						{
							value2.x = x;
						}
						else
						{
							value2.y = x;
						}
						three.Value = value2;
					},
					Where = s.name + "/" + s.FsmName + " $" + name + part
				});
			}
			else
			{
				FsmVector2 two = s.FsmVariables.FindFsmVector2(name);
				if (two != null)
				{
					value.Numbers.Add(new Number
					{
						Get = () => (!(part == ".x")) ? two.Value.y : two.Value.x,
						Set = (float x) =>
						{
							Vector2 value2 = two.Value;
							if (part == ".x")
							{
								value2.x = x;
							}
							else
							{
								value2.y = x;
							}
							two.Value = value2;
						},
						Where = s.name + "/" + s.FsmName + " $" + name + part
					});
				}
			}
		}
		return value;
	}

	private (Kind? X, Kind? Y) Of(PlayMakerFSM s, NamedVariable? v, string where)
	{
		bool flag = v == null || v.IsNone;
		if (!flag)
		{
			bool flag2 = ((v is FsmVector3 || v is FsmVector2) ? true : false);
			flag = !flag2;
		}
		if (flag)
		{
			return (X: null, Y: null);
		}
		if (!string.IsNullOrEmpty(v.Name))
		{
			return (X: Named(s, v.Name, ".x"), Y: Named(s, v.Name, ".y"));
		}
		return (X: Part(x: true), Y: Part(x: false));
		Kind Part(bool x)
		{
			(NamedVariable, bool) tuple = (v, x);
			if (plain.TryGetValue(tuple, out Kind value))
			{
				return value;
			}
			value = (plain[tuple] = New());
			value.Numbers.Add(new Number
			{
				Where = where + (x ? ".x" : ".y"),
				Get = () =>
				{
					if (!(v is FsmVector3 fsmVector))
					{
						if (!x)
						{
							return ((FsmVector2)v).Value.y;
						}
						return ((FsmVector2)v).Value.x;
					}
					return (!x) ? fsmVector.Value.y : fsmVector.Value.x;
				},
				Set = (float n) =>
				{
					if (v is FsmVector3 { Value: var value2 } fsmVector)
					{
						if (x)
						{
							value2.x = n;
						}
						else
						{
							value2.y = n;
						}
						fsmVector.Value = value2;
					}
					else
					{
						FsmVector2 fsmVector2 = (FsmVector2)v;
						Vector2 value3 = fsmVector2.Value;
						if (x)
						{
							value3.x = n;
						}
						else
						{
							value3.y = n;
						}
						fsmVector2.Value = value3;
					}
				}
			});
			return value;
		}
	}

	private static object? Get(object a, string name)
	{
		Type type = a.GetType();
		if (!Fields.TryGetValue(type, out Dictionary<string, FieldInfo> value))
		{
			value = new Dictionary<string, FieldInfo>();
			FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public);
			foreach (FieldInfo fieldInfo in fields)
			{
				value[fieldInfo.Name.ToLowerInvariant()] = fieldInfo;
			}
			Fields[type] = value;
		}
		if (!value.TryGetValue(name, out var value2))
		{
			return null;
		}
		return value2.GetValue(a);
	}

	private void Read(PlayMakerFSM s)
	{
		s.Fsm.InitData();
		FsmState[] fsmStates = s.FsmStates;
		foreach (FsmState fsmState in fsmStates)
		{
			FsmStateAction[] actions = fsmState.Actions;
			foreach (FsmStateAction a in actions)
			{
				if (a == null || a is MissingAction)
				{
					continue;
				}
				string name = a.GetType().Name;
				string where = s.name + "/" + s.FsmName + " [" + fsmState.Name + "] " + name;
				object obj = Get(a, "space");
				bool flag = !(obj is Space) || (Space)obj != Space.Self;
				bool flag2;
				if (flag)
				{
					obj = Get(a, "localspace");
					if (obj is bool)
					{
						if ((bool)obj)
						{
							goto IL_0165;
						}
					}
					else if (obj is FsmBool { Value: not false })
					{
						goto IL_0165;
					}
					flag2 = false;
					goto IL_016d;
				}
				goto IL_0174;
				IL_016d:
				flag = !flag2;
				goto IL_0174;
				IL_0165:
				flag2 = true;
				goto IL_016d;
				IL_0174:
				bool flag3 = flag;
				if (!flag3)
				{
					GameObject gameObject = ((!(Get(a, "gameobject") is FsmOwnerDefault { OwnerOption: OwnerDefaultOption.SpecifyGameObject, GameObject: var gameObject2 })) ? s.gameObject : gameObject2?.Value);
					if ((object)gameObject != null && (bool)gameObject && corners.ContainsKey(gameObject))
					{
						flag3 = true;
					}
				}
				switch (name)
				{
				case "GetPosition":
				case "SetPosition":
				case "GetPosition2D":
				case "SetPosition2D":
				case "SetPosition2DV2":
				case "SetPositionDelay":
				case "SetPosition2dDelay":
					if (flag3)
					{
						At(F("x"), F("y"));
						AtV(V("vector"));
					}
					break;
				case "CheckXPosition":
					if (flag3)
					{
						At(F("compareto"), null);
					}
					break;
				case "CheckYPositionV2":
				case "CheckYPosition":
					if (flag3)
					{
						At(null, F("compareto"));
					}
					break;
				case "ClampPosition":
					if (flag3)
					{
						At(F("minx"), F("miny"));
						At(F("maxx"), F("maxy"));
					}
					break;
				case "AnimateXPositionTo":
				case "EasePosX":
					if (flag3)
					{
						At(F("tovalue"), null);
					}
					break;
				case "AnimateYPositionTo":
				case "AnimateRigidBodyYPositionTo":
					if (flag3)
					{
						At(null, F("tovalue"));
					}
					break;
				case "AnimatePositionTo":
				case "AnimateRigidBody2DPositionTo":
					if (flag3)
					{
						AtV(V("tovalue"));
					}
					break;
				case "AnimatePositionToV2":
				case "AnimateRigidBody2DPositionToV2":
					if (flag3)
					{
						At(F("tox"), F("toy"));
					}
					break;
				case "MoveHeroToPosX":
					At(F("targetx") ?? F("posx"), null);
					break;
				case "RigidBody2DGetPosition":
					AtV(V("position"));
					break;
				case "RigidBody2DSetPositionSafe":
					AtV(V("setposition"));
					break;
				case "iTweenMoveUpdate":
				case "iTweenMoveTo":
					if (flag3 && !(Get(a, "transformposition") is FsmGameObject { IsNone: false, Value: not null }))
					{
						AtV(V("vectorposition"));
					}
					break;
				case "RayCast2dV2":
				case "RayCast2d":
					if (Get(a, "storehitpoint") is NamedVariable)
					{
						AtV(V("storehitpoint"));
					}
					if (Get(a, "fromgameobject") is FsmOwnerDefault { OwnerOption: OwnerDefaultOption.SpecifyGameObject, GameObject: { } gameObject3 } && !gameObject3.Value && string.IsNullOrEmpty(gameObject3.Name))
					{
						AtV(V("fromposition"));
					}
					break;
				case "FloatInRangeV2":
				case "FloatInRange":
					Same(new string[3] { "floatvariable", "lowervalue", "uppervalue" });
					break;
				case "FloatTestToBool":
				case "FloatCompare":
					Same(new string[2] { "float1", "float2" });
					break;
				case "FloatMinClamp":
				case "FloatWrap":
				case "FloatClamp":
					Same(new string[3] { "floatvariable", "minvalue", "maxvalue" });
					break;
				case "RandomFloat":
				case "RandomFloatV2":
					Same(new string[3] { "min", "max", "storeresult" });
					break;
				case "RandomFloatEither":
					Same(new string[3] { "value1", "value2", "storeresult" });
					break;
				case "SetFloatValue":
				case "SetFloatValueV2":
				case "SetFloatValueDelay":
					Same(new string[2] { "floatvariable", "floatvalue" });
					break;
				case "SetFloatToLowest":
				case "SetFloatToSmallest":
				case "SetFloatToHighest":
					Same(new string[3] { "floatvariable", "value1", "value2" });
					break;
				case "EaseFloat":
					Same(new string[3] { "fromvalue", "tovalue", "floatvariable" });
					break;
				case "FloatInterpolate":
					Same(new string[3] { "fromfloat", "tofloat", "storeresult" });
					break;
				case "FloatSwitch":
					if (Get(a, "lessthan") is FsmFloat[] source)
					{
						Join(source.Select((FsmFloat f, int num2) => Of(s, f, $"{where}.{num2}")).Append(F("floatvariable")).ToArray());
					}
					break;
				case "SelectRandomFloat":
					if (Get(a, "floats") is FsmFloat[] source2)
					{
						Join(source2.Select((FsmFloat f, int num2) => Of(s, f, $"{where}.{num2}")).Append(F("storefloat")).ToArray());
					}
					break;
				case "FloatOperator":
				case "FloatOperatorConditional":
				{
					string text4 = Get(a, "operation")?.ToString() ?? "";
					if ((text4 == "Min" || text4 == "Max") ? true : false)
					{
						Same(new string[3] { "float1", "float2", "storeresult" });
					}
					else if ((text4 == "Add" || text4 == "Subtract") ? true : false)
					{
						Sum(F("float1"), F("float2"), F("storeresult"), text4 == "Subtract", Get(a, "float1") as FsmFloat, Get(a, "float2") as FsmFloat);
					}
					break;
				}
				case "FloatSubtract":
					Sum(F("floatvariable"), F("subtract"), New(), minus: true, Get(a, "floatvariable") as FsmFloat, Get(a, "subtract") as FsmFloat);
					break;
				case "SetVector3XYZ":
				case "SetVector2XY":
				{
					string[] array = new string[2] { "vector3value", "vector2value" };
					foreach (string text2 in array)
					{
						if (Get(a, text2) is NamedVariable { IsNone: false })
						{
							Pair(V(text2), V((text2 == "vector3value") ? "vector3variable" : "vector2variable"));
						}
					}
					(Kind, Kind) tuple2 = ((Get(a, "vector3variable") != null) ? V("vector3variable") : V("vector2variable"));
					Join(F("x"), tuple2.Item1);
					Join(F("y"), tuple2.Item2);
					break;
				}
				case "GetVector3XYZ":
				case "GetVector2XY":
				{
					(Kind, Kind) tuple = ((Get(a, "vector3variable") != null) ? V("vector3variable") : V("vector2variable"));
					Join(F("storex"), tuple.Item1);
					Join(F("storey"), tuple.Item2);
					break;
				}
				case "SetVector3Value":
					Pair(V("vector3variable"), V("vector3value"));
					break;
				case "SetVector2Value":
					Pair(V("vector2variable"), V("vector2value"));
					break;
				case "ConvertVector2ToVector3":
					Pair(V("vector2"), V("vector3"));
					break;
				case "EaseVector3":
					Pair(V("fromvalue"), V("vector3variable"));
					Pair(V("tovalue"), V("vector3variable"));
					break;
				case "Vector2Operator":
				case "Vector3Operator":
				{
					string text5 = Get(a, "operation")?.ToString() ?? "";
					string text6 = name[6] + "result";
					if ((text5 == "Add" || text5 == "Subtract") ? true : false)
					{
						(Kind, Kind) tuple3 = V("vector1");
						(Kind, Kind) tuple4 = V("vector2");
						(Kind, Kind) tuple5 = V("storevector" + text6);
						NamedVariable first = Get(a, "vector1") as NamedVariable;
						NamedVariable second = Get(a, "vector2") as NamedVariable;
						Sum(tuple3.Item1, tuple4.Item1, tuple5.Item1, text5 == "Subtract", first, second);
						Sum(tuple3.Item2, tuple4.Item2, tuple5.Item2, text5 == "Subtract", first, second);
					}
					break;
				}
				case "SetFsmFloat":
				case "GetFsmFloat":
				{
					PlayMakerFSM playMakerFSM2 = Other(s, a);
					string text3 = (Get(a, "variablename") as FsmString)?.Value ?? "";
					if ((bool)playMakerFSM2 && text3 != "")
					{
						Join(Named(playMakerFSM2, text3), F((name[0] == 'S') ? "setvalue" : "storevalue"));
					}
					break;
				}
				case "SetFsmVector2":
				case "GetFsmVector2":
				case "SetFsmVector3":
				case "GetFsmVector3":
				{
					PlayMakerFSM playMakerFSM = Other(s, a);
					string text = (Get(a, "variablename") as FsmString)?.Value ?? "";
					if ((bool)playMakerFSM && text != "")
					{
						Pair((X: Named(playMakerFSM, text, ".x"), Y: Named(playMakerFSM, text, ".y")), V((name[0] == 'S') ? "setvalue" : "storevalue"));
					}
					break;
				}
				}
				obj = Get(a, "gameobject");
				FsmGameObject made = obj as FsmGameObject;
				if (made != null && !made.IsNone && (name.StartsWith("Spawn") || name.StartsWith("Create") || name.StartsWith("Fling")))
				{
					if ((bool)made.Value && !Spawned.Any(((FsmGameObject Slot, string Where) g) => g.Slot == made))
					{
						Spawned.Add((made, where));
					}
					flag = Get(a, "position") is FsmVector3 { IsNone: false } && (!(Get(a, "spawnpoint") is FsmGameObject fsmGameObject2) || fsmGameObject2.IsNone);
					if (flag)
					{
						flag2 = ((name == "CreatePoolObjects" || name == "CreatePool") ? true : false);
						flag = !flag2;
					}
					if (flag)
					{
						AtV(V("position"));
					}
				}
				void At(Kind? x, Kind? y)
				{
					Mark(x, Axis.X, where);
					Mark(y, Axis.Y, where);
				}
				void AtV((Kind? X, Kind? Y) p)
				{
					At(p.X, p.Y);
				}
				Kind? F(string text7)
				{
					return Of(s, Get(a, text7) as FsmFloat, where + "." + text7);
				}
				void Same(string[] names)
				{
					Join(names.Select(F).ToArray());
				}
				(Kind? X, Kind? Y) V(string text7)
				{
					return Of(s, Get(a, text7) as NamedVariable, where + "." + text7);
				}
			}
		}
		void Pair((Kind? X, Kind? Y) p, (Kind? X, Kind? Y) q)
		{
			Join(p.X, q.X);
			Join(p.Y, q.Y);
		}
	}

	private void Sum(Kind? a, Kind? b, Kind? to, bool minus, NamedVariable? first, NamedVariable? second)
	{
		if (a != null && b != null && to != null)
		{
			sums.Add((a, b, to, minus, string.IsNullOrEmpty(first?.Name), string.IsNullOrEmpty(second?.Name)));
		}
	}

	private PlayMakerFSM? Other(PlayMakerFSM s, FsmStateAction a)
	{
		GameObject target;
		if (Get(a, "gameobject") is FsmOwnerDefault fsmOwnerDefault)
		{
			target = ((fsmOwnerDefault.OwnerOption == OwnerDefaultOption.UseOwner) ? s.gameObject : fsmOwnerDefault.GameObject?.Value);
		}
		else
		{
			target = null;
		}
		if (!target)
		{
			return null;
		}
		string name = (Get(a, "fsmname") as FsmString)?.Value ?? "";
		return scripts.FirstOrDefault((PlayMakerFSM f) => f.gameObject == target && (name == "" || f.FsmName == name));
	}

	public int Move(Func<float, float> x, Func<float, float> y, Func<float, bool> inX, Func<float, bool> inY)
	{
		int num = 0;
		Vector2 vector = corners.Values.FirstOrDefault((Vector2 c) => c.sqrMagnitude > 1f);
		foreach (Kind item in all)
		{
			Kind k = item;
			if (k.Up != null || k.Is == Axis.None || k.Mixed)
			{
				continue;
			}
			foreach (Number number in k.Numbers)
			{
				float num2 = number.Get();
				float num3 = ((k.Is == Axis.X) ? vector.x : vector.y);
				if (num2 == 0f)
				{
					continue;
				}
				if (!In(num2))
				{
					if (Mathf.Abs(num3) < 1f || !In(num2 + num3))
					{
						continue;
					}
					num2 += num3;
				}
				number.Set((k.Is == Axis.X) ? x(num2) : y(num2));
				num++;
			}
			bool In(float at)
			{
				if (k.Is != Axis.X)
				{
					return inY(at);
				}
				return inX(at);
			}
		}
		foreach (ConstrainPosition item2 in objects.SelectMany((GameObject g) => g.GetComponents<ConstrainPosition>()))
		{
			if ((bool)item2 && !item2.localSpace)
			{
				if (inX(item2.xMin))
				{
					item2.xMin = x(item2.xMin);
				}
				if (inX(item2.xMax))
				{
					item2.xMax = x(item2.xMax);
				}
				if (inY(item2.yMin))
				{
					item2.yMin = y(item2.yMin);
				}
				if (inY(item2.yMax))
				{
					item2.yMax = y(item2.yMax);
				}
				num++;
			}
		}
		return num;
	}

	public IEnumerable<string> Report()
	{
		foreach (Kind item in from k in all
			where k.Up == null && k.Is != Axis.None
			orderby k.Is
			select k)
		{
			List<Number> list = item.Numbers.Where((Number n) => n.Get() != 0f).ToList();
			if (list.Count != 0)
			{
				yield return string.Format("{0}{1} because of {2}: ", item.Is, item.Mixed ? " MIXED" : "", item.Why) + string.Join("; ", list.Select((Number n) => $"{n.Get():0.##} {n.Where}"));
			}
		}
		foreach (ConstrainPosition item2 in objects.SelectMany((GameObject g) => g.GetComponents<ConstrainPosition>()))
		{
			if ((bool)item2)
			{
				yield return string.Format("bounds of {0}: x {1} {2:0.##} to {3:0.##}, y {4} {5:0.##} to {6:0.##}{7}", item2.name, item2.constrainX, item2.xMin, item2.xMax, item2.constrainY, item2.yMin, item2.yMax, item2.localSpace ? ", its own" : "");
			}
		}
		foreach (Kind item3 in all.Where((Kind k) => k.Up == null && k.Is == Axis.None))
		{
			foreach (Number number in item3.Numbers)
			{
				float num = Mathf.Abs(number.Get());
				if (num > 14f && num < 900f && !number.Where.Contains("elocity") && (!number.Where.Contains("$") || !number.Where.Contains("peed")))
				{
					yield return $"? {number.Get():0.##} {number.Where}";
				}
			}
		}
		foreach (string doubt in Doubts)
		{
			yield return "! " + doubt;
		}
	}
}
