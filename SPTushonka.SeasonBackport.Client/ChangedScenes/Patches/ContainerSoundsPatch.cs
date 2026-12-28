using System.Reflection;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.ChangedScenes.Patches;

public class ContainerSoundsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(MetaXRAcousticMap), nameof(MetaXRAcousticMap.Start));
    }

    // Start collects the sound shapes of all scenes
    [PatchPrefix]
    public static void PatchPrefix(MetaXRAcousticMap __instance)
    {
        ContainerSounds.Add(__instance);
    }
}
