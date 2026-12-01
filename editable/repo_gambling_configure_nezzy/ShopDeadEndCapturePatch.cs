using System.Collections.Generic;
using HarmonyLib;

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
		OriginalDeadEnds = null;
		GamblingRoom = null;
		if (RunManager.instance != null && RunManager.instance.levelCurrent.NarrativeName == "Service Station")
		{
			OriginalDeadEnds = new List<PrefabRef>(RunManager.instance.levelCurrent.ModulesDeadEnd1);
		}
	}
}
