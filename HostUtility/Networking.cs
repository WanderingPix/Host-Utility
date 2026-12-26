using System.Collections.Generic;
using HostUtility.Components;
using HostUtility.GameSettings;
using HostUtility.GameSettings.OptionTypes;
using HostUtility.Utilities;
using Hazel;

namespace HostUtility;

public static class Networking
{
    private static PlayerControl FindPlayer(byte id)
    {
        foreach (var p in PlayerControl.AllPlayerControls)
            if (p != null && p.Data != null && p.Data.PlayerId == id) return p;
        return null;
    }

    public static void RpcPromotePlayer(PlayerControl player, Permissions level, bool shouldNotify = true)
    {
        if (!AmongUsClient.Instance.AmHost || player == null) return;

        var w = AmongUsClient.Instance.StartRpcImmediately(
            PlayerControl.LocalPlayer.NetId, 104, SendOption.Reliable, -1);
        w.Write(player.Data.PlayerId);
        w.Write((uint)level);
        w.Write(shouldNotify);
        AmongUsClient.Instance.FinishRpcImmediately(w);
        TrackingDataBehaviour.Get(player)?.SetPermissions(level);
    }

    public static void HandlePromotePlayer(PlayerControl sender, MessageReader reader)
    {
        var targetId = reader.ReadByte();
        var level = (Permissions)reader.ReadUInt32();
        bool shouldNotify = reader.ReadBoolean();
        if (sender.OwnerId != AmongUsClient.Instance.HostId) return;

        TrackingDataBehaviour.Get(FindPlayer(targetId))?.SetPermissions(level, shouldNotify);
    }

    public static void CmdKickPlayer(int clientId, bool ban)
    {
        var w = AmongUsClient.Instance.StartRpcImmediately(
            PlayerControl.LocalPlayer.NetId, 102, SendOption.Reliable, AmongUsClient.Instance.HostId);
        w.Write(clientId);
        w.Write(ban);
        AmongUsClient.Instance.FinishRpcImmediately(w);
    }

    public static void HandleKickPlayer(PlayerControl source, MessageReader reader)
    {
        var clientId = reader.ReadInt32();
        var ban = reader.ReadBoolean();

        var client = AmongUsClient.Instance;
        if (!client.AmHost) return;
        if (!source.IsModerator()) return;
        if (clientId == client.HostId) return;
        if (client.GetClient(clientId) == null) return;

        client.KickPlayer(clientId, ban);
    }

    public static void CmdSyncSettings()
    {
        var w = AmongUsClient.Instance.StartRpcImmediately(
            PlayerControl.LocalPlayer.NetId, 106, SendOption.Reliable, AmongUsClient.Instance.HostId);
        GameManager.Instance.LogicOptions.Serialize(w);
        AmongUsClient.Instance.FinishRpcImmediately(w);
    }

    public static void HandleSyncSettings(PlayerControl source, MessageReader reader)
    {
        if (TrackingDataBehaviour.Local.permissions != Permissions.Host) return;
        if (!source.CanModifySettings(out _)) return;

        var logic = GameManager.Instance?.LogicOptions;
        var optionsManager = GameOptionsManager.Instance;
        if (logic == null || optionsManager == null) return;

        HostUtilityPlugin.Instance.Log.LogInfo($"[106] from {source.PlayerId}");
        logic.Deserialize(reader);
        optionsManager.GameHostOptions = optionsManager.CurrentGameOptions;
        logic.SyncOptions();
        HostUtilityPlugin.Instance.Log.LogInfo("DING DING DING!!! SYNCED!!!");
    }

    public static void CmdSetModdedOption(ModdedOption opt, string value)
    {
        int index = GameSettingsManager.Options.IndexOf(opt);
        if (index < 0) return;

        var w = AmongUsClient.Instance.StartRpcImmediately(
            PlayerControl.LocalPlayer.NetId, 107, SendOption.Reliable, AmongUsClient.Instance.HostId);
        w.Write(HostUtilityPlugin.Version);
        w.Write((byte)index);
        w.Write(value);
        AmongUsClient.Instance.FinishRpcImmediately(w);
    }

    public static void HandleSetModdedOption(PlayerControl source, MessageReader reader)
    {
        if (!AmongUsClient.Instance.AmHost || !source.CanModifySettings(out _)) return;
        if (reader.ReadString() != HostUtilityPlugin.Version) return;

        int index = reader.ReadByte();
        if (index >= GameSettingsManager.Options.Count) return;

        var opt = GameSettingsManager.Options[index];
        var value = reader.ReadString();
        opt.SetSerialized(value);
        HudManager.Instance.Notifier.AddMessage($"{opt.Name}: <b>{value}</b>");
    }

    public static void RpcSyncModdedOptions(IReadOnlyList<ModdedOption> options, int targetId = -1, bool notify = true)
    {
        if (!AmongUsClient.Instance.AmHost) return;

        var w = AmongUsClient.Instance.StartRpcImmediately(
            PlayerControl.LocalPlayer.NetId, 108, SendOption.Reliable, targetId);
        w.Write(HostUtilityPlugin.Version);
        w.Write(notify);
        w.WritePacked(options.Count);
        foreach (var opt in options)
        {
            w.Write((byte)GameSettingsManager.Options.IndexOf(opt));
            w.Write(opt.Serialize());
        }
        AmongUsClient.Instance.FinishRpcImmediately(w);
    }

    public static void HandleSyncModdedOptions(PlayerControl source, MessageReader reader)
    {
        if (source.OwnerId != AmongUsClient.Instance.HostId) return;
        if (reader.ReadString() != HostUtilityPlugin.Version) return;

        bool notify = reader.ReadBoolean();
        int count = reader.ReadPackedInt32();
        for (int i = 0; i < count; i++)
        {
            int index = reader.ReadByte();
            var value = reader.ReadString();
            if (index >= GameSettingsManager.Options.Count) continue;

            var opt = GameSettingsManager.Options[index];
            if (opt.Receive(value) && notify)
                HudManager.Instance.Notifier.AddMessage($"{opt.Name}: <b>{value}</b>");
        }
    }
}
