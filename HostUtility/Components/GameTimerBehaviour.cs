using System;
using System.Collections;
using AmongUs.GameOptions;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using Il2CppInterop.Runtime.Attributes;
using UnityEngine;
using HostUtility.GameSettings;

namespace HostUtility.Components;

public class GameTimerBehaviour(IntPtr ptr) : MonoBehaviour(ptr)
{
    public static bool Ending { get; private set; }
    public static GameTimerBehaviour Instance { get; private set; }
    private HideAndSeekTimerBar _bar;
    public float timeLeft;
    public float maxTime;

    public void Start()
    {
        if (Instance) 
        {
            Destroy(gameObject);
            return;
        }
        Ending = false;
        Instance = this;
        _bar = GetComponent<HideAndSeekTimerBar>();
        timeLeft = maxTime = GameTimerOptions.Duration.Value;
    }

    public void Update()
    {
        if (Ending || MeetingHud.Instance || ExileController.Instance) return;

        timeLeft = timeLeft - Time.deltaTime;
        _bar.UpdateTimer(timeLeft, maxTime);

        if (timeLeft > 0f || !AmongUsClient.Instance.AmHost) return;

        StartCoroutine(EndGame().WrapToIl2Cpp());
    }

    [HideFromIl2Cpp]
    private IEnumerator EndGame()
    {
        Ending = true;
        if (GameTimerOptions.Draw.Value)
        {
            foreach (var p in PlayerControl.AllPlayerControls)
            {
                if (!p || p.Data == null || p.Data.Disconnected) continue;
                p.RpcSetRole(p.Data.IsDead ? RoleTypes.ImpostorGhost : RoleTypes.Impostor, true);
            }
        }

        yield return new WaitForSeconds(0.5f);
        GameManager.Instance.RpcEndGame(GameOverReason.CrewmatesByVote, false);
        Ending = false;
    }
}
