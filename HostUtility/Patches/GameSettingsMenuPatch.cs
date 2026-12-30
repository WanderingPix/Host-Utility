using System;
using System.Collections.Generic;
using System.Linq;
using AmongUs.GameOptions;
using BepInEx.Configuration;
using HarmonyLib;
using HostUtility.BanListAPI;
using HostUtility.Components;
using HostUtility.Components.UI;
using HostUtility.GameSettings;
using HostUtility.GameSettings.OptionTypes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace HostUtility.Patches;

[HarmonyPatch(typeof(GameSettingMenu))]
public class GameSettingsMenuPatch
{
    public static List<GameObject> Menus = new();
    public static List<PassiveButton> Buttons = new();
    [HarmonyPatch(nameof(GameSettingMenu.Start))]
    [HarmonyPostfix]
    public static void GameSettingMenu_Start_Postfix(GameSettingMenu __instance)
    {
        Menus.Clear();
        void ShowMenu(GameObject menu)
        {
            foreach (var menu2 in Menus)
            {
                menu2.SetActive(false);
            }
            menu.gameObject.SetActive(true);
        }
        void SelectButton(PassiveButton btn)
        {
            foreach (var btn2 in Buttons)
            {
                btn2.SelectButton(false);
            }
            btn.SelectButton(true);
        }
        Menus = [
            __instance.GameSettingsTab.gameObject,
            __instance.PresetsTab.gameObject,
            __instance.RoleSettingsTab.gameObject
        ];
        
        Buttons = [
            __instance.GamePresetsButton,
            __instance.GamePresetsButton,
            __instance.RoleSettingsButton
        ];
        
        __instance.GameSettingsButton.OnClick.AddListener(new Action(() => ShowMenu(__instance.GameSettingsTab.gameObject)));
        __instance.GameSettingsButton.OnClick.AddListener(new Action(() => SelectButton(__instance.GameSettingsButton)));
        
        __instance.RoleSettingsButton.OnClick.AddListener(new Action(() => ShowMenu(__instance.RoleSettingsTab.gameObject)));
        __instance.RoleSettingsButton.OnClick.AddListener(new Action(() => SelectButton(__instance.RoleSettingsButton)));
        
        __instance.GamePresetsButton.OnClick.AddListener(new Action(() => ShowMenu(__instance.PresetsTab.gameObject)));
        __instance.GamePresetsButton.OnClick.AddListener(new Action(() => SelectButton(__instance.GamePresetsButton)));
        
        var leftPanel = __instance.transform.Find("LeftPanel").gameObject;
        var firstPage = new GameObject("Page 1");
        firstPage.transform.parent = leftPanel.transform;
        firstPage.transform.localPosition = Vector3.zero;
        __instance.GamePresetsButton.transform.SetParent(firstPage.transform, true);
        __instance.GameSettingsButton.transform.SetParent(firstPage.transform, true);
        __instance.RoleSettingsButton.transform.SetParent(firstPage.transform, true);

        var paginationBehaviour = leftPanel.AddComponent<PaginationBehaviour>();
        var prevBtn = Object.Instantiate(__instance.GamePresetsButton, paginationBehaviour.transform);
        prevBtn.transform.localPosition = new Vector3(-3.775f, -2.2f, -5);
        prevBtn.transform.localScale = Vector3.one;
        prevBtn.OnClick = new Button.ButtonClickedEvent();
        prevBtn.OnClick.AddListener(new Action(paginationBehaviour.PreviousPage));
        prevBtn.activeSprites.GetComponent<SpriteRenderer>().size = prevBtn.inactiveSprites.GetComponent<SpriteRenderer>().size = prevBtn.GetComponent<BoxCollider2D>().size = new Vector2(1f, 0.35f);
        Object.Destroy(prevBtn.buttonText.GetComponent<TextTranslatorTMP>());
        prevBtn.buttonText.text = "◀";
        prevBtn.buttonText.m_maxFontSize = 2f;
        prevBtn.gameObject.name = "PrevBtn";
        prevBtn.buttonText.transform.localPosition = new Vector3(0.025f, 0.05f, -5f);
        prevBtn.buttonText.alignment = TextAlignmentOptions.Center;

        var labelText = Object.Instantiate(__instance.MenuDescriptionText, leftPanel.transform);
        Object.Destroy(labelText.GetComponent<TextTranslatorTMP>());
        labelText.transform.localPosition = new Vector3(-3.35f, -2.3f, -5f);
        labelText.m_maxFontSize = 2;
        labelText.alignment = TextAlignmentOptions.Center;
        paginationBehaviour.text = labelText;

        var nextBtn = Object.Instantiate(prevBtn, leftPanel.transform);
        nextBtn.transform.localPosition = new Vector3(-2f, -2.2f, -5);
        nextBtn.buttonText.text = "▶";
        nextBtn.OnClick = new Button.ButtonClickedEvent();
        nextBtn.OnClick.AddListener(new Action(paginationBehaviour.NextPage));

        nextBtn.buttonText.fontSizeMax = prevBtn.buttonText.fontSizeMax = 2;
        
        paginationBehaviour.pages.Add(firstPage);
        
        List<Vector3> buttonPositions = [ 
            __instance.GamePresetsButton.transform.position, 
            __instance.GameSettingsButton.transform.position,
            __instance.RoleSettingsButton.transform.position
        ];
        
        var menuBase = Object.Instantiate(__instance.GameSettingsTab, __instance.GameSettingsTab.transform.parent, true);
        for (int childIndex = 0; childIndex < menuBase.settingsContainer.childCount; childIndex++)
        {
            Object.Destroy(menuBase.transform.GetChild(childIndex).gameObject);
        }
        menuBase.enabled = false;
        menuBase.gameObject.SetActive(false);
        int i = 0;
        GameObject currentPage = null!;
        foreach (var tab in GameSettingsManager.Tabs)
        {
            if (i >= 3)
            {
                i = 0;
            }
            if (i == 0)
            {
                currentPage?.gameObject.SetActive(false);
                currentPage = new GameObject("Page " + paginationBehaviour.pages.Count);
                currentPage.transform.SetParent(leftPanel.transform);
                paginationBehaviour.pages.Add(currentPage);
            }
            var button = Object.Instantiate(__instance.GamePresetsButton, currentPage.transform);
            Object.Destroy(button.buttonText.GetComponent<TextTranslatorTMP>());
            button.buttonText?.text = tab.Name;
            button.transform.position = buttonPositions[i];
            button.OnClick = new Button.ButtonClickedEvent();
            Buttons.Add(button);
            var menu = Object.Instantiate(menuBase, menuBase.transform.parent, true);
            menu.gameObject.SetActive(false);
            Object.Destroy(menu.MapPicker.gameObject);
            menu.Children = new();
            Menus.Add(menu.gameObject);
            tab.CreateSettings(menu, menu.settingsContainer, out float y);
            FixScroller(menu.scrollBar, y);
            
            button.OnClick.AddListener(new Action(() => ShowMenu(menu.gameObject)));
            button.OnClick.AddListener(new Action(() => SelectButton(button)));
            i++;
        }
    }

