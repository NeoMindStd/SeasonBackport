using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Services.Commerce;
using SPTarkov.Server.Core.Services.InRaid;

namespace SPTushonka.SeasonBackport.Server.Winter;

[Injectable]
public sealed class WinterMessageHandler(
    MailSendService mailSendService,
    RaidWeatherService raidWeatherService,
    WeatherConfig weatherConfig
) : SeasonMessageHandler("winter", Season.WINTER, mailSendService, raidWeatherService, weatherConfig);
