using System;
using System.Collections.Generic;
using EFT;

namespace SPTushonka.SeasonBackport.Bots;

internal static class GoalHeights
{
    private static readonly Dictionary<IntPtr, float> Limits = [];

    public static void Remember(BotOwner bot)
    {
        var limit = bot.MaxGoalHeight;
        if (limit.HasValue)
        {
            Limits[bot.Pointer] = limit.Value;
        }
        else
        {
            Limits.Remove(bot.Pointer);
        }
    }

    public static bool TryGet(BotOwner bot, out float limit)
    {
        return Limits.TryGetValue(bot.Pointer, out limit);
    }

    public static void Clear()
    {
        Limits.Clear();
    }
}
