namespace SPTushonka.SeasonBackport.Seasons;

/// <param name="Index">The place in the material list of the renderer</param>
/// <param name="New">The material in the shared bundle</param>
public sealed record RendererMaterial(string Scene, string[] Path, float[] Position, int Index, string New)
    : SceneObject(Scene, Path, Position);
