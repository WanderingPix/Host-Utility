using AmongUs.Data;
using HarmonyLib;
using Hazel;
using AmongUs.GameOptions;
using HostUtility.Components;
using HostUtility.GameSettings;
using HostUtility.Utilities;
using UnityEngine;
using TMPro;

namespace HostUtility.Patches;

[HarmonyPatch(typeof(GameStartManager))]
public static class GameStartManagerPatches
{
    public static string CancelText = "Press again to cancel.";
    public static string StartText = "Start";
    [HarmonyPatch(nameof(GameStartManager.Start))]
    [HarmonyPrefix]
    public static void GameStartManager_Start_Prefix(GameStartManager __instance)
    {
        __instance.MinPlayers = 1;
        StartText = __instance.StartButton.buttonText.text;
        __instance.StartButton.OnClick.AddListener(new System.Action(() =>
        {
            if (__instance.StartButton.buttonText.text == CancelText)
            {
                __instance.ResetStartState();
                __instance.StartButton.buttonText.text = StartText;
            }
            else __instance.StartButton.buttonText.text = CancelText;
        }));
    }

    [HarmonyPatch(nameof(GameStartManager.ReallyBegin))]
    [HarmonyPrefix]
    public static bool GameStartManager_ReallyBegin_Prefix(GameStartManager __instance, ref bool neverShow)
    {
        __instance.StartButton.gameObject.SetActive(true);
        __instance.startState = GameStartManager.StartingStates.Countdown;
        __instance.GameSizePopup.SetActive(false);
        if (neverShow)
            DataManager.Player.Onboarding.AlwaysShowMinPlayerWarning = false;
        DataManager.Player.Onboarding.ViewedMinPlayerWarning = true;
        DataManager.Player.Save();
        __instance.StartButtonClient.gameObject.SetActive(false);
        __instance.GameStartTextParent.SetActive(false);
        __instance.countDownTimer = SettingTabSingleton<AdvancedTab>.Instance.GameStartCountdown.Value;
        __instance.startState = GameStartManager.StartingStates.Countdown;
        AmongUsClient.Instance.KickNotJoinedPlayers();
        return false;
    }
    
    [HarmonyPatch(nameof(GameStartManager.BeginGame))]
    [HarmonyPrefix]
    public static bool GameStartManager_Begin_Prefix(GameStartManager __instance)
    {
        if (!PlayerControl.LocalPlayer.CanStartGame(out var sendRequest)) return false;
        if (sendRequest)
        {
            var w = AmongUsClient.Instance.StartRpcImmediately(
                PlayerControl.LocalPlayer.NetId, 103, SendOption.Reliable, AmongUsClient.Instance.HostId);
            AmongUsClient.Instance.FinishRpcImmediately(w);
            return false;
        }
        if (MapRandomizationOptions.Enabled.Value)
        {
            var map = MapRandomizationOptions.GetRandomMap();
            var options = GameOptionsManager.Instance.CurrentGameOptions;

            options.SetByte(ByteOptionNames.MapId, (byte)map);
            GameOptionsManager.Instance.GameHostOptions = options;
            GameManager.Instance.LogicOptions.SyncOptions();
        }
        return true;
    }

    [HarmonyPatch(nameof(GameStartManager.FinallyBegin))]
    [HarmonyPrefix]
    public static void OnGameStart()
    {
        foreach (var icon in PlayerIconsBehaviour.AllIcons)
        {
            icon.gameObject.SetActive(false);
        }
        if (GameManager.Instance.IsNormal() && GameTimerOptions.Enabled.Value)
        {
            var bar = GameObject.Instantiate(GameManagerCreator.Instance.HideAndSeekManagerPrefab.TimerBarPrefab, HudManager.Instance.transform.parent);
            bar.timerBarRenderer.material.SetColor("_Color", Color.red);

            var aspectPosition = bar.gameObject.GetComponent<AspectPosition>();
            aspectPosition.Alignment = AspectPosition.EdgeAlignments.Top;
            aspectPosition.DistanceFromEdge = new Vector3(0, .75f, 0);
            aspectPosition.AdjustPosition();
        
            UnityEngine.Object.Destroy(bar.timeText.GetComponent<TextTranslatorTMP>());
            var label = GameObject.Instantiate(bar.timeText, bar.transform);
            label.transform.position += new Vector3(1.5f, 0, 0);
            label.alignment = TextAlignmentOptions.Right;
            label.text = "GAME TIMER";

            bar.gameObject.AddComponent<GameTimerBehaviour>();
        }
    }
}
