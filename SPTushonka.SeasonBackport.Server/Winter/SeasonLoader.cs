using System.Text.Json.Serialization;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Utils;
using SPTushonka.SeasonBackport.Server.Database;

namespace SPTushonka.SeasonBackport.Server.Winter;

[Injectable(TypePriority = OnLoadOrder.Preload + 2)]
public sealed class SeasonLoader(WeatherConfig weatherConfig, JsonUtil jsonUtil, ModDatabase database) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        weatherConfig.OverrideSeason = jsonUtil.Deserialize<SeasonOverride>(database.ReadConfig("weather.json"))!.OverrideSeason;
        return Task.CompletedTask;
    }
}

public sealed record SeasonOverride
{
    [JsonPropertyName("overrideSeason")]
    public Season? OverrideSeason { get; init; }
}
