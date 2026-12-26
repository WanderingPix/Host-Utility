using System;
using System.IO;
using System.Reflection;
using Cpp2IL.Core.Extensions;
using UnityEngine;

namespace HostUtility;

public static class HostUtilityAssets
{
    private static AssetBundle _bundle;
    public static GameObject SuggestionsMenuPrefab;
    public static GameObject ArgumentsMenuPrefab;
    public static Sprite KickButtonSprite;
    public static Sprite LockOptionSprite;
    public static Sprite UnlockOptionSprite;
    public static Sprite FavoriteInactive;
    public static Sprite FavoriteActive;
    public static Sprite FavoriteShine;
    public static Sprite White;
    public static Sprite ArrowConsole;
    public static Sprite CommandButton;

    public static void Initialize()
    {
        try
        {
            string plat = "win";
            if (OperatingSystem.IsAndroid()) plat = "android";
            if (OperatingSystem.IsIOS()) plat = "ios";
            var fs = Assembly.GetAssembly(typeof(HostUtilityPlugin))?.GetManifestResourceStream($"HostUtility.Resources.hostutil-{plat}.bundle");
            _bundle = AssetBundle.LoadFromMemory(fs.ReadBytes());
            SuggestionsMenuPrefab = _bundle.LoadAsset("CommandSuggestionMenu").TryCast<GameObject>();
            ArgumentsMenuPrefab = _bundle.LoadAsset("CommandArgumentsMenu").TryCast<GameObject>();
            KickButtonSprite = SpriteTools.LoadSpriteFromPath("HostUtility.Resources.KickButton.png", typeof(HostUtilityAssets).Assembly, 100);
            LockOptionSprite = SpriteTools.LoadSpriteFromPath("HostUtility.Resources.LockButton.png", typeof(HostUtilityAssets).Assembly, 100);
            UnlockOptionSprite = SpriteTools.LoadSpriteFromPath("HostUtility.Resources.UnlockButton.png", typeof(HostUtilityAssets).Assembly, 100);
            FavoriteInactive = SpriteTools.LoadSpriteFromPath("HostUtility.Resources.StarInactive.png", typeof(HostUtilityAssets).Assembly, 100);
            FavoriteActive = SpriteTools.LoadSpriteFromPath("HostUtility.Resources.StarActive.png", typeof(HostUtilityAssets).Assembly, 100);
            FavoriteShine = SpriteTools.LoadSpriteFromPath("HostUtility.Resources.StarShine.png", typeof(HostUtilityAssets).Assembly, 100);
            White = SpriteTools.LoadSpriteFromPath("HostUtility.Resources.White.png", typeof(HostUtilityAssets).Assembly, 100);
            ArrowConsole = SpriteTools.LoadSpriteFromPath("HostUtility.Resources.ArrowConsole.png", typeof(HostUtilityAssets).Assembly, 256);
            CommandButton = SpriteTools.LoadSpriteFromPath("HostUtility.Resources.CommandsButton.png", typeof(HostUtilityAssets).Assembly, 100);
            _bundle.hideFlags = SuggestionsMenuPrefab!.hideFlags =
                ArgumentsMenuPrefab!.hideFlags = HideFlags.DontUnloadUnusedAsset;
        }
        catch (NullReferenceException nre)
        {
            HostUtilityPlugin.Instance.Log.LogError("Something went wrong during asset loading.\n" + nre.Message);
        }
    }
}
