using System;
using System.Collections.Generic;
using AmongUs.GameOptions;
using HostUtility.CustomGameModes;
using HostUtility.Utilities;
using UnityEngine;
using Object = UnityEngine.Object;

namespace HostUtility.GameSettings.OptionTypes;

public class SubGameModeOption : ModdedOption<string>
{
    public static SubGameModeOption Instance { get; private set; }

    private static List<BaseGameMode> Modes
    {
        get
        {
            List<BaseGameMode> modes = GameModeSwitchPatch.GameMode == GameModes.HideNSeek
                ? new(GameModeManager.HideAndSeekModes)
                : new(GameModeManager.ClassicModes);
            modes.Insert(0, null);
            return modes;
        }
    }

    public SubGameModeOption()
    {
        DefaultValue = StoredValue = string.Empty;
        Instance = this;
    }

    public override GameObject Create(GameOptionsMenu __instance, Transform parentTransform, ref float y)
    {
        y -= 0.45f;
        var optionBehaviour = Object.Instantiate(__instance.numberOptionOrigin, Vector3.zero, Quaternion.identity, __instance.settingsContainer);
        optionBehaviour.transform.localPosition = new Vector3(1f, y, -2f);
        Object.Destroy(optionBehaviour.TitleText.GetComponent<TextTranslatorTMP>());
        optionBehaviour.SetClickMask(__instance.ButtonClickMask);
        foreach (var rend in optionBehaviour.GetComponentsInChildren<SpriteRenderer>(true))
        {
            rend.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
        }

        optionBehaviour.TitleText.text = Name;
        optionBehaviour.intOptionName = Int32OptionNames.Invalid;
        optionBehaviour.floatOptionName = FloatOptionNames.Invalid;

        var mode = GameModeManager.ActiveMode;
        optionBehaviour.ValueText.text = mode?.TargetMode == GameModeSwitchPatch.GameMode ? mode.Name : "None";

        int[] steps = { -1, 1 };

        for (var i = 0; i < steps.Length; i++)
        {
            var step = steps[i];
            optionBehaviour.buttons[i].OnClick = new();
            optionBehaviour.buttons[i].OnClick.AddListener(new System.Action(() =>
            {
                var modes = Modes;
                var next = (modes.IndexOf(GameModeManager.ActiveMode) + step + modes.Count) % modes.Count;
                SetValue(modes[next]?.Name ?? string.Empty);
                optionBehaviour.ValueText.text = modes[next]?.Name ?? "None";
            }));
        }

        __instance.Children.Add(optionBehaviour);
        optionBehaviour.enabled = false;

        return optionBehaviour.gameObject;
    }
}
