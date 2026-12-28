using System.Reflection;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Bushes;

public class SilentPlantsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(SeasonsController), nameof(SeasonsController.Run));
    }

    [PatchPostfix]
    public static void PatchPostfix()
    {
        SilentPlants.AddBushes();
    }
}
