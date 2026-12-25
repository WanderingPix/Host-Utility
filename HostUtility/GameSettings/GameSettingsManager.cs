using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx.Configuration;
using HostUtility.GameSettings.OptionTypes;

namespace HostUtility.GameSettings;

public static class GameSettingsManager
{
    public static List<GameSettingsTab> Tabs = [
        new RulesetsTab(),
        new ModerationTab(),
        new AnticheatTab(),
        new PlayerManagementTab(),
        new AdvancedTab()
    ];

    public static List<ModdedOption> Options = new();

    public static void Initialize()
    {
        foreach (var tab in Tabs)
        {
            foreach (var opt in tab.Options) Options.Add(opt);
        }
    }

    public static string GetSerializedValues()
    {
        string ver = HostUtilityPlugin.Version;
        string s = ver + "\n";
        foreach (var opt in Options) s += opt.ConfigEntry.GetSerializedValue() + "\n";

        return s;
    }

    public static void SetValues(string data)
    {
        int i = 0;
        foreach (var s in Data.Split("\n"))
        {
            if (valIsNotTheSame) HudManager.Instance.Notifier.AddMessage($"{opt.Name}: <b>{s}</b>")
            opt.SetSerializedValue(s);
        }
    }
}