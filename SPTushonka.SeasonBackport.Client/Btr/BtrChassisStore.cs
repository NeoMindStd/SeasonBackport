using System;
using System.Collections.Generic;
using EFT.Vehicle;
using EFT.Vehicle.Vehicles;

namespace SPTushonka.SeasonBackport.Btr;

/// <summary>
///     Chassis of each BTR. The game's own class has no field for it
/// </summary>
public static class BtrChassisStore
{
    private static readonly Dictionary<IntPtr, BtrDrive> Drives = [];

    public static BtrDrive Get(BTRView view)
    {
        return Drives.GetValueOrDefault(view.Pointer);
    }

    public static void Create(BTRView view)
    {
        VehicleWheelsBase[] wheels =
        [
            view.leftWheel1,
            view.leftWheel2,
            view.leftWheel3,
            view.leftWheel4,
            view.rightWheel1,
            view.rightWheel2,
            view.rightWheel3,
            view.rightWheel4,
        ];
        foreach (var wheel in wheels)
        {
            wheel.enabled = false;
        }

        var suspension = new SuspensionBody(view.suspension);
        var chassis = new BTRChassis(
            view.transform,
            view.PhysicsRoot,
            suspension,
            wheels,
            [true, true, false, false, true, true, false, false]
        );
        Drives[view.Pointer] = new BtrDrive(suspension, chassis);
    }

    public static void Remove(BTRView view)
    {
        if (Drives.Remove(view.Pointer, out var drive))
        {
            drive.Chassis.Dispose();
        }
    }
}
