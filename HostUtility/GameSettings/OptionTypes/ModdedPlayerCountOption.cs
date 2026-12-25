using AmongUs.GameOptions;
using HostUtility.Utilities;
using TMPro;
using UnityEngine;
using Object = UnityEngine.Object;

namespace HostUtility.GameSettings.OptionTypes;

public class ModdedPlayerCountOption : ModdedOption<int>
{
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
        optionBehaviour1.Value = GameOptionsManager.Instance.currentGameOptions.GetInt(Int32OptionNames.MaxPlayers);
        optionBehaviour1.ValidRange = new FloatRange(4, 15);
        optionBehaviour1.ValueText.text = ((int)optionBehaviour1.Value).ToString();
        optionBehaviour1.Increment = 1;
        optionBehaviour1.intOptionName = Int32OptionNames.Invalid;
        optionBehaviour1.floatOptionName = FloatOptionNames.Invalid;

        optionBehaviour1.StartCoroutine(Effects.ActionAfterDelay(0.05f, new System.Action(() =>
        {
            optionBehaviour1.MinusBtn.SetInteractable(true);
            optionBehaviour1.PlusBtn.SetInteractable(true);
            optionBehaviour1.TitleText.text = Name;
        })));
        optionBehaviour1.buttons[0].OnClick = new();
        var playerCount = LobbyInfoPane.Instance.transform.GetChild(0).GetChild(10).GetChild(1).GetComponent<TextMeshPro>();
        optionBehaviour1.buttons[0].OnClick.AddListener(new System.Action(() =>
        {
            if (!PlayerControl.LocalPlayer.CanModifySettings(out bool sendRequest)) return;

            optionBehaviour1.Value -= optionBehaviour1.Increment;
            optionBehaviour1.Value = Mathf.Clamp(optionBehaviour1.Value, optionBehaviour1.ValidRange.min, optionBehaviour1.ValidRange.max);
            optionBehaviour1.Value = Mathf.Clamp(optionBehaviour1.Value, AmongUsClient.Instance.allClients.Count, optionBehaviour1.ValidRange.max);
            optionBehaviour1.ValueText.text = ((int)optionBehaviour1.Value).ToString();
            optionBehaviour1.PlusBtn.SetInteractable(true);
            optionBehaviour1.MinusBtn.SetInteractable(true);
            GameOptionsManager.Instance.currentGameOptions.SetInt(Int32OptionNames.MaxPlayers, (int)optionBehaviour1.Value);
            if (sendRequest) Networking.CmdSyncSettings();
            else GameManager.Instance.LogicOptions.SyncOptions();
            if (LobbyInfoPane.InstanceExists)
            {
                string colorTag = string.Empty;
                if (AmongUsClient.Instance.allClients.Count < 5) colorTag = "<color=yellow>";
                playerCount.text = colorTag + AmongUsClient.Instance.allClients.Count + "/" + optionBehaviour1.Value;
            }
        }));
        optionBehaviour1.buttons[1].OnClick = new();
        optionBehaviour1.buttons[1].OnClick.AddListener(new System.Action(() =>
        {
            if (!PlayerControl.LocalPlayer.CanModifySettings(out bool sendRequest)) return;

            optionBehaviour1.Value += optionBehaviour1.Increment;
            optionBehaviour1.Value = Mathf.Clamp(optionBehaviour1.Value, optionBehaviour1.ValidRange.min, optionBehaviour1.ValidRange.max);
            optionBehaviour1.Value = Mathf.Clamp(optionBehaviour1.Value, AmongUsClient.Instance.allClients.Count, optionBehaviour1.ValidRange.max);
            optionBehaviour1.ValueText.text = ((int)optionBehaviour1.Value).ToString();
            optionBehaviour1.PlusBtn.SetInteractable(true);
            optionBehaviour1.MinusBtn.SetInteractable(true);
            GameOptionsManager.Instance.currentGameOptions.SetInt(Int32OptionNames.MaxPlayers, (int)optionBehaviour1.Value);
            if (sendRequest) Networking.CmdSyncSettings();
            else GameManager.Instance.LogicOptions.SyncOptions();
            if (LobbyInfoPane.InstanceExists)
            {
                string colorTag = string.Empty;
                if (AmongUsClient.Instance.allClients.Count < 5) colorTag = "<color=yellow>";
                playerCount.text = colorTag + AmongUsClient.Instance.allClients.Count + "/" + optionBehaviour1.Value;
            }
        }));
        __instance.Children.Add(optionBehaviour1);
        optionBehaviour1.enabled = false;

        return optionBehaviour1.gameObject;
    }

    public override void Bind(string groupName)
    {
    }

    public override string Serialize() => "";
    public override void SetSerialized(string value) { }
    public override bool Receive(string value) => false;
}
