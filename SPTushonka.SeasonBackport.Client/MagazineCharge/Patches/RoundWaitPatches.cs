using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using Task = Il2CppSystem.Threading.Tasks.Task;

namespace SPTushonka.SeasonBackport.MagazineCharge.Patches;

public class LoadWaitPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(Player.PlayerInventoryController.LoadMagazineProcess),
            nameof(Player.PlayerInventoryController.LoadMagazineProcess.Method_Private_Task_0)
        );
    }

    [PatchPostfix]
    public static void PatchPostfix(Player.PlayerInventoryController.LoadMagazineProcess __instance, Task __result)
    {
        MagazineCharger.OnRoundWait(__instance._inventoryController, __result);
    }
}

public class UnloadWaitPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(Player.PlayerInventoryController.UnloadMagazineProcess),
            nameof(Player.PlayerInventoryController.UnloadMagazineProcess.Method_Private_Task_0)
        );
    }

    [PatchPostfix]
    public static void PatchPostfix(Player.PlayerInventoryController.UnloadMagazineProcess __instance, Task __result)
    {
        MagazineCharger.OnRoundWait(__instance._inventoryController, __result);
    }
}
