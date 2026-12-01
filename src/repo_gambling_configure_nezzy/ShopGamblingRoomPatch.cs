using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using REPOGambling;
using REPOLib.Modules;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;
using GamblingPlugin = REPOGambling.REPOGambling;

namespace repo_gambling_configure_nezzy;

[HarmonyPatch(typeof(LevelGenerator), "Start")]
internal static class ShopGamblingRoomPatch
{
	[HarmonyPrefix]
	[HarmonyPriority(0)]
	private static void GuaranteeGamblingRoom()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		List<PrefabRef> original = ShopDeadEndCapturePatch.OriginalDeadEnds;
		if (original == null || (Object)RunManager.instance == (Object)null || RunManager.instance.levelCurrent.NarrativeName != "Service Station")
		{
			return;
		}
		List<PrefabRef> modulesDeadEnd = RunManager.instance.levelCurrent.ModulesDeadEnd1;
		PrefabRef val = ((IEnumerable<PrefabRef>)modulesDeadEnd).FirstOrDefault((Func<PrefabRef, bool>)((PrefabRef prefab) => !original.Any((PrefabRef originalPrefab) => ((PrefabRef<GameObject>)(object)originalPrefab).ResourcePath == ((PrefabRef<GameObject>)(object)prefab).ResourcePath)));
		string text = "REPOGambling default selection";
		if (val == null)
		{
			GamblingPlugin val2 = Object.FindObjectOfType<GamblingPlugin>();
			if ((Object)val2 == (Object)null)
			{
				RepoGamblingConfigurePlugin.Logger.LogWarning((object)"Guaranteed Gambling room skipped: REPOGambling was unavailable.");
				return;
			}
			List<GameObject> list = val2.LoadModulePrefabsFromBundle();
			if (list.Count == 0)
			{
				RepoGamblingConfigurePlugin.Logger.LogWarning((object)"Guaranteed Gambling room skipped: no Gambling room prefab was available.");
				return;
			}
			GameObject val3 = list[Random.Range(0, list.Count)];
			val = NetworkPrefabs.RegisterNetworkPrefab("Level/Shop/Modules/" + ((Object)val3).name, val3);
			text = "guarantee fallback";
		}
		modulesDeadEnd.Clear();
		modulesDeadEnd.Add(val);
		ShopDeadEndCapturePatch.GamblingRoom = val;
		UpgradeDropConfig.LogShopInfo("Guaranteed Gambling room selected via " + text + ": " + ((PrefabRef<GameObject>)(object)val).ResourcePath);
	}
}
