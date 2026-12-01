using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace repo_gambling_configure_nezzy;

internal static class UpgradeAnnouncePatch
{
	private static readonly FieldInfo IsDisabledField = AccessTools.Field(typeof(PlayerAvatar), "isDisabled") ?? throw new MissingFieldException(typeof(PlayerAvatar).FullName, "isDisabled");

	internal static void Announce(int index, PlayerAvatar avatar)
	{
		if (avatar == null)
		{
			return;
		}
		object value = IsDisabledField.GetValue(avatar);
		if ((value is bool && (bool)value) || index < 0 || index >= UpgradeDropConfig.Upgrades.Count)
		{
			return;
		}
		ChatManager instance = ChatManager.instance;
		if (instance == null)
		{
			return;
		}
		try
		{
			string text = ((UnityEngine.Random.value > 0.5f) ? "Upgraded" : "Just what I wanted, a");
			instance.PossessChatScheduleStart(-1);
			instance.PossessChat(ChatManager.PossessChatID.SelfDestruct, text + " " + UpgradeDropConfig.Upgrades[index].Label, 2f, Color.blue);
			instance.PossessChatScheduleEnd();
			UpgradeDropConfig.LogDetailed("Sunstone upgrade announcement returned successfully.");
		}
		catch (Exception arg)
		{
			RepoGamblingConfigurePlugin.Logger.LogWarning($"Failed to show upgrade announcement: {arg}");
		}
	}
}
