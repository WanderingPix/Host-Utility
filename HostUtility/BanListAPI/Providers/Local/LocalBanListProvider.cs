using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Networking;
using InnerNet;

namespace HostUtility.BanListAPI.Providers.Local;

public class LocalBanListProvider : BanListProvider
{
    public override string Name => "Local";
    public override string Owner => "Literally you";

    private HashSet<string> FriendCodes = new(StringComparer.OrdinalIgnoreCase);

    public override void LoadFromCache()
    {
        FriendCodes = File.Exists(FilePath)
            ? File.ReadAllText(FilePath)
                .Split('\n')
                .Select(line => line.Trim())
                .Where(line => line.Length > 0)
                .ToHashSet(StringComparer.OrdinalIgnoreCase)
        : new(StringComparer.OrdinalIgnoreCase);

        State = ProviderState.Initialized;
    }

    public override IEnumerator CoLoadFromCloud()
    {
        LoadFromCache();
        LastFetchTime.Value = DateTime.Today.ToString(
            System.Globalization.CultureInfo.CurrentCulture);
    }

    public override int GetSize()
    {
        return FriendCodes.Count;
    }

    public override bool IsTargetOnBanList(
        ClientData client, out string banReason)
    {
        if (FriendCodes.Contains(client.FriendCode))
        {
            banReason = "Bot Player";
            return true;
        }

        banReason = string.Empty;
        return false;
    }
}
