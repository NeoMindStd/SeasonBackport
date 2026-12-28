using System.Reflection;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Screens.Fixes;

public class FrameAwakePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(PixelPerfectSpriteScaler), nameof(PixelPerfectSpriteScaler.Awake));
    }

    [PatchPostfix]
    public static void PatchPostfix(PixelPerfectSpriteScaler __instance)
    {
        if (!__instance.enabled || __instance._image == null || __instance._sidesToScale != PixelPerfectSpriteScaler.EScaleSide.All)
        {
            return;
        }

        // A copy of a frame already brings the component along
        var snapper = __instance.GetComponent<PixelSnapper>();
        if (snapper == null)
        {
            snapper = __instance.gameObject.AddComponent<PixelSnapper>();
        }

        snapper.Init(__instance);
    }
}

public class FrameScalePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(PixelPerfectSpriteScaler), nameof(PixelPerfectSpriteScaler.UpdateScale));
    }

    [PatchPrefix]
    public static bool PatchPrefix(PixelPerfectSpriteScaler __instance)
    {
        FrameScale.Update(__instance, __instance.GetComponent<PixelSnapper>());
        return false;
    }
}

internal static class FrameScale
{
    public static void Update(PixelPerfectSpriteScaler scaler, PixelSnapper snapper)
    {
        var lossyScale = scaler.transform.lossyScale;
        var scale = Mathf.Min(lossyScale.x, lossyScale.y);
        if (!(scale > 0f))
        {
            return;
        }

        var image = scaler._image;
        if (image != null && !Utils.ApproxEquals(scale, image.pixelsPerUnitMultiplier))
        {
            image.pixelsPerUnitMultiplier = scale;
            image.SetVerticesDirty();
        }

        if (snapper != null && snapper.IsSnapped)
        {
            snapper.Snap(lossyScale);
            return;
        }

        var rect = scaler._rectTransform;
        var sides = scaler._sidesToScale;
        var defaultMin = scaler._defaultOffsetMin;
        var defaultMax = scaler._defaultOffsetMax;
        var min = rect.offsetMin;
        var max = rect.offsetMax;
        if ((sides & PixelPerfectSpriteScaler.EScaleSide.Top) != 0)
        {
            max.y = defaultMax.y / scale;
        }

        if ((sides & PixelPerfectSpriteScaler.EScaleSide.Left) != 0)
        {
            min.x = defaultMin.x / scale;
        }

        if ((sides & PixelPerfectSpriteScaler.EScaleSide.Bottom) != 0)
        {
            min.y = defaultMin.y / scale;
        }

        if ((sides & PixelPerfectSpriteScaler.EScaleSide.Right) != 0)
        {
            max.x = defaultMax.x / scale;
        }

        rect.offsetMin = min;
        rect.offsetMax = max;
    }
}
