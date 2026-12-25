using System;
using System.Collections.Generic;
using BepInEx.Configuration;
using HostUtility.Components;
using HostUtility.Utilities;
using UnityEngine;

namespace HostUtility.GameSettings.OptionTypes;

public abstract class ModdedOption
{
    public string Name;
    protected bool Init = false;
    public abstract Type OptionType { get; }
    public abstract GameObject Create(GameOptionsMenu menu, Transform parentTransform, ref float y);
    public abstract void Bind(string groupName);
    public virtual string Serialize() {}
    public virtual void SetSerialized(string value) {}
    public virtual bool Receive(string value) {}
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
        if (!PlayerControl.LocalPlayer.CanModifySettings(out bool sendRequest)) return;

        if (sendRequest)
        {
            Networking.CmdSetModdedOption(this, TomlTypeConverter.ConvertToString(val, typeof(T)));
            return;
        }

        if (!Init) Bind(Name);
        ConfigEntry.Value = StoredValue = val;
        Networking.RpcSyncModdedOptions(new ModdedOption[] { this });
    }

    public override string Serialize() => TomlTypeConverter.ConvertToString(Value, typeof(T));

    public override void SetSerialized(string value) =>
        SetValue(TomlTypeConverter.ConvertToValue<T>(value));

    public override bool Receive(string value)
    {
        var v = TomlTypeConverter.ConvertToValue<T>(value);
        if (EqualityComparer<T>.Default.Equals(StoredValue, v)) return false;

        StoredValue = v;
        OnValueChanged?.Invoke(v);
        return true;
    }

    public override void Bind(string groupName)
    {
        void ValueChanged(object sender, EventArgs e)
        {
            OnValueChanged?.Invoke(Value);
        }

        HostUtilityPlugin.Instance.Log.LogInfo($"Binding {OptionType} option {Name}...");
        ConfigEntry = HostUtilityPlugin.Instance.Config.Bind(OptionType.Name + " Options", Name, DefaultValue);
        ConfigEntry.SettingChanged += ValueChanged;
        HostUtilityPlugin.Instance.Log.LogInfo($"Bound {OptionType} option {Name}...");
        Init = true;
    }
}
