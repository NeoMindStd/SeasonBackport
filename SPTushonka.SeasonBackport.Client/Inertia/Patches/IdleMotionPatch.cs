using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Inertia.Patches;

public class IdleMotionPatch : ModulePatch
{
    // The idle states of players and zombies share one native BlendMotion. Patching it crashes the game once a zombie stands still
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(MovementState), nameof(MovementState.ApplyMotion));
    }

    [PatchPrefix]
    public static void PatchPrefix(float __1, out float __state)
    {
        var settings = EFTHardSettings.Instance;
        __state = settings.IdleStateMotionPreservation;
        settings.IdleStateMotionPreservation = MotionPreservation.GetFactor(__state, __1);
    }

    [PatchPostfix]
    public static void PatchPostfix(float __state)
    {
        EFTHardSettings.Instance.IdleStateMotionPreservation = __state;
    }
}
