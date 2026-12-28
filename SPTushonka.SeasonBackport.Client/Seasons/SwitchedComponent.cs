namespace SPTushonka.SeasonBackport.Seasons;

public sealed record SwitchedComponent(string Scene, string[] Path, float[] Position, string Component, bool Enabled)
    : SceneObject(Scene, Path, Position);
