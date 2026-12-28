using System.Reflection;
using DG.Tweening;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.MenuGlow;

public class MenuGlowInitPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(EnvironmentUI), nameof(EnvironmentUI.Awake));
    }

    [PatchPrefix]
    public static void PatchPrefix(EnvironmentUI __instance)
    {
        GameModeGlow.Init(__instance);
    }
}

public class GameModeVisualPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(EnvironmentUI), nameof(EnvironmentUI.SetGameModeVisual));
    }

    [PatchPrefix]
    public static bool PatchPrefix(EnvironmentUI __instance, EGameMode __0)
    {
        GameModeGlow.SetGameMode(__instance, __0);
        return false;
    }
}

public class MenuGlowDestroyPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(EnvironmentUI), nameof(EnvironmentUI.OnDestroy));
    }

    [PatchPostfix]
    public static void PatchPostfix(EnvironmentUI __instance)
    {
        __instance._currentSequence.Kill();
    }
}
