using System;
using System.Collections.Generic;
using HostUtility.Utilities;
using InnerNet;
using UnityEngine;

namespace HostUtility.Components;

public class AntiNoclipBehaviour(IntPtr ptr) : MonoBehaviour(ptr)
{
    private const float MinMoveDistance = 0.05f;
    private const float MaxStepDistance = 0.25f;
    private const float HitLifetime = 60f;
    private const int MaxHits = 60;

    public static readonly List<AntiNoclipBehaviour> All = new();

    private readonly Queue<float> hits = new();
    private PlayerControl pc;
    private Vector2 cachedPosition;
    private float activeTime;
    private bool noclipping;

    public void Awake()
    {
        pc = GetComponent<PlayerControl>();
        All.Add(this);
    }

    public void OnDestroy() => All.Remove(this);

    public void FixedUpdate()
    {
        if (!ShouldCheck())
        {
            noclipping = false;
            return;
        }

        activeTime += Time.fixedDeltaTime;

        Vector2 currPos = pc.GetTruePosition();
        Vector2 delta = currPos - cachedPosition;
        float dist = delta.magnitude;
        if (dist <= MinMoveDistance) return;

        if (!noclipping && dist > MaxStepDistance)
        {
            cachedPosition = currPos;
            return;
        }

        noclipping = PhysicsHelpers.AnyNonTriggersBetween(
            cachedPosition, delta / dist, dist, Constants.ShipOnlyMask);

        if (!noclipping)
        {
            cachedPosition = currPos;
            return;
        }

        hits.Enqueue(activeTime);
        while (activeTime - hits.Peek() > HitLifetime) hits.Dequeue();

        if (hits.Count >= MaxHits) Kick();
    }

    private bool ShouldCheck() =>
        pc && pc.Data && !pc.AmOwner &&
        TrackingDataBehaviour.Local.permissions == Permissions.Host &&
        ShipStatus.Instance && !MeetingHud.Instance && !ExileController.Instance &&
        !IntroCutscene.Instance && !pc.Data.IsDead && !pc.inVent &&
        !pc.walkingToVent && !pc.onLadder && !pc.inMovingPlat && !LobbyBehaviour.Instance;

    private void Kick()
    {
        AmongUsClient.Instance.KickWithReason(pc.Data.ClientId, "Noclip", true);
        enabled = false;
    }
}
