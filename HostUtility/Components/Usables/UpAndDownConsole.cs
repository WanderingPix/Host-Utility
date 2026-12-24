using UnityEngine;
using System;

namespace HostUtility.Components.Usables;

public class UpAndDownConsole(IntPtr ptr) : MonoBehaviour(ptr)
{
    public bool isActive;
    public BoxCollider2D myCollider;
    public ImageNames UseIcon => ImageNames.FreeplayButton;
    public float UsableDistance => 50f;
    public float PercentCool => 0f;

    public void Use()
    {
        //TODO
    }

    public void SetOutline(bool on, bool mainTarget)
    {
        if (on) myRend.UpdateOutline(Color.white);
        else myRend.UpdateOutline(new Color(0f, 0f, 0f, 0f));
    }

    public float CanUse(NetworkedPlayerInfo pc, out bool canUse, out bool couldUse)
    {
        var num = float.MaxValue;
        var @object = pc.Object;
        couldUse = !pc.IsDead;
        canUse = couldUse;
        if (canUse)
        {
            var truePosition = @object.GetTruePosition();
            var position = transform.position;
            num = Vector2.Distance(truePosition, position);
            canUse &= num <= UsableDistance;
        }

        return num;
    }

    public static UpAndDownConsole Create()
    {
        var go = new GameObject("UpAndDownConsole");
        var c = go.AddComponent<UpAndDownConsole>();
        c.myRend = go.AddComponent<SpriteRenderer>();
        c.myRend.sprite = HostUtilityAssets.ArrowConsole;
        c.myCollider = go.AddComponent<BoxCollider2D>();

        return c;
    }
}
