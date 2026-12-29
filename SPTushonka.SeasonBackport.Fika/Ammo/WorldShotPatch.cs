using System.Reflection;
using EFT.Ballistics;
using Fika.Core.Main.ClientClasses;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using SPTushonka.SeasonBackport.AmmoEffects.Patches;

namespace SPTushonka.SeasonBackport.Fika.Ammo;

// Fika overrides ClientGameWorld.ShotDelegate without a call to the original
internal class WorldShotPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.DeclaredMethod(typeof(FikaClientGameWorld), nameof(FikaClientGameWorld.ShotDelegate));
    }

    [PatchPrefix]
    public static bool Prefix(Shot shotResult)
    {
        return ShotDelegatePatch.Prefix(shotResult);
    }

    [PatchFinalizer]
    public static void Finalizer()
    {
        ShotDelegatePatch.Finalizer();
    }
}
