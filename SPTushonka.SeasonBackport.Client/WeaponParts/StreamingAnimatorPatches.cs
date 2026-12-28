using System.Reflection;
using EFT.StreamingAnimatorSystem;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace SPTushonka.SeasonBackport.WeaponParts;

public class StreamingAnimatorDonorPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(StreamingAnimator), nameof(StreamingAnimator.SetDonorAnimator));
    }

    [PatchPrefix]
    public static void PatchPrefix(StreamingAnimator __instance)
    {
        if (__instance._donorAnimator != null)
        {
            __instance.Unsubscribe();
        }
    }

    [PatchPostfix]
    public static void PatchPostfix(StreamingAnimator __instance)
    {
        var recipient = __instance._recipientAnimator;
        if (!recipient.gameObject.activeInHierarchy)
        {
            return;
        }

        var donor = __instance._donorAnimator;
        foreach (var parameter in recipient.parameters)
        {
            var hash = parameter.nameHash;
            if (!__instance.CanSetParam(hash) || !donor.HasParameter(hash))
            {
                continue;
            }

            switch (parameter.type)
            {
                case AnimatorControllerParameterType.Float:
                    recipient.SetFloat(hash, donor.GetFloat(hash));
                    break;
                case AnimatorControllerParameterType.Int:
                    recipient.SetInteger(hash, donor.GetInteger(hash));
                    break;
                case AnimatorControllerParameterType.Bool:
                    recipient.SetBool(hash, donor.GetBool(hash));
                    break;
            }
        }
    }
}

public class StreamingAnimatorClearPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(StreamingAnimator), nameof(StreamingAnimator.ClearData));
    }

    [PatchPrefix]
    public static bool PatchPrefix(StreamingAnimator __instance)
    {
        if (__instance._donorAnimator != null)
        {
            return true;
        }

        __instance._streamingParamsHashset.Clear();
        __instance.enabled = false;
        return false;
    }

    // OnEnable drops the state it kept for the next owner when that state is too old
    [PatchPostfix]
    public static void PatchPostfix(StreamingAnimator __instance)
    {
        __instance._cachedTime = 0f;
    }
}
