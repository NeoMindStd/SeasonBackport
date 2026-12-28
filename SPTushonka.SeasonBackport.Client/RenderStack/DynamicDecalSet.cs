using UnityEngine;

namespace RenderStackStructure.DecalsStructure;

/// <summary>
///     The decals that shots, grenades and blood leave in a raid
/// </summary>
public sealed class DynamicDecalSet
{
    /// <summary>
    ///     Decals of the same kind that may lie on top of each other, 0 for no limit
    /// </summary>
    public int StackLimit
    {
        get => Mathf.Max(field, 0);
        init;
    }

    /// <summary>
    ///     Distance within which decals count as stacked, as a part of their size
    /// </summary>
    public float StackRadiusScale
    {
        get => Mathf.Max(field, 0f);
        init;
    }

    /// <summary>
    ///     Id of the decal for materials without one of their own
    /// </summary>
    public int FallbackId { get; init; }

    public DynamicDecalGroup[] Groups { get; init; } = [];
}