    private static void FixScroller(Scroller scroller, float y)
    {
        scroller.SetYBoundsMax(- y - 1.65f);
    }

    [HarmonyPatch(typeof(GameOptionsMenu), nameof(GameOptionsMenu.CreateSettings))]
    [HarmonyPostfix]
    public static void CreateSettingsPostfix(GameOptionsMenu __instance)
    {
        foreach (var option in __instance.Children)
        {
            var numOption = option.TryCast<NumberOption>();
            if (numOption != null) InitOption(numOption);
        }

        List<Transform> vanillaChildren = new();
        for (int i = 1; i < __instance.settingsContainer.childCount; i++)
        {
            vanillaChildren.Add(__instance.settingsContainer.GetChild(i));
        }

        float vanillaBottom = -(__instance.scrollBar.ContentYBounds.max + 1.65f);
        float y = 0.713f;
        foreach (var group in topMostAddedOptions)
        {
            group.Create(__instance, __instance.settingsContainer, ref y);
        }

        float offset = topMostAddedOptions.Count > 0 ? y - 0.713f - .5f : 0f;
        foreach (var child in vanillaChildren)
        {
            child.localPosition += new Vector3(0, offset, 0);
        }

        y = vanillaBottom + offset;
        foreach (var group in appendedOptions)
        {
            group.Create(__instance, __instance.settingsContainer, ref y);
        }
        FixScroller(__instance.scrollBar, y);
    }

