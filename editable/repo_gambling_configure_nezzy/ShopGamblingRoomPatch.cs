using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using REPOGambling;
using REPOLib.Modules;
using UnityEngine;

namespace repo_gambling_configure_nezzy;

[HarmonyPatch(typeof(LevelGenerator), "Start")]
internal static class ShopGamblingRoomPatch
{
	[HarmonyPrefix]
	[HarmonyPriority(0)]
	private static void GuaranteeGamblingRoom()
	{
		List<PrefabRef> original = ShopDeadEndCapturePatch.OriginalDeadEnds;
		if (original == null || RunManager.instance == null || RunManager.instance.levelCurrent.NarrativeName != "Service Station")
		{
			return;
		}
		List<PrefabRef> modulesDeadEnd = RunManager.instance.levelCurrent.ModulesDeadEnd1;
		PrefabRef prefabRef = modulesDeadEnd.FirstOrDefault((PrefabRef prefab) => !original.Any((PrefabRef originalPrefab) => originalPrefab.ResourcePath == prefab.ResourcePath));
		string text = "REPOGambling default selection";
		if (prefabRef == null)
		{
			global::REPOGambling.REPOGambling rEPOGambling = Object.FindObjectOfType<global::REPOGambling.REPOGambling>();
			if (rEPOGambling == null)
			{
				RepoGamblingConfigurePlugin.Logger.LogWarning("Guaranteed Gambling room skipped: REPOGambling was unavailable.");
				return;
			}
			List<GameObject> list = rEPOGambling.LoadModulePrefabsFromBundle();
			if (list.Count == 0)
			{
				RepoGamblingConfigurePlugin.Logger.LogWarning("Guaranteed Gambling room skipped: no Gambling room prefab was available.");
				return;
			}
			GameObject gameObject = list[Random.Range(0, list.Count)];
			prefabRef = NetworkPrefabs.RegisterNetworkPrefab("Level/Shop/Modules/" + gameObject.name, gameObject);
			text = "guarantee fallback";
		}
		modulesDeadEnd.Clear();
		modulesDeadEnd.Add(prefabRef);
		ShopDeadEndCapturePatch.GamblingRoom = prefabRef;
		UpgradeDropConfig.LogShopInfo("Guaranteed Gambling room selected via " + text + ": " + prefabRef.ResourcePath);
	}
}
