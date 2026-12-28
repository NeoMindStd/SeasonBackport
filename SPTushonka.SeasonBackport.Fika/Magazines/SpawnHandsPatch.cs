using System.Reflection;
using EFT;
using Fika.Core.Main.Players;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Fika.Magazines;

internal class SpawnHandsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ObservedPlayer), nameof(ObservedPlayer.SpawnHandsController));
    }

    [PatchPrefix]
    public static void Prefix(ObservedPlayer __instance, ref EHandsControllerType controllerType, out bool __state)
    {
        __state = controllerType == EHandsControllerType.QuickUseItem && MagazineSync.IsCharging(__instance);
        if (__state)
        {
            controllerType = EHandsControllerType.Empty;
        }
    }

    [PatchPostfix]
    public static void Postfix(ObservedPlayer __instance, bool __state)
    {
        if (__state)
        {
            MagazineSync.ShowLast(__instance);
        }
    }
}
