using System.Reflection;
using EFT.Vehicle;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Btr.Patches;

public class BtrDestroyPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BTRView), nameof(BTRView.OnDestroy));
    }

    [PatchPrefix]
    public static void PatchPrefix(BTRView __instance)
    {
        BtrChassisStore.Remove(__instance);
    }
}
