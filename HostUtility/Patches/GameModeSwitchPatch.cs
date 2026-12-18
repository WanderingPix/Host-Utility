using AmongUs.GameOptions;
using HarmonyLib;

namespace HostUtility;

[HarmonyPatch]
public static class GameModeSwitchPatch
{
    public static GameModes GameMode;

    [HarmonyPatch(typeof(EndGameManager), nameof(EndGameManager.Start))]
    [HarmonyPostfix]
    public static void OnGameEnd()
    {
        if (GameOptionsManager.Instance.currentGameMode != GameMode)
        {
            GameOptionsManager.Instance.SwitchGameMode(GameMode);
        }
    }

    [HarmonyPatch(typeof(GameOptionsManager), nameof(GameOptionsManager.SwitchGameMode))]
    [HarmonyPostfix]
    public static void SwitchGameMode(GameModes gameMode)
    {
        GameMode = gameMode;
    }
}