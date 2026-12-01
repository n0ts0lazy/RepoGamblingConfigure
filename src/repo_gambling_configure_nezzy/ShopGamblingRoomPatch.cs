using System.Linq;
using BepInEx.Bootstrap;
using HarmonyLib;
using REPOLib.Modules;
using UnityEngine;
using GamblingPlugin = REPOGambling.REPOGambling;

namespace repo_gambling_configure_nezzy;

[HarmonyPatch(typeof(LevelGenerator), "Start")]
internal static class ShopGamblingRoomPatch
{
    [HarmonyPrefix]
    [HarmonyPriority(Priority.Last)]
    private static void GuaranteeGamblingRoom()
    {
        if (ShopDeadEndCapturePatch.OriginalDeadEnds == null)
            return;

        var deadEnds = RunManager.instance.levelCurrent.ModulesDeadEnd1;
        PrefabRef room = deadEnds.FirstOrDefault(ShopDeadEndCapturePatch.IsGamblingRoom);
        if (room == null)
        {
            var gambling = (GamblingPlugin)Chainloader.PluginInfos["DirtyGames.REPOGambling"].Instance;
            var prefabs = gambling.LoadModulePrefabsFromBundle();
            if (prefabs == null || prefabs.Count == 0)
            {
                RepoGamblingConfigurePlugin.Logger.LogWarning("Guaranteed Gambling room skipped: no Gambling room prefab was available.");
                return;
            }

            GameObject prefab = prefabs[Random.Range(0, prefabs.Count)];
            string path = "Level/Shop/Modules/" + prefab.name;
            room = NetworkPrefabs.GetNetworkPrefabRef(path) ?? NetworkPrefabs.RegisterNetworkPrefab(path, prefab);
        }

        if (room == null)
            return;

        deadEnds.Clear();
        deadEnds.Add(room);
        ShopDeadEndCapturePatch.GamblingRoom = room;
        UpgradeDropConfig.LogShopInfo("Guaranteed Gambling room selected: " + room.ResourcePath);
    }
}
