using System.Reflection;
using Audio.Effects;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.SoundMixer.Patches;

internal sealed class HearingApplyPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(HearingEffectsController), nameof(HearingEffectsController.Apply));
    }

    [PatchPostfix]
    private static void Postfix()
    {
        HearingHighpass.Update();
    }
}
