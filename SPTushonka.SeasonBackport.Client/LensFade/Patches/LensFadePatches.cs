using System.Reflection;
using EFT.Animations;
using EFT.CameraControl;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.LensFade.Patches;

public class UpdateOpticSightsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ProceduralWeaponAnimation), nameof(ProceduralWeaponAnimation.UpdateOpticSights));
    }

    [PatchPrefix]
    public static void PatchPrefix(ProceduralWeaponAnimation __instance, bool __0)
    {
        ForceLensFadePatch.KeepsLens = __0 && __instance.ScopeAimTransforms.Count > 0 && !__instance.CurrentScope.UsesOpticCamera;
    }

    [PatchFinalizer]
    public static void PatchFinalizer()
    {
        ForceLensFadePatch.KeepsLens = false;
    }
}

public class ForceLensFadePatch : ModulePatch
{
    public static bool KeepsLens { get; set; }

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(OpticSight), nameof(OpticSight.ForceLensFade));
    }

    [PatchPrefix]
    public static bool PatchPrefix()
    {
        return !KeepsLens;
    }
}
