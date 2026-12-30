using System.Reflection;
using EFT.Interactive;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.BodyHitReactions.Patches;

public class CorpsePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.DeclaredMethod(typeof(Corpse), nameof(Corpse.Init));
    }

    [PatchPostfix]
    private static void PatchPostfix(Corpse __instance)
    {
        var playerBody = __instance.PlayerBody;
        if (playerBody != null)
        {
            HitReactionsRaid.Current?.OnDeath(playerBody);
        }
    }
}
