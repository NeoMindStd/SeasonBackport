using System.Reflection;
using Audio.ReverbSubsystem;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.AmbientSounds.Patches;

public class ReverbVolumePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(SuperSource), nameof(SuperSource.UpdateSourceVolume));
    }

    [PatchPostfix]
    public static void PatchPostfix(SuperSource __instance)
    {
        var reverb = __instance.TryCast<ReverbSuperSource>();
        if (reverb != null)
        {
            reverb._reverbSourceA.volume = reverb.Source1.volume;
            reverb._reverbSourceB.volume = reverb.Source2.volume;
        }
    }
}
