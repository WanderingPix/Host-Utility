using System;
using AmongUs.GameOptions;
using HostUtility.Utilities;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;
using UnityEngine.Events;
using Object = UnityEngine.Object;

namespace HostUtility.GameSettings.OptionTypes;

public class ModdedNumberSliderOption : ModdedOption<float>
{
    public ModdedNumberSliderOption(string name, float defaultValue, float min, float max, float increment = 0.1f, string suffix = "", bool roundToInt = false)
    {
        Name = name;
        MinimumValue = min;
        MaximumValue = Math.Max(min, max);
        Increment = Mathf.Max(0f, increment);
        DefaultValue = Math.Clamp(defaultValue, MinimumValue, MaximumValue);
        Suffix = suffix;
        RoundToInt = roundToInt;
        DefaultValue = Snap(DefaultValue);
    }

    private const float Epsilon = 0.0001f;
    public bool RoundToInt { get; set; }
    private bool IntMode => RoundToInt && Mathf.Ceil(MinimumValue - Epsilon) <= MaximumValue + Epsilon;

    public float MinimumValue { get; set; }
    public float MaximumValue { get; set; }
    public float Increment { get; set; }
    public string Suffix { get; set; }

    private float Snap(float v)
    {
        float low = IntMode ? Mathf.Ceil(MinimumValue - Epsilon) : MinimumValue;
        float high = IntMode ? Mathf.Floor(MaximumValue + Epsilon) : MaximumValue;

        if (v >= high - Epsilon) return high;
        if (Increment > 0f)
            v = MinimumValue + Mathf.Round((v - MinimumValue) / Increment) * Increment;
        if (IntMode) v = Mathf.Round(v);
        return Mathf.Clamp(v, low, high);
    }

    private float ToNormalized(float v) =>
        MaximumValue <= MinimumValue ? 0f : Mathf.Clamp01((v - MinimumValue) / (MaximumValue - MinimumValue));

    private float FromNormalized(float t) => Snap(Mathf.Lerp(MinimumValue, MaximumValue, t));

    public override GameObject Create(GameOptionsMenu __instance, Transform parentTransform, ref float y)
    {
        y -= 0.45f;
        var option = Object.Instantiate(__instance.numberOptionOrigin, Vector3.zero, Quaternion.identity, __instance.settingsContainer);
        option.transform.localPosition = new Vector3(1f, y, -2f);
        Object.Destroy(option.TitleText.GetComponent<TextTranslatorTMP>());
        option.TitleText.text = Name;
        option.ValueText.gameObject.SetActive(false);
        option.transform.FindChild("ValueBox").gameObject.SetActive(false);
        option.SetClickMask(__instance.ButtonClickMask);
        foreach (var btn in option.buttons)
        {
            btn.gameObject.SetActive(false);
        }
        option.enabled = false;

        var slider = Object.Instantiate(HudManager.Instance.GameMenu.SoundSlider, option.transform);
        slider.transform.localPosition = new Vector3(0.15f, -0.1f, -2f);
        slider.transform.GetChild(1).gameObject.SetActive(false);
        var collider = slider.Dot.gameObject.AddComponent<BoxCollider2D>();
        collider.isTrigger = true;
        collider.size = new Vector2(3f, 3f);
        slider.Colliders = new Il2CppReferenceArray<Collider2D>([collider]);
        slider.Dot.transform.localScale = new Vector3(0.1f, .75f, 1);

        var valueText = Object.Instantiate(option.TitleText, option.transform);
        Object.Destroy(valueText.GetComponent<TextTranslatorTMP>());
        valueText.transform.localPosition = new Vector3(1.8f, -0.5f, -10);

        foreach (var rend in option.GetComponentsInChildren<SpriteRenderer>(true))
        {
            rend.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
        }

        bool syncing = false;
        float shown = Value;

        void Show(float value)
        {
            shown = value;
            syncing = true;
            slider.SetValue(ToNormalized(value));
            syncing = false;
            valueText.text = value.ToString("0.##") + Suffix;
        }

        slider.OnValueChange = new UnityEvent();
        Show(shown);

        slider.OnValueChange.AddListener(new Action(() =>
        {
            if (syncing) return;

            if (!PlayerControl.LocalPlayer.CanModifySettings(out _))
            {
                Show(Value);
                return;
            }

            float value = FromNormalized(slider.Value);
            bool changed = Mathf.Abs(value - shown) > Epsilon;
            Show(value);
            if (changed) SetValue(value);
        }));

        OnValueChanged += value =>
        {
            if (option == null) return;
            Show(value);
        };

        return option.gameObject;
    }
}
