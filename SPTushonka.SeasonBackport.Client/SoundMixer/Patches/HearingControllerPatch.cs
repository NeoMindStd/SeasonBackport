using System.Reflection;
using Audio.Data;
using Audio.Effects;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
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
        __instance._names = new Il2CppStringArray([.. __instance._names, nameof(EchoLowpassFreq)]);
        __instance._defaultValues = new Il2CppStructArray<float>([.. __instance._defaultValues, EchoLowpassDefault])
        {
            [(int)EHearingMixerParameter.WorldHighpassFreq] = HighpassDefault,
        };
        __instance._isApplied = new Il2CppStructArray<bool>(__instance._names.Length);
        HearingHighpass.Watch(__instance._mixer, __instance._isApplied);
    }
}
