using System.Collections.Generic;
using System.Text.Json;
using EFT;
using RenderStackStructure.DetailsStructure;
using SPTushonka.Common.Http;
using UnityEngine;
using RenderProfile = RenderStackStructure.Data.Profile;

namespace SPTushonka.SeasonBackport.Winter;

internal static class RaidSeason
{
    private const string WinterBundle = "winter14";
    private const string AutumnBundle = "autumn14";
    private const string WeatherRoute = "/client/weather";
    private const string CustomsSnowObstacles = "Custom_DryPlanes_snow";
    private const string HideoutScene = "bunker_2";

    private static readonly HashSet<string> MapsWithoutSnow =
    [
        "Laboratory_Scripts",
        "Laboratory_Event_Scripts",
        "Labyrinth_Scripts",
        "EOL_Scripts",
    ];

    private static SeasonBundle _bundle;
    private static SeasonMaterials _materials;
    private static DistantTrees _distantTrees;
    private static SnowCover _snowCover;

    public static bool IsWinter { get; private set; }

    public static SeasonBundle Bundle
    {
        get { return _bundle; }
    }

    public static void Begin(RenderProfile profile)
    {
        End();
        IsWinter = false;

        var level = Object.FindObjectOfType<LevelSettings>();
        var scene = level == null ? HideoutScene : level.gameObject.scene.name;
        if (scene == HideoutScene)
        {
            return;
        }

        var season = GetServerSeason();
        IsWinter = season == ESeason.Winter;
        var hasSnow = IsWinter && !MapsWithoutSnow.Contains(scene);
        if (IsWinter && !hasSnow)
        {
            level._useTimeOfYear = true;
            level._timeOfYear = ESeason.Summer;
        }

        var shown = hasSnow || !level._useTimeOfYear ? season : level._timeOfYear;
        WinterFeature.Log.LogInfo($"The server sent {season}, the map shows {shown}");
        if (season == ESeason.Winter)
        {
            _bundle = SeasonBundle.Open(WinterBundle);
        }
        else if (!level._useTimeOfYear)
        {
            // Maps without a season lock can bring winter plants along
            _bundle = SeasonBundle.Open(AutumnBundle);
        }

        if (_bundle == null)
        {
            return;
        }

        ChangeGrass();
        if (hasSnow)
        {
            level._timeOfYear = season;
            EnableSnowObjects(level);
            _snowCover = new SnowCover(profile, _bundle);
        }
    }

    public static void ChangePlants()
    {
        if (_bundle != null)
        {
            _materials = new SeasonMaterials(_bundle);
            _distantTrees = new DistantTrees(_bundle);
        }
    }

    public static void End()
    {
        if (_bundle == null)
        {
            return;
        }

        _snowCover?.Restore();
        _distantTrees?.Restore();
        _materials?.Restore();
        _snowCover = null;
        _distantTrees = null;
        _materials = null;
        _bundle.Close();
        _bundle = null;
    }

    private static void EnableSnowObjects(LevelSettings level)
    {
        var snowfall = level.GetComponentInChildren<SnowFlakes>(true);
        if (snowfall != null)
        {
            snowfall.gameObject.SetActive(true);
        }

        foreach (var area in Object.FindObjectsOfType<SeasonEnvironment>(true))
        {
            if (area.name == CustomsSnowObstacles)
            {
                area.gameObject.SetActive(true);
            }
        }
    }

    // The session holds the season of the last weather request until the raid sends its own
    private static ESeason GetServerSeason()
    {
        using var weather = JsonDocument.Parse(RequestHandler.GetJson(WeatherRoute));
        return (ESeason)weather.RootElement.GetProperty("data").GetProperty("season").GetByte();
    }

    private static void ChangeGrass()
    {
        foreach (var source in Object.FindObjectsOfType<DetailsCollectionAuthoringRs>())
        {
            var winter = source._collection == null ? null : _bundle.Load<DetailCollection>($"grass/{source._collection.name}");
            if (winter != null)
            {
                source._collection = winter;
            }
        }

        DetailsCollectionAuthoringRs.Invalidate();
    }
}
