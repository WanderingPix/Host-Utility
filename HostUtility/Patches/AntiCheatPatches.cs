using System.Collections.Generic;
using HarmonyLib;
using HostUtility.Components;
using InnerNet;
using Hazel;
using HostUtility.GameSettings;
using UnityEngine;

namespace HostUtility.Patches;

[HarmonyPatch]
public class AntiCheatPatch
{
    [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.MurderPlayer))]
    [HarmonyPostfix]
    public static void PlayerControl_MurderPlayer_Postfix(PlayerControl __instance)
    {
        if (TrackingDataBehaviour.Local.permissions != Permissions.Host) return;
        if (!SettingTabSingleton<AnticheatTab>.Instance.RestrictMurderRPC.Value) return;
        var trackingData = __instance.GetComponent<TrackingDataBehaviour>();
        if (trackingData.timeSinceLastMurder < 0.25f)
        {
            AmongUsClient.Instance.KickWithReason(__instance.Data.ClientId, "Spamming murder player RPC", true);
        }
        else trackingData.timeSinceLastMurder = 0;
        if (LobbyBehaviour.Instance) AmongUsClient.Instance.KickWithReason(__instance.Data.ClientId, "Attempting to murder player in lobby", true);
    }
    
    [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.SetColor))]
    [HarmonyPostfix]
    public static void PlayerControl_SetColor_Postfix(PlayerControl __instance)
    {
        if (TrackingDataBehaviour.Local.permissions != Permissions.Host) return;
        if (!SettingTabSingleton<AnticheatTab>.Instance.RestrictSetColorRPC.Value) return;
        var trackingData = __instance.GetComponent<TrackingDataBehaviour>();
        if (trackingData.timeSinceLastSetColor < 0.25f)
        {
            AmongUsClient.Instance.KickWithReason(__instance.Data.ClientId, "Spamming set color RPC", true);
        }
        else trackingData.timeSinceLastSetColor = 0;
    }
    
    //[HarmonyPatch(typeof(ShipStatus), nameof(ShipStatus.UpdateSystem))]
    //[HarmonyPostfix]
    //public static void ShipStatus_UpdateSystem_Postfix(ShipStatus __instance, ref SystemTypes systemType, ref PlayerControl player, ref byte amount)
    //{
    //    if (TrackingDataBehaviour.Local.permissions != Permissions.Host) return;
    //    var trackingData = player.GetComponent<TrackingDataBehaviour>();
    //    if (trackingData.timeSinceLastUpdateSystem < 0.25f)
    //    {
    //        AmongUsClient.Instance.KickWithReason(player.Data.ClientId, "Spamming update system RPC", "", true);
    //    }
    //    else trackingData.timeSinceLastUpdateSystem = 0;
    //}

    [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.ReportDeadBody))]
    [HarmonyPrefix]
    public static bool PlayerControl_ReportDeadBody_Prefix(PlayerControl __instance)
    {
        var amongUsClient = AmongUsClient.Instance;
        if (TrackingDataBehaviour.Local.permissions != Permissions.Host) return true;
        if (!SettingTabSingleton<AnticheatTab>.Instance.RestrictMeetingRPC.Value) return true;
        
        bool isCheating = false;
        string reason = "";
        if (LobbyBehaviour.Instance)
        {
            isCheating = true;
            reason = "Attempting to call meeting in lobby";
        }
        else if (amongUsClient.GameState == InnerNetClient.GameStates.Started)
        {
            if (MeetingHud.Instance) return false;

            if (GameManager.Instance.IsHideAndSeek())
            {
                isCheating = true;
                reason = "Attempting to call meeting in HnS";
            }

            if (!GameManager.Instance.GameHasStarted)
            {
                isCheating = true;
                reason = "Attempting to call meeting while loading";
            }
        }

        if (isCheating)
        {
            amongUsClient.KickWithReason(__instance.Data.ClientId, reason, true);
        }
        return !isCheating;
    }
    
    private static Dictionary<byte, byte> Cleaners = new();
    [HarmonyPatch(typeof(VentilationSystem), nameof(VentilationSystem.UpdateSystem))]
    [HarmonyPrefix]
    public static bool VentilationSystem_UpdateSystem_Prefix(PlayerControl player, MessageReader msgReader)
    {
        if (TrackingDataBehaviour.Local.permissions != Permissions.Host) return true;
        if (!SettingTabSingleton<AnticheatTab>.Instance.RestrictVentSystem.Value) return true;

        int start = msgReader.Position;
        msgReader.ReadUInt16();
        var op = (VentilationSystem.Operation)msgReader.ReadByte();
        byte ventId = msgReader.ReadByte();
        msgReader.Position = start;

        bool exists = false;
        foreach (var vent in ShipStatus.Instance.AllVents)
        {
            if (vent.Id == ventId) exists = true;
        }

        switch (op)
        {
            case VentilationSystem.Operation.Enter:
            case VentilationSystem.Operation.Move:
                if (!exists)
                {
                    AmongUsClient.Instance.KickWithReason(player.Data.ClientId, "Entering a nonexistent vent", true);
                    return false;
                }
                return !player.Data.IsDead && player.Data.Role.CanVent;
            case VentilationSystem.Operation.StartCleaning:
                Cleaners[player.PlayerId] = ventId;
                return true;
            case VentilationSystem.Operation.StopCleaning:
                Cleaners.Remove(player.PlayerId);
                return true;
            case VentilationSystem.Operation.BootImpostors:
                return Cleaners.TryGetValue(player.PlayerId, out var cleaning) && cleaning == ventId;
            default:
                return true;
        }
    }

    [HarmonyPatch(typeof(SabotageSystemType), nameof(SabotageSystemType.UpdateSystem))]
    [HarmonyPrefix]
    public static bool SabotageSystemType_UpdateSystem_Prefix(PlayerControl player)
    {
        if (TrackingDataBehaviour.Local.permissions != Permissions.Host) return true;
        if (!SettingTabSingleton<AnticheatTab>.Instance.RestrictSabotageRPC.Value) return true;

        return !GameManager.Instance.IsHideAndSeek() && RoleManager.IsImpostorRole(player.Data.RoleType);
    }

    private static Dictionary<SystemTypes, float> LastDoorClose = new();
    private const float DoorCloseInterval = 25f;
    [HarmonyPatch(typeof(ShipStatus), nameof(ShipStatus.CloseDoorsOfType))]
    [HarmonyPrefix]
    public static bool ShipStatus_CloseDoorsOfType_Prefix(SystemTypes room)
    {
        if (TrackingDataBehaviour.Local.permissions != Permissions.Host) return true;
        if (!SettingTabSingleton<AnticheatTab>.Instance.RestrictDoorRPC.Value) return true;

        if (GameManager.Instance.IsHideAndSeek() || MeetingHud.Instance) return false;

        if (LastDoorClose.TryGetValue(room, out var last) && Time.time - last < DoorCloseInterval) return false;

        LastDoorClose[room] = Time.time;
        return true;
    }

    private static Dictionary<PlayerControl, float> MessageCooldowns = new Dictionary<PlayerControl, float>();
    [HarmonyPatch(typeof(ChatController), nameof(ChatController.AddChat))]
    [HarmonyPostfix]
    public static void ChatController_AddChat_Postfix(ChatController __instance, ref PlayerControl sourcePlayer)
    {
        if (TrackingDataBehaviour.Local.permissions != Permissions.Host) return;
        if (!SettingTabSingleton<AnticheatTab>.Instance.EnforceMessageCooldowns.Value) return;
        if (!MessageCooldowns.TryGetValue(sourcePlayer, out var cooldown))
        {
            MessageCooldowns.Add(sourcePlayer, 0);
        }
        else if (cooldown > 0f)
        {
            AmongUsClient.Instance.KickWithReason(sourcePlayer.Data.ClientId, "Bypassing message cooldowns", true);
        }
    }

    private static Dictionary<byte, string> CheatRpcDictionary = new()
    {
        { 202, "SlopMenuCrew" },
        { 201, "SlopMenuCrew" },
        { 121, "ChocooMenu" },
        { 250, "KillNetwork" },
        { 101, "SickoMenu" },
        { 164, "SickoMenu" },
        { 85, "AmongUsMenu" }
    };
    
    [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.HandleRpc))]
    [HarmonyPostfix]
    public static void PlayerControl_HandleRpc_Prefix(PlayerControl __instance, ref byte callId, ref MessageReader reader)
    {
        if (TrackingDataBehaviour.Local.permissions != Permissions.Host) return;
        if (!SettingTabSingleton<AnticheatTab>.Instance.CheckCheatRPCs.Value) return;
        foreach (byte cheatCallId in CheatRpcDictionary.Keys)
        {
            if (callId == cheatCallId)
            {
                if (CheatRpcDictionary.TryGetValue(cheatCallId, out string cheatName)) AmongUsClient.Instance.KickWithReason(__instance.Data.ClientId, "using " + cheatName, "", true);
                return;
            }
        }
    }

    [HarmonyPatch(typeof(ChatController), nameof(ChatController.Update))]
    [HarmonyPostfix]
    public static void ChatController_Update_Postfix()
    {
        var newCooldowns = new Dictionary<PlayerControl, float>();
        foreach (var data in MessageCooldowns)
        {
            if (data.Key == null) continue;
            newCooldowns.Add(data.Key, data.Value - Time.deltaTime);
        }
        MessageCooldowns = newCooldowns;
    }
}
