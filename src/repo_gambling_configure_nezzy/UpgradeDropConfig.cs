using System;
using System.Collections.Generic;
using BepInEx;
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

	private static ConfigEntry<bool> extendedLogging = null;

	internal static bool RemovePlayerCountRepeat => removePlayerCountRepeat.Value;

	internal static bool RemoveRangeAtTen => removeRangeAtTen.Value;

	internal static bool TrySpawnShopSecret => trySpawnShopSecret.Value;

	internal static bool ExtendedLogging => extendedLogging?.Value ?? false;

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
		trySpawnShopSecret = config.Bind<bool>("QOL", "Try To Spawn Shop Secret (Host Controlled)", true, "Try to add a second Shop dead-end for the original secret-room pool. The host controls this setting.");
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
		return index >= 0 && index < Upgrades.Count && Entries[Upgrades[index].Key].Value;
	}

	internal static void SetAllowed(int index, bool allowed)
	{
		if (index >= 0 && index < Upgrades.Count)
		{
			Entries[Upgrades[index].Key].Value = allowed;
			((BaseUnityPlugin)RepoGamblingConfigurePlugin.Instance).Config.Save();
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
			if (IsAllowed(i) && IsEligible(Upgrades[i], steamId))
			{
				list.Add(i);
			}
		}
		if (list.Count == 0)
		{
			RepoGamblingConfigurePlugin.Logger.LogWarning((object)"All eligible upgrade drops disabled; falling back to eligible upgrades.");
			for (int j = 0; j < Upgrades.Count; j++)
			{
				if (IsEligible(Upgrades[j], steamId))
				{
					list.Add(j);
				}
			}
		}
		return list[Random.Range(0, list.Count)];
	}

	private static bool IsEligible(Upgrade upgrade, string steamId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		if ((Object)StatsManager.instance == (Object)null)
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
		((BaseUnityPlugin)RepoGamblingConfigurePlugin.Instance).Config.Save();
	}

	internal static void SetRemoveRangeAtTen(bool enabled)
	{
		removeRangeAtTen.Value = enabled;
		((BaseUnityPlugin)RepoGamblingConfigurePlugin.Instance).Config.Save();
	}

	internal static void SetTrySpawnShopSecret(bool enabled)
	{
		trySpawnShopSecret.Value = enabled;
		((BaseUnityPlugin)RepoGamblingConfigurePlugin.Instance).Config.Save();
	}

	internal static void SetExtendedLogging(bool enabled)
	{
		extendedLogging.Value = enabled;
		((BaseUnityPlugin)RepoGamblingConfigurePlugin.Instance).Config.Save();
	}

	internal static void LogShopInfo(string message)
	{
		LogDetailed(message);
	}

	internal static void LogDetailed(string message)
	{
		if (ExtendedLogging)
			RepoGamblingConfigurePlugin.Logger.LogInfo(message);
	}

	internal static bool Apply(int index, string steamId)
	{
		if (index < 0 || index >= Upgrades.Count)
		{
			RepoGamblingConfigurePlugin.Logger.LogWarning((object)$"Invalid upgrade index: {index}");
			return false;
		}
		Upgrades[index].Apply(steamId);
		return true;
	}
}
