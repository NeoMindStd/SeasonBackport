namespace SPTushonka.SeasonBackport.Povodyr.Hallucinations;

internal sealed record HallucinationKind(
    float Chance,
    float Duration,
    float Cooldown,
    bool TrackPlayer,
    float[][] PositionX,
    float[][] PositionY,
    float[][] PositionZ,
    float[][] RotationX,
    float[][] RotationY,
    float[][] RotationZ,
    HallucinationObject[] Objects
);

internal sealed record HallucinationObject(
    string Path,
    float[] Position,
    string OuterEnter,
    string InnerEnter,
    string InnerExit,
    string Light
);
