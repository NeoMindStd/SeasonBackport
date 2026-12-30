using System.Reflection;
using EFT;
using EFT.Hideout;
using EFT.UI;
using EFT.UI.Matchmaker;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using Banners = Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppReferenceArray<JsonType.LocationSettings.Location.LocationBanner>;
using Location = JsonType.LocationSettings.Location;

namespace SPTushonka.SeasonBackport.Screens.Loading;

public class MatchmakerBannerLayoutPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(MatchmakerTimeHasCome), nameof(MatchmakerTimeHasCome.Awake));
    }

    [PatchPostfix]
    public static void PatchPostfix(MatchmakerTimeHasCome __instance)
    {
        BannerLayout.Fit(__instance._bannersPanel, __instance._locationName);
    }
}

public class ReconnectionBannerLayoutPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ReconnectionScreen), nameof(ReconnectionScreen.Awake));
    }

    [PatchPostfix]
    public static void PatchPostfix(ReconnectionScreen __instance)
    {
        BannerLayout.Fit(__instance._bannersPanel, __instance._locationName);
    }
}

public class BannerSidePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(MatchmakerBannersPanel), nameof(MatchmakerBannersPanel.Show));
    }

    // The panel uses the side only to add the scav banner
    [PatchPrefix]
    public static void PatchPrefix(Location location, ref ESideType side, out Banners __state)
    {
        __state = location.Banners;
        location.Banners = BannerSides.Filter(__state, side);
        side = ESideType.Pmc;
    }

    [PatchFinalizer]
    public static void PatchFinalizer(Location location, Banners __state)
    {
        if (__state != null)
        {
            location.Banners = __state;
        }
    }
}

public class KeyBindingBannerPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(MatchmakerBannersPanel), nameof(MatchmakerBannersPanel.AddKeyBindingBanner));
    }

    [PatchPostfix]
    public static void PatchPostfix(MatchmakerBannersPanel __instance)
    {
        KeyBindingBanner.Remember(__instance);
    }
}

public class FirstBannerPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(MatchmakerBannersPanel), nameof(MatchmakerBannersPanel.SelectBanner));
    }

    [PatchPrefix]
    public static void PatchPrefix(MatchmakerBannersPanel __instance, ref BannerWithToggle bannerWithToggle)
    {
        bannerWithToggle = KeyBindingBanner.MoveToEnd(__instance, bannerWithToggle);
    }
}

public class GameModeSwitchPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(TarkovApplication), nameof(TarkovApplication.RecreateBackendWithResult));
    }

    [PatchPrefix]
    public static void PatchPrefix(EGameMode gameMode)
    {
        ModeVideo.Mode = gameMode;
    }
}

public class ModeLoadingShowPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(PveGameModeLoadingScreen), nameof(PveGameModeLoadingScreen.Show));
    }

    [PatchPrefix]
    public static bool PatchPrefix(PveGameModeLoadingScreen __instance)
    {
        return !ModeVideo.TryShow(__instance);
    }
}

public class ModeLoadingCompletePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(PveGameModeLoadingScreen), nameof(PveGameModeLoadingScreen.LoadComplete));
    }

    [PatchPrefix]
    public static bool PatchPrefix()
    {
        return !ModeVideo.TryHide();
    }
}
