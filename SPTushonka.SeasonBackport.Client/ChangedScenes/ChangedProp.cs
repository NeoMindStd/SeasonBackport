using SPTushonka.SeasonBackport.Seasons;

namespace SPTushonka.SeasonBackport.ChangedScenes;

/// <param name="Kind">The entry with the parts that the prop gets</param>
public sealed record ChangedProp(string Kind, string Scene, string[] Path, float[] Position) : SceneObject(Scene, Path, Position);
