
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Networking;
using InnerNet;

namespace HostUtility.BanListAPI.Providers.AUGL;

public class AUGLBanListProvider : BanListProvider
{
    public override string Name => "AUGL";
    public override string Owner => "AUGL";

    private const string BotListUrl =
        "https://raw.githubusercontent.com/WanderingPix/Host-Utility/refs/heads/master/augl-bot-list.txt";

    private HashSet<string> FriendCodes = new(StringComparer.OrdinalIgnoreCase);

    public override void LoadFromCache()
    {
        // No local cache.
        State = ProviderState.Initialized;
    }

    public override IEnumerator CoLoadFromCloud()
    {
        var plugin = HostUtilityPlugin.Instance;

        plugin.Log.LogInfo("Fetching AUGL bot friend codes.");

        var request = UnityWebRequest.Get(BotListUrl);
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            plugin.Log.LogError($"Failed to fetch AUGL bot list: {request.error}");
            State = ProviderState.Failed;
            yield break;
        }

        FriendCodes = new HashSet<string>(
            request.downloadHandler.text
                .Split('\n')
                .Select(fc => fc.Trim())
                .Where(fc => !string.IsNullOrEmpty(fc)),
            StringComparer.OrdinalIgnoreCase
        );

        plugin.Log.LogInfo($"Loaded {FriendCodes.Count} AUGL bot friend codes.");

        State = ProviderState.Initialized;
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
