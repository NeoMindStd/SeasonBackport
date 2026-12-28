using SPTushonka.SeasonBackport.FrameRate.Patches;

namespace SPTushonka.SeasonBackport.FrameRate;

public static class FrameRateFeature
{
    public const float ReferenceFrameRate = 60f;

    public static void Enable()
    {
        new JumpMovementPatch().Enable();
        new JumpMotionlessPatch().Enable();
        new ClampRotationPatch().Enable();
        new WeaponEffectorsPatch().Enable();
        new AimSwayPatch().Enable();
        new MountedAimSwayPatch().Enable();
    }
}
