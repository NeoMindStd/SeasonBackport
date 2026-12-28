using System.Reflection;
using EFT.Interactive;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.ExitCars;

public class ExitCarStartPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ExfiltrationSubscriber), nameof(ExfiltrationSubscriber.Start));
    }

    [PatchPostfix]
    public static void PatchPostfix(ExfiltrationSubscriber __instance)
    {
        var car = __instance.TryCast<CarExtraction>();
        if (car != null)
        {
            ExitCar.Prepare(car);
        }
    }
}

public class ExitCarStatusPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ExfiltrationSubscriber), nameof(ExfiltrationSubscriber.OnStatusChangedHandler));
    }

    [PatchPrefix]
    public static void PatchPrefix(ExfiltrationSubscriber __instance, ExfiltrationPoint __0)
    {
        var car = __instance.TryCast<CarExtraction>();
        if (car != null)
        {
            ExitCar.ApplyPhysicalState(car, __0.Status);
        }
    }
}

public class ExitCarDeparturePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(CarExtraction), nameof(CarExtraction.Play));
    }

    // The car stops after a few seconds when its driver still waits to fall asleep
    [PatchPrefix]
    public static void PatchPrefix(CarExtraction __instance, bool __0)
    {
        if (!__0)
        {
            __instance.Driver.StopAllCoroutines();
        }
    }
}
