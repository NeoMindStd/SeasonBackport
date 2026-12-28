using System.IO;
using System.Reflection;
using HarmonyLib;
using Koenigz.PerfectCulling.EFT;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Seasons;

public class RoofCellsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(PerfectCullingAdaptiveGrid.__c__DisplayClass30_0),
            nameof(PerfectCullingAdaptiveGrid.__c__DisplayClass30_0._RuntimeLoadExternalDataAsync_b__0)
        );
    }

    [PatchPrefix]
    private static bool PatchPrefix(PerfectCullingAdaptiveGrid.__c__DisplayClass30_0 __instance)
    {
        var file = new FileInfo(__instance.filePath);
        if (!file.Exists || file.Length != RoofCells.FileSize)
        {
            return true;
        }

        __instance.__4__this._packedData._data = RoofCells.Load(file);
        return false;
    }
}
