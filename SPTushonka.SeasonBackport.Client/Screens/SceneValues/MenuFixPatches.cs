using System.Reflection;
using EFT.Hideout;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using SPTushonka.SeasonBackport.Screens.Values;
using UI.Hideout;
using UnityEngine;
using UnityEngine.UI;

namespace SPTushonka.SeasonBackport.Screens.SceneValues;

public class SplashPicturesPatch : ModulePatch
{
    private static readonly string[] Pictures = ["splash_21_season_2", "splash_22_boss_povodyr"];

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(SplashScreenPanel), nameof(SplashScreenPanel.Awake));
    }

    [PatchPrefix]
    public static void PatchPrefix(SplashScreenPanel __instance)
    {
        __instance._useEventSplashes = true;
        __instance._eventSprites = new Sprite[] { UiAssets.LoadOnce(Pictures[Random.Range(0, Pictures.Length)]) };
    }
}

public class CustomizationScrollPatch : ModulePatch
{
    private const float Sensitivity = 63f;

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(HideoutCustomizationScreen), nameof(HideoutCustomizationScreen.Show));
    }

    [PatchPrefix]
    public static void PatchPrefix(HideoutCustomizationScreen __instance)
    {
        foreach (var scroll in __instance.GetComponentsInChildren<ScrollRect>(true))
        {
            scroll.scrollSensitivity = Sensitivity;
        }
    }
}

public class LeagueTutorialKeysPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(SeasonsLeaguesTutorialScreen), nameof(SeasonsLeaguesTutorialScreen.Awake));
    }

    [PatchPostfix]
    public static void PatchPostfix(SeasonsLeaguesTutorialScreen __instance)
    {
        __instance._children.Add(__instance._prevShortcut);
        __instance._children.Add(__instance._nextShortcut);
    }
}

public class DroneLayerPatch : ModulePatch
{
    private const string CameraPart =
        "CyberpunkLayout/QuadcopterContainer/Quadcopter/Quadcopter/quadcopter/quadcopter_part_01_L001/quadcopter_part_camera_LOD0";

    // The only layer the camera of this background draws
    private const int BackgroundLayer = 25;

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(VideoEnvironmentUIRoot), nameof(VideoEnvironmentUIRoot.Init));
    }

    [PatchPostfix]
    public static void PatchPostfix(VideoEnvironmentUIRoot __instance)
    {
        var part = __instance.transform.Find(CameraPart);
        if (part != null)
        {
            part.gameObject.layer = BackgroundLayer;
        }
    }
}

public class HideoutCameraPatch : ModulePatch
{
    private const string HiddenLayer = "Weapon Preview";

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(HideoutCameraFlashlight), nameof(HideoutCameraFlashlight.Awake));
    }

    [PatchPostfix]
    public static void PatchPostfix(HideoutCameraFlashlight __instance)
    {
        __instance.GetComponent<Camera>().cullingMask &= ~LayerMask.GetMask(HiddenLayer);
    }
}
