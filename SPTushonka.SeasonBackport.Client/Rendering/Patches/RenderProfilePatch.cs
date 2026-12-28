using System.Reflection;
using HarmonyLib;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Rendering.Patches;

public class RenderProfilePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(RenderStackInstance), nameof(RenderStackInstance.Initialize));
    }

    [PatchPrefix]
    public static void PatchPrefix(Profile profile)
    {
        ThermalCameras.Clear();
        RenderProfile.Apply(profile);
    }
}
