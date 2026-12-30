using System.Collections.Generic;
using HostUtility.GameSettings.OptionTypes;
using HostUtility.CustomGameModes.HideAndSeek;

namespace HostUtility.CustomGameModes;

public static class GameModeManager
{
    public static List<ClassicGameMode> ClassicModes { get; } = new()
    {
    };

    public static List<HideAndSeekGameMode> HideAndSeekModes { get; } = new()
    {
        new InfectionGameMode(),
        new FreeForAllGameMode()
    };

    public static BaseGameMode ActiveMode
    {
        get
        {
            var name = SubGameModeOption.Instance?.Value;

            return (BaseGameMode)ClassicModes.Find(mode => mode.Name == name)
            ?? HideAndSeekModes.Find(mode => mode.Name == name);
        }
    }
}
