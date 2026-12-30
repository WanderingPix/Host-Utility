using System.Collections.Generic;
using AmongUs.GameOptions;
using Hazel;
using UnityEngine;
using TMPro;

namespace HostUtility.CustomGameModes.HideAndSeek;

public class FreeForAllGameMode : HideAndSeekGameMode
{
    private const float VentSeconds = 5f;

    private readonly List<(PlayerControl Player, int VentId)> ventedPlayers = new();
    private float ventTimer;

    public override string Name => "Free For All";

    public override bool BypassKillChecks => true;
    
    public override bool CanSabotage(PlayerControl player, SystemTypes system) => false;

    public override bool CanStartMeeting(PlayerControl player, NetworkedPlayerInfo target) => false;

    public override bool CheckGameEnd() => false;

    public override void AssignRoles()
    {
        ventedPlayers.Clear();
        ventTimer = default;

        foreach (var viewer in PlayerControl.AllPlayerControls)
        {
            viewer.RpcSetName($"<color=#{ColorUtility.ToHtmlStringRGB(Palette.PlayerColors[viewer.Data.DefaultOutfit.ColorId])}>{viewer.Data.PlayerName}</color>");
            foreach (var player in PlayerControl.AllPlayerControls)
            {
                var role = player.PlayerId == viewer.PlayerId ? RoleTypes.Impostor : RoleTypes.Crewmate;

                if (viewer.AmOwner)
                {
                    player.StartCoroutine(player.CoSetRole(role, false));
                    continue;
                }

                var writer = AmongUsClient.Instance.StartRpcImmediately(player.NetId, (byte)RpcCalls.SetRole, SendOption.Reliable, viewer.OwnerId);
                writer.Write((ushort)role);
                writer.Write(false);
                AmongUsClient.Instance.FinishRpcImmediately(writer);
            }
        }
    }

    public override void OnRoundStart(int roundIndex)
    {
        var vents = ShipStatus.Instance.AllVents;

        foreach (var player in GetAlivePlayers())
        {
            var vent = vents[Random.Range(0, vents.Length)];
            player.NetTransform.RpcSnapTo(vent.transform.position);
            player.MyPhysics.RpcEnterVent(vent.Id);
            ventedPlayers.Add((player, vent.Id));

            //gradient logic
            int colorId = player.CurrentOutfit.ColorId;
            if (colorId < 0 || colorId >= Palette.PlayerColors.Length) return;

            var text = player.cosmetics.nameText;
            Color bottom = Palette.PlayerColors[colorId];

            text.overrideColorTags = true;
            text.color = Color.white;
            text.enableVertexGradient = true;
            text.colorGradient = new VertexGradient(Color.white, Color.white, bottom, bottom);

            //body type
            player.MyPhysics.SetBodyType(PlayerBodyTypes.Seeker);
        }

        ventTimer = VentSeconds;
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
}
