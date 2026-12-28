using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using SPTushonka.SeasonBackport.Povodyr;

namespace SPTushonka.SeasonBackport.BodyHitReactions.Patches;

public class BotCreationPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BotOwner), nameof(BotOwner.Create));
    }

    [PatchPostfix]
    private static void PatchPostfix(Player player)
    {
        HitReactionsRaid.Add(player);
        PhantomEyesRaid.Add(player);
    }
}
