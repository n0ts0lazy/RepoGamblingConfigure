using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using Tile = LevelGenerator.Tile;
using Type = Module.Type;

namespace repo_gambling_configure_nezzy;

[HarmonyPatch(typeof(LevelGenerator), "GenerateConnectObjects")]
internal static class ShopSecretPlacementPatch
{
	private static readonly FieldInfo? LevelGrid = AccessTools.Field(typeof(LevelGenerator), "LevelGrid");

	[HarmonyPrefix]
	private static void TryAddSecretDeadEnd(LevelGenerator __instance)
	{
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		List<PrefabRef> originalDeadEnds = ShopDeadEndCapturePatch.OriginalDeadEnds;
		if (!UpgradeDropConfig.TrySpawnShopSecret || originalDeadEnds == null || originalDeadEnds.Count == 0 || ShopDeadEndCapturePatch.GamblingRoom == null || !SemiFunc.IsMasterClientOrSingleplayer())
		{
			return;
		}
		if (!(LevelGrid?.GetValue(__instance) is Tile[,] array))
		{
			UpgradeDropConfig.LogShopInfo("Shop secret skipped: the store grid was unavailable.");
			return;
		}
		List<Tile> list = new List<Tile>();
		for (int i = 0; i < array.GetLength(0); i++)
		{
			for (int j = 0; j < array.GetLength(1); j++)
			{
				Tile val = array[i, j];
				if (!val.active && HasOneOpenConnection(array, i, j) && !TouchesReservedTile(array, i, j))
				{
					list.Add(val);
				}
			}
		}
		if (list.Count == 0)
		{
			UpgradeDropConfig.LogShopInfo("Shop secret skipped: no eligible second dead-end socket.");
			return;
		}
		Tile val2 = list[Random.Range(0, list.Count)];
		val2.active = true;
		val2.type = (Type)2;
		PrefabRef val3 = originalDeadEnds[Random.Range(0, originalDeadEnds.Count)];
		RunManager.instance.levelCurrent.ModulesDeadEnd1.Add(val3);
		UpgradeDropConfig.LogShopInfo("Shop secret spawned: " + ((PrefabRef<GameObject>)(object)val3).ResourcePath);
	}

	private static bool HasOneOpenConnection(Tile[,] grid, int x, int y)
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

	private static bool TouchesReservedTile(Tile[,] grid, int x, int y)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Invalid comparison between Unknown and I4
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Invalid comparison between Unknown and I4
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Invalid comparison between Unknown and I4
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
				Type type = grid[num, num2].type;
				if ((int)type == 2 || (int)type == 3 || (int)type == 4)
				{
					return true;
				}
			}
		}
		return false;
	}
}
