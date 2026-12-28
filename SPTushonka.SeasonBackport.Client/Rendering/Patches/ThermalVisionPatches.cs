using System.Reflection;
using HarmonyLib;
using RenderStackStructure.ThermalVisionStructure;
using SPTushonka.Reflection.Patching;
using LightBeamsRenderer = RenderStackStructure.VolumetricsStructure.VolumetricLightRenderer;

namespace SPTushonka.SeasonBackport.Rendering.Patches;

public class ThermalVisionActivatedPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ThermalVisionRenderer), nameof(ThermalVisionRenderer.OnActivated));
    }

    [PatchPostfix]
    public static void PatchPostfix(RenderStackStructure.Data.CameraType __0)
    {
        ThermalCameras.Add(__0);
    }
}

public class ThermalVisionDeactivatedPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ThermalVisionRenderer), nameof(ThermalVisionRenderer.OnDeactivated));
    }

    [PatchPostfix]
    public static void PatchPostfix(RenderStackStructure.Data.CameraType __0)
    {
        ThermalCameras.Remove(__0);
    }
}

public class LightBeamsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(LightBeamsRenderer), nameof(LightBeamsRenderer.Render));
    }

    [PatchPrefix]
    public static bool PatchPrefix(LightBeamsRenderer __instance)
    {
        if (!ThermalCameras.Any || !ThermalCameras.Contains(__instance._featureContext.CameraType))
        {
            return true;
        }

        // The buffers stay on the camera and would draw the beams of the last frame
        __instance._preLightPass.Clear();
        __instance._featureContext.CameraData.Buffer.BindTo(__instance._preLightPass);
        __instance._postRenderPass.Clear();
        return false;
    }
}
