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
    public static void PatchPrefix(float __1, out float? __state)
    {
        var settings = EFTHardSettings.Instance;
        var preservation = settings.IdleStateMotionPreservation;
        __state = preservation;
        settings.IdleStateMotionPreservation = MotionPreservation.GetFactor(preservation, __1);
    }

    // All players and bots share this setting. A postfix would leave it changed when the game's method throws
    [PatchFinalizer]
    public static void PatchFinalizer(float? __state)
    {
        if (__state != null)
        {
            EFTHardSettings.Instance.IdleStateMotionPreservation = __state.Value;
        }
    }
}
