using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace repo_gambling_configure_nezzy;

[HarmonyPatch(typeof(LevelGenerator), "GenerateConnectObjects")]
internal static class ShopSecretPlacementPatch
{
	private static readonly FieldInfo? LevelGrid = AccessTools.Field(typeof(LevelGenerator), "LevelGrid");

	[HarmonyPrefix]
	private static void TryAddSecretDeadEnd(LevelGenerator __instance)
	{
		List<PrefabRef> originalDeadEnds = ShopDeadEndCapturePatch.OriginalDeadEnds;
		if (!UpgradeDropConfig.TrySpawnShopSecret || originalDeadEnds == null || originalDeadEnds.Count == 0 || ShopDeadEndCapturePatch.GamblingRoom == null || !SemiFunc.IsMasterClientOrSingleplayer())
		{
			return;
		}
		if (!(LevelGrid?.GetValue(__instance) is LevelGenerator.Tile[,] array))
		{
			UpgradeDropConfig.LogShopInfo("Shop secret skipped: the store grid was unavailable.");
			return;
		}
		List<LevelGenerator.Tile> list = new List<LevelGenerator.Tile>();
		for (int i = 0; i < array.GetLength(0); i++)
		{
			for (int j = 0; j < array.GetLength(1); j++)
			{
				LevelGenerator.Tile tile = array[i, j];
				if (!tile.active && HasOneOpenConnection(array, i, j) && !TouchesReservedTile(array, i, j))
				{
					list.Add(tile);
				}
			}
		}
		if (list.Count == 0)
		{
			UpgradeDropConfig.LogShopInfo("Shop secret skipped: no eligible second dead-end socket.");
			return;
		}
		LevelGenerator.Tile tile2 = list[Random.Range(0, list.Count)];
		tile2.active = true;
		tile2.type = Module.Type.DeadEnd;
		PrefabRef prefabRef = originalDeadEnds[Random.Range(0, originalDeadEnds.Count)];
		RunManager.instance.levelCurrent.ModulesDeadEnd1.Add(prefabRef);
		UpgradeDropConfig.LogShopInfo("Shop secret spawned: " + prefabRef.ResourcePath);
	}

	private static bool HasOneOpenConnection(LevelGenerator.Tile[,] grid, int x, int y)
	{
		int num = 0;
		(int, int)[] array = new(int, int)[4]
		{
			(x - 1, y),
			(x + 1, y),
			(x, y - 1),
			(x, y + 1)
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (num2, num3) = array[i];
			if (num2 >= 0 && num2 < grid.GetLength(0) && num3 >= 0 && num3 < grid.GetLength(1) && grid[num2, num3].active)
			{
				num++;
			}
		}
		return num == 1;
	}

	private static bool TouchesReservedTile(LevelGenerator.Tile[,] grid, int x, int y)
	{
		(int, int)[] array = new(int, int)[4]
		{
			(x - 1, y),
			(x + 1, y),
			(x, y - 1),
			(x, y + 1)
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (num, num2) = array[i];
			if (num >= 0 && num < grid.GetLength(0) && num2 >= 0 && num2 < grid.GetLength(1))
			{
				Module.Type type = grid[num, num2].type;
				if (type == Module.Type.DeadEnd || type == Module.Type.Extraction || type == Module.Type.Special)
				{
					return true;
				}
			}
		}
		return false;
	}
}
