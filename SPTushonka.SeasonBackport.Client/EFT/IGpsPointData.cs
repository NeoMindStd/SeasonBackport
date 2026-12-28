using UnityEngine;

namespace EFT;

public interface IGpsPointData
{
    string Id { get; }

    /// <summary>
    ///     Locale key or text of the name
    /// </summary>
    string Name { get; }

    /// <summary>
    ///     Locale key or text of the description
    /// </summary>
    string Description { get; }

    /// <summary>
    ///     Horizontal way from the point to the player
    /// </summary>
    Vector3 DistanceVector { get; }

    bool IsDefaultExit { get; }

    bool IsNear { get; }

    void SelectAction();
}
