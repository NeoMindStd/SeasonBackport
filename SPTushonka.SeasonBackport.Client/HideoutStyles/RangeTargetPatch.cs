using System.Reflection;
using EFT;
using EFT.Hideout;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.HideoutStyles;

public class RangeTargetPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(HideoutCustomizationController),
            nameof(HideoutCustomizationController.InstallCustomization),
            [typeof(ResourceKey), typeof(EHideoutCustomizationType)]
        );
    }

    [PatchPrefix]
    public static void PatchPrefix(HideoutCustomizationController __instance)
    {
        if (__instance.Icons != null)
        {
            HideoutStylesFeature.AddPictures(__instance.Icons);
        }
    }
}
