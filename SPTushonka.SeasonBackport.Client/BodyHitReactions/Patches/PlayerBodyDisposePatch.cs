using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.BodyHitReactions.Patches;

public class PlayerBodyDisposePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(PlayerBody), nameof(PlayerBody.Dispose));
    }

    [PatchPostfix]
    private static void PatchPostfix(PlayerBody __instance)
    {
        HitReactionsRaid.Current?.DestroyHitEffects(__instance);
    }
}
