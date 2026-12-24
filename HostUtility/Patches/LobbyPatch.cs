using HarmonyLib;
using HostUtility.Components.Usables;
using UnityEngine;

namespace HostUtility.Patches;

[HarmonyPatch]
public static class LobbyBehaviourStartPatch
{
    [HarmonyPatch(typeof(LobbyBehaviour), nameof(LobbyBehaviour.Start))]
    public static void Postfix(LobbyBehaviour __instance)
    {
        var position = new Vector3(0f, -1f, -10f);

        var console = UpAndDownConsole.Create(position);
        console.transform.SetParent(__instance.transform, true);
    }
}
