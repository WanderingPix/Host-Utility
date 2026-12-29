using System.Collections.Generic;
using HostUtility.GameSettings.OptionTypes;
using HostUtility.Components;
using UnityEngine;

namespace HostUtility.GameSettings;

public class AnticheatTab : GameSettingsTab
{
    public override string Name => "Anticheat";
    public override List<OptionGroup> OptionGroups => [
        new OptionGroup()
        {
            Name = "Anti-Cheat",
            Options = [
                CheckCheatRPCs,
                RestrictMurderRPC,
                RestrictSetColorRPC,
                RestrictMeetingRPC,
                RestrictVentSystem,
                RestrictSabotageRPC,
                RestrictDoorRPC,
                EnforceMessageCooldowns,
                StopLobbyCrashes,
                AntiNoClip
            ]
        }
    ];
    public ModdedBoolOption RestrictMurderRPC = 
        new ModdedBoolOption("Restrict Murder RPC", false);
    public ModdedBoolOption RestrictSetColorRPC = 
        new ModdedBoolOption("Restrict SetColor RPC", false);
    public ModdedBoolOption RestrictMeetingRPC = 
        new ModdedBoolOption("Restrict Meeting RPC", true);
    public ModdedBoolOption RestrictVentSystem = 
        new ModdedBoolOption("Restrict Vent System", true);
    public ModdedBoolOption RestrictSabotageRPC = 
        new ModdedBoolOption("Restrict Sabotage RPC", true);
    public ModdedBoolOption RestrictDoorRPC = 
        new ModdedBoolOption("Restrict Door RPC", true);
    public ModdedBoolOption CheckCheatRPCs = 
        new ModdedBoolOption("Check For Known Cheats", true);
    public ModdedBoolOption EnforceMessageCooldowns = 
        new ModdedBoolOption("Enforce Message Cooldowns", false);
    public ModdedBoolOption StopLobbyCrashes = 
        new ModdedBoolOption("Stop Lobby Crashes", true);
    public ModdedBoolOption AntiNoClip = 
        new ModdedBoolOption("Restrict Clipping Through Walls", false)
        {
            OnValueChanged = value =>
            {
                foreach (var behaviour in AntiNoclipBehaviour.All)
                {
                    behaviour.enabled = value;
                }
            }
        };
}
