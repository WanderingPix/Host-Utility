using HarmonyLib;
using HostUtility.GameSettings;
using HostUtility.Components;

namespace HostUtility.Patches;

[HarmonyPatch]
public static class MeetingHudPatch
{
    [HarmonyPatch(typeof(MeetingHud), nameof(MeetingHud.Start))]
    [HarmonyPostfix]
    public static void Start_Postfix()
    {
        if (!GameTimerBehaviour.Instance || !AmongUsClient.Instance.AmHost) return;

        int totalSeconds = UnityEngine.Mathf.Max(0, UnityEngine.Mathf.CeilToInt(GameTimerBehaviour.Instance.timeLeft));
        string time = $"{totalSeconds / 60}:{totalSeconds % 60:00}";

        string result = GameTimerOptions.Draw.Value ? "Reaching 0 will lead to a <b>DRAW</b>" : "Reaching 0 will lead to a <b>Crewmate Win</b>";
        PlayerControl.LocalPlayer.RpcSendChat($"◉ Game Timer: {time}\n<size=75%>{result}</size>");
    }
}
