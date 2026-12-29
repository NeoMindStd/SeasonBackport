using System.Reflection;
using Audio.Data;
using Audio.Effects;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine.Audio;

namespace SPTushonka.SeasonBackport.SoundMixer.Patches;

internal sealed class HearingControllerPatch : ModulePatch
{
    public const EHearingMixerParameter EchoLowpassFreq = (EHearingMixerParameter)17;

    private const float HighpassDefault = 20f;
    private const float EchoLowpassDefault = 22000f;

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Constructor(typeof(HearingEffectsController), [typeof(AudioMixer), typeof(AudioMixerDataContainer)]);
    }

    [PatchPostfix]
    private static void Postfix(HearingEffectsController __instance)
    {
        __instance._names[(int)EchoLowpassFreq] = nameof(EchoLowpassFreq);
        __instance._defaultValues[(int)EchoLowpassFreq] = EchoLowpassDefault;
        __instance._defaultValues[(int)EHearingMixerParameter.WorldHighpassFreq] = HighpassDefault;
        HearingHighpass.Watch(__instance._mixer, __instance._isApplied);
    }
}
