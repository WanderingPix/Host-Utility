using HarmonyLib;
using HostUtility.Components;
using InnerNet;
using HostUtility.GameSettings;

namespace HostUtility.Patches;

[HarmonyPatch]
public static class AutoStartPatches
{
    [HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.OnPlayerJoined))]
    [HarmonyPostfix]
    public static void OnPlayerJoined_Postfix([HarmonyArgument(0)] ClientData client)
    {
        var tab = SettingTabSingleton<AdvancedTab>.Instance;
        if (!tab.AutoStartEnabled.Value) return;
        if (TrackingDataBehaviour.Local.permissions != Permissions.Host) return;

        var startManager = GameStartManager.Instance;
        if (!startManager) return;
        if (startManager.startState != GameStartManager.StartingStates.NotStarting) return;

        var minPlayers = tab.AutoStartPlayerCount.Value;
        if (AmongUsClient.Instance.allClients.Count < minPlayers) return;

        startManager.StartButton.ReceiveClickUp();
    }
}
