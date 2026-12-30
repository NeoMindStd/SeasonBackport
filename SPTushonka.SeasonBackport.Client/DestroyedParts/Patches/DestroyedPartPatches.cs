using System.Reflection;
using EFT.Ballistics;
using EFT.HealthSystem;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.DestroyedParts.Patches;

public class ApplyDamagePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ActiveHealthController), nameof(ActiveHealthController.ApplyDamage));
    }

    [PatchPrefix]
    public static void PatchPrefix(ActiveHealthController __instance, EBodyPart __0, float __1, DamageInfo __2, out bool __state)
    {
        __state = TryToKillAfterDestroyPartPatch.IsHarmless;
        TryToKillAfterDestroyPartPatch.IsHarmless =
            __0 is EBodyPart.Head or EBodyPart.Chest && !DoesDamage(__instance, __0, __1, __2) && __instance.BodyState[__0].IsDestroyed;
    }

    [PatchFinalizer]
    public static void PatchFinalizer(bool __state)
    {
        TryToKillAfterDestroyPartPatch.IsHarmless = __state;
    }

    private static bool DoesDamage(ActiveHealthController health, EBodyPart bodyPart, float damage, DamageInfo info)
    {
        if (damage <= 0f)
        {
            return false;
        }

        if (health.DamageMultiplier <= 0f && (bodyPart != EBodyPart.Head || !info.DamageType.IsEnemyDamage()))
        {
            return false;
        }

        return !info.DamageType.IsEnvironmental()
            || BaseHealthController<ActiveHealthController.Effect>
                ._settings
                .ProfileHealthSettings
                .BodyPartsSettings[bodyPart]
                .EnvironmentDamageMultiplier > 0f;
    }
}

public class TryToKillAfterDestroyPartPatch : ModulePatch
{
    public static bool IsHarmless { get; set; }

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ActiveHealthController), nameof(ActiveHealthController.TryToKillAfterDestroyPart));
    }

    [PatchPrefix]
    public static bool PatchPrefix()
    {
        return !IsHarmless;
    }
}
