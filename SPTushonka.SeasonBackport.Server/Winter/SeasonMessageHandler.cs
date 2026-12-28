using SPTarkov.Server.Core.Helpers.Dialogue.SPTFriend.Commands;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Eft.Profile;
using SPTarkov.Server.Core.Models.Eft.Weather;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Services.Commerce;
using SPTarkov.Server.Core.Services.InRaid;

namespace SPTushonka.SeasonBackport.Server.Winter;

public abstract class SeasonMessageHandler(
    string command,
    Season season,
    MailSendService mailSendService,
    RaidWeatherService raidWeatherService,
    WeatherConfig weatherConfig
) : IChatMessageHandler
{
    public int GetPriority()
    {
        return 99;
    }

    public bool CanHandle(string? message)
    {
        return string.Equals(message?.Trim(), command, StringComparison.OrdinalIgnoreCase);
    }

    public ValueTask Process(MongoId sessionId, UserDialogInfo sptFriendUser, PmcData? sender, object? extraInfo = null)
    {
        weatherConfig.OverrideSeason = season;

        // The service returns its own list. An empty one gets filled with weather of the new season
        if (raidWeatherService.GetUpcomingWeather() is List<Weather> forecast)
        {
            forecast.Clear();
        }

        mailSendService.SendUserMessageToPlayer(sessionId, sptFriendUser, $"Your next raid is in {command}.", [], null);
        return ValueTask.CompletedTask;
    }
}
