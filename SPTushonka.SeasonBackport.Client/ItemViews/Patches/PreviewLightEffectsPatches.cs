using System.Reflection;
using EFT.UI.WeaponModding;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.ItemViews.Patches;

public class HidePreviewLightEffectsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(WeaponPreview), nameof(WeaponPreview.SetPreviewMaskToChildrenLights));
    }

    [PatchPostfix]
    public static void PatchPostfix(WeaponPreview __instance)
    {
        PreviewLightEffects.Disable(__instance);
    }
}

public class RestorePreviewLightEffectsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(WeaponPreview), nameof(WeaponPreview.RestorePreviousObjectLightMasks));
    }

    [PatchPostfix]
    public static void PatchPostfix(WeaponPreview __instance)
    {
        PreviewLightEffects.Restore(__instance);
    }
}
