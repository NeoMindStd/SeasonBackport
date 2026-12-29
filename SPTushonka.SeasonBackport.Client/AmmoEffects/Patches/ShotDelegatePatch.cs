using System.Reflection;
using EFT;
using EFT.Ballistics;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.AmmoEffects.Patches;

public class ShotDelegatePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ClientGameWorld), nameof(ClientGameWorld.ShotDelegate));
    }

    [PatchPrefix]
    public static bool Prefix(Shot shotResult)
    {
        // ShotWarmUpPatch leaves the game without a shot to pass on
        if (shotResult == null)
        {
            return false;
        }

        var bodyPart = shotResult.HittedBallisticCollider?.TryCast<BodyPartCollider>();
        if (bodyPart != null && !shotResult.IsFlyingOutOfTime)
        {
            CurrentHit.BeginHit(shotResult.Ammo.StringTemplateId, shotResult.Player, bodyPart.playerBridge?.iPlayer);
        }

        return true;
    }

    [PatchFinalizer]
    public static void Finalizer()
    {
        CurrentHit.Info = default;
    }
}
