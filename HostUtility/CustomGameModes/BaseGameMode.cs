using System.Collections.Generic;
using AmongUs.GameOptions;

namespace HostUtility.CustomGameModes;

public abstract class BaseGameMode
{
    public abstract string Name { get; }
    public abstract GameModes TargetMode { get; }
    public virtual bool BypassKillChecks => false;

    public abstract void AssignRoles();

    public virtual void FixedUpdate()
    {
    }

    public virtual bool CanSabotage(PlayerControl player, SystemTypes system) => true;

    public virtual void OnDeath(PlayerControl player, DeathReason reason)
    {
    }

    public virtual bool OnMurder(PlayerControl killer, PlayerControl target) => true;

    public virtual bool CanStartMeeting(PlayerControl player, NetworkedPlayerInfo target) => true;
    
    public virtual void OnMeetingStart()
    {
        
    }

    public virtual void OnMeetingEnd()
    {
    }

    public virtual void OnRoundStart(int roundIndex)
    {
    }

    public abstract bool CheckGameEnd();

    public virtual List<PlayerControl> GetAlivePlayers()
    {
        var alivePlayers = new List<PlayerControl>();

        foreach (var player in PlayerControl.AllPlayerControls)
        {
            if (player.Data != null && !player.Data.IsDead && !player.Data.Disconnected)
            {
                alivePlayers.Add(player);
            }
        }

        return alivePlayers;
    }
}
