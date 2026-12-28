namespace SPTushonka.SeasonBackport.Seasons;

/// <summary>The object that takes a season object as its child</summary>
/// <param name="Index">The place of the season object below the prefab</param>
public sealed record AttachedProp(int Index, string Scene, string[] Path, float[] Position) : SceneObject(Scene, Path, Position);
