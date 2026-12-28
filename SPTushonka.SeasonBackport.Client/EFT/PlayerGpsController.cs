using EFT.InventoryLogic;
using SPTushonka.SeasonBackport.Gps;

namespace EFT;

public sealed class PlayerGpsController : IGpsController
{
    internal const float NearSqrDist = 5f;

    private readonly GpsPointProviderRegistry _providers;
    private IGpsPointData _selectedPoint;

    public PlayerGpsController()
    {
        _providers = new GpsPointProviderRegistry(
            new ExitGpsPointProvider(this),
            new BtrGpsPointProvider(this),
            new QuestGpsPointProvider(this)
        );
    }

    public Player Player { get; private set; }

    /// <summary>
    ///     Database id of the map
    /// </summary>
    public string LocationId { get; private set; }

    public bool GpsAvailable { get; private set; }

    /// <summary>
    ///     Chosen point, or the nearest default exit until the player chooses one
    /// </summary>
    public IGpsPointData SelectedPoint
    {
        get
        {
            _selectedPoint ??= GetDefaultPoint();
            return _selectedPoint;
        }
    }

    public void Init(Player player, bool gpsAvailable, string locationId)
    {
        Player = player;
        GpsAvailable = gpsAvailable;
        LocationId = locationId;
    }

    public bool IsGpsInSpecSlot(Item item)
    {
        foreach (var carried in Player.InventoryController.GetSpecItems())
        {
            if (carried.Id == item.Id)
            {
                return true;
            }
        }

        return false;
    }

    public IGpsPointProvider GetProvider(EGpsPointCategory category)
    {
        return _providers.Get(category);
    }

    public void SelectPoint(IGpsPointData point)
    {
        _selectedPoint = point;
    }

    private IGpsPointData GetDefaultPoint()
    {
        var provider = GetProvider(EGpsPointCategory.Exit);
        if (!provider.CanShowPoints(out _))
        {
            return null;
        }

        IGpsPointData nearest = null;
        IGpsPointData nearestDefault = null;
        foreach (var point in provider.GetPoints())
        {
            nearest = GetNearer(nearest, point);
            if (point.IsDefaultExit)
            {
                nearestDefault = GetNearer(nearestDefault, point);
            }
        }

        return nearestDefault ?? nearest;
    }

    private static IGpsPointData GetNearer(IGpsPointData current, IGpsPointData other)
    {
        return current == null || other.DistanceVector.sqrMagnitude < current.DistanceVector.sqrMagnitude ? other : current;
    }
}
