using System.Reflection;
using EFT.Vehicle;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Btr.Patches;

public class BtrStartPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BTRView), nameof(BTRView.Start));
    }

    [PatchPostfix]
    public static void PatchPostfix(BTRView __instance)
    {
        BtrChassisStore.Create(__instance);
    }
}
