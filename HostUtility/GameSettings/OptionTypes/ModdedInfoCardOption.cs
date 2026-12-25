using System;
using BepInEx.Configuration;
using TMPro;
using UnityEngine;
using Object = UnityEngine.Object;

namespace HostUtility.GameSettings.OptionTypes;

public class ModdedInfoCardOption : ModdedOption
{
    public override Type OptionType => null;
    public Func<string> GetText;
    public override GameObject Create(GameOptionsMenu menu, Transform parentTransform, ref float y)
    {
        y -= .25f;
        var container = new GameObject("InfoCardOption");
        container.transform.SetParent(parentTransform);
        container.transform.localPosition = new Vector3(1f, y, -2f);
        var text = Object.Instantiate(menu.checkboxOrigin.TitleText, container.transform);
        text.transform.localPosition = Vector3.zero;
        text.text = GetText.Invoke();
        text.alignment = TextAlignmentOptions.Center;
        text.enableWordWrapping = false;
        Object.Destroy(text.GetComponent<TextTranslatorTMP>());
        text.ForceMeshUpdate(true, true);
        var originalRend = menu.checkboxOrigin.transform.GetChild(2).GetComponent<SpriteRenderer>();
        var rend = Object.Instantiate(originalRend, container.transform);
        rend.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
        var textSize = new Vector2(text.GetRenderedWidth(), text.GetNotDumbRenderedHeight());
        rend.size = textSize + new Vector2(.25f, .25f);
        rend.transform.localPosition = Vector3.zero;
        y -= textSize.y;
        container.transform.localPosition = new Vector3(1f, y, -2f);
        y -= .2f;
        return container;
    }

    public override void Bind(string groupName)
    {
    }

    public override string Serialize() => "";
    public override void SetSerialized(string value) { }
    public override bool Receive(string value) => false;
}
