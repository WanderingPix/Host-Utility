using HostUtility.GameSettings.OptionTypes;

namespace HostUtility.GameSettings;

public static class GameTimerOptions
{
    public static readonly ModdedBoolOption Enabled = new("Game Timer Enabled", false);
    public static readonly ModdedNumberOption Duration = new("Max Game Duration", 600, 450, 1200, 30, "s");
    public static readonly ModdedBoolOption Draw = new("Draw On Timer End", false);
}
