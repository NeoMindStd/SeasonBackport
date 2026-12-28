using System.Reflection;
using HarmonyLib;
using RenderStackStructure.DetailsStructure;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Seasons;

public class GrassPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(DetailResidency), nameof(DetailResidency.Register));
    }

    // The renderer keeps drawing every file that it has registered once
    [PatchPrefix]
    public static void PatchPrefix(ref DetailBakeData data)
    {
        data = SeasonsFeature.FindGrass(data);
    }
}
