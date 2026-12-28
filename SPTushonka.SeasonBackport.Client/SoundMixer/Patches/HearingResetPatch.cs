using System.Reflection;
using Audio.Effects;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.SoundMixer.Patches;

internal sealed class HearingResetPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(HearingEffectsController), nameof(HearingEffectsController.Reset));
    }

    // The reset ends with applying the running effects, which opens the highpass again
    [PatchPrefix]
    private static void Prefix()
    {
        HearingHighpass.Close();
    }
}
