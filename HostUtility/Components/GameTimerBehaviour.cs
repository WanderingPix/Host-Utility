using UnityEngine;

namespace HostUtility.Components;

public class GameTimerBehaviour(IntPtr ptr) : MonoBehaviour(ptr)
{
    private HideAndSeekTimerBar _bar;
    public float timeLeft:
    public float maxTime;
    public void Start()
    {
        _bar = GetComponent<HideAndSeekTimerBar>();
        timeLeft = maxTime = GameTimerOptions.Duration.Value;
    }
    public void Update()
    {
        if (MeetingHud.Instance) return;
        if (timeLeft < 0)
        {
            StartCoroutine(EndGame().WrapToIl2Cpp());
            return;
        }
        timeLeft -= Time.deltaTime;
        _bar.UpdateTimer(timeLeft, maxTime);
    }
    public IEnumerator EndGame()
    {
        foreach (var p in PlayerControl.AllPlayerControls)
        {
            if (!p.Data.Role.IsImpostor) p.RpcSetRole(RoleTypes.Impostor, true);
        }
        GameManager.Instance.RpcEndGame(GameOverReason.CrewmatesByVote, false)
    }
}
