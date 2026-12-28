using System.Reflection;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Bots.Patches;

public class LightUpdatePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BotLight), nameof(BotLight.UpdateLightEnable));
    }

    [PatchPrefix]
    public static bool PatchPrefix(BotLight __instance, float curLightDist, ref float __result, bool __runOriginal)
    {
        if (!__runOriginal || !__instance.IsAlwaysOn)
        {
            return true;
        }

        __result = __instance.UpdateAlwaysOn(curLightDist);
        return false;
    }
}

public class LightSearchPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BotLight), nameof(BotLight.FindLight));
    }

    [PatchPostfix]
    public static void PatchPostfix(BotLight __instance)
    {
        if (__instance.IsAlwaysOn && __instance._haveLight)
        {
            __instance.TurnOn(true);
        }
    }
}

public class LightOffPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        // Both callers with their own copy are patched
#pragma warning disable SPT0002
        return AccessTools.Method(typeof(BotLight), nameof(BotLight.TurnOff));
#pragma warning restore SPT0002
    }

    [PatchPrefix]
    public static bool PatchPrefix(BotLight __instance)
    {
        return !__instance.IsAlwaysOn;
    }
}

public class DarkPlaceExitPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BotLight), nameof(BotLight.LeaveDarkPlace));
    }

    [PatchPrefix]
    public static bool PatchPrefix(BotLight __instance)
    {
        return !__instance.IsAlwaysOn;
    }
}
