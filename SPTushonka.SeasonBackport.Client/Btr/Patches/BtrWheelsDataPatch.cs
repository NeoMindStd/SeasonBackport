using System.Reflection;
using EFT.Vehicle;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Btr.Patches;

public class BtrWheelsDataPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BTRView), nameof(BTRView.InitWheelsData));
    }

    [PatchPostfix]
    public static void PatchPostfix(BTRView __instance)
    {
        BtrChassisStore.Get(__instance)?.Chassis.ApplyWheelSettings();
    }
}
