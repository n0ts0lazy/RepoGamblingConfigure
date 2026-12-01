using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx.Configuration;
using Random = UnityEngine.Random;
using ItemType = SemiFunc.itemType;

namespace repo_gambling_configure_nezzy;

internal static class MysteryShopRewardConfig
{
    internal enum Kind
    {
        Upgrades, Guns, Melee, Grenades, Drones, Tools, Mines, HealthPacks,
        Trackers, Launchers, Orbs, Vehicles, Carts, PowerCrystals, Custom
    }

    private enum Group
    {
        PowerCrystal, CartsAndVehicles, Utility, HealthPack, GrenadesAndMines, Weapons, Upgrades, CustomModItem
    }

    private const double DefaultFewCustom = 0.05;
    private const double DefaultManyCustom = 0.15;
    private const double WeightTolerance = 1e-9;

    private static readonly string[] GroupNames =
    {
        "Power Crystal", "Carts and Vehicles", "Utility", "Health Pack",
        "Grenades and Mines", "Weapons", "Upgrades", "Custom Mod Item"
    };

    // Defaults reserve the 4+ custom-item share. Unused custom weight is
    // divided equally among the five flexible categories before eligibility checks.
    private static readonly Dictionary<Kind, (Group Group, string Name, double Weight)> Categories = new()
    {
        [Kind.Upgrades] = (Group.Upgrades, "Upgrades", 0.30),
        [Kind.Guns] = (Group.Weapons, "Guns", 0.01),
        [Kind.Melee] = (Group.Weapons, "Melee", 0.01),
        [Kind.Grenades] = (Group.GrenadesAndMines, "Grenades", 0.19),
        [Kind.Drones] = (Group.Utility, "Drones", 0.03),
        [Kind.Tools] = (Group.Utility, "Tools", 0.02),
        [Kind.Mines] = (Group.GrenadesAndMines, "Mines", 0.045),
        [Kind.HealthPacks] = (Group.HealthPack, "Health Packs", 0.16),
        [Kind.Trackers] = (Group.Utility, "Trackers", 0.01),
        [Kind.Launchers] = (Group.Weapons, "Launchers", 0.01),
        [Kind.Orbs] = (Group.Utility, "Orbs", 0.02),
        [Kind.Vehicles] = (Group.CartsAndVehicles, "Vehicles", 0.02),
        [Kind.Carts] = (Group.CartsAndVehicles, "Carts and Pocket Carts", 0.02),
        [Kind.PowerCrystals] = (Group.PowerCrystal, "Power Crystals", 0.005),
        [Kind.Custom] = (Group.CustomModItem, "Custom Mod Items", DefaultManyCustom)
    };

    private static readonly Kind[] FlexibleCategories =
    {
        Kind.Grenades, Kind.HealthPacks, Kind.Mines, Kind.Drones, Kind.Tools
    };

    private static readonly (Kind Kind, string Key, string Name, double Weight)[] ItemDefaults =
    {
        (Kind.Guns, "Item Gun Shotgun", "Shotgun", 0.05),
        (Kind.Guns, "Item Gun Tranq", "Tranq Gun", 0.05),
        (Kind.Guns, "Item Gun Handgun", "Gun", 0.05),
        (Kind.Melee, "Item Melee Sledge Hammer", "Sledge Hammer", 0.01),
        (Kind.Melee, "Item Melee Inflatable Hammer", "Inflatable Hammer", 0.01),
        (Kind.Melee, "Item Melee Frying Pan", "Frying Pan", 0.40),
        (Kind.Grenades, "Item Grenade Explosive", "Grenade", 0.05),
        (Kind.Grenades, "Item Grenade Stun", "Stun Grenade", 0.05),
        (Kind.Mines, "Item Mine Explosive", "Explosive Mine", 0.05),
        (Kind.Mines, "Item Mine Stun", "Trapzap", 0.05),
        (Kind.Drones, "Item Drone Indestructible", "Indestructible Drone", 0.05),
        (Kind.Drones, "Item Drone Feather", "Feather Drone", 0.05),
        (Kind.Vehicles, "Item Vehicle Semiscooter", "Hauler", 0.10),
        (Kind.Vehicles, "Item Vehicle Semiscooter Small", "Scout", 0.90),
        (Kind.Carts, "Item Cart Small", "POCKET C.A.R.T.", 0.70),
        (Kind.Carts, "Item Cart Medium", "C.A.R.T.", 0.30)
    };

    private static readonly ConfigEntry<bool>[] groups = new ConfigEntry<bool>[GroupNames.Length];
    private static readonly Dictionary<Kind, ConfigEntry<double>> categoryWeights = new();
    private static readonly Dictionary<string, ConfigEntry<double>> itemWeights = new(StringComparer.Ordinal);
    private static ConfigEntry<double> fewCustom;
    private static ConfigEntry<double> manyCustom;

    private static int cachedRevision = -1;
    private static IReadOnlyDictionary<Kind, double>[] weightsByCustomCount;
    private static readonly Dictionary<Kind, (Dictionary<string, double> Overrides, double Remainder)> resolvedItemWeights = new();

    internal static IEnumerable<ConfigEntry<bool>> GroupSettings => groups;

