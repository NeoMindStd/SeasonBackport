namespace SPTushonka.SeasonBackport.ChangedScenes;

/// <param name="Mesh">The name of the shape in the data</param>
/// <param name="MeshOf">The child of the prop that has the mesh already. Used when there is no shape</param>
/// <param name="Bullets">Null when bullets do not hit the part</param>
public sealed record PropPart(
    string Name,
    int Layer,
    float[] Rotation,
    string Mesh,
    string MeshOf,
    bool IsConvex,
    bool IsShadow,
    BulletValues Bullets
);
