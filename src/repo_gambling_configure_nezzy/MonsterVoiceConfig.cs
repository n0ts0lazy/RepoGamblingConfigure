using System;
using System.Collections.Generic;
using BepInEx.Configuration;

namespace repo_gambling_configure_nezzy;

internal static class MonsterVoiceConfig
{
    private const string DefaultLine = "Something is coming";
    private static readonly string[] MonsterNames =
    {
        "Animal", "Apex Predator", "Banger", "Bella", "Birthday Boy", "Bowtie",
        "Chef", "Cleanup Crew", "Clown", "Elsa", "Gambit", "Gnome", "Headgrab",
        "Headman", "Heart Hugger", "Hidden", "Huntsman", "Loom", "Mentalist",
        "Oogly", "Peeper", "Pony", "Reaper", "Robe", "Rugrat", "Shadow Child",
        "Spewer", "Tick", "Trudge", "Upscream"
    };

    private static readonly Dictionary<string, ConfigEntry<string>> Lines = new(StringComparer.Ordinal);
    private static ConfigFile config;
    private static ConfigEntry<bool> useCustomLines;

    internal static ConfigEntry<bool> UseCustomLines => useCustomLines;

    internal static void Bind(ConfigFile file)
    {
        config = file;
        useCustomLines = file.Bind("QOL", "Use Custom Monster Lines", false,
            "Use the voice lines under [Monster Voice Lines] when a Mystery Prize spawns a monster.");
        foreach (string name in MonsterNames)
            BindLine(name);
    }

    internal static void SetUseCustomLines(bool enabled)
    {
        useCustomLines.Value = enabled;
    }

    internal static string GetLine(string monsterName)
    {
        if (string.IsNullOrWhiteSpace(monsterName) || monsterName.IndexOfAny(new[] { '=', '\r', '\n', '\t', '[', ']' }) >= 0)
            return DefaultLine;

        // Match the installed game's English HUD names for these two prefabs.
        string displayName = monsterName switch
        {
            "Snatcher" => "Pony",
            "Virus" => "Mentalist",
            _ => monsterName
        };
        string line = BindLine(displayName).ActiveValue();
        return UseCustomLines.ActiveValue() && !string.IsNullOrWhiteSpace(line) ? line.Trim() : DefaultLine;
    }

    private static ConfigEntry<string> BindLine(string monsterName)
    {
        if (!Lines.TryGetValue(monsterName, out ConfigEntry<string> entry))
        {
            entry = config.Bind("Monster Voice Lines", monsterName, string.Empty,
                "Voice line for this monster. Blank uses the default warning.");
            Lines.Add(monsterName, entry);
        }

        return entry;
    }
}
