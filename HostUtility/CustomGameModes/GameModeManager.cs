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

    public static BaseGameMode ActiveMode { get; set; }
}
