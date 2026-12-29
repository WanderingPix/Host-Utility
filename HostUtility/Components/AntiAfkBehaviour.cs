using System.Collections.Generic;
using HostUtility.Utilities;
using InnerNet;
using UnityEngine;
using HostUtility.GameSettings;
using System;
namespace HostUtility.Components;

public class AntiAfkBehaviour(IntPtr ptr) : MonoBehaviour(ptr)
{
    public float afkTimer;
    private PlayerControl pc;
    private PlayerPhysics phys;
    private Vector2 cachedPosition;

    public static List<AntiAfkBehaviour> All = new();

    public void Awake()
    {
        pc = GetComponent<PlayerControl>();
        phys = GetComponent<PlayerPhysics>();
        Reset();
        All.Add(this);
    }

    public void OnDestroy()
    {
        All.Remove(this);
    }

    public void Reset()
    {
        afkTimer = SettingTabSingleton<ModerationTab>.Instance.AfkMaxTime.Value;
    }

    public void Update()
    {
        if (MeetingHud.Instance || ExileController.Instance || IntroCutscene.Instance || 
            pc.AmOwner || pc.Data.IsDead) return;
        afkTimer -= Time.deltaTime;
        if (afkTimer < 0) Kick();
    }

    public void FixedUpdate()
    {
        var currPos = pc.GetTruePosition();
        if (Vector2.Distance(currPos, cachedPosition) > 0.15f)
        {
            cachedPosition = currPos;
            Reset();
        }
    }

    public static readonly List<RpcCalls> AfkCancellingRPCs = new()
    {
        RpcCalls.SendChat,
        RpcCalls.SendQuickChat,
        RpcCalls.CheckColor,
        RpcCalls.CheckName,
        RpcCalls.CompleteTask,
        RpcCalls.ReportDeadBody,
        RpcCalls.CheckMurder,
        RpcCalls.CheckProtect,
        RpcCalls.CheckShapeshift,
        RpcCalls.CheckVanish,
        RpcCalls.CheckAppear,
        RpcCalls.UsePlatform,
        RpcCalls.CheckZipline
    };

    public void OnHandleRpc(RpcCalls call)
    {
        if (AfkCancellingRPCs.Contains(call)) Reset();
    }

    public void Kick()
    {
        if (TrackingDataBehaviour.Local.permissions != Permissions.Host) return;
        AmongUsClient.Instance.KickWithReason(pc.Data.ClientId, "Inactivity", true);
        enabled = false;
    }
}
