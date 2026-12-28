using System.Reflection;
using EFT;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using JsonType;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Transits;

public class TransitPointsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(TransitController), nameof(TransitController.InitTransitPoints));
    }

    [PatchPostfix]
    public static void PatchPostfix(
        TransitController __instance,
        Il2CppReferenceArray<LocationSettings.Location.TransitParameters> parameters
    )
    {
        TransitsFeature.AddMissing(__instance, parameters);
    }
}
