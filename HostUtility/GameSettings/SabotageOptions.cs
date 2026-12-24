using HostUtility.GameSettings.OptionTypes;

namespace HostUtility.GameSettings;

public static class SabotageOptions
{
    public static readonly ModdedBoolOption DeadImpostorsSabotage = new()
    {
        Name = "Dead Impostors Can Sabotage",
        DefaultValue = true
    };

    public static readonly ModdedBoolOption LightsSab = new()
    {
        Name = "Lights Sabotage",
        DefaultValue = true
    };

    public static readonly ModdedBoolOption CommsSab = new()
    {
        Name = "Comms Sabotage",
        DefaultValue = true
    };

    public static readonly ModdedBoolOption OxygenSab = new()
    {
        Name = "Oxygen Sabotage",
        DefaultValue = true
    };

    public static readonly ModdedBoolOption ReactorSab = new()
    {
        Name = "Reactor Sabotage",
        DefaultValue = true
    };

    public static readonly ModdedBoolOption MixUpSab = new()
    {
        Name = "Mushroom Mix-Up Sabotage",
        DefaultValue = true
    };
}
