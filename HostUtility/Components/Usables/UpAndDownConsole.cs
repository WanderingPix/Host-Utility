using System;
using Reactor.Utilities.Attributes;
using UnityEngine;

namespace HostUtility.Components.Usables;

public class UpAndDownConsole(IntPtr ptr) : MonoBehaviour(ptr)
{
    public SpriteRenderer myRend;
    public BoxCollider2D myCollider;

    public ImageNames UseIcon => ImageNames.FreeplayButton;
    public float UsableDistance => 1.5f;
    public float PercentCool => 0f;

    public void Use()
    {
        CanUse(PlayerControl.LocalPlayer.Data, out var canUse, out _);
        if (!canUse) return;

        //TODO
    }

    public void SetOutline(bool on, bool mainTarget)
    {
        myRend.material.SetFloat("_Outline", on ? 1f : 0f);
        myRend.material.SetColor("_OutlineColor", Color.white);
        myRend.material.SetColor("_AddColor", mainTarget ? Color.white : Color.clear);
    }

    public float CanUse(NetworkedPlayerInfo pc, out bool canUse, out bool couldUse)
    {
        var num = float.MaxValue;
        var player = pc.Object;
        couldUse = player && !pc.IsDead;
        canUse = couldUse;

        if (canUse)
        {
            num = Vector2.Distance(player.GetTruePosition(), transform.position);
            canUse = num <= UsableDistance;
        }

        return num;
    }

    public static UpAndDownConsole Create(Vector3 position)
    {
        var go = new GameObject("UpAndDownConsole")
        {
            layer = LayerMask.NameToLayer("ShortObjects")
        };
        go.transform.position = position;

        var c = go.AddComponent<UpAndDownConsole>();
        c.myRend = go.AddComponent<SpriteRenderer>();
        c.myRend.sprite = HostUtilityAssets.ArrowConsole;
        c.myRend.material = new Material(Shader.Find("Sprites/Outline"));
        c.myCollider = go.AddComponent<BoxCollider2D>(); // sizes itself to the sprite
        c.myCollider.isTrigger = true;

        return c;
    }
}
