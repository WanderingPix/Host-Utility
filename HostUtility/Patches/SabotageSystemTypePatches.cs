using HarmonyLib;
using Hazel;
using HostUtility.GameSettings;

namespace HostUtility.Patches;

[HarmonyPatch(typeof(SabotageSystemType))]
public class SabotagePatch
{
    [HarmonyPatch(nameof(SabotageSystemType.UpdateSystem))]
    [HarmonyPrefix]
    public static bool UpdateSystemPrefix(PlayerControl player, MessageReader msgReader)
    {
        var system = (SystemTypes)msgReader.ReadByte();
        msgReader.Position--;

        if (player.Data.IsDead && !SabotageOptions.DeadImpostorsSabotage.Value)
        {
            return false;
        }

        return IsEnabled(system);
    }

    private static bool IsEnabled(SystemTypes system)
    {
        return system switch
        {
            SystemTypes.Electrical => SabotageOptions.LightsSab.Value,
            SystemTypes.Comms => SabotageOptions.CommsSab.Value,
            SystemTypes.LifeSupp => SabotageOptions.OxygenSab.Value,
            SystemTypes.Reactor or SystemTypes.Laboratory or SystemTypes.HeliSabotage => SabotageOptions.ReactorSab.Value,
            SystemTypes.MushroomMixupSabotage => SabotageOptions.MixUpSab.Value,
            _ => true
        };
    }
}
