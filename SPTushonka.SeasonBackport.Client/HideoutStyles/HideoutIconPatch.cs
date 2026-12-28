using System.Reflection;
using EFT.Hideout;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.HideoutStyles;

public class HideoutIconPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(HideoutCustomizationIcons), nameof(HideoutCustomizationIcons.GetSprite));
    }

    [PatchPrefix]
    public static void PatchPrefix(HideoutCustomizationIcons __instance)
    {
        HideoutStylesFeature.AddPictures(__instance);
    }
}
