using System.Collections.Generic;
using HostUtility.Commands.Arguments;
using HostUtility.Components.Usables;
using UnityEngine;

namespace HostUtility.Commands;

public class UpCommand : ChatCommand
{
    public override string Command => "up";

    public override string Description => "Teleport a player out of the dropship.";

    public override List<CommandArgument> Arguments => new(new[]
    {
        new PlayerArgument("TargetPlayer", player => !player.AmOwner)
    });

    public override void Execute(string[] args)
    {
        if (args.Length == 0 || !UpAndDownConsole.Instance) return;

        var target = (Arguments[0] as PlayerArgument)?.Deserialize(args[0]);
        if (!target) return;

        target.NetTransform.RpcSnapTo(UpAndDownConsole.Instance.transform.position + Vector3.down);
    }
}
