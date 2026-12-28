using EFT.Vehicle.Vehicles;

namespace SPTushonka.SeasonBackport.Btr;

public class BtrDrive(SuspensionBody suspension, BTRChassis chassis)
{
    public SuspensionBody Suspension { get; } = suspension;

    public BTRChassis Chassis { get; } = chassis;
}
