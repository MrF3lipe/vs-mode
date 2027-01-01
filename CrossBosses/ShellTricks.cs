using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;

namespace CrossBosses;

[HarmonyPatch]
internal static class ShellTricks
{
	private static IEnumerable<MethodBase> TargetMethods()
	{
		return typeof(HeroController).GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).Where((MethodInfo m) =>
		{
			bool flag = m.ReturnType == typeof(bool);
			if (flag)
			{
				bool flag2;
				switch (m.Name)
				{
				case "CanBind":
				case "GetWillThrowTool":
				case "CanHarpoonDash":
				case "CanSuperJump":
				case "CanSprint":
				case "CanNailArt":
					flag2 = true;
					break;
				default:
					flag2 = false;
					break;
				}
				flag = flag2;
			}
			return flag;
		});
	}

	private static bool Prefix(ref bool __result)
	{
		if (!Shell.Worn)
		{
			return true;
		}
		__result = false;
		return false;
	}
}
