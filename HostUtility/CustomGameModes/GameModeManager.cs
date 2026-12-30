using System.Collections.Generic;

namespace HostUtility.CustomGameModes;

public static class GameModeManager
{
    public static List<ClassicGameMode> ClassicModes { get; } = new()
    {
    };

    public static List<HideAndSeekGameMode> HideAndSeekModes { get; } = new()
    {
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
