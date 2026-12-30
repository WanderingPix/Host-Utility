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
    private static bool introPending;
    private static bool introShown;

    public static bool IsCustomMode()
    {
        return GameModeManager.ActiveMode != null
            && GameModeManager.ActiveMode.TargetMode == GameOptionsManager.Instance.CurrentGameOptions.GameMode;
    }

    [HarmonyPatch(typeof(RoleManager), nameof(RoleManager.SelectRoles))]
    [HarmonyPrefix]
    public static bool SelectRolesPrefix()
    {
        if (!IsCustomMode()) return true;
        if (TrackingDataBehaviour.Local.permissions != Permissions.Host) return true;

        introPending = true;
        introShown = false;
        GameModeManager.ActiveMode.AssignRoles();
        return false;
    }

    [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.FixedUpdate))]
    [HarmonyPostfix]
    public static void FixedUpdatePostfix(PlayerControl __instance)
    {
        if (!__instance.AmOwner || !GameManager.Instance || !GameManager.Instance.GameHasStarted) return;

        if (!IsCustomMode()) return;

        if (introPending)
        {
            var introDisplayed = HudManager.Instance.IsIntroDisplayed;
            introShown |= introDisplayed;

            if (introShown && !introDisplayed)
            {
                introPending = false;
                roundIndex = 0;
                GameModeManager.ActiveMode.OnRoundStart(roundIndex);
            }
        }

        GameModeManager.ActiveMode.FixedUpdate();
    }

    [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.CheckMurder))]
    [HarmonyPrefix]
    public static bool CheckMurderPrefix(PlayerControl __instance, PlayerControl target)
    {
        if (!IsCustomMode()) return true;

        var allowed = GameModeManager.ActiveMode.OnMurder(__instance, target);
        if (allowed && !GameModeManager.ActiveMode.BypassKillChecks) return true;

        var succeeded = allowed && !__instance.Data.IsDead && !target.Data.IsDead && !target.inVent && !MeetingHud.Instance;
        __instance.isKilling = false;
        __instance.RpcMurderPlayer(target, succeeded);
        return false;
    }

    [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.Die))]
    [HarmonyPostfix]
    public static void DiePostfix(PlayerControl __instance, DeathReason reason)
    {
        if (IsCustomMode()) GameModeManager.ActiveMode.OnDeath(__instance, reason);
    }

    [HarmonyPatch(typeof(SabotageSystemType), nameof(SabotageSystemType.UpdateSystem))]
    [HarmonyPrefix]
    public static bool SabotagePrefix(PlayerControl player, MessageReader msgReader)
    {
        if (!IsCustomMode()) return true;

        var position = msgReader.Position;
        var system = (SystemTypes)msgReader.ReadByte();
        msgReader.Position = position;

        return GameModeManager.ActiveMode.CanSabotage(player, system);
    }

    [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.ReportDeadBody))]
    [HarmonyPrefix]
    public static bool ReportDeadBodyPrefix(PlayerControl __instance, NetworkedPlayerInfo target)
    {
        return !IsCustomMode() || GameModeManager.ActiveMode.CanStartMeeting(__instance, target);
    }

    [HarmonyPatch(typeof(MeetingHud), nameof(MeetingHud.Start))]
    [HarmonyPostfix]
    public static void MeetingStartPostfix()
    {
        if (IsCustomMode()) GameModeManager.ActiveMode.OnMeetingStart();
    }

    [HarmonyPatch(typeof(ExileController), nameof(ExileController.ReEnableGameplay))]
    [HarmonyPostfix]
    public static void MeetingEndPostfix()
    {
        roundIndex++;

        if (!IsCustomMode()) return;

        GameModeManager.ActiveMode.OnMeetingEnd();
        GameModeManager.ActiveMode.OnRoundStart(roundIndex);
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
