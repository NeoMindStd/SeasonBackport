using System.Reflection;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Seasons;

public class BotScenePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(AICoversData), nameof(AICoversData.CreateOrFind));
    }

    // The game looks for all bot data of the scene here, and only on the host
    [PatchPrefix]
    public static void PatchPrefix()
    {
        SeasonsFeature.PlaceBots();
    }
}
