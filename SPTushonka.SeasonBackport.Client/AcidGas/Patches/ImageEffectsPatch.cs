using System.Reflection;
using EFT.CameraControl;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.AcidGas.Patches;

public class ImageEffectsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(EmptyEffectController), nameof(EmptyEffectController.Update));
    }

    [PatchPrefix]
    private static void PatchPrefix(EmptyEffectController __instance)
    {
        AcidGasRaid.Current?.Images.Restore(__instance);
    }

    [PatchPostfix]
    private static void PatchPostfix(EmptyEffectController __instance)
    {
        AcidGasRaid.Current?.Images.Apply(__instance);
    }
}
