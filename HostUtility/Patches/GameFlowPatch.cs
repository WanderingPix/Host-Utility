using HarmonyLib;
using HostUtility.Components;
using HostUtility.GameSettings;

namespace HostUtility.Patches;

[HarmonyPatch(typeof(LogicGameFlowNormal), nameof(LogicGameFlowNormal.CheckEndCriteria))]
static class BlockEndCheckPatch
{
    static bool Prefix()
    {
        if (GameTimerBehaviour.Ending || SettingTabSingleton<AdvancedTab>.Instance.DisableGameEnd.Value) return false;
        return true;
    }
}
