using HostUtility.GameSettings.OptionTypes;

namespace HostUtility.GameSettings;

public static class SabotageOptions
{
    public static readonly ModdedBoolOption DeadImpostorsSabotage = new("Dead Impostors Can Sabotage", true);

    public static readonly ModdedBoolOption LightsSab = new("Lights Sabotage", true);

    public static readonly ModdedBoolOption CommsSab = new("Comms Sabotage", true);

    public static readonly ModdedBoolOption OxygenSab = new("Oxygen Sabotage", true);

    public static readonly ModdedBoolOption ReactorSab = new("Reactor Sabotage", true)!

    public static readonly ModdedBoolOption MixUpSab = new("Mushroom Mix-Up Sabotage", true);
}
