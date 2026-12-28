using UnityEngine;

namespace RenderStackStructure.DecalsStructure;

/// <summary>
///     Decals that share a number of places. The oldest one makes room when all are taken
/// </summary>
public sealed class DynamicDecalGroup
{
    public string Name { get; init; }

    public int Capacity
    {
        get => Mathf.Max(field, 0);
        init;
    }

    public DynamicDecalDefinition[] Decals { get; init; } = [];
}
