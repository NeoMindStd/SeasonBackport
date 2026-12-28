using System.Reflection;
using EFT.InventoryLogic;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.AmmoEffects.Patches;

internal class ArmorDamagePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ArmorComponent), nameof(ArmorComponent.ApplyDamage));
    }

    [PatchPostfix]
    public static void Postfix(ref float __result)
    {
        __result *= 1f - CurrentHit.Info.ArmorDamageReduction;
    }
}