    public static List<OptionGroup> topMostAddedOptions = [
        new()
        {
            Name = string.Empty,
            Options = [
                MapRandomizationOptions.Enabled,
                MapRandomizationOptions.SkeldWeight,
                MapRandomizationOptions.MiraWeight,
                MapRandomizationOptions.PolusWeight,
                MapRandomizationOptions.AirshipWeight,
                MapRandomizationOptions.FungleWeight
            ]
        },
        new()
        {
            Name = "Lobby",
            Options = [
                new GameModeOption()
                {
                    Name = "Game Mode"
                },
                new ModdedInfoCardOption()
                {
                    GetText = new(() =>
                    {
                        return "Switching Gamemodes will only apply after\n the game ends.";
                    })
                },
                new SubGameModeOption()
                {
                    Name = "Sub-Mode"
                },
                new ModdedPlayerCountOption()
                {
                    Name = "Lobby Size"
                }
            ]
        }
    ];

    public static List<OptionGroup> appendedOptions = [
        new()
        {
            Name = "Sabotages",
            Options = [
                SabotageOptions.DeadImpostorsSabotage,
                SabotageOptions.LightsSab,
                SabotageOptions.CommsSab,
                SabotageOptions.OxygenSab,
                SabotageOptions.ReactorSab,
                SabotageOptions.MixUpSab
            ]
        },
        new()
        {
            Name = "Game Timer",
            Options = [
                GameTimerOptions.Enabled,
                GameTimerOptions.Duration,
                GameTimerOptions.Draw
            ]
        }
    ];
    
    [HarmonyPatch(typeof(RolesSettingsMenu), nameof(RolesSettingsMenu.CreateAdvancedSettings))]
    [HarmonyPostfix]
    public static void SetUpPostfix(RolesSettingsMenu __instance)
    {
        foreach (var option in __instance.advancedSettingChildren)
        {
            var numOption = option.TryCast<NumberOption>();
            if (numOption != null) InitOption(numOption, true);
        }
    }

    public static void InitOption(NumberOption numOption, bool isRoleSetting = false)
    {
        if (isRoleSetting) numOption.buttons[1].ClickMask = null;
        if (!LockedIntOptions.Contains(numOption.intOptionName))
        {
            var unlockBtn = Object.Instantiate(numOption.buttons[1], numOption.buttons[1].transform.parent, true);
            unlockBtn.transform.localPosition += Vector3.right* (isRoleSetting ? 1f : 1.75f);
            unlockBtn.OnClick = new Button.ButtonClickedEvent();
            var range = new FloatRange(0, int.MaxValue); //Default
            if (FloatRanges.TryGetValue(numOption.floatOptionName, out var specifiedRange))
            {
                range = specifiedRange;
            }
            unlockBtn.gameObject.AddComponent<NumberOptionUnlocker>().Init(numOption, range);
        }

        if (numOption.floatOptionName == FloatOptionNames.Invalid) return;
        var incrementButton = Object.Instantiate(numOption.buttons[1], numOption.buttons[1].transform.parent, true);
        incrementButton.transform.localPosition += Vector3.right * (isRoleSetting ? 0.5f : 1);
        incrementButton.OnClick = new Button.ButtonClickedEvent();
        incrementButton.gameObject.AddComponent<NumberOptionDivider>().Init(numOption);
    }

    private static readonly List<Int32OptionNames> LockedIntOptions = [
        Int32OptionNames.NumImpostors
    ];
    
    private static readonly Dictionary<FloatOptionNames, FloatRange> FloatRanges = new Dictionary<FloatOptionNames, FloatRange>()
    {
        { FloatOptionNames.KillCooldown , new FloatRange(0.01f, int.MaxValue) }
    };
}
