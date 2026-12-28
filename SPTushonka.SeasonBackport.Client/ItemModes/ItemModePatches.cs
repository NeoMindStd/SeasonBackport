using System.Reflection;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.ItemModes;

public class SkipFireModeAnimationPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(FirearmsAnimator), nameof(FirearmsAnimator.SetFireMode));
    }

    [PatchPrefix]
    public static void PatchPrefix(FirearmsAnimator __instance, ref bool skipAnimation)
    {
        skipAnimation |= ItemModeSwitcher.SkipsHandAnimation(__instance);
    }
}

public class SkipModToggleAnimationPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(FirearmsAnimator), nameof(FirearmsAnimator.ModToggleTrigger));
    }

    [PatchPrefix]
    public static bool PatchPrefix(FirearmsAnimator __instance)
    {
        return !ItemModeSwitcher.SkipsHandAnimation(__instance);
    }
}
