namespace SPTushonka.SeasonBackport.Seasons;

public sealed record DoorAngle(string Scene, string[] Path, float[] Position, float OpenAngle) : SceneObject(Scene, Path, Position);
