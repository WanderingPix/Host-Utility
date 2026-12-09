using System;
using UnityEngine;

namespace HostUtility.Components.UI;

public class ScrollShowerBehaviour(IntPtr ptr) : MonoBehaviour(ptr)
{
    public GameObject target;
    public Scroller targetScroller;
    public float minPercentage;
    public bool bottomOnly;
    private void LateUpdate()
    {
        bool show = bottomOnly ? targetScroller.AtBottom : targetScroller.GetScrollPercY() > minPercentage;
        if (show)
        {
            if (target.active) return;
            target.SetActive(true);
            StartCoroutine(Effects.Bloop(0, target.transform, 1, .5f));
        }
        else target.SetActive(false);
    }
}