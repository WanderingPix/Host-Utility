using System.Linq;
using HarmonyLib;
using HostUtility.Components;
using HostUtility.Components.UI;
using HostUtility.GameSettings;
using UnityEngine;
using UnityEngine.UI;

namespace HostUtility.Patches;

[HarmonyPatch(typeof(ChatController))]
public class ChatControllerPatches
{
    [HarmonyPatch(nameof(ChatController.AddChat))]
    [HarmonyPostfix]
    public static void ChatController_AddChat_Postfix(ChatController __instance, ref PlayerControl sourcePlayer, string chatText)
    {
        if (!sourcePlayer) return;

        var trackingDataBehaviour = sourcePlayer.GetComponent<TrackingDataBehaviour>();
        if (trackingDataBehaviour)
        {
            trackingDataBehaviour.chatMessages = trackingDataBehaviour.chatMessages.Append(chatText).ToList();
        }
        if (!AmongUsClient.Instance.AmHost) return;
        
        var tab = SettingTabSingleton<ModerationTab>.Instance;
        if (BanWords.ContainsSwear(chatText) && tab.BanInappropriateMessages.Value)
        {
            AmongUsClient.Instance.KickWithReason(sourcePlayer.Data.ClientId, "Inappropriate Message", true);
        }
        else if (chatText.ToLower() == "start" || chatText.ToLower().Contains("start "))
        {
            AmongUsClient.Instance.KickWithReason(sourcePlayer.Data.ClientId, "Saying start", "", true);
        }
    }

    [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.RpcSendChat))]
    [HarmonyPrefix]
    public static bool PlayerControl_RpcSendChat_Prefix(PlayerControl __instance, string chatText, ref bool __result)
    {
        if (!__instance.AmOwner) return true;

        var parts = chatText.Split(' ', 3, System.StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0 || parts[0] != "/cmd") return true;

        if (parts.Length >= 2)
        {
            var cmd = ChatCommandsManager.Commands.Find(x => x.Command.Equals(parts[1], System.StringComparison.OrdinalIgnoreCase));
            var args = parts.Length == 3
                ? parts[2].Split(',', System.StringSplitOptions.TrimEntries)
                : System.Array.Empty<string>();
            cmd?.Execute(args);
        }

        __result = true;
        return false;
    }

    public static ChatInputFieldButton cancelButton;

    [HarmonyPatch(nameof(ChatController.Awake))]
    [HarmonyPostfix]
    public static void ChatController_Awake_Postfix(ChatController __instance)
    {
        Object.Instantiate(HostUtilityAssets.SuggestionsMenuPrefab, __instance.chatScreen.transform);
        Object.Instantiate(HostUtilityAssets.ArgumentsMenuPrefab, __instance.chatScreen.transform);
        cancelButton = Object.Instantiate(__instance.freeChatField.submitButton, __instance.freeChatField.submitButton.transform.parent, true);
        cancelButton.text.text = "Cancel";
        cancelButton.text.color = new Color(1, 0.7f, 0.7f);
        foreach (var rend in cancelButton.backgroundSprites)
        {
            rend.color = new Color(1, 0.3f, 0.3f);
        }
        foreach (var icon in cancelButton.iconSprites)
        {
            icon.color = cancelButton.text.color;
            icon.flipX = !icon.flipX;
        }

        cancelButton.OnPressed = new System.Action(() =>
        {
            __instance.freeChatField.textArea.SetText(string.Empty);
            CommandArgumentsMenu.Instance.ForceClose();
        });
        Object.Destroy(cancelButton.text.GetComponent<TextTranslatorTMP>());
        cancelButton.gameObject.SetActive(false);
        CreateButton(__instance);
    }
    
    public static void CreateButton(ChatController chat)
    {
        var button = Object.Instantiate(chat.openKeyboardButton, chat.openKeyboardButton.transform.parent)
            .GetComponent<PassiveButton>();
        
        button.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = HostUtilityAssets.CommandButton;
        button.gameObject.SetActive(true);
        button.name = "CmdButton";
        var pos = chat.openKeyboardButton.transform.localPosition;
        pos.y += 2;
        button.transform.localPosition = pos;
        button.OnClick = new Button.ButtonClickedEvent();
        button.OnClick.AddListener(new System.Action(() =>
        {
            chat.freeChatField.textArea.SetText("/cmd ");
        }));
    }

    [HarmonyPatch(typeof(TextBoxTMP), nameof(TextBoxTMP.IsCharAllowed))]
    [HarmonyPostfix]
    public static void TextBoxTMP_IsCharAllowed_Postfix(TextBoxTMP __instance, ref bool __result, char i)
    {
        var s = i.ToString();
        if (__instance.allowAllCharacters) __result = s != "\b";
    }
    
    [HarmonyPatch(typeof(TextBoxTMP), nameof(TextBoxTMP.SetText))]
    [HarmonyPostfix]
    public static void SetTextPostfix(TextBoxTMP __instance)
    {
        var t = __instance.outputText;
        if (t != null && t.text.Contains("\r"))
            t.text = t.text.Replace("\r\n", "\n").Replace("\r", "\n");
    }
}
