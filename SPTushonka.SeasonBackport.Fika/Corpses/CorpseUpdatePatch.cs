using System.Reflection;
using EFT.Interactive;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Fika.Corpses;

internal class CorpseUpdatePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ObservedCorpse), nameof(ObservedCorpse.LateUpdate));
    }

    [PatchPrefix]
    public static bool Prefix(ObservedCorpse __instance)
    {
        return !ObservedCorpseSync.TryLateUpdate(__instance);
    }
}
