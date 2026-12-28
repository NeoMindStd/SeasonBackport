using System.Reflection;
using EFT.Hideout;
using HarmonyLib;
using SPTushonka.Reflection.Il2Cpp;
using SPTushonka.Reflection.Patching;
using CancellationTokenSource = Il2CppSystem.Threading.CancellationTokenSource;
using SpawnPoints = Il2CppSystem.Collections.Generic.Dictionary<string, EFT.Hideout.StashItemModelSpawnPoint>;
using SpawnTask = Il2CppSystem.Threading.Tasks.Task<bool>;

namespace SPTushonka.SeasonBackport.HideoutStash;

public class AreaStashSpawnPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(HideoutAreaStashController), nameof(HideoutAreaStashController.ProcessSpawnOperation));
    }

    [PatchPrefix]
    public static bool PatchPrefix(
        HideoutAreaStashController __instance,
        SpawnPoints __0,
        CancellationTokenSource __1,
        ref SpawnTask __result
    )
    {
        __result = StashModels.Spawn(__instance, __0, __1).ToIl2Cpp();
        return false;
    }
}

public class CircleStashSpawnPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(CircleOfCultistsAreaStashController),
            nameof(CircleOfCultistsAreaStashController.ProcessSpawnOperation)
        );
    }

    [PatchPrefix]
    public static bool PatchPrefix(
        CircleOfCultistsAreaStashController __instance,
        SpawnPoints __0,
        CancellationTokenSource __1,
        ref SpawnTask __result
    )
    {
        __result = StashModels.Spawn(__instance, __0, __1).ToIl2Cpp();
        return false;
    }
}
