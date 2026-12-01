using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using REPOGambling;
using UnityEngine;

namespace repo_gambling_configure_nezzy;

[HarmonyPatch(typeof(EnvironmentPlacementPatch), "UpgradeAnnounce")]
internal static class UpgradeAnnouncePatch
{
	private static readonly AccessTools.FieldRef<PlayerAvatar, bool> IsDisabled =
		AccessTools.FieldRefAccess<PlayerAvatar, bool>("isDisabled");

	private static readonly MethodInfo? PossessChat = typeof(ChatManager).GetMethods().FirstOrDefault((MethodInfo method) => method.Name == "PossessChat" && method.GetParameters().Length == 8);

	private static bool Prefix(int index, PlayerAvatar avatar)
	{
		if (index < 8)
		{
			return true;
		}
		if (avatar == null || IsDisabled(avatar) || index >= UpgradeDropConfig.Upgrades.Count)
		{
			return false;
		}
		ChatManager instance = ChatManager.instance;
		if (instance == null)
		{
			return false;
		}
		if (PossessChat == null)
		{
			return false;
		}
		try
		{
			string text = ((UnityEngine.Random.value > 0.5f) ? "Upgraded" : "Just what I wanted, a");
			ParameterInfo[] parameters = PossessChat.GetParameters();
			instance.PossessChatScheduleStart(-1);
			PossessChat.Invoke(instance, new object[8]
			{
				Enum.ToObject(parameters[0].ParameterType, 3),
				text + " " + UpgradeDropConfig.Upgrades[index].Label,
				2f,
				Color.blue,
				0f,
				false,
				0,
				null
			});
			instance.PossessChatScheduleEnd();
		}
		catch (Exception arg)
		{
			RepoGamblingConfigurePlugin.Logger.LogWarning($"Failed to show upgrade announcement: {arg}");
		}
		return false;
	}
}
