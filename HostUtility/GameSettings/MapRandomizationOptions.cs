using System.Collections.Generic;
using HostUtility.GameSettings.OptionTypes;
using UnityEngine;

namespace HostUtility.GameSettings;

public static class MapRandomizationOptions
{
    public static readonly ModdedBoolOption Enabled = new("Randomize Map", false);
    public static readonly ModdedNumberSliderOption SkeldWeight = new("Skeld Weight", 1, 1, 10, 1, "", true);
    public static readonly ModdedNumberSliderOption MiraWeight = new("Mira Weight", 1, 1, 10, 1, "", true);
    public static readonly ModdedNumberSliderOption PolusWeight = new("Polus Weight", 1, 1, 10, 1, "", true);
    public static readonly ModdedNumberSliderOption AirshipWeight = new("Airship Weight", 1, 1, 10, 1, "", true);
    public static readonly ModdedNumberSliderOption FungleWeight = new("Fungle Weight", 1, 1, 10, 1, "", true);

    public static MapNames GetRandomMap()
    {
        var maps = GetMapList();
        return maps[Random.Range(0, maps.Count)];
    }

    private static List<MapNames> GetMapList()
    {
        var maps = new List<MapNames>();

        Add(MapNames.Skeld, SkeldWeight);
        Add(MapNames.MiraHQ, MiraWeight);
        Add(MapNames.Polus, PolusWeight);
        Add(MapNames.Airship, AirshipWeight);
        Add(MapNames.Fungle, FungleWeight);

        return maps;

        void Add(MapNames map, ModdedNumberSliderOption weight)
        {
            for (var i = 0; i < Mathf.RoundToInt(weight.Value); i++)
                maps.Add(map);
        }
    }
}
