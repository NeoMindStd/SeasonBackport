namespace SPTushonka.SeasonBackport.Seasons;

/// <param name="Texture">The main texture of the old material. Null when no other material of the scene has its name</param>
public sealed record MaterialSwap(string Scene, string Old, string Texture, string New);
