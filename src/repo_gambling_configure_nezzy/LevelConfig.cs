using System;
using System.Collections.Generic;
using BepInEx.Configuration;
using HarmonyLib;

namespace repo_gambling_configure_nezzy;

[HarmonyPatch(typeof(LevelGenerator), "Start")]
internal static class LevelConfig
{
    private static ConfigFile config;
    private static Dictionary<ConfigDefinition, object> activeValues = new();

    internal static int Revision { get; private set; }

    internal static void Initialize(ConfigFile file)
    {
        config = file;
        Capture();
    }

    internal static T ActiveValue<T>(this ConfigEntry<T> entry)
    {
        // A modded monster may be discovered during play. Its newly bound line
        // stays at the default until the next level loads.
        return activeValues.TryGetValue(entry.Definition, out object value)
            ? (T)value
            : (T)entry.DefaultValue;
    }

    [HarmonyPrefix]
    [HarmonyPriority(Priority.First)]
    private static void ApplyForLevel()
    {
        if (config == null)
            return;

        try
        {
            ReloadAndCapture();
            UpgradeDropConfig.LogDetailed("Applied RC settings for this level.");
        }
        catch (Exception error)
        {
            RepoGamblingConfigurePlugin.Logger.LogWarning($"Could not reload the RC config for this level: {error.Message}");
        }
    }

    private static void ReloadAndCapture()
    {
        bool saveOnConfigSet = config.SaveOnConfigSet;
        // Prevent BepInEx from saving the file while it is still reading entries.
        config.SaveOnConfigSet = false;
        try
        {
            config.Reload();
            Capture();
        }
        finally
        {
            config.SaveOnConfigSet = saveOnConfigSet;
        }
    }

    private static void Capture()
    {
        var values = new Dictionary<ConfigDefinition, object>();
        foreach (var entry in config)
            values.Add(entry.Key, entry.Value.BoxedValue);

        activeValues = values;
        Revision++;
    }
}
