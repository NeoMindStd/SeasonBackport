using System;
using System.Collections.Generic;
using EFT;
using Fika.Core;
using Random = UnityEngine.Random;

namespace SPTushonka.SeasonBackport.Fika.Documents;

internal static class DocumentRoll
{
    // Players with the same pass find their documents at the same spots when Fika is set to that
    private static readonly Dictionary<string, float> Ranks = [];

    public static void Reset()
    {
        Ranks.Clear();
    }

    public static List<int> Select(GameWorld world, List<string> templateIds, int count)
    {
        if (!FikaPlugin.Instance.Settings.SyncBattlePassDocumentSpawns)
        {
            Ranks.Clear();
        }

        var loot = world._battlePassDocumentLootItems;
        List<int> indices = [];
        List<float> ranks = [];
        for (var i = 0; i < loot.Count; i++)
        {
            var rank = GetRank(loot[i].Id);
            ranks.Add(rank);
            if (templateIds.Contains(loot[i].Item.TemplateId.ToString()))
            {
                indices.Add(i);
            }
        }

        indices.Sort((left, right) => ranks[left].CompareTo(ranks[right]));
        return indices.GetRange(0, Math.Clamp(count, 0, indices.Count));
    }

    private static float GetRank(string lootId)
    {
        if (!Ranks.TryGetValue(lootId, out var rank))
        {
            rank = Random.value;
            Ranks[lootId] = rank;
        }

        return rank;
    }
}
