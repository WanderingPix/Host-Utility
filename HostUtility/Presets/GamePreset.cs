using System;
using System.IO;
using System.Text.Json;
using AmongUs.GameOptions;
using BepInEx.Logging;
using Hazel;
using InnerNet;
using UnityEngine.Serialization;

namespace HostUtility.Presets;

[Serializable]
public class GamePreset
{
    public string ModConfig { get; set; } 
    public byte[] VanillaOptions { get; set; }
    public GameModes GameMode { get; set; }
    public string Name { get; set; }
    public int PresetIndex { get; set; }
    public bool IsStarred { get; set; }
    private static GameOptionsFactory _factory =  new GameOptionsFactory(new UnityLogger().TryCast<ILogger>());

    public string ToJson()
    {
        return JsonSerializer.Serialize(this);
    }

    public static GamePreset FromJson(string json)
    {
        return JsonSerializer.Deserialize<GamePreset>(json);
    }

    public void Apply()
    {
        var options = GameOptionsManager.Instance;
        if (options.currentGameOptions.GameMode != GameMode) return;
        options.currentGameOptions = _factory.FromBytes(VanillaOptions);
        options.GameHostOptions = options.CurrentGameOptions;
        GameManager.Instance.LogicOptions.SyncOptions();
    }

    public void Save()
    {
        File.WriteAllText(Path.Combine(HostUtilityDirectories.PresetsPath, $"{Name}.aupreset"), ToJson());
    }

    public static GamePreset FromCurrentSettings(string name)
    {
        var options = GameOptionsManager.Instance.currentGameOptions;
        var preset = new GamePreset
        {
            ModConfig = File.ReadAllText(HostUtilityPlugin.Instance.Config.ConfigFilePath),
            VanillaOptions = _factory.ToBytes(options, options.GameMode is GameModes.NormalFools or GameModes.SeekFools),
            GameMode = options.GameMode,
            Name = name,
            PresetIndex = PresetManager.GetNextIndex(),
            IsStarred = false
        };
        return preset;
    }

    public void SetStarred(bool b)
    { 
        IsStarred = b;
        if (IsStarred) PresetIndex = PresetManager.GetNextIndex();
        Save();
    }
}