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
    public static void Prefix(Shot shotResult)
    {
        var bodyPart = shotResult.HittedBallisticCollider?.TryCast<BodyPartCollider>();
        if (bodyPart != null && !shotResult.IsFlyingOutOfTime)
        {
            CurrentHit.BeginHit(shotResult.Ammo.StringTemplateId, shotResult.Player, bodyPart.playerBridge?.iPlayer);
        }
    }

    [PatchFinalizer]
    public static void Finalizer()
    {
        CurrentHit.Info = default;
    }
}
