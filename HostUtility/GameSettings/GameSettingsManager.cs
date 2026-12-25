using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx.Configuration;
using HostUtility.GameSettings.OptionTypes;
using HostUtility.Utilities;
using HostUtility.BanListAPI;
using HostUtility.Patches;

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
        Options.Clear();
        foreach (var tab in Tabs)
        {
            foreach (var opt in tab.Options) Options.Add(opt);
        }
        foreach (var banList in BanListManager.Providers)
        {
            Options.Add(banList.IsEnabled);
            foreach (var opt in banList.Options) Options.Add(opt);
        }
        foreach (var g in GameSettingsMenuPatch.topMostAddedOptions)
        {
            foreach (var opt in g.Options) Options.Add(opt);
        }
        foreach (var g in GameSettingsMenuPatch.appendedOptions)
        {
            foreach (var opt in g.Options) Options.Add(opt);
        }
    }

    public static string GetSerializedValues()
    {
        var values = Options.Select(o => o.ConfigEntry.GetSerializedValue());
        return string.Join("\n", values.Prepend(HostUtilityPlugin.Version));
    }

    public static void SetValues(string data)
    {
        var lines = data.TrimEnd('\n').Split('\n');

        if (lines[0] != HostUtilityPlugin.Version || lines.Length != Options.Count + 1)
            return;

        for (int i = 0; i < Options.Count; i++)
        {
            var opt = Options[i];
            var value = lines[i + 1];

            if (opt.ConfigEntry.GetSerializedValue() == value)
                continue;

            opt.ConfigEntry.SetSerializedValue(value);
            HudManager.Instance.Notifier.AddMessage($"{opt.Name}: <b>{value}</b>");
        }
    }
}
