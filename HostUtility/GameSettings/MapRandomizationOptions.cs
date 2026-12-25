using HostUtility.GameSettings.OptionTypes;

namespace HostUtility.GameSettings;

public static class MapRandomizationOptions
{
    public static readonly ModdedBoolOption Enabled = new("Randomize Map", false);
    public static readonly ModdedNumberSliderOption SkeldWeight = new("Skeld Weight", 1, 1, 10, 1, "", true);
    public static readonly ModdedNumberSliderOption MiraWeight = new("Mira Weight", 1, 1, 10, 1, "", true);
    public static readonly ModdedNumberSliderOption PolusWeight = new("Polus Weight", 1, 1, 10, 1, "", true);
    public static readonly ModdedNumberSliderOption AirshipWeight = new("Airship Weight", 1, 1, 10, 1, "", true);
    public static readonly ModdedNumberSliderOption FungleWeight = new("Fungle Weight", 1, 1, 10, 1, "", true);
}
