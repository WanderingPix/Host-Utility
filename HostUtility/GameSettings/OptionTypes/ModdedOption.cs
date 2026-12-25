using System;
using BepInEx.Configuration;
using UnityEngine;
using Object = System.Object;

namespace HostUtility.GameSettings.OptionTypes;

public abstract class ModdedOption
{
    public string Name;
    protected bool Init = false;
    public abstract Type OptionType { get; }
    public abstract GameObject Create(GameOptionsMenu menu, Transform parentTransform, ref float y);
    public abstract void Bind(string groupName);
}

public abstract class ModdedOption<T> : ModdedOption
{
    public override Type OptionType => typeof(T);
    public ConfigEntry<T> ConfigEntry;
    public T Value => GetValue();
    public T StoredValue { get; set; }
    public T DefaultValue { get; set; }
    public Action<T> OnValueChanged;
    private T GetValue()
    {
        if (TrackingDataBehaviour.Local.permissions == Permissions.Host)
        {
            if (!Init) Bind(Name);
            return ConfigEntry.Value;
        }

        return StoredValue;
    }
    public virtual void SetValue(T val)
    {
        if (!Init) Bind(Name);
        ConfigEntry.Value = StoredValue = val;
        if (PlayerControl.LocalPlayer.CanModifySettings(out bool semdRequest))
        {
            if (sendRequest)
            {
                //send request for modded opt change.
                return;
            }
            //sync optiojs for all modded clients
        }
    }
    public override void Bind(string groupName)
    {
        void ValueChanged(object sender, EventArgs e)
        {
            OnValueChanged?.Invoke(Value);
        }
        HostUtilityPlugin.Instance.Log.LogInfo($"Binding {OptionType.ToString()} option {Name}...");
        ConfigEntry = HostUtilityPlugin.Instance.Config.Bind(OptionType.Name + " Options", Name, DefaultValue);
        ConfigEntry.SettingChanged += ValueChanged;
        HostUtilityPlugin.Instance.Log.LogInfo($"Bound {OptionType.ToString()} option {Name}...");
        Init = true;
    }
}