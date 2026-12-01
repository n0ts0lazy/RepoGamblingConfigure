using System;
using System.Reflection;
using HarmonyLib;
using REPOGambling;
using UnityEngine;
using Random = UnityEngine.Random;

namespace repo_gambling_configure_nezzy;

internal static class UpgradeAnnouncePatch
{
    private static readonly Action<int, PlayerAvatar> AnnounceOriginal =
        AccessTools.MethodDelegate<Action<int, PlayerAvatar>>(
            AccessTools.Method(typeof(EnvironmentPlacementPatch), "UpgradeAnnounce"));

    private static readonly FieldInfo IsDisabledField = AccessTools.Field(typeof(PlayerAvatar), "isDisabled");

    internal static void Announce(int index, PlayerAvatar avatar)
    {
        if (index < 8)
        {
            AnnounceOriginal(index, avatar);
            return;
        }

        if (avatar == null || IsDisabledField.GetValue(avatar) is true || index >= UpgradeDropConfig.Upgrades.Count)
            return;

        ChatManager chat = ChatManager.instance;
        if (chat == null)
            return;

        try
        {
            string lead = Random.value > 0.5f ? "Upgraded" : "Just what I wanted, a";
            chat.PossessChatScheduleStart(-1);
            chat.PossessChat((ChatManager.PossessChatID)1,
                lead + " " + UpgradeDropConfig.Upgrades[index].Label,
                2f, Color.blue, 0f, false, 2, null, null);
            chat.PossessChatScheduleEnd();
        }
        catch (Exception error)
        {
            RepoGamblingConfigurePlugin.Logger.LogWarning($"Failed to show upgrade announcement: {error}");
        }
    }
}
