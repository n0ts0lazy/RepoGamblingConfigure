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
	private static MethodBase TargetMethod()
	{
		return AccessTools.Method("REPOConfig.ConfigMenu:CreateModEntries", new Type[2]
		{
			typeof(REPOPopupPage),
			typeof(ConfigEntryBase[])
		}, (Type[])null);
	}

	private static bool Prefix(REPOPopupPage modPage, ConfigEntryBase[] configEntryBases)
	{
		if (!Array.Exists(configEntryBases, entry => entry.Definition.Section == "QOL" &&
			entry.Definition.Key == "Remove Player Count Repeat"))
			return true;

		AddHeader(modPage, "QOL");
		AddToggle(modPage, "Remove Player\nCount Repeat", UpgradeDropConfig.SetRemovePlayerCountRepeat, UpgradeDropConfig.RemovePlayerCountRepeat.Value);
		AddToggle(modPage, "Replace Range At\nMax Range Upgrade", UpgradeDropConfig.SetRemoveRangeAtTen, UpgradeDropConfig.RemoveRangeAtTen.Value);
		AddToggle(modPage, "Try To Spawn Shop\nSecret (Host Controlled)", UpgradeDropConfig.SetTrySpawnShopSecret, UpgradeDropConfig.TrySpawnShopSecret.Value);
		AddToggle(modPage, "Include Death in\nMystery Prize", UpgradeDropConfig.SetIncludeMysteryDeath, UpgradeDropConfig.IncludeMysteryDeath.Value);
		AddToggle(modPage, "Include Random Monster\nin Mystery Prize", UpgradeDropConfig.SetIncludeMysteryMonster, UpgradeDropConfig.IncludeMysteryMonster.Value);
		AddToggle(modPage, "Use Full Mystery Shop Pool\n(Host Controlled)", UpgradeDropConfig.SetUseFullMysteryShopPool, UpgradeDropConfig.UseFullMysteryShopPool.Value);
		AddToggle(modPage, "Use Custom Monster Lines\n(Edit text in config)", MonsterVoiceConfig.SetUseCustomLines, MonsterVoiceConfig.UseCustomLines.Value);
		AddToggle(modPage, "Scale Wheel Price & Payouts\n(Host Controlled)", UpgradeDropConfig.SetScaleWheelPrice, UpgradeDropConfig.ScaleWheelPrice.Value);
		modPage.AddElementToScrollView(parent => MenuAPI.CreateREPOSlider(
			"Wheel Price & Payout Multiplier",
			"Host controlled. Scales spin cost, cash prizes, and the extra Lose penalty.",
			UpgradeDropConfig.SetWheelPriceMultiplier,
			parent, min: 1, max: 30, defaultValue: UpgradeDropConfig.WheelPriceMultiplier.Value, prefix: "×").rectTransform, 0f, 2f);
		modPage.AddElementToScrollView(parent => MenuAPI.CreateREPOSlider(
			"Shop Secret Spawn Chance",
			"Host controlled. Chance to add a second dead end.",
			UpgradeDropConfig.SetShopSecretSpawnChance,
			parent, min: 0f, max: 1f, precision: 2, defaultValue: UpgradeDropConfig.ShopSecretSpawnChance.Value).rectTransform, 0f, 2f);
		AddSectionSpacer(modPage);
		AddUpgrades(modPage, "Yellow Upgrade");
		AddUpgrades(modPage, "Orange Upgrade");
		AddUpgrades(modPage, "Blue Upgrade");
		AddUpgrades(modPage, "Green Upgrade");
		AddUpgrades(modPage, "Death");
		AddUpgrades(modPage, "Custom");
		AddHeader(modPage, "Mystery Shop Item Reward");
		foreach (ConfigEntry<bool> setting in MysteryShopRewardConfig.GroupSettings)
		{
			AddToggle(modPage, setting.Definition.Key, enabled => setting.Value = enabled, setting.Value);
		}
		AddSectionSpacer(modPage);
		AddHeader(modPage, "Developer");
		AddToggle(modPage, "Extended Logging", UpgradeDropConfig.SetExtendedLogging, UpgradeDropConfig.ExtendedLogging.Value);
		UpgradeDropConfig.LogDetailed("Configure menu section spacing applied (30 px).");
		return false;
	}

	private static void AddSectionSpacer(REPOPopupPage page)
	{
		page.AddElementToScrollView(parent => MenuAPI.CreateREPOSpacer(parent, size: new Vector2(0f, 30f)).rectTransform);
	}

	private static void AddHeader(REPOPopupPage page, string text)
	{
		page.AddElementToScrollView(parent =>
			(RectTransform)MenuAPI.CreateREPOLabel(text, parent).transform, 0f, 4f);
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
				}, UpgradeDropConfig.IsSelected(index));
			}
		}
		AddSectionSpacer(page);
	}

	private static void AddToggle(REPOPopupPage page, string text, Action<bool> onToggle, bool value)
	{
		page.AddElementToScrollView(parent =>
			(RectTransform)MenuAPI.CreateREPOToggle(text, onToggle, parent, default, "ON", "OFF", value).transform, 0f, 2f);
	}
}
