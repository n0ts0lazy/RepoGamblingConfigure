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
	private static readonly MethodInfo? PossessChat = typeof(ChatManager).GetMethods().FirstOrDefault((MethodInfo method) => method.Name == "PossessChat" && method.GetParameters().Length == 8);

	private static bool Prefix(int index, PlayerAvatar avatar)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		if (index < 8)
		{
			return true;
		}
		if ((Object)avatar == (Object)null || avatar.isDisabled || index >= UpgradeDropConfig.Upgrades.Count)
		{
			return false;
		}
		ChatManager instance = ChatManager.instance;
		if ((Object)instance == (Object)null)
		{
			return false;
		}
		if (PossessChat == null)
		{
			return false;
		}
		try
		{
			string text = ((Random.value > 0.5f) ? "Upgraded" : "Just what I wanted, a");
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
			RepoGamblingConfigurePlugin.Logger.LogWarning((object)$"Failed to show upgrade announcement: {arg}");
		}
		return false;
	}
}
