using System.Reflection;
using EFT.InventoryLogic;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.AmmoEffects.Patches;

internal class ArmorDurabilityPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ArmorComponent), nameof(ArmorComponent.ApplyDurabilityDamage));
    }

    [PatchPrefix]
    public static bool Prefix(ref float armorDamage)
    {
        if (CurrentHit.Info.ArmorDamageReduction == 0f)
        {
            return true;
        }

        armorDamage *= 1f - CurrentHit.Info.ArmorDamageReduction;
        return armorDamage > 0f;
    }
}
