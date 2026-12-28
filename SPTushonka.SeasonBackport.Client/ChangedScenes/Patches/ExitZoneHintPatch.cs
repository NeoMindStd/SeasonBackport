using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.ChangedScenes.Patches;

public class ExitZoneHintPatch : ModulePatch
{
    private const string ExitZoneHint = "tutorial_trigger_exit_zones";

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(StartMissionController), nameof(StartMissionController.Init));
    }

    [PatchPostfix]
    public static void PatchPostfix(StartMissionController __instance)
    {
        foreach (var hint in __instance._hintsConfig._triggers)
        {
            if (hint.Key == ExitZoneHint)
            {
                hint.Activations = 9999;
                hint.OnlyInTrigger = true;
            }
        }
    }
}
