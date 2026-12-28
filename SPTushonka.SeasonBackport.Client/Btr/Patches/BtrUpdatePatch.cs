using System.Reflection;
using EFT.Vehicle;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Btr.Patches;

public class BtrUpdatePatch : ModulePatch
{
    private const float MinInterpolatedSpeed = 0.1f;

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BTRView), nameof(BTRView.Update));
    }

    // The original starts the old springs, which register the body for physics and never take it out again
    [PatchPrefix]
    public static bool PatchPrefix(BTRView __instance)
    {
        var drive = BtrChassisStore.Get(__instance);
        if (drive == null)
        {
            return false;
        }

        var speed = __instance.CurrentSpeed;
        var runs = __instance.BtrState == EBtrState.Running;
        if (__instance.enableSyncPosition && !__instance._offlineGame)
        {
            __instance._interpolator.Interpolate(runs && speed > MinInterpolatedSpeed);
        }

        drive.Suspension.UpdateDriveState(speed > 0f && runs, speed == 0f, __instance.ActivateSuspensionTime, Time.deltaTime);
        drive.Chassis.Tick(runs, speed, __instance.inertiaSuspension);
        return false;
    }
}
