using System.Reflection;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.AcidGas.Patches;

public class BodyPartPanelPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(EffectsPanel), nameof(EffectsPanel.UpdateEffects));
    }

    [PatchPostfix]
    private static void PatchPostfix(EffectsPanel __instance)
    {
        if (__instance._bodyPart != EBodyPart.Head || __instance._effectsFilterList != null)
        {
            return;
        }

        var effect = AcidGasRaid.GetEffect(__instance._healthController);
        if (effect != null)
        {
            __instance._bindableActiveEffects.Add(effect);
        }
    }
}
