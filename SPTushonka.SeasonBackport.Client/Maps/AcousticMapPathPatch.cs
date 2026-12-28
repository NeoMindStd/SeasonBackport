using System.Reflection;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Maps;

public class AcousticMapPathPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(MetaXRAcousticMap), nameof(MetaXRAcousticMap.ReadFileAsync));
    }

    [PatchPrefix]
    private static void PatchPrefix(ref string __0)
    {
        ModFiles.Redirect(ref __0);
    }
}
