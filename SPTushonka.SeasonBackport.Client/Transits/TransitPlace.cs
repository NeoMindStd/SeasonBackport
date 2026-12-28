namespace SPTushonka.SeasonBackport.Transits;

public sealed record TransitPlace(int Id, string Name, float[] Position, float[] Rotation, float[] Size, float[] Center);
