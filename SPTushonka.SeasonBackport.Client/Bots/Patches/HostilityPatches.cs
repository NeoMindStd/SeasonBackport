using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Bots.Patches;

public class NeutralRolesPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Constructor(
            typeof(BotGroupInnerHostilityData),
            [typeof(IBotsGroup), typeof(BotSettingsComponents), typeof(AdditionalHostilitySettings), typeof(int)]
        );
    }

    [PatchPostfix]
    public static void PatchPostfix(BotGroupInnerHostilityData __instance, AdditionalHostilitySettings initialBotBackendHostility)
    {
        NeutralRoles.Remember(__instance, initialBotBackendHostility);
    }
}

public class BackendHostilityPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(BackendAdditionalHostilityMainCheckHostilityRule),
            nameof(BackendAdditionalHostilityMainCheckHostilityRule.EvaluateHostility),
            [typeof(BotGroupInnerHostilityData), typeof(BotHostilityData)]
        );
    }

    [PatchPostfix]
    public static void PatchPostfix(
        BotGroupInnerHostilityData botGroupHostilityData,
        BotHostilityData botHostilityData,
        ref BotHostilityStatus __result
    )
    {
        if (__result != BotHostilityStatus.Undefined)
        {
            return;
        }

        var role = botHostilityData.Role;
        if (
            NeutralRoles.Contains(botGroupHostilityData, role)
            || botGroupHostilityData.EnemiesByDefault.Contains(role)
                && botGroupHostilityData.ChancedEnemiesByBackendHostility.ContainsKey(role)
        )
        {
            __result = BotHostilityStatus.Neutral;
        }
    }
}

public class BtrGunnerHostilityPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(BtrSupportHostilityRule),
            nameof(BtrSupportHostilityRule.EvaluateHostility),
            [typeof(BotGroupInnerHostilityData), typeof(BotHostilityData)]
        );
    }

    [PatchPostfix]
    public static void PatchPostfix(BotHostilityData botHostilityData, ref BotHostilityStatus __result)
    {
        if (__result == BotHostilityStatus.Enemy && botHostilityData.Role == WildSpawnType.gifter)
        {
            __result = BotHostilityStatus.Undefined;
        }
    }
}

public class ZryachiyEnemyPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BossZryachiy), nameof(BossZryachiy.AddEnemy));
    }

    [PatchPostfix]
    public static void PatchPostfix(IPlayer person)
    {
        ZryachiyIntruders.Mark(person);
    }
}

public class ZryachiyCloseCheckPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BossZryachiy), nameof(BossZryachiy.Method_Private_Void_IPlayer_BotOwner_0));
    }

    [PatchPrefix]
    public static void PatchPrefix()
    {
        ZryachiyIntruders.IsMarking = true;
    }

    [PatchFinalizer]
    public static void PatchFinalizer()
    {
        ZryachiyIntruders.IsMarking = false;
    }
}

public class ZryachiyGesturePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ZryachiyCheckCloseEnemiesLayer), nameof(ZryachiyCheckCloseEnemiesLayer.ShallUseNow));
    }

    [PatchPrefix]
    public static void PatchPrefix()
    {
        ZryachiyIntruders.IsMarking = true;
    }

    [PatchFinalizer]
    public static void PatchFinalizer()
    {
        ZryachiyIntruders.IsMarking = false;
    }
}

public class ZryachiyBotHostilityPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(ZryachiyHostilityRule),
            nameof(ZryachiyHostilityRule.EvaluateHostility),
            [typeof(BotGroupInnerHostilityData), typeof(BotHostilityData)]
        );
    }

    [PatchPostfix]
    public static void PatchPostfix(
        BotGroupInnerHostilityData botGroupHostilityData,
        BotHostilityData botHostilityData,
        ref BotHostilityStatus __result
    )
    {
        if (ZryachiyIntruders.AreEnemies(botGroupHostilityData, botHostilityData.Player))
        {
            __result = BotHostilityStatus.Enemy;
        }
    }
}

public class ZryachiyPlayerHostilityPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(ZryachiyHostilityRule),
            nameof(ZryachiyHostilityRule.EvaluateHostility),
            [typeof(BotGroupInnerHostilityData), typeof(PlayerHostilityData)]
        );
    }

    [PatchPostfix]
    public static void PatchPostfix(
        BotGroupInnerHostilityData botGroupHostilityData,
        PlayerHostilityData playerHostilityData,
        ref BotHostilityStatus __result
    )
    {
        if (ZryachiyIntruders.AreEnemies(botGroupHostilityData, playerHostilityData.Player))
        {
            __result = BotHostilityStatus.Enemy;
        }
    }
}
