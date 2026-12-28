namespace SPTushonka.SeasonBackport.Seasons;

/// <param name="Values">The chances of a bullet to penetrate, to ricochet and to break apart. Null when only the layer changes</param>
public sealed record ColliderValues(string Scene, string[] Path, float[] Position, int Layer, float[] Values)
    : SceneObject(Scene, Path, Position);
