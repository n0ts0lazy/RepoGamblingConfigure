using System;
using System.Reflection;
using BepInEx.Configuration;
using HarmonyLib;
using MenuLib;
using MenuLib.MonoBehaviors;
using UnityEngine;
using ScrollViewBuilderDelegate = MenuLib.MonoBehaviors.REPOPopupPage.ScrollViewBuilderDelegate;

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
		}, (Type[])null);
	}

	private static bool Prefix(REPOPopupPage modPage, ConfigEntryBase[] configEntryBases)
	{
		bool flag = false;
		foreach (ConfigEntryBase val in configEntryBases)
		{
			if (val.Definition.Section == "QOL" && val.Definition.Key == "Remove Player Count Repeat")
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
		AddSectionSpacer(modPage);
		AddUpgrades(modPage, "Yellow Upgrade");
		AddUpgrades(modPage, "Orange Upgrade");
		AddUpgrades(modPage, "Blue Upgrade");
		AddUpgrades(modPage, "Green Upgrade");
		AddUpgrades(modPage, "Death");
		AddUpgrades(modPage, "Custom");
		AddHeader(modPage, "Developer");
		AddToggle(modPage, "Extended Logging", UpgradeDropConfig.SetExtendedLogging, UpgradeDropConfig.ExtendedLogging);
		UpgradeDropConfig.LogDetailed("Configure menu section spacing applied (30 px).");
		return false;
	}

	private static void AddSectionSpacer(REPOPopupPage page)
	{
		page.AddElementToScrollView(parent => MenuAPI.CreateREPOSpacer(parent, size: new Vector2(0f, 30f)).rectTransform);
	}

	private static void AddHeader(REPOPopupPage page, string text)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		page.AddElementToScrollView((ScrollViewBuilderDelegate)((Transform parent) => (RectTransform)((Component)MenuAPI.CreateREPOLabel(text, parent, default(Vector2))).transform), 0f, 4f);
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
		AddSectionSpacer(page);
	}

	private static void AddToggle(REPOPopupPage page, string text, Action<bool> onToggle, bool value)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		page.AddElementToScrollView((ScrollViewBuilderDelegate)delegate(Transform parent)
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			string text2 = text;
			Action<bool> action = onToggle;
			bool flag = value;
			return (RectTransform)((Component)MenuAPI.CreateREPOToggle(text2, action, parent, default(Vector2), "ON", "OFF", flag)).transform;
		}, 0f, 2f);
	}
}
