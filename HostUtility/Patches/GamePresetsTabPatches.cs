using System;
using System.Collections.Generic;
using System.Linq;
using AmongUs.GameOptions;
using HarmonyLib;
using HostUtility.Components.UI;
using HostUtility.Presets;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace HostUtility.Patches;

[HarmonyPatch]
public class GamePresetsTabPatches
{
    [HarmonyPatch(typeof(GamePresetsTab), nameof(GamePresetsTab.Start))]
    [HarmonyPostfix]
    public static void GamePresetsTab_Start_Postfix(GamePresetsTab __instance)
    {
        var allChildren = new List<Transform>();
        for (int i = 0; i < __instance.transform.childCount; i++)
        {
            Transform child = __instance.transform.GetChild(i);
            allChildren.Add(child);
        }
        var menuBase = Object.Instantiate(__instance.GameOptionsMenu, __instance.transform, true);
        menuBase.gameObject.SetActive(true);
        menuBase.MapPicker.gameObject.SetActive(false);
        for (int childIndex = 0; childIndex < menuBase.settingsContainer.childCount; childIndex++)
        {
            Object.Destroy(menuBase.settingsContainer.transform.GetChild(childIndex).gameObject);
        }
        menuBase.enabled = false;
        var mask = menuBase.MaskArea.gameObject.AddComponent<SpriteMask>();
        mask.sprite = HostUtilityAssets.White;
        mask.transform.localScale = new Vector3(menuBase.MaskArea.size.x, 3.425f, 1f);
        var originalLabel = menuBase.checkboxOrigin.TitleText;
        var header = Object.Instantiate(originalLabel, menuBase.settingsContainer, true);
        header.transform.localPosition = new Vector3(-1f, -2.4f, -10);
        __instance.PresetDescriptionText.fontMaterial = new(originalLabel.fontMaterial);
        __instance.PresetDescriptionText.font = originalLabel.font;
        foreach (var c in allChildren)
        {
            c.transform.SetParent(menuBase.settingsContainer.transform);
        }
        Object.Destroy(header.GetComponent<TextTranslatorTMP>());
        header.alignment = TextAlignmentOptions.Left;
        header.fontSizeMin = header.fontSizeMax = 6;
        header.enableWordWrapping = false;
        header.text = "Custom Presets";
        var grid = new GameObject("Custom Presets").AddComponent<GridArrange>();
        grid.transform.SetParent(menuBase.settingsContainer);
        grid.transform.localPosition = new Vector3(-0.25f, -3, -1);
        grid.Alignment = GridArrange.StartAlign.Right;
        grid.CellSize = new Vector2(3f, -.75f);
        grid.MaxColumns = 2;
        Dictionary<GamePreset, Transform> favorites = new();
        foreach (var preset in PresetManager.GetPresets())
        {
            CreateButton(menuBase, __instance, grid.transform, preset, ref favorites);
        }

        foreach (var fave in favorites.Keys.OrderBy(p => p.PresetIndex))
        {
            if (!favorites.TryGetValue(fave, out var t)) return;
            t.SetAsFirstSibling();
        }
        var saveField = Object.Instantiate(HudManager.Instance.Chat.freeChatField, __instance.transform);
        saveField.submitButton.button.OnClick = new();
        saveField.submitButton.button.OnClick.AddListener(new Action(() =>
        {
            var fromCurrentSettings = GamePreset.FromCurrentSettings(saveField.Text);
            fromCurrentSettings.Save();
            CreateButton(menuBase, __instance, grid.transform, fromCurrentSettings, ref favorites);
        }));
        saveField.textArea.SetText(string.Empty);
        saveField.submitButton.button.buttonText.GetComponent<TextTranslatorTMP>().enabled = false; 
        saveField.submitButton.button.buttonText.text = "Save";
        saveField.submitButton.button.buttonText.transform.localPosition = new Vector3(-0.125f, 0, -10);
        saveField.submitButton.transform.localPosition = new Vector3(2.1f, 0, -1f);
        saveField.charCountText.enabled = false;
        saveField.transform.localPosition = new Vector3(-0.25f, -1.5f, -50);
        saveField.OnChangedEvent += new Action(() =>
        {
            saveField.transform.localPosition = new Vector3(-0.25f, -1.5f, -50);
        });
        var buttonRolloverHandler = saveField.background.GetComponent<ButtonRolloverHandler>();
        buttonRolloverHandler.OutColor = saveField.background.color = new Color(.3f, .3f, .3f, 1);
        HudManager.Instance.StartCoroutine(Effects.ActionAfterDelay(0.01f, new Action(() => 
            saveField.submitButton.transform.localPosition = new Vector3(2.1f, 0, -1f))));
        __instance.ConfirmPresetPopUp.transform.SetParent(__instance.transform);
        var scrollShowerBehaviour = __instance.gameObject.AddComponent<ScrollShowerBehaviour>();
        scrollShowerBehaviour.target = saveField.gameObject;
        scrollShowerBehaviour.targetScroller = menuBase.scrollBar;
        scrollShowerBehaviour.bottomOnly = false;
        scrollShowerBehaviour.minPercentage = 0.25f;
        ApplyMask(menuBase, menuBase.gameObject);
        AmongUsClient.Instance.StartCoroutine(Effects.ActionAfterDelay(0.1f, new Action(() => ApplyMask(menuBase, menuBase.gameObject))));
        menuBase.scrollBar.SetYBoundsMax(1f + grid.transform.childCount / 2f);
    }
    private static void CreateButton(GameOptionsMenu gameOptionsMenu, GamePresetsTab presetsTab, Transform parentTransform, GamePreset preset,
        ref Dictionary<GamePreset, Transform> favourites)
    {
        var gameSettingMenu = gameOptionsMenu.transform.parent.parent.parent.GetComponent<GameSettingMenu>();
        var button = Object.Instantiate(gameSettingMenu.GamePresetsButton, parentTransform);
        Object.Destroy(button.buttonText.GetComponent<TextTranslatorTMP>());
        button.buttonText.text = preset.Name;
        button.OnClick = new Button.ButtonClickedEvent();
        var cachedSprite = gameOptionsMenu.checkboxOrigin.CheckMark.transform.parent.GetChild(1).GetComponent<SpriteRenderer>().sprite;
        
        button.inactiveSprites.GetComponent<SpriteRenderer>().sprite = cachedSprite;
        var spriteRenderer = button.activeSprites.GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = cachedSprite;
        spriteRenderer.color = button.activeTextColor= new Color32(43, 233, 198, 255);
        button.buttonText.fontSizeMax = 4;

        button.buttonText.fontMaterial = Object.Instantiate(gameOptionsMenu.checkboxOrigin.TitleText.fontMaterial);
        button.buttonText.font = gameOptionsMenu.checkboxOrigin.TitleText.font;
        button.buttonText.color = button.inactiveTextColor = Color.white;
        button.OnClick.AddListener(new Action( () =>
        {
            presetsTab.PresetConfirmButton.OnClick = new Button.ButtonClickedEvent();
            presetsTab.PresetConfirmButton.OnClick.AddListener(new Action(() =>
            {
                preset.Apply();
                presetsTab.ConfirmPresetPopUp.gameObject.SetActive(false);
            }));
            foreach (var cancel in presetsTab.PresetCancelButtons)
            {
                cancel.OnClick = new Button.ButtonClickedEvent();
                cancel.OnClick.AddListener(new Action(() =>
                {
                    presetsTab.ConfirmPresetPopUp.gameObject.SetActive(false);
                }));
            }
            presetsTab.ConfirmPresetPopUp.gameObject.SetActive(true);
        }));
        button.buttonText.alignment = TextAlignmentOptions.Left;

        var starBtn = Object.Instantiate(button, button.transform);
        foreach (var rend in starBtn.GetComponentsInChildren<SpriteRenderer>(true))
        {
            rend.size = Vector2.one;
            rend.color = Color.white;
        }

        starBtn.Colliders[0].TryCast<BoxCollider2D>()?.size = Vector2.one;
        starBtn.buttonText.enabled = false;
        starBtn.activeSprites.GetComponent<SpriteRenderer>().sprite = starBtn.selectedSprites.GetComponent<SpriteRenderer>().sprite = HostUtilityAssets.FavoriteActive;
        starBtn.inactiveSprites.GetComponent<SpriteRenderer>().sprite = HostUtilityAssets.FavoriteInactive;
        starBtn.transform.localPosition = new Vector3(1.5f, 0, -10);
        starBtn.OnClick = new Button.ButtonClickedEvent();
        starBtn.SelectButton(preset.IsStarred);
        if (preset.IsStarred) favourites.Add(preset, button.transform);
        starBtn.OnClick.AddListener(new Action(() =>
        {
            if (!starBtn.selected)
            {
                var rend = new GameObject("ShineAnim").AddComponent<SpriteRenderer>();
                rend.sprite = HostUtilityAssets.FavoriteShine;
                rend.gameObject.layer = LayerMask.NameToLayer("UI");
                rend.transform.position = starBtn.activeSprites.transform.position - new Vector3(0, 0, 10);
                HudManager.Instance.StartCoroutine(Effects.ScaleIn(rend.transform, 1f, 1.7f, 1f));
                HudManager.Instance.StartCoroutine(Effects.ColorFade(rend, Color.white, new Color(1, 1, 1, 0), 0.7f));
                HudManager.Instance.StartCoroutine(Effects.ActionAfterDelay(2, new Action(() => Object.Destroy(rend.gameObject))));
            }
            starBtn.SelectButton(!starBtn.selected);
            preset.SetStarred(starBtn.selected);
        }));
        gameOptionsMenu.scrollBar.SetYBoundsMax(1f + parentTransform.childCount / 2f);
        ApplyMask(gameOptionsMenu, button.gameObject);
    }

    private const int MaskLayerValue = 20;

    private static void ApplyMask(GameOptionsMenu menu, GameObject root)
    {
        foreach (var text in root.GetComponentsInChildren<TextMeshPro>(true))
        {
            text.fontMaterial.SetFloat("Stencil", 1);
            text.fontMaterial.SetFloat("StencilComp", 4);
        }
        
        foreach (var rend in root.GetComponentsInChildren<SpriteRenderer>(true))
        {
            rend.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
        }

        foreach (var btn in root.GetComponentsInChildren<PassiveButton>(true))
        {
            btn.ClickMask = menu.ButtonClickMask;
        }
    }
}