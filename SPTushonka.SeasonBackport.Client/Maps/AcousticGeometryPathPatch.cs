using System.Reflection;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Maps;

public class AcousticGeometryPathPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(MetaXRAcousticGeometry), nameof(MetaXRAcousticGeometry.ReadFileAsync));
    }

    [PatchPrefix]
    private static void PatchPrefix(ref string __0)
    {
        ModFiles.Redirect(ref __0);
    }
}
