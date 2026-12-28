using SPTushonka.SeasonBackport.Seasons;

namespace SPTushonka.SeasonBackport.ChangedScenes;

/// <summary>An invisible wall below an object of the scene</summary>
public sealed record SceneWall(
    string Name,
    string Scene,
    string[] Path,
    float[] Position,
    int Layer,
    float[] Place,
    float[] Rotation,
    float[] Size,
    float[] Center
) : SceneObject(Scene, Path, Position);
