using System.Reflection;
using CommonAssets.Scripts.Game;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Exfiltration;

public class ScavExitsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ExfiltrationController), nameof(ExfiltrationController.InitAllExfiltrationPoints));
    }

    [PatchPostfix]
    public static void PatchPostfix(ExfiltrationController __instance)
    {
        var settings = ScavExitSettings.Read();
        if (settings != null)
        {
            ScavExitSettings.Apply(__instance, settings);
        }
    }
}
