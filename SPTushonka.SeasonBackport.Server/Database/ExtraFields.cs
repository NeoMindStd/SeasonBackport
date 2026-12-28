using SPTarkov.Common.Extensions;

namespace SPTushonka.SeasonBackport.Server.Database;

public static class ExtraFields
{
    /// <summary>
    ///     Add fields that the server's own models lack, fields that are already there keep their value
    /// </summary>
    /// <param name="known">Object of the server's database</param>
    /// <param name="fields">Fields by their name in the JSON</param>
    public static void AddMissing(object known, Dictionary<string, object> fields)
    {
        if (fields.Count == 0)
        {
            return;
        }

        var existing = known.GetExtensionData();
        foreach (var (name, value) in fields)
        {
            existing.TryAdd(name, value);
        }
    }
}
