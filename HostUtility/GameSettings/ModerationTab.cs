using System.Collections.Generic;
using HostUtility.BanListAPI;
using HostUtility.GameSettings.OptionTypes;
using HostUtility.Components;
using UnityEngine;

namespace HostUtility.GameSettings;

public class ModerationTab : GameSettingsTab
{
    public override string Name => "Moderation";
    public override List<OptionGroup> OptionGroups => [
        new OptionGroup()
        {
            Name = "Join Conditions",
            Options = [
                PlayerLevelCap,
                AllowOverLeveled
            ]
        },
        new OptionGroup()
        {
            Name = "Filters",
            Options = [
                BanInappropriateNames,
                BanInappropriateMessages,
                DontSayStartYouLittleShit,
                KickSuspectedBots
            ]
        },
        new OptionGroup()
        {
            Name = "Toxic Behaviours",
            Options = [
                DisableR1ButtonPresses
            ]
        },
        new OptionGroup()
        {
            Name = "Inactivity",
            Options = [
                AntiAfkEnabled,
                AfkMaxTime
            ]
        }
    ];

    public override void CreateSettings(GameOptionsMenu gameOptionsMenu, Transform parentTransform, out float y)
    {
        base.CreateSettings(gameOptionsMenu, parentTransform, out y);
        foreach (var banList in BanListManager.Providers)
        {
            var options = banList.Options;
            if (!options.Contains(banList.IsEnabled)) options.Add(banList.IsEnabled);
            var group = new OptionGroup()
            {
                Name = banList.Name + " Ban List",
                Options = options
            };
            group.Create(gameOptionsMenu, parentTransform, ref y);
        }
    }

    public ModdedBoolOption DisableR1ButtonPresses = new ModdedBoolOption("Disable R1 Button Presses", false);
    public ModdedBoolOption AllowOverLeveled = new ModdedBoolOption("Allow level 100+ players", true);
    public ModdedBoolOption BanInappropriateNames = new ModdedBoolOption("Ban Inappropriate Names", false);
    public ModdedBoolOption BanInappropriateMessages = new ModdedBoolOption("Ban Inappropriate Messages", false);
    public ModdedBoolOption KickSuspectedBots = new ModdedBoolOption("Kick Suspected Bots", false);
    public ModdedFloatRangeOption PlayerLevelCap = new ModdedFloatRangeOption()
    {
        Name = "Player Level Range",
        Range = new FloatRange(0, 100),
        DefaultValue = new FloatRange(0, 100),
        MinDistance = 5,
        RoundToInt = true
    };
    public ModdedBoolOption DontSayStartYouLittleShit = new ModdedBoolOption("Ban 'Start' Messages", false);
    public ModdedNumberOption AfkMaxTime = new ModdedNumberOption("Max Inactivity Period", 60, 30, 120, 15, "s");
    public ModdedBoolOption AntiAfkEnabled = 
        new ModdedBoolOption("Kick Inactive Players", false)
        {
            OnValueChanged = value =>
            {
                foreach (var behaviour in AntiAfkBehaviour.All)
                {
                    behaviour.enabled = value;
                }
            }
        };
}
