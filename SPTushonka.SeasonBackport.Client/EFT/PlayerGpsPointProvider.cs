using System.Collections.Generic;

namespace EFT;

public abstract class PlayerGpsPointProvider(PlayerGpsController controller) : IGpsPointProvider
{
    public abstract EGpsPointCategory Category { get; }

    protected PlayerGpsController Controller { get; } = controller;

    public virtual bool CanShowPoints(out string error)
    {
        error = null;
        return true;
    }

    public bool HasPoints()
    {
        return GetPoints().Count > 0;
    }

    public abstract List<IGpsPointData> GetPoints();
}
