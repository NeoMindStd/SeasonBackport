using System;
using Comfort.Common;
using EFT;
using Il2CppInterop.Runtime.Injection;
using SPTushonka.SeasonBackport.Povodyr.Hallucinations;
using SPTushonka.SeasonBackport.Povodyr.Suite;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Povodyr;

public class PovodyrRaid(IntPtr pointer) : MonoBehaviour(pointer)
{
    public const string LocationId = "End_of_line";

    private const string BotAreasPath = "/AIPlaceInfoHolder";

    private readonly PovodyrScene _scene = PovodyrScene.Load();
    private PovadyrSuiteDirector _director;

    internal static void Start(GameWorld world)
    {
        var raid = Get(world);
        if (raid != null)
        {
            HallucinationBuilder.Build(raid._scene.Hallucinations);
        }
    }

    internal static void AddBot(BotOwner bot, BaseBrain brain)
    {
        var director = Get(Singleton<GameWorld>.Instance)?._director;
        if (director != null)
        {
            director.Add(bot).SetBrain(brain);
        }
    }

    internal static PovadyrSuiteDirector GetDirector(BotOwner bot)
    {
        var raid = PovodyrRoles.Contains(bot.Profile.Info.Settings.Role) ? Singleton<GameWorld>.Instance.GetComponent<PovodyrRaid>() : null;
        return raid == null ? null : raid._director;
    }

    internal static SuiteBot Find(BotOwner bot)
    {
        return GetDirector(bot)?.Find(bot);
    }

    // The first bots spawn before the raid starts
    private static PovodyrRaid Get(GameWorld world)
    {
        if (!string.Equals(world.LocationId, LocationId, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        if (!ClassInjector.IsTypeRegisteredInIl2Cpp<PovodyrRaid>())
        {
            ClassInjector.RegisterTypeInIl2Cpp<PovodyrRaid>();
        }

        var raid = world.GetComponent<PovodyrRaid>();
        if (raid != null)
        {
            return raid;
        }

        var settings = PovodyrSettings.Read();
        if (settings == null)
        {
            return null;
        }

        raid = world.gameObject.AddComponent<PovodyrRaid>();
        var botAreas = GameObject.Find(BotAreasPath);
        // A game that runs no bots does not load their areas
        if (botAreas != null)
        {
            raid._director = new PovadyrSuiteDirector(settings, raid._scene, botAreas);
        }

        return raid;
    }

    private void Update()
    {
        _director?.Tick();
    }

    private void OnDestroy()
    {
        _director?.Dispose();
        _director = null;
    }
}
