using System.Linq;

namespace HostUtility.BanListAPI;

public static class BanListSingleton<T> where T : BanListProvider
{
    public static T Instance =>
        BanListManager.Providers?.OfType<T>().FirstOrDefault();
}
