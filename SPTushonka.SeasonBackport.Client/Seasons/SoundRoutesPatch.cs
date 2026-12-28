using System.Reflection;
using Audio.SpatialSystem;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Seasons;

public class SoundRoutesPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(SpatialAudioDataContainer), nameof(SpatialAudioDataContainer.FinalizeRoutesData));
    }

    // The game has read its own file here and packs the routes next
    [PatchPrefix]
    public static void PatchPrefix(SpatialAudioDataContainer __instance)
    {
        SoundRooms.AddRoutes(__instance);
    }
}
