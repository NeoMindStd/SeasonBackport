using BepInEx.Unity.IL2CPP;
using EFT.CameraControl;
using SPTushonka.Reflection.Patching;
using SPTushonka.SeasonBackport.AmmoEffects.Patches;

namespace SPTushonka.SeasonBackport.AmmoEffects;

internal static class AmmoEffectsFeature
{
    internal static void Enable(BasePlugin plugin)
    {
        CurrentHit.Watch();

        var patches = new PatchManager(plugin);
        patches.AddPatches([
            new WorldCreatePatch(),
            new WorldDisposePatch(),
            new ShotDelegatePatch(),
            new ApplyShotPatch(),
            new EnergyDamagePatch(),
            new ArmorDamagePatch(),
            new ArmorDurabilityPatch(),
            new ArmorShatterPatch(),
            new AimPunchPatch(),
            new HitSoundPatch(typeof(EffectsController)),
            new HitSoundPatch(typeof(EmptyEffectController)),
            new BodyReactionPatch(),
            new BodyBloodPatch(),
            new HitEffectPatch(),
            new HitParticlesPatch(),
            new EnvironmentBloodPatch(),
        ]);
        patches.EnablePatches();
    }
}
