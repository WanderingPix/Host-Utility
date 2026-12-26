using System.Collections.Generic;
using BepInEx.Configuration;
using HostUtility.GameSettings.OptionTypes;
using UnityEngine;

namespace HostUtility.GameSettings;

public abstract class GameSettingsTab
{
    public abstract string Name { get; }
    public virtual Color DisplayColor { get; } = new(0.2f, 0, 0.6f);
    public virtual bool ShowOnUI { get; } = true;
    public abstract List<OptionGroup> OptionGroups { get; }
    public virtual void CreateSettings(GameOptionsMenu gameOptionsMenu, Transform parentTransform, out float y)
    {
        y = 2.6f;
        foreach (var optionGroup in OptionGroups)
        {
            optionGroup.Create(gameOptionsMenu, parentTransform, ref y);
        }
        OnCreate(gameOptionsMenu, parentTransform, ref y);
    }
    public virtual void OnCreate(GameOptionsMenu menu, Transform parentTransform, ref float y)
    {
    }
}