    internal static void Bind(ConfigFile config)
    {
        for (int i = 0; i < groups.Length; i++)
            groups[i] = config.Bind("Mystery Shop Item Reward", GroupNames[i], true,
                "Allow this group in the host's Mystery Free Shop Item pool on the next level load.");

        foreach (var category in Categories.Where(pair => pair.Key != Kind.Custom))
            categoryWeights[category.Key] = config.Bind("Mystery Shop Category Weights", category.Value.Name,
                category.Value.Weight, "Base weight from 0 to 1. Invalid weights use the default split.");

        fewCustom = config.Bind("Mystery Shop Category Weights", "Custom Mod Items (1-3 eligible)",
            DefaultFewCustom, "Weight when one to three custom items are eligible.");
        manyCustom = config.Bind("Mystery Shop Category Weights", "Custom Mod Items (4+ eligible)",
            DefaultManyCustom, "Weight when four or more custom items are eligible.");

        foreach (var item in ItemDefaults)
            itemWeights[item.Key] = config.Bind("Mystery Shop Item Weights", item.Name, item.Weight,
                $"Share of {Categories[item.Kind].Name} rolls, from 0 to 1. Unassigned items share the remainder.");
    }

    internal static bool IsEnabled(Kind kind)
    {
        return groups[(int)Categories[kind].Group].ActiveValue();
    }

    internal static Kind? CategoryFor(ItemType itemType, bool isCustom)
    {
        if (isCustom)
            return Kind.Custom;

        return itemType switch
        {
            ItemType.item_upgrade or ItemType.player_upgrade => Kind.Upgrades,
            ItemType.gun => Kind.Guns,
            ItemType.melee => Kind.Melee,
            ItemType.grenade => Kind.Grenades,
            ItemType.drone => Kind.Drones,
            ItemType.tool => Kind.Tools,
            ItemType.mine => Kind.Mines,
            ItemType.healthPack => Kind.HealthPacks,
            ItemType.tracker => Kind.Trackers,
            ItemType.launcher => Kind.Launchers,
            ItemType.orb => Kind.Orbs,
            ItemType.vehicle => Kind.Vehicles,
            ItemType.cart or ItemType.pocket_cart => Kind.Carts,
            ItemType.power_crystal => Kind.PowerCrystals,
            _ => null
        };
    }

    internal static IReadOnlyDictionary<Kind, double> GetCategoryWeights(int eligibleCustomItems)
    {
        RefreshWeights();
        int tier = eligibleCustomItems == 0 ? 0 : eligibleCustomItems <= 3 ? 1 : 2;
        return weightsByCustomCount[tier];
    }

    private static void RefreshWeights()
    {
        if (cachedRevision == LevelConfig.Revision)
            return;

        var baseWeights = categoryWeights.ToDictionary(pair => pair.Key, pair => pair.Value.ActiveValue());
        double few = fewCustom.ActiveValue();
        double many = manyCustom.ActiveValue();
        if (!ValidWeights(baseWeights.Values.Append(Math.Max(few, many))) ||
            !(few >= 0 && few <= 1 && many >= 0 && many <= 1))
        {
            baseWeights = Categories.Where(pair => pair.Key != Kind.Custom)
                .ToDictionary(pair => pair.Key, pair => pair.Value.Weight);
            few = DefaultFewCustom;
            many = DefaultManyCustom;
        }

        double reserve = Math.Max(few, many);
        weightsByCustomCount = new[]
        {
            RebalanceCustomWeight(baseWeights, reserve, 0),
            RebalanceCustomWeight(baseWeights, reserve, few),
            RebalanceCustomWeight(baseWeights, reserve, many)
        };

        resolvedItemWeights.Clear();
        foreach (var defaults in ItemDefaults.GroupBy(item => item.Kind))
        {
            var weights = defaults.ToDictionary(item => item.Key, item => itemWeights[item.Key].ActiveValue());
            if (!ValidWeights(weights.Values))
                weights = defaults.ToDictionary(item => item.Key, item => item.Weight);

            resolvedItemWeights.Add(defaults.Key, (weights, Math.Max(0, 1 - weights.Values.Sum())));
        }

        cachedRevision = LevelConfig.Revision;
    }

    private static IReadOnlyDictionary<Kind, double> RebalanceCustomWeight(Dictionary<Kind, double> baseWeights,
        double reserve, double custom)
    {
        var weights = new Dictionary<Kind, double>(baseWeights) { [Kind.Custom] = custom };
        double share = (reserve - custom) / FlexibleCategories.Length;
        foreach (Kind kind in FlexibleCategories)
            weights[kind] += share;
        return weights;
    }

    internal static List<(Item Item, double Weight)> GetItemWeights(Kind kind, IReadOnlyList<Item> items)
    {
        RefreshWeights();
        var options = new List<(Item Item, double Weight)>(items.Count);
        if (!resolvedItemWeights.TryGetValue(kind, out var weights))
        {
            double weight = 1.0 / items.Count;
            foreach (Item item in items)
                options.Add((item, weight));
            return options;
        }

        int unassigned = items.Count(item => !weights.Overrides.ContainsKey(item.name));
        double evenShare = unassigned > 0 ? weights.Remainder / unassigned : 0;
        foreach (Item item in items)
        {
            double weight = weights.Overrides.GetValueOrDefault(item.name, evenShare);
            if (weight > 0)
                options.Add((item, weight));
        }

        return options;
    }

    private static bool ValidWeights(IEnumerable<double> weights)
    {
        double total = 0;
        foreach (double weight in weights)
        {
            if (!(weight >= 0 && weight <= 1))
                return false;

            total += weight;
        }

        return total <= 1 + WeightTolerance;
    }

    internal static T PickWeighted<T>(IReadOnlyList<(T Value, double Weight)> options)
    {
        double roll = Random.value * options.Sum(option => option.Weight);
        foreach (var option in options)
        {
            roll -= option.Weight;
            if (roll < 0)
                return option.Value;
        }

        // Unity's random value can be exactly one.
        return options[options.Count - 1].Value;
    }
}
