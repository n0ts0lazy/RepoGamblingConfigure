using System;
using System.Collections.Generic;
using BepInEx.Configuration;
using REPOLib.Modules;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;
using RegisteredUpgrades = REPOLib.Modules.Upgrades;
using HarmonyLib;
using System.Reflection;

namespace repo_gambling_configure_nezzy;

internal static class UpgradeDropConfig
{
	internal sealed class Upgrade
	{
		internal string Key { get; }

		internal string Label { get; }

		internal string Section { get; }

		internal Action<string> Apply { get; }

		internal Upgrade(string key, string label, string section, Action<string> apply)
		{
			Key = key;
			Label = label;
			Section = section;
			Apply = apply;
		}
	}

	internal static readonly List<Upgrade> Upgrades = new List<Upgrade>
	{
		new Upgrade("MapPlayerCount", "Map Player Count", "Green Upgrade", delegate(string steamId)
		{
			PunManager.instance.UpgradeMapPlayerCount(steamId, 1);
		}),
		new Upgrade("PlayerStamina", "Player Stamina", "Yellow Upgrade", delegate(string steamId)
		{
			PunManager.instance.UpgradePlayerEnergy(steamId, 1);
		}),
		new Upgrade("ExtraJump", "Extra Jump", "Blue Upgrade", delegate(string steamId)
		{
			PunManager.instance.UpgradePlayerExtraJump(steamId, 1);
		}),
		new Upgrade("GrabRange", "Grab Range", "Orange Upgrade", delegate(string steamId)
		{
			PunManager.instance.UpgradePlayerGrabRange(steamId, 1);
		}),
		new Upgrade("GrabStrength", "Grab Strength", "Orange Upgrade", delegate(string steamId)
		{
			PunManager.instance.UpgradePlayerGrabStrength(steamId, 1);
		}),
		new Upgrade("Health", "Health", "Green Upgrade", delegate(string steamId)
		{
			PunManager.instance.UpgradePlayerHealth(steamId, 1);
		}),
		new Upgrade("SprintSpeed", "Sprint Speed", "Yellow Upgrade", delegate(string steamId)
		{
			PunManager.instance.UpgradePlayerSprintSpeed(steamId, 1);
		}),
		new Upgrade("TumbleLaunch", "Tumble Launch", "Blue Upgrade", delegate(string steamId)
		{
			PunManager.instance.UpgradePlayerTumbleLaunch(steamId, 1);
		}),
		new Upgrade("TumbleClimb", "Tumble Climb", "Blue Upgrade", delegate(string steamId)
		{
			PunManager.instance.UpgradePlayerTumbleClimb(steamId, 1);
		}),
		new Upgrade("DeathHeadBattery", "Death Head Battery", "Death", delegate(string steamId)
		{
			PunManager.instance.UpgradeDeathHeadBattery(steamId, 1);
		}),
		new Upgrade("TumbleWings", "Tumble Wings", "Blue Upgrade", delegate(string steamId)
		{
			PunManager.instance.UpgradePlayerTumbleWings(steamId, 1);
		}),
		new Upgrade("CrouchRest", "Crouch Rest", "Yellow Upgrade", delegate(string steamId)
		{
			PunManager.instance.UpgradePlayerCrouchRest(steamId, 1);
		})
	};

	private static readonly Dictionary<string, ConfigEntry<bool>> Entries = new Dictionary<string, ConfigEntry<bool>>();
	private static readonly FieldInfo SteamIdField = AccessTools.Field(typeof(PlayerAvatar), "steamID")
		?? throw new MissingFieldException(typeof(PlayerAvatar).FullName, "steamID");

	private static ConfigEntry<bool> removePlayerCountRepeat = null;

	private static ConfigEntry<bool> removeRangeAtTen = null;

	private static ConfigEntry<bool> trySpawnShopSecret = null;

	private static ConfigEntry<float> shopSecretSpawnChance = null;

	private static ConfigEntry<bool> scaleWheelPrice = null;

	private static ConfigEntry<int> wheelPriceMultiplier = null;

	private static ConfigEntry<bool> includeMysteryDeath = null;

	private static ConfigEntry<bool> includeMysteryMonster = null;

	private static ConfigEntry<bool> useFullMysteryShopPool = null;

	private static ConfigEntry<bool> extendedLogging = null;

	internal static ConfigEntry<bool> RemovePlayerCountRepeat => removePlayerCountRepeat;

	internal static ConfigEntry<bool> RemoveRangeAtTen => removeRangeAtTen;

	internal static ConfigEntry<bool> TrySpawnShopSecret => trySpawnShopSecret;

