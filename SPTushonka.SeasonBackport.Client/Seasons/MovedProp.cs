namespace SPTushonka.SeasonBackport.Seasons;

/// <param name="NewPosition">The place in the world</param>
/// <param name="NewRotation">The rotation in the world</param>
/// <param name="NewScale">The scale below the parent</param>
public sealed record MovedProp(string Scene, string[] Path, float[] Position, float[] NewPosition, float[] NewRotation, float[] NewScale)
    : SceneObject(Scene, Path, Position);
