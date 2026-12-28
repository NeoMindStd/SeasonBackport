using System;
using System.Collections.Generic;
using EFT;
using SPTushonka.Reflection.Utils;
using SPTushonka.SeasonBackport.Json;
using Banner = JsonType.LocationSettings.Location.LocationBanner;

namespace SPTushonka.SeasonBackport.Screens.Loading;

internal static class BannerSides
{
    private const string Field = "sides";

    public static void Init()
    {
        ExtraFields.Watch<Banner>(Field);
    }

    public static Banner[] Filter(IEnumerable<Banner> banners, ESideType sideType)
    {
        var side = sideType == ESideType.Savage ? EPlayerSide.Savage : PatchConstants.BackEndSession.Profile.Side;
        var shown = new List<Banner>();
        foreach (var banner in banners)
        {
            var sides = ExtraFields.Read<EPlayerSide[]>(banner, Field);
            if (sides == null || sides.Length == 0 || Array.IndexOf(sides, side) >= 0)
            {
                shown.Add(banner);
            }
        }

        return [.. shown];
    }
}
