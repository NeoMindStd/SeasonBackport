using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.AnimationEvents.Patches;

public class StreamingAnimatorsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Firearms), nameof(Firearms.OnReturnToPool));
    }

    [PatchPrefix]
    public static void PatchPrefix(Firearms __instance)
    {
        var animators = __instance._streamingAnimators;
        if (animators == null)
        {
            return;
        }

        foreach (var animator in animators)
        {
            animator.Value.ClearData();
        }

        animators.Clear();
    }
}
