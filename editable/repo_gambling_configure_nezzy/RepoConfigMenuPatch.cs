using System;
using System.Reflection;
using BepInEx.Configuration;
using HarmonyLib;
using MenuLib;
using MenuLib.MonoBehaviors;
using UnityEngine;

namespace repo_gambling_configure_nezzy;

[HarmonyPatch]
internal static class RepoConfigMenuPatch
{
	private static MethodBase? TargetMethod()
	{
		return AccessTools.Method("REPOConfig.ConfigMenu:CreateModEntries", new Type[2]
		{
			typeof(REPOPopupPage),
			typeof(ConfigEntryBase[])
		});
	}

	private static bool Prefix(REPOPopupPage modPage, ConfigEntryBase[] configEntryBases)
	{
		bool flag = false;
		foreach (ConfigEntryBase configEntryBase in configEntryBases)
		{
			if (configEntryBase.Definition.Section == "QOL" && configEntryBase.Definition.Key == "Remove Player Count Repeat")
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return true;
		}
		AddHeader(modPage, "QOL");
		AddToggle(modPage, "Remove Player\nCount Repeat", UpgradeDropConfig.SetRemovePlayerCountRepeat, UpgradeDropConfig.RemovePlayerCountRepeat);
		AddToggle(modPage, "Replace Range At\nMax Range Upgrade", UpgradeDropConfig.SetRemoveRangeAtTen, UpgradeDropConfig.RemoveRangeAtTen);
		AddToggle(modPage, "Try To Spawn Shop\nSecret (Host Controlled)", UpgradeDropConfig.SetTrySpawnShopSecret, UpgradeDropConfig.TrySpawnShopSecret);
		AddUpgrades(modPage, "Yellow Upgrade");
		AddUpgrades(modPage, "Orange Upgrade");
		AddUpgrades(modPage, "Blue Upgrade");
		AddUpgrades(modPage, "Green Upgrade");
		AddUpgrades(modPage, "Death");
		AddUpgrades(modPage, "Custom");
		AddHeader(modPage, "Developer");
		AddToggle(modPage, "Extended Shop Logging", UpgradeDropConfig.SetExtendedShopLogging, UpgradeDropConfig.ExtendedShopLogging);
		return false;
	}

	private static void AddHeader(REPOPopupPage page, string text)
	{
		page.AddElementToScrollView((Transform parent) => (RectTransform)MenuAPI.CreateREPOLabel(text, parent).transform, 0f, 4f);
	}

	private static void AddUpgrades(REPOPopupPage page, string section)
	{
		AddHeader(page, section);
		for (int i = 0; i < UpgradeDropConfig.Upgrades.Count; i++)
		{
			UpgradeDropConfig.Upgrade upgrade = UpgradeDropConfig.Upgrades[i];
			if (upgrade.Section == section)
			{
				int index = i;
				AddToggle(page, upgrade.Label, delegate(bool enabled)
				{
					UpgradeDropConfig.SetAllowed(index, enabled);
				}, UpgradeDropConfig.IsAllowed(index));
			}
		}
	}

	private static void AddToggle(REPOPopupPage page, string text, Action<bool> onToggle, bool value)
	{
		page.AddElementToScrollView(delegate(Transform parent)
		{
			string text2 = text;
			Action<bool> onToggle2 = onToggle;
			bool defaultValue = value;
			return (RectTransform)MenuAPI.CreateREPOToggle(text2, onToggle2, parent, default(Vector2), "ON", "OFF", defaultValue).transform;
		}, 0f, 2f);
	}
}
