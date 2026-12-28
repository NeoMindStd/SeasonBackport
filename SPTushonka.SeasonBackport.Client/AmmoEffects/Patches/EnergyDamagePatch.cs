using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.AmmoEffects.Patches;

internal class EnergyDamagePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Player), nameof(Player.ApplyDamageInfo));
    }

    [PatchPostfix]
    public static void Postfix(Player __instance)
    {
        if (CurrentHit.Info.EnergyDamage > 0f)
        {
            __instance.ActiveHealthController?.ChangeEnergy(-CurrentHit.Info.EnergyDamage, null);
        }
    }
}
