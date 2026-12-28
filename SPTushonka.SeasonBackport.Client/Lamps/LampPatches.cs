using System.Reflection;
using EFT;
using EFT.Interactive;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Lamps;

public class LampInitializePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(LampLights), nameof(LampLights.Initialize));
    }

    [PatchPostfix]
    public static void PatchPostfix(LampLights __instance)
    {
        LampGroup.Add(__instance);
    }
}

public class LampIntensityPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(LampLights), nameof(LampLights.SetIntensity));
    }

    [PatchPrefix]
    public static bool PatchPrefix(LampLights __instance, float __0)
    {
        LampGroup.Get(__instance).SetIntensity(__0);
        return false;
    }
}

public class LampSwitchPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(LampLights), nameof(LampLights.TurnLights));
    }

    // Culled lights come back at full brightness when their object is switched on
    [PatchPostfix]
    public static void PatchPostfix(LampLights __instance, bool __0)
    {
        var objects =
            __instance._lampController.LampState == Turnable.EState.Destroyed ? __instance._destroyedObjects
            : __0 ? __instance._onObjects
            : __instance._offObjects;
        foreach (var gameObject in objects)
        {
            if (gameObject == null)
            {
                continue;
            }

            foreach (var light in gameObject.GetComponentsInChildren<CullingLightObject>())
            {
                if (light.enabled && light._lastMultiplier == CullingLightExtensions.NotApplied)
                {
                    light.UpdateIntensity();
                }
            }
        }
    }
}

public class LampRaidEndPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(GameWorld), nameof(GameWorld.Dispose));
    }

    [PatchPostfix]
    public static void PatchPostfix()
    {
        LampGroup.Clear();
    }
}
