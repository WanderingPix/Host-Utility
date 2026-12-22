using System;
using System.Collections.Generic;
using System.IO;
using BepInEx;

namespace HostUtility;

public static class HostUtilityDirectories
{
    private static string GetDataPath()
    {
        return Path.Combine((OperatingSystem.IsAndroid() || OperatingSystem.IsIOS()
            ? Environment.GetEnvironmentVariable("STAR_DATA_PATH")
            : Paths.GameRootPath)!, "Host Utility");
    }
    public static string RulesetsPath => Path.Combine(GetDataPath(), "Rulesets");
    public static string PresetsPath => Path.Combine(GetDataPath(), "Presets");
    public static string LocalBanListDir => Path.Combine(GetDataPath(), "LocalBanList.json");
    private static List<string> AllDirectories => [
        RulesetsPath,
        PresetsPath
    ];

    public static void InitializeDirectories()
    {
        foreach (var dir in AllDirectories)
        {
            if (dir == null) continue;
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
        }
        if (!File.Exists(LocalBanListDir) ||
            string.IsNullOrWhiteSpace(File.ReadAllText(LocalBanListDir)))
        {
            File.WriteAllText(LocalBanListDir, "[]");
        }
    }
}
