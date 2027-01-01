using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using UnityEngine;

namespace CrossBosses;

[HarmonyPatch(typeof(HeroController), "TakeDamage")]
internal static class FleshSparks
{
	private static void Prefix(GameObject go)
	{
		Flesh.From(go);
	}

	private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> code)
	{
		List<CodeInstruction> list = code.ToList();
		MethodInfo method = AccessTools.PropertyGetter(typeof(Transform), "position");
		int num = 0;
		for (int i = 0; i + 1 < list.Count; i++)
		{
			if (list[i].Calls(method) && list[i + 1].operand is MethodInfo { Name: "Spawn" } methodInfo && methodInfo.GetParameters().Length == 2)
			{
				list[i].opcode = OpCodes.Call;
				list[i].operand = AccessTools.Method(typeof(Flesh), "Met");
				num++;
			}
		}
		if (num < 4)
		{
			Game.Log.LogWarning($"only {num} places where sparks of a blow appear");
		}
		return list;
	}
}
