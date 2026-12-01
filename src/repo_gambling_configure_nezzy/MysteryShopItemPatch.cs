using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Photon.Pun;
using REPOGambling;
using UnityEngine;
using Kind = repo_gambling_configure_nezzy.MysteryShopRewardConfig.Kind;
using ItemType = SemiFunc.itemType;
using Object = UnityEngine.Object;

namespace repo_gambling_configure_nezzy;

[HarmonyPatch(typeof(EnvironmentPlacementPatch), "AwardRandomShopItem")]
internal static class MysteryShopItemPatch
{
    private const string ChargeTotal = "chargingStationChargeTotal";
    private const int CrystalCharge = 17;
    private const int MaximumCharge = 100;
    private static readonly AccessTools.FieldRef<ItemAttributes, bool> IsShopItem =
        AccessTools.FieldRefAccess<ItemAttributes, bool>("shopItem");
    private static readonly AccessTools.FieldRef<ItemAttributes, int> ShopPrice =
        AccessTools.FieldRefAccess<ItemAttributes, int>("value");
    private static HashSet<Item> vanillaItems;

    [HarmonyPrefix]
    private static bool AwardWeightedShopItem(ref string __result)
    {
        Item reward = AwardItem();
        __result = reward != null ? GetDisplayName(reward) : string.Empty;
        return false;
    }

    internal static Item AwardItem()
    {
        StatsManager stats = StatsManager.instance;
        if (!SemiFunc.IsMasterClientOrSingleplayer() || stats == null || GameDirector.instance == null)
            return null;

        // Use the same Resources folder that the game loads before mods add their items.
        vanillaItems ??= new HashSet<Item>(Resources.LoadAll<Item>(stats.folderPath));

        bool fullPool = UpgradeDropConfig.UseFullMysteryShopPool.ActiveValue();
        int currentCharge = stats.runStats.GetValueOrDefault(ChargeTotal);
        var stock = new List<Item>();
        int stockedCrystals = 0;
        if (!fullPool || currentCharge < MaximumCharge)
        {
            foreach (ItemAttributes entry in Object.FindObjectsByType<ItemAttributes>(FindObjectsSortMode.None))
            {
                if (entry == null || entry.item == null || !IsShopItem(entry) ||
                    ShopPrice(entry) <= 0 || !entry.gameObject.activeInHierarchy)
                    continue;

                if (!fullPool)
                    stock.Add(entry.item);
                if (entry.item.itemType == ItemType.power_crystal)
                    stockedCrystals++;
            }
        }

        int crystalAward = CrystalRewardAmount(currentCharge, stockedCrystals);
        IEnumerable<Item> source = fullPool ? stats.itemDictionary.Values : stock;
        var eligible = CollectEligibleItems(source, stats, crystalAward);
        var options = new Dictionary<Kind, List<(Item Item, double Weight)>>(eligible.Count);
        foreach (var group in eligible)
        {
            var itemOptions = MysteryShopRewardConfig.GetItemWeights(group.Key, group.Value);
            if (itemOptions.Count > 0)
                options.Add(group.Key, itemOptions);
        }

        int customCount = options.TryGetValue(Kind.Custom, out var customItems) ? customItems.Count : 0;
        var weights = MysteryShopRewardConfig.GetCategoryWeights(customCount);
        var categories = new List<(Kind Kind, double Weight)>(options.Count);
        foreach (Kind kind in options.Keys)
        {
            if (weights[kind] > 0)
                categories.Add((kind, weights[kind]));
        }
        if (categories.Count == 0)
        {
            UpgradeDropConfig.LogDetailed("Mystery Prize found no enabled Shop prizes with eligible items and positive weights.");
            return null;
        }

        Kind selected = MysteryShopRewardConfig.PickWeighted(categories);
        Item reward = MysteryShopRewardConfig.PickWeighted(options[selected]);
        stats.ItemPurchase(reward.name);
        if (reward.itemType == ItemType.item_upgrade)
            stats.AddItemsUpgradesPurchased(reward.name);
        else if (reward.itemType == ItemType.power_crystal)
            stats.runStats[ChargeTotal] = currentCharge + crystalAward;

        string extra = reward.itemType == ItemType.power_crystal ? $" (+{crystalAward} station charge)" : string.Empty;
        RepoGamblingConfigurePlugin.Logger.LogInfo($"Mystery Prize awarded {GetDisplayName(reward)} from {selected}{extra}.");
        return reward;
    }

