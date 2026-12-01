using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using REPOGambling;
using UnityEngine;

namespace repo_gambling_configure_nezzy;

[HarmonyPatch(typeof(EnvironmentPlacementPatch), "HandleWheelPrize")]
internal static class UpgradeDropRollTranspiler
{
	private static readonly MethodInfo RandomRangeInt = AccessTools.Method(typeof(UnityEngine.Random), "Range", new Type[2]
	{
		typeof(int),
		typeof(int)
	});

	private static readonly MethodInfo PickUpgradeIndex = AccessTools.Method(typeof(UpgradeDropConfig), "PickUpgradeIndex", new Type[1] { typeof(PlayerAvatar) });

	private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
	{
		List<CodeInstruction> list = instructions.ToList();
		int num = 0;
		for (int i = 0; i <= list.Count - 3; i++)
		{
			if (list[i].LoadsConstant(0L) && list[i + 1].LoadsConstant(8L) && list[i + 2].Calls(RandomRangeInt))
			{
				list[i].opcode = OpCodes.Ldarg_3;
				list[i + 1].opcode = OpCodes.Nop;
				list[i + 1].operand = null;
				list[i + 2].opcode = OpCodes.Call;
				list[i + 2].operand = PickUpgradeIndex;
				num++;
			}
		}
		RepoGamblingConfigurePlugin.Logger.LogInfo($"Patched {num} REPOGambling upgrade roll(s).");
		return list;
	}
}
