using System;
using AmongUs.GameOptions;
using HostUtility.Utilities;
using UnityEngine;
using Object = UnityEngine.Object;

namespace HostUtility.GameSettings.OptionTypes;

public class GameModeOption : ModdedOption
{
    public override Type OptionType => typeof(GameModes);
    private Action refresh;

    public override GameObject Create(GameOptionsMenu __instance, Transform parentTransform, ref float y)
    {
        y -= 0.45f;
        var optionBehaviour1 = Object.Instantiate(__instance.numberOptionOrigin, Vector3.zero, Quaternion.identity, __instance.settingsContainer);
        optionBehaviour1.transform.localPosition = new Vector3(1f, y, -2f);
        Object.Destroy(optionBehaviour1.TitleText.GetComponent<TextTranslatorTMP>());
        optionBehaviour1.SetClickMask(__instance.ButtonClickMask);
        foreach (var rend in optionBehaviour1.GetComponentsInChildren<SpriteRenderer>(true))
        {
            rend.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
        }

        optionBehaviour1.TitleText.text = Name;
        optionBehaviour1.intOptionName = Int32OptionNames.Invalid;
        optionBehaviour1.floatOptionName = FloatOptionNames.Invalid;

        refresh = () =>
        {
            if (optionBehaviour1 == null) return;
            optionBehaviour1.ValueText.text = TranslationController.Instance.GetString(GameModeSwitchPatch.GameMode == GameModes.HideNSeek ? StringNames.GameTypeHideAndSeek : StringNames.GameTypeClassic);
        };
        refresh();

        optionBehaviour1.buttons[0].OnClick = new();
        optionBehaviour1.buttons[0].OnClick.AddListener(new System.Action(() =>
        {
            var next = GameModeSwitchPatch.GameMode == GameModes.HideNSeek ? GameModes.Normal : GameModes.HideNSeek;
            SetSerialized(next.ToString());
        }));
        optionBehaviour1.buttons[1].OnClick = optionBehaviour1.buttons[0].OnClick;
        __instance.Children.Add(optionBehaviour1);
        optionBehaviour1.enabled = false;

        return optionBehaviour1.gameObject;
    }

    public override void Bind(string groupName)
    {
    }

    public override string Serialize() => GameModeSwitchPatch.GameMode.ToString();

    public override void SetSerialized(string value)
    {
        if (!PlayerControl.LocalPlayer.CanModifySettings(out bool sendRequest)) return;

        if (sendRequest)
        {
            Networking.CmdSetModdedOption(this, value);
            return;
        }

        Receive(value);
        Networking.RpcSyncModdedOptions(new ModdedOption[] { this });
    }

    public override bool Receive(string value)
    {
        if (!Enum.TryParse(value, out GameModes mode) || mode == GameModeSwitchPatch.GameMode) return false;

        GameModeSwitchPatch.GameMode = mode;
        refresh?.Invoke();
        return true;
    }
}
