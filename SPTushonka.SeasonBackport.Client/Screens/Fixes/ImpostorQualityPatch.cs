using System.Reflection;
using EFT.Settings.Graphics;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Screens.Fixes;

// Low texture quality also blurs the pictures of distant trees and buildings
public class ImpostorQualityPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(GraphicsSettingsCameraController),
            nameof(GraphicsSettingsCameraController._CreateBindings_b__3_10)
        );
    }

    [PatchPrefix]
    public static bool PatchPrefix()
    {
        return false;
    }
}
