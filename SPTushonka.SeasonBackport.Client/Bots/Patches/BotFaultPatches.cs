using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Bots.Patches;

public class BossCheckPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BossDecider), nameof(BossDecider.Check));
    }

    [PatchPrefix]
    public static bool PatchPrefix(BossDecider __instance)
    {
        return __instance._owner.BotState == EBotState.Active;
    }
}

public class BotActivationPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BotSpawner), nameof(BotSpawner.ActivateBotCallback));
    }

    [PatchPrefix]
    public static bool PatchPrefix(BotSpawner __instance, BotOwner bot)
    {
        if (bot != null)
        {
            return true;
        }

        __instance._inSpawnProcess--;
        return false;
    }
}

public class BotDeathPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BotSpawner), nameof(BotSpawner.BotDied));
    }

    [PatchPostfix]
    public static void PatchPostfix(BotSpawner __instance, BotOwner bot)
    {
        __instance._bots._botsToAdd.Remove(bot);
    }
}

public class PlayerWarningPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Constructor(typeof(WarnPlayerRequest), [typeof(BotOwner), typeof(IPlayer), typeof(PlayerWarnData)]);
    }

    [PatchPrefix]
    public static void PatchPrefix(BotOwner executor)
    {
        executor.WarnData._warnPlayerRequest?.Dispose();
    }
}

public class KillerReportPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BotOwner), nameof(BotOwner.OnBeenKilledByAggressor));
    }

    // A killer who died or left the raid has no body that the group could look for
    [PatchPrefix]
    public static bool PatchPrefix(IPlayer lastAggressor)
    {
        if (lastAggressor == null)
        {
            return false;
        }

        var health = lastAggressor.HealthController;
        var body = lastAggressor.Transform;
        return health != null && health.IsAlive && body != null && body.Original != null;
    }
}
