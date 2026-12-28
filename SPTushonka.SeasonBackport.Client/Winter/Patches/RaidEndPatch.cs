using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Winter.Patches;

public class RaidEndPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(GameWorld), nameof(GameWorld.Dispose));
    }

    // The hideout can be disposed while the next raid is loading
    [PatchPrefix]
    public static void PatchPrefix(GameWorld __instance)
    {
        if (__instance.TryCast<HideoutGameWorld>() == null)
        {
            RaidSeason.End();
        }
    }
}
