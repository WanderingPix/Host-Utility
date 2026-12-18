using System;
using AmongUs.GameOptions;
using BepInEx.Configuration;
using UnityEngine;
using Object = UnityEngine.Object;

namespace HostUtility.GameSettings.OptionTypes;

public class GameModeOption : ModdedOption
{
    public override Type OptionType => null;

    public override GameObject Create(GameOptionsMenu __instance, Transform parentTransform, ref float y)
    {
        y -= 0.45f;
        var optionBehaviour1 = UnityEngine.Object.Instantiate(__instance.numberOptionOrigin, Vector3.zero, Quaternion.identity, __instance.settingsContainer);
        optionBehaviour1.transform.localPosition = new Vector3(1f, y, -2f);
        Object.Destroy(optionBehaviour1.TitleText.GetComponent<TextTranslatorTMP>());
        optionBehaviour1.SetClickMask(__instance.ButtonClickMask);
        foreach (var rend in optionBehaviour1.GetComponentsInChildren<SpriteRenderer>(true))
        {
            rend.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
        }

        optionBehaviour1.TitleText.text = Name;
        optionBehaviour1.ValueText.text = TranslationController.Instance.GetString(GameModeSwitchPatch.GameMode == GameModes.Normal ? StringNames.GameTypeClassic : StringNames.GameTypeHideAndSeek);
        optionBehaviour1.intOptionName = Int32OptionNames.Invalid;
        optionBehaviour1.floatOptionName = FloatOptionNames.Invalid;
        optionBehaviour1.buttons[0].OnClick = new();
        optionBehaviour1.buttons[0].OnClick.AddListener(new System.Action(() =>
        {
            if (GameModeSwitchPatch.GameMode is GameModes.Normal or GameModes.None) GameModeSwitchPatch.GameMode = GameModes.HideNSeek;
            else GameModeSwitchPatch.GameMode = GameModes.Normal;
            optionBehaviour1.ValueText.text = TranslationController.Instance.GetString(GameModeSwitchPatch.GameMode == GameModes.Normal ? StringNames.GameTypeClassic : StringNames.GameTypeHideAndSeek);
        }));
        optionBehaviour1.buttons[1].OnClick = optionBehaviour1.buttons[0].OnClick;
        __instance.Children.Add(optionBehaviour1);
        optionBehaviour1.enabled = false;
        
        return optionBehaviour1.gameObject;
    }

    public override void Bind(string groupName)
    {
    }
}