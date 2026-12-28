using EFT;
using EFT.UI;
using JsonType;

namespace SPTushonka.SeasonBackport.Gps;

public static class GpsRaid
{
    private static PlayerGpsController _controller;

    /// <summary>
    ///     GPS of the player in this raid, null outside of raids
    /// </summary>
    public static PlayerGpsController Controller
    {
        get
        {
            _controller ??= Create();
            return _controller;
        }
    }

    internal static LocationSettings.Location Location { get; private set; }

    internal static bool IsCarried()
    {
        foreach (var item in Controller.Player.InventoryController.GetSpecItems())
        {
            if (GpsItemClass.IsGps(item))
            {
                return true;
            }
        }

        return false;
    }

    private static PlayerGpsController Create()
    {
        var player = GamePlayerOwner.MyPlayer;
        if (player == null)
        {
            return null;
        }

        var owner = player.GetComponent<GamePlayerOwner>();
        if (owner == null || owner._location == null)
        {
            return null;
        }

        Location = owner._location;
        PlayerGpsController controller = new();
        controller.Init(player, GpsData.HasSignal(Location), Location._Id);

        // The game drops the subscribers of this event each time it raises it
        GameWorld.OnDispose += OnRaidEnd;
        return controller;
    }

    private static void OnRaidEnd()
    {
        _controller = null;
        Location = null;
        GpsUiPanel.Reset();
    }
}
