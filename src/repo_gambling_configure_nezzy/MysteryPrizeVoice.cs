using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace repo_gambling_configure_nezzy;

internal static class MysteryPrizeVoice
{
    private static readonly System.Random VoiceRandom = new();
    private static readonly FieldInfo IsLocalField = AccessTools.Field(typeof(PlayerAvatar), "isLocal");

    internal static bool IsLocalSpinner(PlayerAvatar avatar)
    {
        return avatar != null && (!SemiFunc.IsMultiplayer() || IsLocalField.GetValue(avatar) is true);
    }

    internal static void QueueRandom(PlayerAvatar avatar, string outcome, string[] lines, Color color)
    {
        if (!IsLocalSpinner(avatar))
            return;

        string line = lines[VoiceRandom.Next(lines.Length)];
        if (TryQueue(line, color))
            RepoGamblingConfigurePlugin.Logger.LogInfo($"Mystery Prize {outcome} voice queued: {line}");
    }

    internal static bool TryQueue(string line, Color color)
    {
        ChatManager chat = ChatManager.instance;
        if (chat == null)
            return false;

        try
        {
            chat.PossessChatScheduleStart(-1);
            chat.PossessChat(ChatManager.PossessChatID.None, line, 2f, color);
            chat.PossessChatScheduleEnd();
            return true;
        }
        catch (Exception error)
        {
            RepoGamblingConfigurePlugin.Logger.LogWarning($"Failed to queue Mystery Prize voice line: {error}");
            return false;
        }
    }
}
