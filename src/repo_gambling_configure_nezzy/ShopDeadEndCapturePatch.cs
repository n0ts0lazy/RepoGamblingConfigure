using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;

namespace repo_gambling_configure_nezzy;

[HarmonyPatch(typeof(LevelGenerator), "Start")]
internal static class ShopDeadEndCapturePatch
{
    private static readonly Dictionary<Level, List<PrefabRef>> OriginalPools = new();

    internal static List<PrefabRef> OriginalDeadEnds { get; private set; }
    internal static PrefabRef GamblingRoom { get; set; }

    internal static bool IsGamblingRoom(PrefabRef prefab)
    {
        string path = prefab?.ResourcePath;
        return path != null && (path.EndsWith(" - Gambling Room", StringComparison.OrdinalIgnoreCase) ||
                                path.EndsWith(" - Solo Wheel", StringComparison.OrdinalIgnoreCase));
    }

    [HarmonyPrefix]
    [HarmonyPriority(Priority.First)]
    private static void CaptureOriginalDeadEnds()
    {
        OriginalDeadEnds = null;
        GamblingRoom = null;
        Level level = RunManager.instance?.levelCurrent;
        if (level == null || level.NarrativeName != "Service Station")
            return;

        // REPOGambling replaces the level asset's list in place on each visit.
        if (!OriginalPools.TryGetValue(level, out List<PrefabRef> pool))
        {
            pool = level.ModulesDeadEnd1.Where(prefab => prefab != null && !IsGamblingRoom(prefab)).ToList();
            OriginalPools.Add(level, pool);
        }

        OriginalDeadEnds = pool;
    }
}
