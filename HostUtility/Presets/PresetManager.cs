using System.Collections.Generic;
using System.IO;

namespace HostUtility.Presets;

public static class PresetManager
{
    public static List<GamePreset> GetPresets()
    {
        List<GamePreset> presets = new();
        foreach (var path in Directory.GetFiles(HostUtilityDirectories.PresetsPath))
        {
            var contents = File.ReadAllText(path);
            var preset = GamePreset.FromJson(contents);
            presets.Add(preset);
        }
        return presets;
    }

    public static int GetNextIndex()
    {
        int x = 0;
        foreach (var preset in GetPresets())
        {
            if (preset.PresetIndex > x) x = preset.PresetIndex;
        }

        return x + 1;
    }
}