using System.Reflection;
using Comfort.Common;
using EFT;
using EFT.Airdrop;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Airdrops;

public class AirdropInitPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ServerAirdropManager), nameof(ServerAirdropManager.Init));
    }

    [PatchPrefix]
    public static void PatchPrefix(ref bool __0)
    {
        SummonPolicy.Update();
        __0 = __0 && SummonPolicy.Current.IsLocationAllowed(Singleton<GameWorld>.Instance.LocationId);
    }

    [PatchPostfix]
    public static void PatchPostfix(ServerAirdropManager __instance)
    {
        var minPlayers = SummonPolicy.Current.MinPlayers;
        if (minPlayers == null)
        {
            return;
        }

        foreach (var parameters in __instance.AirdropParameters)
        {
            parameters.MinPlayersCountToSpawnAirdrop = minPlayers.Value;
        }
    }
}

public class AirdropCooldownPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.PropertyGetter(typeof(ServerAirdropManager), nameof(ServerAirdropManager.PlaneAirdropCooldown));
    }

    [PatchPrefix]
    public static bool PatchPrefix(ref float __result)
    {
        var cooldown = SummonPolicy.Current.CooldownSeconds;
        __result = cooldown ?? 0f;
        return cooldown == null;
    }
}

public class AirdropEventPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ServerAirdropManager), nameof(ServerAirdropManager.AirdropEvent));
    }

    [PatchPrefix]
    public static bool PatchPrefix()
    {
        return SummonPolicy.Current.FlareEnabled;
    }
}

public class AirdropFlarePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ServerAirdropManager), nameof(ServerAirdropManager.FlareSuccessEventHandler));
    }

    [PatchPrefix]
    public static bool PatchPrefix()
    {
        return SummonPolicy.Current.FlareEnabled;
    }
}

public class AutoAirdropPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ServerAirdropManager), nameof(ServerAirdropManager.HasLeftPlayersCount));
    }

    [PatchPrefix]
    public static bool PatchPrefix()
    {
        return SummonPolicy.Current.AutoDropEnabled;
    }
}
