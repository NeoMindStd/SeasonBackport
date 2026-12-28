using UnityEngine;

namespace RenderStackStructure.DecalsStructure;

/// <summary>
///     Look and size of one kind of decal
/// </summary>
public sealed class DynamicDecalDefinition
{
    private const float MinSize = 0.001f;

    public string Name { get; init; }

    /// <summary>
    ///     Numbers of the ballistic materials, or the negative ids of <see cref="Systems.Effects.DynamicDecalsManager" />
    /// </summary>
    public int[] Ids { get; init; } = [];

    public Material Material { get; init; }

    public Vector2 SizeRange { get; init; }

    public float Depth
    {
        get => Mathf.Max(field, MinSize);
        init;
    }

    public int TileColumns
    {
        get => Mathf.Max(field, 1);
        init;
    }

    public int TileRows
    {
        get => Mathf.Max(field, 1);
        init;
    }

    public bool RandomRotation { get; init; }

    public float MinSide => Mathf.Max(Mathf.Min(SizeRange.x, SizeRange.y), MinSize);

    public float MaxSide => Mathf.Max(Mathf.Max(SizeRange.x, SizeRange.y), MinSize);
}
