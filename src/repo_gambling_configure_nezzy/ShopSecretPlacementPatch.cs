using System.Collections.Generic;
using HarmonyLib;
using Random = UnityEngine.Random;
using Tile = LevelGenerator.Tile;

namespace repo_gambling_configure_nezzy;

[HarmonyPatch(typeof(LevelGenerator), "ModuleGeneration")]
internal static class ShopSecretPlacementPatch
{
    private static readonly (int X, int Y)[] Directions = { (-1, 0), (1, 0), (0, -1), (0, 1) };

    [HarmonyPrefix]
    private static void TryAddSecretDeadEnd(Tile[,] ___LevelGrid)
    {
        List<PrefabRef> originalDeadEnds = ShopDeadEndCapturePatch.OriginalDeadEnds;
        if (!UpgradeDropConfig.TrySpawnShopSecret.ActiveValue() || !SemiFunc.IsMasterClientOrSingleplayer() ||
            originalDeadEnds == null || originalDeadEnds.Count == 0 || ShopDeadEndCapturePatch.GamblingRoom == null)
            return;

        float chance = UpgradeDropConfig.ShopSecretSpawnChance.ActiveValue();
        if (chance <= 0f || (chance < 1f && Random.value >= chance))
        {
            UpgradeDropConfig.LogShopInfo($"Shop secret skipped by the host's spawn chance ({chance:0.00}).");
            return;
        }

        if (___LevelGrid == null)
        {
            UpgradeDropConfig.LogShopInfo("Shop secret skipped: the Shop grid was unavailable.");
            return;
        }

        List<Tile> candidates = FindDeadEndSockets(___LevelGrid);
        if (candidates.Count == 0)
        {
            UpgradeDropConfig.LogShopInfo("Shop secret skipped: this layout had no eligible second dead-end socket.");
            return;
        }

        Tile tile = candidates[Random.Range(0, candidates.Count)];
        PrefabRef prefab = originalDeadEnds[Random.Range(0, originalDeadEnds.Count)];
        tile.active = true;
        tile.type = Module.Type.DeadEnd;
        RunManager.instance.levelCurrent.ModulesDeadEnd1.Add(prefab);
        UpgradeDropConfig.LogShopInfo($"Shop secret queued at ({tile.x}, {tile.y}): {prefab.ResourcePath}");
    }

    private static List<Tile> FindDeadEndSockets(Tile[,] grid)
    {
        var candidates = new List<Tile>();
        for (int x = 0; x < grid.GetLength(0); x++)
        {
            for (int y = 0; y < grid.GetLength(1); y++)
            {
                if (grid[x, y].active)
                    continue;

                Tile neighbor = null;
                foreach (var (dx, dy) in Directions)
                {
                    int adjacentX = x + dx;
                    int adjacentY = y + dy;
                    if (adjacentX < 0 || adjacentX >= grid.GetLength(0) ||
                        adjacentY < 0 || adjacentY >= grid.GetLength(1) ||
                        !grid[adjacentX, adjacentY].active)
                        continue;

                    if (neighbor != null || grid[adjacentX, adjacentY].type != Module.Type.Normal)
                    {
                        neighbor = null;
                        break;
                    }

                    // The first grid tile is the main Shop room. Its truck connection
                    // is outside the grid, so the other sides can host dead ends.
                    neighbor = grid[adjacentX, adjacentY];
                }

                if (neighbor != null)
                    candidates.Add(grid[x, y]);
            }
        }

        return candidates;
    }
}
