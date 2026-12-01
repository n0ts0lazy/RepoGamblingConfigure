using System;
using System.Collections.Generic;
using BepInEx.Configuration;
using HarmonyLib;
using REPOLib.Modules;
using UnityEngine;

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
			PunManager.instance.UpgradeMapPlayerCount(steamId);
		}),
		new Upgrade("PlayerStamina", "Player Stamina", "Yellow Upgrade", delegate(string steamId)
		{
			PunManager.instance.UpgradePlayerEnergy(steamId);
		}),
		new Upgrade("ExtraJump", "Extra Jump", "Blue Upgrade", delegate(string steamId)
		{
			PunManager.instance.UpgradePlayerExtraJump(steamId);
		}),
		new Upgrade("GrabRange", "Grab Range", "Orange Upgrade", delegate(string steamId)
		{
			PunManager.instance.UpgradePlayerGrabRange(steamId);
		}),
		new Upgrade("GrabStrength", "Grab Strength", "Orange Upgrade", delegate(string steamId)
		{
			PunManager.instance.UpgradePlayerGrabStrength(steamId);
		}),
		new Upgrade("Health", "Health", "Green Upgrade", delegate(string steamId)
		{
			PunManager.instance.UpgradePlayerHealth(steamId);
		}),
		new Upgrade("SprintSpeed", "Sprint Speed", "Yellow Upgrade", delegate(string steamId)
		{
			PunManager.instance.UpgradePlayerSprintSpeed(steamId);
		}),
		new Upgrade("TumbleLaunch", "Tumble Launch", "Blue Upgrade", delegate(string steamId)
		{
			PunManager.instance.UpgradePlayerTumbleLaunch(steamId);
		}),
		new Upgrade("TumbleClimb", "Tumble Climb", "Blue Upgrade", delegate(string steamId)
		{
			PunManager.instance.UpgradePlayerTumbleClimb(steamId);
		}),
		new Upgrade("DeathHeadBattery", "Death Head Battery", "Death", delegate(string steamId)
		{
			PunManager.instance.UpgradeDeathHeadBattery(steamId);
		}),
		new Upgrade("TumbleWings", "Tumble Wings", "Blue Upgrade", delegate(string steamId)
		{
			PunManager.instance.UpgradePlayerTumbleWings(steamId);
		}),
		new Upgrade("CrouchRest", "Crouch Rest", "Yellow Upgrade", delegate(string steamId)
		{
			PunManager.instance.UpgradePlayerCrouchRest(steamId);
		})
	};

	private static readonly Dictionary<string, ConfigEntry<bool>> Entries = new Dictionary<string, ConfigEntry<bool>>();

	private static ConfigEntry<bool> removePlayerCountRepeat = null;

	private static ConfigEntry<bool> removeRangeAtTen = null;

	private static ConfigEntry<bool> trySpawnShopSecret = null;

	private static ConfigEntry<bool> extendedShopLogging = null;

	internal static bool RemovePlayerCountRepeat => removePlayerCountRepeat.Value;

	internal static bool RemoveRangeAtTen => removeRangeAtTen.Value;

	internal static bool TrySpawnShopSecret => trySpawnShopSecret.Value;

	internal static bool ExtendedShopLogging => extendedShopLogging.Value;

	internal static void Bind(ConfigFile config)
	{
		removePlayerCountRepeat = config.Bind("QOL", "Remove Player Count Repeat", defaultValue: true, "Remove Map Player Count when the player already has it.");
		ConfigDefinition configDefinition = new ConfigDefinition("QOL", "Remove Range At 10");
		bool defaultValue = true;
		if (config.TryGetEntry(configDefinition, out ConfigEntry<bool> entry))
		{
			defaultValue = entry.Value;
		}
		config.Remove(configDefinition);
		removeRangeAtTen = config.Bind("QOL", "Replace Range At Max Range Upgrade", defaultValue, "Remove Grab Range when the player has more than 9 levels.");
		trySpawnShopSecret = config.Bind("QOL", "Try To Spawn Shop Secret (Host Controlled)", defaultValue: true, "Try to add a second Shop dead-end for the original secret-room pool. The host controls this setting.");
		foreach (PlayerUpgrade upgrade in REPOLib.Modules.Upgrades.PlayerUpgrades)
		{
			string key = "REPOLib." + upgrade.UpgradeId;
			if (!Upgrades.Exists((Upgrade existing) => existing.Key == key))
			{
				Upgrades.Add(new Upgrade(key, upgrade.UpgradeId, "Custom", delegate(string steamId)
				{
					upgrade.AddLevel(steamId);
				}));
			}
		}
		string[] array = new string[6] { "Yellow Upgrade", "Orange Upgrade", "Blue Upgrade", "Green Upgrade", "Death", "Custom" };
		foreach (string text in array)
		{
			foreach (Upgrade upgrade2 in Upgrades)
			{
				if (!(upgrade2.Section != text))
				{
					ConfigDefinition configDefinition2 = new ConfigDefinition("Upgrade Drops", upgrade2.Key);
					bool defaultValue2 = true;
					if (config.TryGetEntry(configDefinition2, out ConfigEntry<bool> entry2))
					{
						defaultValue2 = entry2.Value;
					}
					config.Remove(configDefinition2);
					string section = upgrade2.Section.Replace(" Upgrade", string.Empty);
					ConfigDefinition configDefinition3 = new ConfigDefinition(section, upgrade2.Key);
					if (config.TryGetEntry(configDefinition3, out ConfigEntry<bool> entry3))
					{
						defaultValue2 = entry3.Value;
					}
					config.Remove(configDefinition3);
					Entries[upgrade2.Key] = config.Bind(upgrade2.Section, upgrade2.Key, defaultValue2, "Allow REPOGambling to award " + upgrade2.Label + ".");
				}
			}
		}
		extendedShopLogging = config.Bind("Developer", "Extended Shop Logging", defaultValue: false, "Log the selected Gambling room and Shop secret placement result.");
		RepoGamblingConfigurePlugin.Logger.LogInfo($"Configured {Upgrades.Count} upgrade drops ({Upgrades.Count - 12} REPOLib custom).");
	}

	internal static bool IsAllowed(int index)
	{
		return index >= 0 && index < Upgrades.Count && Entries[Upgrades[index].Key].Value;
	}

	internal static void SetAllowed(int index, bool allowed)
	{
		if (index >= 0 && index < Upgrades.Count)
		{
			Entries[Upgrades[index].Key].Value = allowed;
			RepoGamblingConfigurePlugin.Instance.Config.Save();
		}
	}

	private static readonly AccessTools.FieldRef<PlayerAvatar, string> SteamId =
		AccessTools.FieldRefAccess<PlayerAvatar, string>("steamID");

	internal static int PickUpgradeIndex(PlayerAvatar avatar)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < Upgrades.Count; i++)
		{
			if (IsAllowed(i) && IsEligible(Upgrades[i], SteamId(avatar)))
			{
				list.Add(i);
			}
		}
		if (list.Count == 0)
		{
			RepoGamblingConfigurePlugin.Logger.LogWarning("All eligible upgrade drops disabled; falling back to eligible upgrades.");
			for (int j = 0; j < Upgrades.Count; j++)
			{
				if (IsEligible(Upgrades[j], SteamId(avatar)))
				{
					list.Add(j);
				}
			}
		}
		return list[UnityEngine.Random.Range(0, list.Count)];
	}

	private static bool IsEligible(Upgrade upgrade, string steamId)
	{
		if (StatsManager.instance == null)
		{
			return true;
		}
		if (upgrade.Key == "MapPlayerCount" && removePlayerCountRepeat.Value && StatsManager.instance.playerUpgradeMapPlayerCount.TryGetValue(steamId, out var value) && value > 0)
		{
			return false;
		}
		int value2;
		return upgrade.Key != "GrabRange" || !removeRangeAtTen.Value || !StatsManager.instance.playerUpgradeRange.TryGetValue(steamId, out value2) || value2 <= 9;
	}

	internal static void SetRemovePlayerCountRepeat(bool enabled)
	{
		removePlayerCountRepeat.Value = enabled;
		RepoGamblingConfigurePlugin.Instance.Config.Save();
	}

	internal static void SetRemoveRangeAtTen(bool enabled)
	{
		removeRangeAtTen.Value = enabled;
		RepoGamblingConfigurePlugin.Instance.Config.Save();
	}

	internal static void SetTrySpawnShopSecret(bool enabled)
	{
		trySpawnShopSecret.Value = enabled;
		RepoGamblingConfigurePlugin.Instance.Config.Save();
	}

	internal static void SetExtendedShopLogging(bool enabled)
	{
		extendedShopLogging.Value = enabled;
		RepoGamblingConfigurePlugin.Instance.Config.Save();
	}

	internal static void LogShopInfo(string message)
	{
		if (ExtendedShopLogging)
		{
			RepoGamblingConfigurePlugin.Logger.LogInfo(message);
		}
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
