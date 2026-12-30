using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Hazel;
using HostUtility.CustomGameModes;
using HostUtility.Components;

namespace HostUtility.Patches;

[HarmonyPatch]
public static class GameModePatches
{
    private static int roundIndex;

    public static bool IsCustomMode()
    {
        return GameModeManager.ActiveMode != null
            && TrackingDataBehaviour.Local.permissions == Permissions.Host
            && GameModeManager.ActiveMode.TargetMode == GameOptionsManager.Instance.CurrentGameOptions.GameMode;
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(RoleManager), nameof(RoleManager.SelectRoles))]
    public static bool SelectRolesPrefix()
    {
        if (!IsCustomMode()) return true;

        GameModeManager.ActiveMode.AssignRoles();
        return false;
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(IntroCutscene), nameof(IntroCutscene.OnDestroy))]
    public static void IntroEndPostfix()
    {
        roundIndex = 0;
        if (IsCustomMode()) GameModeManager.ActiveMode.OnRoundStart(roundIndex);
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.FixedUpdate))]
    public static void FixedUpdatePostfix(PlayerControl __instance)
    {
        if (!__instance.AmOwner || !GameManager.Instance || !GameManager.Instance.GameHasStarted) return;

        if (IsCustomMode()) GameModeManager.ActiveMode.FixedUpdate();
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.CheckMurder))]
    public static bool CheckMurderPrefix(PlayerControl __instance, PlayerControl target)
    {
        if (!IsCustomMode() || GameModeManager.ActiveMode.OnMurder(__instance, target)) return true;

        __instance.RpcMurderPlayer(target, false);
        return false;
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.Die))]
    public static void DiePostfix(PlayerControl __instance, DeathReason reason)
    {
        if (IsCustomMode()) GameModeManager.ActiveMode.OnDeath(__instance, reason);
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(SabotageSystemType), nameof(SabotageSystemType.UpdateSystem))]
    public static bool SabotagePrefix(PlayerControl player, MessageReader msgReader)
    {
        if (!IsCustomMode()) return true;

        var position = msgReader.Position;
        var system = (SystemTypes)msgReader.ReadByte();
        msgReader.Position = position;

        return GameModeManager.ActiveMode.CanSabotage(player, system);
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(MeetingHud), nameof(MeetingHud.Start))]
    public static void MeetingStartPostfix()
    {
        if (IsCustomMode()) GameModeManager.ActiveMode.OnMeetingStart();
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(ExileController), nameof(ExileController.ReEnableGameplay))]
    public static void MeetingEndPostfix()
    {
        roundIndex++;

        if (!IsCustomMode()) return;

        GameModeManager.ActiveMode.OnMeetingEnd();
        GameModeManager.ActiveMode.OnRoundStart(roundIndex);
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.ReportDeadBody))]
    public static bool ReportDeadBodyPrefix(PlayerControl __instance, NetworkedPlayerInfo target)
    {
        return !IsCustomMode() || GameModeManager.ActiveMode.CanStartMeeting(__instance, target);
    }
}

[HarmonyPatch]
public static class GameModeEndPatches
{
    [HarmonyTargetMethods]
    public static IEnumerable<MethodBase> TargetMethods()
    {
        yield return AccessTools.Method(typeof(LogicGameFlowNormal), nameof(LogicGameFlowNormal.CheckEndCriteria));
        yield return AccessTools.Method(typeof(LogicGameFlowHnS), nameof(LogicGameFlowHnS.CheckEndCriteria));
    }

    [HarmonyPrefix]
    public static bool Prefix()
    {
        return !GameModePatches.IsCustomMode() || GameModeManager.ActiveMode.CheckGameEnd();
    }
}