    private static Dictionary<Kind, List<Item>> CollectEligibleItems(IEnumerable<Item> source, StatsManager stats, int crystalAward)
    {
        int playerCount = SemiFunc.PlayerGetList().Count;
        string[] steamIds = GetAccountedPlayerIds();
        var seen = new HashSet<Item>();
        var groups = new Dictionary<Kind, List<Item>>();
        foreach (Item item in source)
        {
            if (!seen.Add(item) || !IsPurchasable(item, stats, playerCount, crystalAward) ||
                IsCappedForLobby(item.name, steamIds))
                continue;

            Kind? category = MysteryShopRewardConfig.CategoryFor(item.itemType, !vanillaItems.Contains(item));
            if (!category.HasValue || !MysteryShopRewardConfig.IsEnabled(category.Value))
                continue;

            if (!groups.TryGetValue(category.Value, out List<Item> items))
            {
                items = new List<Item>();
                groups.Add(category.Value, items);
            }
            items.Add(item);
        }

        return groups;
    }

    internal static string GetDisplayName(Item item)
    {
        if (item.itemNameLocalized != null)
        {
            try
            {
                string localized = item.itemNameLocalized.GetLocalizedString();
                if (!string.IsNullOrWhiteSpace(localized))
                    return localized;
            }
            catch (Exception error)
            {
                UpgradeDropConfig.LogDetailed($"Could not localize Mystery Prize item {item.name}: {error.Message}");
            }
        }

        return string.IsNullOrWhiteSpace(item.itemName) ? item.name : item.itemName;
    }

    private static int CrystalRewardAmount(int currentCharge, int stockedCrystals)
    {
        long shortfall = MaximumCharge - (long)currentCharge - stockedCrystals * (long)CrystalCharge;
        return (int)Math.Max(0, Math.Min(CrystalCharge, shortfall));
    }

    private static bool IsPurchasable(Item item, StatsManager stats, int playerCount, int crystalAward)
    {
        if (item == null || item.disabled || item.value == null || item.value.valueMax <= 0f ||
            item.prefab == null || !item.prefab.IsValid() || playerCount < item.minPlayerCount ||
            !stats.itemDictionary.ContainsKey(item.name))
            return false;

        int owned = stats.itemsPurchased.GetValueOrDefault(item.name);
        bool unlimitedShopStock = item.itemType == ItemType.item_upgrade && item.maxAmountInShop <= 0;
        if ((!unlimitedShopStock && owned >= item.maxAmountInShop) ||
            (item.physicalItem && owned >= item.maxAmount) ||
            (item.maxPurchase && stats.GetItemsUpgradesPurchasedTotal(item.name) >= item.maxPurchaseAmount))
            return false;

        return item.itemType != ItemType.power_crystal || crystalAward > 0;
    }

    private static string[] GetAccountedPlayerIds()
    {
        if (!UpgradeDropConfig.RemovePlayerCountRepeat.ActiveValue() && !UpgradeDropConfig.RemoveRangeAtTen.ActiveValue())
            return Array.Empty<string>();

        string[] steamIds = SemiFunc.PlayerGetList()
            .Where(player => player != null)
            .Select(SemiFunc.PlayerGetSteamID)
            .Distinct(StringComparer.Ordinal)
            .ToArray();

        // Leave the upgrade pool alone when someone's stats are not available yet.
        if (steamIds.Any(string.IsNullOrEmpty) ||
            (SemiFunc.IsMultiplayer() && PhotonNetwork.CurrentRoom?.PlayerCount != steamIds.Length))
            return Array.Empty<string>();

        return steamIds;
    }

    private static bool IsCappedForLobby(string itemName, string[] steamIds)
    {
        string upgradeKey = itemName switch
        {
            "Item Upgrade Map Player Count" => "MapPlayerCount",
            "Item Upgrade Player Grab Range" => "GrabRange",
            _ => null
        };
        return upgradeKey != null && steamIds.Length > 0 && steamIds.All(steamId => !UpgradeDropConfig.IsEligible(upgradeKey, steamId));
    }
}
