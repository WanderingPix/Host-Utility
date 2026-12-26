using System.Collections.Generic;
using HostUtility.Commands.Arguments;
using HostUtility.Components.Usables;

namespace HostUtility.Commands;

public class DownCommand : ChatCommand
{
    public override string Command => "down";

    public override string Description => "Teleport inside the dropship.";

    public override List<CommandArgument> Arguments => [];

    public override void Execute(string[] args)
    {
        PlayerControl.LocalPlayer.transform.position = UpAndDownConsole.Instance.transform.position + Vector3.up;
    }
}
