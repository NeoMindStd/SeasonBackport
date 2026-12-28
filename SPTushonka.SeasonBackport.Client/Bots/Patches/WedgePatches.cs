using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using SPTushonka.SeasonBackport.Povodyr.Brain;

namespace SPTushonka.SeasonBackport.Bots.Patches;

public class WedgeLayerPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Constructor(typeof(BaseWedgeLayer), [typeof(BotOwner), typeof(int)]);
    }

    [PatchPostfix]
    public static void PatchPostfix(BaseWedgeLayer __instance)
    {
        __instance.EnsureTactics();
    }
}

public class WedgeBossFoundPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BotFollower), nameof(BotFollower.BossFindAction));
    }

    // The layers drop their tactics when they find a boss that is not Wedge
    [PatchPostfix]
    public static void PatchPostfix(BotFollower __instance)
    {
        var brain = __instance._owner.Brain?.BaseBrain;
        if (brain == null)
        {
            return;
        }

        foreach (var pair in brain._layers)
        {
            pair.Value.TryCast<BaseWedgeLayer>()?.EnsureTactics();
        }
    }
}

public class WedgeFlankPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BossWedge), nameof(BossWedge.ShallDeferFlankBecauseRecentGroupFlank));
    }

    [PatchPrefix]
    public static bool PatchPrefix(BossWedge __instance)
    {
        return !__instance.IsLocal;
    }
}

public class WedgeHelpPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(WedgeRooms), nameof(WedgeRooms.WannaHelp));
    }

    [PatchPrefix]
    public static bool PatchPrefix(WedgeRooms __instance)
    {
        return !__instance._boss.BossLogic.IsLocal;
    }
}

public class WedgeSectorPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BaseWedgeLayer), nameof(BaseWedgeLayer.TryChangeSectorOrHold));
    }

    // The game reads the position of the next sector without asking whether there is one
    [PatchPrefix]
    public static bool PatchPrefix(
        BaseWedgeLayer __instance,
        ref AICoreActionResult<BotLogicDecision, CoreActionResultParams> result,
        ref bool __result
    )
    {
        var tactics = __instance._boss.BossLogic;
        if (tactics._allWedgeZones.Count != 1 || !tactics.IsEnemyAtMyZone(__instance._owner.Memory.GoalEnemy.Person, out _))
        {
            return true;
        }

        result = LayerResult.Do(BotLogicDecision.holdPosition, "np2h");
        __result = true;
        return false;
    }
}
