using SPTarkov.Server.Core.Models.Spt.Mod;
using Range = SemanticVersioning.Range;
using Version = SemanticVersioning.Version;

namespace SPTushonka.SeasonBackport.Server;

public sealed class ModMetadata : IModMetadata
{
    public string ModGuid { get; init; } = "com.sptushonka.seasonbackport.server";
    public string Name { get; init; } = "SPTushonka Season Backport";
    public string Author { get; init; } = "ArchangelWTF";
    public List<string>? Contributors { get; init; }
    public Version Version { get; init; } = new(BuildInfo.Version);
    public Range SptVersion { get; init; } = new($"~{BuildInfo.SptVersion}");
    public bool HasPrepatcher { get; init; }
    public List<string>? Incompatibilities { get; init; }
    public Dictionary<string, Range>? ModDependencies { get; init; }
    public string? Url { get; init; }
    public string License { get; init; } = "CC BY-NC-SA 4.0";
}
