using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Networking;
using InnerNet;
using System.IO;
using System.Text.Json;

namespace HostUtility.BanListAPI.Providers.Local;

public class LocalBanListProvider : BanListProvider
{
    public override string Name => "Local";
    public override string Owner => "Literally you";

    private HashSet<string> FriendCodes = new(StringComparer.OrdinalIgnoreCase);
    private List<LocalBanListEntry> Entries = new();
    
    public override IEnumerator CoLoadFromCloud()
    {
        LoadFromCache();
        LastFetchTime.Value = DateTime.Today.ToString(
            System.Globalization.CultureInfo.CurrentCulture);
        yield break;
    }
    public override void LoadFromCache()
    {
        Entries = File.Exists(HostUtilityDirectories.LocalBanListDir)
            ? JsonSerializer.Deserialize<List<LocalBanListEntry>>(
                File.ReadAllText(HostUtilityDirectories.LocalBanListDir))
            : new();

        State = ProviderState.Initialized;
    }

    public void AddEntry(LocalBanListEntry entry)
    {
        if (string.IsNullOrEmpty(entry.FriendCode)) return;

        Entries.RemoveAll(existing => string.Equals(
            existing.FriendCode, entry.FriendCode,
            StringComparison.OrdinalIgnoreCase));
            Entries.Add(entry);
        Save();
    }

    private void Save()
    {
        File.WriteAllText(HostUtilityDirectories.LocalBanListDir, JsonSerializer.Serialize(
            Entries, new JsonSerializerOptions { WriteIndented = true }));
    }

    public override int GetSize()
    {
        return Entries.Count;
    }

    public override bool IsTargetOnBanList(
        ClientData client, out string banReason)
    {
        LocalBanListEntry match = string.IsNullOrEmpty(client.FriendCode)
            ? null
            : Entries.FirstOrDefault(entry => string.Equals(
                entry.FriendCode, client.FriendCode,
                StringComparison.OrdinalIgnoreCase));

        banReason = match?.BanReason ?? string.Empty;
            return match != null;
    }
}
