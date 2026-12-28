using System.Collections.Generic;

namespace EFT;

public interface IGpsPointProvider
{
    EGpsPointCategory Category { get; }

    /// <summary>
    ///     Check whether the points can be chosen
    /// </summary>
    /// <param name="error">Locale key of the reason when they cannot</param>
    /// <returns>True when they can be chosen</returns>
    bool CanShowPoints(out string error);

    bool HasPoints();

    List<IGpsPointData> GetPoints();
}
