using EFT.Interactive;

namespace SPTushonka.SeasonBackport.ExitCars;

internal static class ExitCar
{
    private static WheelDrive _startedDriver;

    public static void Prepare(CarExtraction car)
    {
        _startedDriver = null;
        if (car.Driver == null || (car.Subscribee != null && HasPhysics(car.Subscribee.Status)))
        {
            return;
        }

        if (car.Driver.wheels.Length > 0)
        {
            _startedDriver = car.Driver;
        }

        car.Driver.StopAllCoroutines();
        car.Driver.enabled = false;
    }

    public static void ApplyPhysicalState(CarExtraction car, EExfiltrationStatus status)
    {
        if (car.Driver == null || !HasPhysics(status))
        {
            return;
        }

        car.Driver.enabled = true;
        if (_startedDriver != null)
        {
            // Unity calls Start only once, so the driver would never fall asleep again
            _startedDriver.StartCoroutine(_startedDriver.Sleep());
            _startedDriver = null;
        }
    }

    private static bool HasPhysics(EExfiltrationStatus status)
    {
        return status is not (EExfiltrationStatus.NotPresent or EExfiltrationStatus.Pending);
    }
}
