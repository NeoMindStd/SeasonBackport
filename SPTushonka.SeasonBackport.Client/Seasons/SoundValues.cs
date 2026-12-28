namespace SPTushonka.SeasonBackport.Seasons;

public sealed record SoundValues(string Scene, string[] Path, float[] Position, float Volume, float MaxDistance)
    : SceneObject(Scene, Path, Position);
