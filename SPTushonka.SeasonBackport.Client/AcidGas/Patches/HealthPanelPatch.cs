using System.Reflection;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.AcidGas.Patches;

public class HealthPanelPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(CharacterHealthPanel), nameof(CharacterHealthPanel.UpdateActiveEffects));
    }

    [PatchPostfix]
    private static void PatchPostfix(CharacterHealthPanel __instance)
    {
        var effect = AcidGasRaid.GetEffect(__instance._healthController);
        if (effect != null)
        {
            __instance._bindableEffects.Add(new CharacterHealthPanel.MergedEffectIconData { Description = effect, StackCount = 1 });
        }
    }
}
