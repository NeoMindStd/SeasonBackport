using System.Reflection;
using EFT;
using EFT.UI.Matchmaker;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Screens.Fixes;

public class ScavSideSwitchPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(MatchMakerSideSelectionScreen), nameof(MatchMakerSideSelectionScreen.SetScavAvailable));
    }

    [PatchPostfix]
    public static void PatchPostfix(MatchMakerSideSelectionScreen __instance)
    {
        if (__instance._sideType == ESideType.Savage && !__instance.ScavAvailable)
        {
            __instance.SetSelectedSide(ESideType.Pmc);
        }
    }
}

public class ScavSideNextPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(MatchMakerSideSelectionScreen), nameof(MatchMakerSideSelectionScreen._Awake_b__42_5));
    }

    [PatchPrefix]
    public static bool PatchPrefix(MatchMakerSideSelectionScreen __instance)
    {
        return __instance._sideType != ESideType.Savage || __instance.ScavAvailable;
    }
}
