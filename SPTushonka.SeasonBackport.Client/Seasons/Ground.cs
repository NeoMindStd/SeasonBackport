using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SPTushonka.SeasonBackport.Seasons;

internal static class Ground
{
    private const float HighestStoredValue = 32766f;

    // The wrapper takes a two-dimensional array, which Il2CppInterop cannot create
    private static readonly SetHeights _setHeights = IL2CPP.ResolveICall<SetHeights>(
        "UnityEngine.TerrainData::Internal_SetHeights_Injected"
    );

    private delegate void SetHeights(IntPtr terrainData, int x, int z, int width, int height, in HeightSpan heights);

    public static bool Apply(GroundPatch patch)
    {
        foreach (var root in SceneManager.GetSceneByName(patch.Scene).GetRootGameObjects())
        {
            foreach (var terrain in root.GetComponentsInChildren<Terrain>(true))
            {
                if (terrain.name == patch.Terrain)
                {
                    Apply(patch, terrain.terrainData);
                    return true;
                }
            }
        }

        return false;
    }

    private static void Apply(GroundPatch patch, TerrainData terrainData)
    {
        var heights = Array.ConvertAll(patch.Heights, h => h / HighestStoredValue);
        var pinned = GCHandle.Alloc(heights, GCHandleType.Pinned);
        try
        {
            var span = new HeightSpan(pinned.AddrOfPinnedObject(), heights.Length);
            _setHeights(terrainData.m_CachedPtr, patch.X, patch.Z, patch.Width, heights.Length / patch.Width, in span);
        }
        finally
        {
            pinned.Free();
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private readonly struct HeightSpan(IntPtr start, int length)
    {
        private readonly IntPtr _start = start;
        private readonly int _length = length;
    }
}
