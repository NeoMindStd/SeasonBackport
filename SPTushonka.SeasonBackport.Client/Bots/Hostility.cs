using System;
using System.Collections.Generic;
using EFT;

namespace SPTushonka.SeasonBackport.Bots;

internal static class NeutralRoles
{
    private static readonly Dictionary<IntPtr, HashSet<WildSpawnType>> Groups = [];

    public static void Remember(BotGroupInnerHostilityData group, AdditionalHostilitySettings settings)
    {
        var neutral = settings?.Neutral;
        if (neutral == null || neutral.Length == 0)
        {
            Groups.Remove(group.Pointer);
            return;
        }

        Groups[group.Pointer] = [.. neutral];
    }

    public static bool Contains(BotGroupInnerHostilityData group, WildSpawnType role)
    {
        return Groups.TryGetValue(group.Pointer, out var roles) && roles.Contains(role);
    }

    public static void Clear()
    {
        Groups.Clear();
    }
}

internal static class ZryachiyIntruders
{
    private static readonly HashSet<int> Marked = [];

    public static bool IsMarking { get; set; }

    public static void Mark(IPlayer person)
    {
        if (IsMarking)
        {
            Marked.Add(person.Id);
        }
    }

    public static bool AreEnemies(BotGroupInnerHostilityData group, IPlayer person)
    {
        return group.InitialBotRole is WildSpawnType.bossZryachiy or WildSpawnType.followerZryachiy && Marked.Contains(person.Id);
    }

    public static void Clear()
    {
        Marked.Clear();
        IsMarking = false;
    }
}
