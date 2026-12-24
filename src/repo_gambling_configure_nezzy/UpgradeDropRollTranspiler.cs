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
	private static int upgradeRollCount;

	private static int announcementCount;


	private static readonly MethodInfo RandomRangeInt = AccessTools.Method(typeof(UnityEngine.Random), "Range", new Type[2]
	{
		typeof(int),
		typeof(int)
	});

	private static readonly MethodInfo PickUpgradeIndex = AccessTools.Method(typeof(UpgradeDropConfig), "PickUpgradeIndex", new Type[1] { typeof(PlayerAvatar) });

	private static readonly MethodInfo UpgradeAnnounce = AccessTools.Method(typeof(EnvironmentPlacementPatch), "UpgradeAnnounce", new Type[2]
	{
		typeof(int),
		typeof(PlayerAvatar)
	});

	private static readonly MethodInfo CompatibleAnnounce = AccessTools.Method(typeof(UpgradeAnnouncePatch), "Announce", new Type[2]
	{
		typeof(int),
		typeof(PlayerAvatar)
	});



	private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
	{
		List<CodeInstruction> list = instructions.ToList();
		int rolls = 0;
		for (int i = 0; i <= list.Count - 3; i++)
		{
			if (list[i].LoadsConstant(0L) && list[i + 1].LoadsConstant(8L) && list[i + 2].Calls(RandomRangeInt))
			{
				list[i].opcode = OpCodes.Ldarg_3;
				list[i + 1].opcode = OpCodes.Nop;
				list[i + 1].operand = null;
				list[i + 2].opcode = OpCodes.Call;
				list[i + 2].operand = PickUpgradeIndex;
				rolls++;
			}
		}
		int announcements = 0;
		foreach (CodeInstruction item in list)
		{
			if (item.Calls(UpgradeAnnounce))
			{
				item.opcode = OpCodes.Call;
				item.operand = CompatibleAnnounce;
				announcements++;
			}
		}
		if (rolls != 1 || announcements != 1)
		{
			throw new InvalidOperationException($"Expected one upgrade roll and one announcement in REPOGambling 1.8.2 HandleWheelPrize. Found {rolls} upgrade rolls, {announcements} announcement calls.");
		}
		upgradeRollCount = rolls;
		announcementCount = announcements;
		return list;
	}

	internal static void LogPatchCounts()
	{
		UpgradeDropConfig.LogDetailed($"Patched {upgradeRollCount} REPOGambling upgrade roll(s).");
		UpgradeDropConfig.LogDetailed($"Routed {announcementCount} upgrade announcement call(s) through the extended pool.");
	}

	private static void Postfix(PrizeEntry prize)
	{
		UpgradeDropConfig.LogDetailed("REPOGambling wheel prize handler returned: " + prize.name + ".");
	}
}
