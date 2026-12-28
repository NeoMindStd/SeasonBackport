using System.Reflection;
using EFT.HealthSystem;
using EFT.UI;
using HarmonyLib;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Screens.Fixes;

public class EffectListPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(EffectsPanel), nameof(EffectsPanel.UpdateEffects));
    }

    [PatchPrefix]
    public static void PatchPrefix()
    {
        AfterEffectPatch.HasActiveEffects = false;
    }
}

public class AfterEffectPatch : ModulePatch
{
    internal static bool HasActiveEffects { get; set; }

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(EffectsPanel),
            nameof(EffectsPanel.Method_Private_Void_IEnumerable_1_IHealthEffect_byref___c__DisplayClass11_0_0)
        );
    }

    // The first call adds the active effects and the second one the after effects
    [PatchPrefix]
    public static bool PatchPrefix(EffectsPanel __instance, IEnumerable<IHealthEffect> effects, ref EffectsPanel.__c__DisplayClass11_0 __1)
    {
        if (!HasActiveEffects)
        {
            HasActiveEffects = true;
            return true;
        }

        var enumerator = effects.GetEnumerator();
        var steps = enumerator.Cast<IEnumerator>();
        while (steps.MoveNext())
        {
            var effect = enumerator.Current;
            if (__instance.Method_Private_Boolean_Type_byref___c__DisplayClass11_0_0(effect.Type, ref __1))
            {
                AddNew(__instance, effect, __1.resultList);
            }
        }

        enumerator.Cast<Il2CppSystem.IDisposable>().Dispose();
        return false;
    }

    private static void AddNew(EffectsPanel panel, IHealthEffect effect, List<EffectDescription> descriptions)
    {
        foreach (var variation in effect.DisplayableVariations)
        {
            if (panel._icons.ContainsKey(variation.Type) && EffectsPanel.FindDescription(descriptions, variation.Type) == null)
            {
                descriptions.Add(variation);
            }
        }
    }
}