	internal static ConfigEntry<float> ShopSecretSpawnChance => shopSecretSpawnChance;

	internal static ConfigEntry<bool> ScaleWheelPrice => scaleWheelPrice;

	internal static ConfigEntry<int> WheelPriceMultiplier => wheelPriceMultiplier;

	internal static ConfigEntry<bool> IncludeMysteryDeath => includeMysteryDeath;

	internal static ConfigEntry<bool> IncludeMysteryMonster => includeMysteryMonster;

	internal static ConfigEntry<bool> UseFullMysteryShopPool => useFullMysteryShopPool;

	internal static ConfigEntry<bool> ExtendedLogging => extendedLogging;

	internal static void BindLogging(ConfigFile config)
	{
		// Preserve the existing config key so an enabled setting survives the update.
		extendedLogging = config.Bind<bool>("Developer", "Extended Shop Logging", false,
			"Log detailed Configure patch, wheel, slot, font, and Shop events.");
	}

	internal static void Bind(ConfigFile config)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Expected O, but got Unknown
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Expected O, but got Unknown
		removePlayerCountRepeat = config.Bind<bool>("QOL", "Remove Player Count Repeat", true, "Remove Map Player Count when the player already has it.");
		ConfigDefinition val = new ConfigDefinition("QOL", "Remove Range At 10");
		bool flag = true;
		ConfigEntry<bool> val2 = default(ConfigEntry<bool>);
		if (config.TryGetEntry<bool>(val, out val2))
		{
			flag = val2.Value;
		}
		config.Remove(val);
		removeRangeAtTen = config.Bind<bool>("QOL", "Replace Range At Max Range Upgrade", flag, "Remove Grab Range when the player has more than 9 levels.");
		trySpawnShopSecret = config.Bind<bool>("QOL", "Try To Spawn Shop Secret (Host Controlled)", true, "Allow a second Shop dead end from the original room pool. The host controls this setting.");
		shopSecretSpawnChance = config.Bind("QOL", "Shop Secret Spawn Chance (Host Controlled)", 1f,
			new ConfigDescription("Chance to add a second dead end on a Shop visit.", new AcceptableValueRange<float>(0f, 1f)));
		scaleWheelPrice = config.Bind("QOL", "Scale Wheel Price (Host Controlled)", false,
			"Scale spin costs, cash prizes, and the extra Lose penalty by run level times the multiplier. OFF uses the base mod's amounts.");
		wheelPriceMultiplier = config.Bind("QOL", "Wheel Price Multiplier (Host Controlled)", 1,
			new ConfigDescription("Whole-number multiplier for spin costs, cash prizes, and the extra Lose penalty.", new AcceptableValueRange<int>(1, 30)));
		includeMysteryDeath = config.Bind("QOL", "Include Death in Mystery Prize", true,
			"Give Mystery Prize a 25% chance of death when enabled. In multiplayer, the host controls this setting.");
		includeMysteryMonster = config.Bind("QOL", "Include Random Monster in Mystery Prize", true,
			"Allow Mystery Prize to spawn a random monster. OFF replaces it with grenades. In multiplayer, the host controls this setting.");
		useFullMysteryShopPool = config.Bind("QOL", "Use Full Mystery Shop Pool (Host Controlled)", false,
			"Let Mystery Free Shop Item draw from the purchasable catalog, including items not stocked in the current Shop. Applies on the next level load.");
		foreach (PlayerUpgrade upgrade in RegisteredUpgrades.PlayerUpgrades)
		{
			string key = "REPOLib." + upgrade.UpgradeId;
			if (!Upgrades.Exists((Upgrade existing) => existing.Key == key))
			{
				Upgrades.Add(new Upgrade(key, upgrade.UpgradeId, "Custom", delegate(string steamId)
				{
					upgrade.AddLevel(steamId, 1);
				}));
			}
		}
		string[] array = new string[6] { "Yellow Upgrade", "Orange Upgrade", "Blue Upgrade", "Green Upgrade", "Death", "Custom" };
		ConfigEntry<bool> val4 = default(ConfigEntry<bool>);
		ConfigEntry<bool> val6 = default(ConfigEntry<bool>);
		foreach (string text in array)
		{
			foreach (Upgrade upgrade2 in Upgrades)
			{
				if (!(upgrade2.Section != text))
				{
					ConfigDefinition val3 = new ConfigDefinition("Upgrade Drops", upgrade2.Key);
					bool flag2 = true;
					if (config.TryGetEntry<bool>(val3, out val4))
					{
						flag2 = val4.Value;
					}
					config.Remove(val3);
					string text2 = upgrade2.Section.Replace(" Upgrade", string.Empty);
					ConfigDefinition val5 = new ConfigDefinition(text2, upgrade2.Key);
					if (config.TryGetEntry<bool>(val5, out val6))
					{
						flag2 = val6.Value;
					}
					config.Remove(val5);
					Entries[upgrade2.Key] = config.Bind<bool>(upgrade2.Section, upgrade2.Key, flag2, "Allow REPOGambling to award " + upgrade2.Label + ".");
				}
			}
		}
		BindLogging(config);
		LogDetailed($"Configured {Upgrades.Count} upgrade drops ({Upgrades.Count - 12} REPOLib custom).");
	}

	internal static bool IsAllowed(int index)
	{
		return index >= 0 && index < Upgrades.Count && Entries[Upgrades[index].Key].ActiveValue();
	}

	internal static bool IsSelected(int index)
	{
		return Entries[Upgrades[index].Key].Value;
	}

	internal static void SetAllowed(int index, bool allowed)
	{
		if (index >= 0 && index < Upgrades.Count)
		{
			Entries[Upgrades[index].Key].Value = allowed;
		}
	}

	internal static int PickUpgradeIndex(PlayerAvatar avatar)
	{
		string steamId = SteamIdField.GetValue(avatar) as string;
		if (string.IsNullOrEmpty(steamId))
			throw new InvalidOperationException("PlayerAvatar steamID was unavailable.");
		List<int> list = new List<int>();
		for (int i = 0; i < Upgrades.Count; i++)
		{
			if (IsAllowed(i) && IsEligible(Upgrades[i].Key, steamId))
			{
				list.Add(i);
			}
		}
		if (list.Count == 0)
		{
			RepoGamblingConfigurePlugin.Logger.LogWarning("All eligible upgrade drops disabled; falling back to eligible upgrades.");
			for (int j = 0; j < Upgrades.Count; j++)
			{
				if (IsEligible(Upgrades[j].Key, steamId))
				{
					list.Add(j);
				}
			}
		}
		return list[Random.Range(0, list.Count)];
	}

	internal static bool IsEligible(string upgradeKey, string steamId)
	{
		StatsManager stats = StatsManager.instance;
		if (stats == null)
			return true;

		return upgradeKey switch
		{
			"MapPlayerCount" when RemovePlayerCountRepeat.ActiveValue() =>
				stats.playerUpgradeMapPlayerCount.GetValueOrDefault(steamId) < 1,
			"GrabRange" when RemoveRangeAtTen.ActiveValue() =>
				stats.playerUpgradeRange.GetValueOrDefault(steamId) < 10,
			_ => true
		};
	}

	internal static void SetRemovePlayerCountRepeat(bool enabled)
	{
		removePlayerCountRepeat.Value = enabled;
	}

	internal static void SetRemoveRangeAtTen(bool enabled)
	{
		removeRangeAtTen.Value = enabled;
	}

	internal static void SetTrySpawnShopSecret(bool enabled)
	{
		trySpawnShopSecret.Value = enabled;
	}

	internal static void SetShopSecretSpawnChance(float chance)
	{
		shopSecretSpawnChance.Value = chance;
	}

	internal static void SetScaleWheelPrice(bool enabled)
	{
		scaleWheelPrice.Value = enabled;
	}

	internal static void SetWheelPriceMultiplier(int multiplier)
	{
		wheelPriceMultiplier.Value = multiplier;
	}

	internal static void SetIncludeMysteryDeath(bool enabled)
	{
		includeMysteryDeath.Value = enabled;
	}

	internal static void SetIncludeMysteryMonster(bool enabled)
	{
		includeMysteryMonster.Value = enabled;
	}

	internal static void SetUseFullMysteryShopPool(bool enabled)
	{
		useFullMysteryShopPool.Value = enabled;
	}

	internal static void SetExtendedLogging(bool enabled)
	{
		extendedLogging.Value = enabled;
	}

	internal static void LogShopInfo(string message)
	{
		LogDetailed(message);
	}

	internal static void LogDetailed(string message)
	{
		if (ExtendedLogging?.ActiveValue() == true)
			RepoGamblingConfigurePlugin.Logger.LogInfo(message);
	}

	internal static bool Apply(int index, string steamId)
	{
		if (index < 0 || index >= Upgrades.Count)
		{
			RepoGamblingConfigurePlugin.Logger.LogWarning($"Invalid upgrade index: {index}");
			return false;
		}
		Upgrades[index].Apply(steamId);
		return true;
	}
}
