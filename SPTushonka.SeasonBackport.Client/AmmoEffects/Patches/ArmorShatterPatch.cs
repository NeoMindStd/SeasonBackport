using System.Reflection;
using EFT.InventoryLogic;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.AmmoEffects.Patches;

internal class ArmorShatterPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ArmorComponent), nameof(ArmorComponent.TryShatter));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return CurrentHit.Info.ArmorDamageReduction < 1f;
    }
}
