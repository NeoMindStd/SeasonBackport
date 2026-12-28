using System.Reflection;
using HarmonyLib;
using Koenigz.PerfectCulling.EFT;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Maps;

public class CullingFilePathPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(PackedCullingGridData), nameof(PackedCullingGridData.GetPackedFilePath));
    }

    [PatchPostfix]
    private static void PatchPostfix(ref string __result)
    {
        ModFiles.Redirect(ref __result);
    }
}
