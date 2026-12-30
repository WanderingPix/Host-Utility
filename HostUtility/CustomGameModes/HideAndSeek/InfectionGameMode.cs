using System.Collections.Generic;
using AmongUs.GameOptions;
using Hazel;
using UnityEngine;

namespace HostUtility.CustomGameModes.HideAndSeek;

public class InfectionGameMode : HideAndSeekGameMode
{
    public override string Name => "Infection";

    public override bool BypassKillChecks => true;
    
    public override bool CanSabotage(PlayerControl player, SystemTypes system) => false;

    public override bool CanStartMeeting(PlayerControl player, NetworkedPlayerInfo target) => false;

    public override bool CheckGameEnd() => true;

    public override void AssignRoles()
    {
        var players = PlayerControl.AllPlayerControls.ToArray().Where(p => p.Data != null && !p.Data.Disconnected).ToArray();
        var seeker = players[Random.Range(0, players.Length)];

        foreach (var player in players)
        player.RpcSetRole(player == seeker ? RoleTypes.Impostor : RoleTypes.Crewmate, true);
    }
    
    public override void FixedUpdate()
    {
        if (ventTimer <= 0) return;
        ventTimer -= Time.fixedDeltaTime;
        if (ventTimer > 0) return;

        foreach (var (player, ventId) in ventedPlayers)
        {
            if (player) player.MyPhysics.RpcBootFromVent(ventId);
        }

        ventedPlayers.Clear();
    }

    public override bool OnMurder(PlayerControl killer, PlayerControl target)
    {
        if (killer.Data.IsDead || target.Data.IsDead || target.inVent || target.Data.Role.IsImpostor) return false;

        target.RpcSetRole(RoleTypes.Impostor, true);
        return false;
    }
}
