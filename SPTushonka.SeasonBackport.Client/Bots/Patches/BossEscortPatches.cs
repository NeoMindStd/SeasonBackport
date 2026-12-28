using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using Il2CppTasks = Il2CppSystem.Threading.Tasks;

namespace SPTushonka.SeasonBackport.Bots.Patches;

// The boss of a start wave gets the callback of the later waves, which spawns his escort once he is active
public class BossSpawnPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(BotBossSpawn.__c__DisplayClass24_0),
            nameof(BotBossSpawn.__c__DisplayClass24_0._SpawnBossAndFollowers_b__0)
        );
    }

    [PatchPrefix]
    public static bool PatchPrefix(BotBossSpawn.__c__DisplayClass24_0 __instance, BotOwner owner)
    {
        __instance.Method_Internal_Void_BotOwner_PDM_0(owner);
        return false;
    }
}

public class BossEscortPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BotBossSpawn), nameof(BotBossSpawn.SpawnBossSupports));
    }

    [PatchPrefix]
    public static bool PatchPrefix(BossLocationSpawn wave, ref bool forceSpawn, ref Il2CppTasks.Task __result)
    {
        if (!wave.IsStartWave())
        {
            return true;
        }

        // Only the call that does not wait for the boss passes true
        if (forceSpawn)
        {
            __result = Il2CppTasks.Task.CompletedTask;
            return false;
        }

        forceSpawn = true;
        return true;
    }
}
