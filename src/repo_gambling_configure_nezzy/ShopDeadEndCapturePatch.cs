using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace repo_gambling_configure_nezzy;

[HarmonyPatch(typeof(LevelGenerator), "Start")]
internal static class ShopDeadEndCapturePatch
{
	internal static List<PrefabRef>? OriginalDeadEnds;

	internal static PrefabRef? GamblingRoom;

	[HarmonyPrefix]
	[HarmonyPriority(800)]
	private static void CaptureOriginalDeadEnds()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		OriginalDeadEnds = null;
		GamblingRoom = null;
		if ((Object)RunManager.instance != (Object)null && RunManager.instance.levelCurrent.NarrativeName == "Service Station")
		{
			OriginalDeadEnds = new List<PrefabRef>(RunManager.instance.levelCurrent.ModulesDeadEnd1);
		}
	}
}
