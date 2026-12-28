using System.Collections.Generic;
using CommonAssets.Scripts.Game;
using EFT.Interactive;

namespace EFT;

public sealed class ExitGpsPointProvider(PlayerGpsController controller) : PlayerGpsPointProvider(controller)
{
    private const string NoExit = "UI/Gps/ExitsNotFound";

    public override EGpsPointCategory Category => EGpsPointCategory.Exit;

    public override bool CanShowPoints(out string error)
    {
        error = Controller.GpsAvailable ? null : NoExit;
        return Controller.GpsAvailable;
    }

    public override List<IGpsPointData> GetPoints()
    {
        List<IGpsPointData> points = [];
        var exits = ExfiltrationController.Instance;
        if (exits == null)
        {
            return points;
        }

        foreach (var exit in GetEligiblePoints(exits, Controller.Player))
        {
            points.Add(new GpsExitPointData(exit, Controller.Player, points.Count + 1, Controller.SelectPoint));
        }

        return points;
    }

    private static List<ExfiltrationPoint> GetEligiblePoints(ExfiltrationController controller, Player player)
    {
        List<ExfiltrationPoint> exits = [];
        foreach (var exit in controller.EligiblePoints(player.Profile))
        {
            exits.Add(exit);
        }

        foreach (var exit in controller.SecretEligiblePoints())
        {
            if (exit.Status != EExfiltrationStatus.Hidden)
            {
                exits.Add(exit);
            }
        }

        return exits;
    }
}
