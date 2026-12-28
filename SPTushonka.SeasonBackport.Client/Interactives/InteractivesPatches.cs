using System.Reflection;
using EFT.Interactive;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Interactives;

public class StartStatePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(WorldInteractiveObject), nameof(WorldInteractiveObject.Awake));
    }

    [PatchPrefix]
    public static void PatchPrefix(WorldInteractiveObject __instance)
    {
        if (UnlockedObjects.Contains(__instance))
        {
            __instance._doorState = EDoorState.Shut;
            __instance.KeyId = string.Empty;
        }
    }
}

public class LocationScenePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(LocationScene), nameof(LocationScene.Awake));
    }

    [PatchPrefix]
    public static void PatchPrefix(LocationScene __instance)
    {
        AirdropPlaces.Move(__instance, __instance.gameObject.scene.name);
    }
}
