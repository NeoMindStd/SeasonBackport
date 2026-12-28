using EFT.Ballistics;

namespace SPTushonka.SeasonBackport.ChangedScenes;

/// <param name="Chances">The chances of a bullet to penetrate, to ricochet, to break apart and to change its way, then how far it changes its way</param>
public sealed record BulletValues(int Preset, MaterialType Material, float Level, float[] Chances);
