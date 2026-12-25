using HarmonyLib;
using HostUtility.Components;

namespace HostUtility.Patches;

[HarmonyPatch(typeof(LogicGameFlowNormal), nameof(LogicGameFlowNormal.CheckEndCriteria))]
static class BlockEndCheckPatch
{
    static bool Prefix() => !GameTimerBehaviour.Ending;
}
