using System.Reflection;
using Audio.SpatialSystem;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Maps;

public class AudioBakePathPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(AudioBakeDataReader), nameof(AudioBakeDataReader.ReadAndWriteToDataContainerCoroutine));
    }

    [PatchPrefix]
    private static void PatchPrefix(ref string __0)
    {
        ModFiles.Redirect(ref __0);
    }
}
