using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.AmmoEffects.Patches;

internal class WorldCreatePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(GameWorld), nameof(GameWorld.Awake));
    }

    [PatchPostfix]
    public static void Postfix(GameWorld __instance)
    {
        CurrentHit.Load(__instance);
    }
}
