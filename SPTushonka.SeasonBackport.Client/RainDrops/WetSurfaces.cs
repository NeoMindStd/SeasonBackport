using System;
using System.Collections.Generic;
using EFT.CameraControl;

namespace SPTushonka.SeasonBackport.RainDrops;

internal static class WetSurfaces
{
    private static readonly Dictionary<IntPtr, WetSurface> Surfaces = [];

    public static void Add(RainCondensator condensator)
    {
        var surface = new WetSurface(condensator);
        if (surface.HasSlots)
        {
            Surfaces[condensator.Pointer] = surface;
        }
    }

    public static void Remove(RainCondensator condensator)
    {
        Surfaces.Remove(condensator.Pointer);
    }

    public static bool TryUpdate(RainCondensator condensator)
    {
        if (!Surfaces.TryGetValue(condensator.Pointer, out var surface))
        {
            return false;
        }

        var effects = CameraManager.Exist ? CameraManager.Instance.EffectsController : null;
        surface.Update(effects != null && effects.IsCameraUnderRain, PrecipitationController.FallingVectorV3);
        return true;
    }
}
