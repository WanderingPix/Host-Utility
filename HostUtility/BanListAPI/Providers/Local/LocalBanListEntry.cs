using System;

namespace HostUtility.BanListAPI.Providers.Local;

public class LocalBanListEntry
{
    public string Name { get; set; }
    public string FriendCode { get; set; }
    public DateTime BannedTimestamp { get; set; }
    public string HatId { get; set; }
    public string SkinId { get; set; }
    public string VisorId { get; set; }
    public byte ColorId { get; set; }
    public string BanReason { get; set; }
    public static LocalBanListEntry Create(PlayerControl player, string reason)
    {
        NetworkedPlayerInfo data = player.Data;
        NetworkedPlayerInfo.PlayerOutfit outfit = data.DefaultOutfit;

        return new LocalBanListEntry
        {
            Name = data.PlayerName,
            FriendCode = data.FriendCode,
            BannedTimestamp = DateTime.UtcNow,
            HatId = outfit.HatId,
            SkinId = outfit.SkinId,
            VisorId = outfit.VisorId,
            ColorId = (byte)outfit.ColorId,
            BanReason = reason
        };
    }
}
