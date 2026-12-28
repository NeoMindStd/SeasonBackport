using System.Reflection;
using EFT.Visual;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.LampBeams;

public class FlickerAwakePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(LightFlicker), nameof(LightFlicker.Awake));
    }

    [PatchPostfix]
    public static void PatchPostfix(LightFlicker __instance)
    {
        LampBeamWatcher.Add(__instance);
    }
}
