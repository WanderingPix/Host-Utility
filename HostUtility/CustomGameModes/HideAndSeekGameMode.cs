using AmongUs.GameOptions;
using UnityEngine;
using HostUtility.Components;

namespace HostUtility.CustomGameModes;

public abstract class HideAndSeekGameMode : BaseGameMode
{
    private const float MinimumSeconds = 0f;

    public override GameModes TargetMode => GameModes.HideNSeek;

    public HideAndSeekManager Manager => GameManager.Instance.TryCast<HideAndSeekManager>();
    public LogicGameFlowHnS Flow => Manager.LogicFlowHnS;
    public LogicOptionsHnS Options => Manager.LogicOptionsHnS;
    public LogicHnSDangerLevel DangerLevel => Manager.LogicDangerLevel;
    public LogicRoleSelectionHnS RoleSelection => Manager.LogicRoleSelection.TryCast<LogicRoleSelectionHnS>();
    public HideAndSeekTimerBar TimerBar => Flow.timerBar;

    public void SetHideTime(float seconds)
    {
        if (TrackingDataBehaviour.Local.permissions != Permissions.Host || Flow.IsFinalCountdown) return;

        Flow.AdjustEscapeTimer(Flow.currentHideTime - Mathf.Max(seconds, MinimumSeconds), true);
    }

    public void SetFinalHideTime(float seconds)
    {
        if (TrackingDataBehaviour.Local.permissions != Permissions.Host) return;

        Flow.AdjustFinalEscapeTimer(Flow.currentFinalHideTime - Mathf.Max(seconds, MinimumSeconds));
        Flow.SetDirty();
    }
}
