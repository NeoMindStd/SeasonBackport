using System;
using System.Collections.Generic;
using CameraType = RenderStackStructure.Data.CameraType;

namespace SPTushonka.SeasonBackport.Rendering;

/// <summary>
///     Cameras that show a thermal image. No light beams are drawn for them
/// </summary>
internal static class ThermalCameras
{
    private static readonly HashSet<IntPtr> Active = [];

    public static bool Any
    {
        get { return Active.Count > 0; }
    }

    public static bool Contains(CameraType camera)
    {
        return Active.Contains(camera.Pointer);
    }

    public static void Add(CameraType camera)
    {
        Active.Add(camera.Pointer);
    }

    public static void Remove(CameraType camera)
    {
        Active.Remove(camera.Pointer);
    }

    public static void Clear()
    {
        Active.Clear();
    }
}
