using System.Collections.Generic;
using EFT.UI.Seasons;
using SPTushonka.SeasonBackport.Screens.Prefabs;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Screens.Passes;

internal static class RewardTiles
{
    private const float ClaimedIconAlpha = 0.6f;

    private static readonly string[] _parts =
    [
        "RewardViewContent/BarterInfo",
        "RewardViewContent/PlayerSides",
        "RewardViewContent/InfoButton",
        "RewardViewContent/Completion",
        "Content/Completion",
        "Content/TitleGroup",
    ];

    private static readonly Dictionary<int, List<SeasonalRewardSpriteSwap>> _spriteSwaps = [];

    public static void SetSelected(Component tile, bool selected)
    {
        var id = tile.GetInstanceID();
        if (!_spriteSwaps.TryGetValue(id, out var swaps))
        {
            swaps = FindSwaps(tile);
            _spriteSwaps.Add(id, swaps);
        }

        foreach (var swap in swaps)
        {
            swap.SetSelected(selected);
        }
    }

    public static void ShowClaimed(BattleBassRewardView tile)
    {
        if (tile.Reward.Claimed && tile.GetComponentInParent<PrefabLinks>(true) != null)
        {
            tile._iconAlpha.alpha = ClaimedIconAlpha;
        }
    }

    public static void Clear()
    {
        _spriteSwaps.Clear();
    }

    private static List<SeasonalRewardSpriteSwap> FindSwaps(Component tile)
    {
        List<SeasonalRewardSpriteSwap> swaps = [];
        var links = tile.GetComponentInParent<PrefabLinks>(true);
        if (links == null)
        {
            return swaps;
        }

        foreach (var part in _parts)
        {
            var swap = new SeasonalRewardSpriteSwap(links, part, tile.transform);
            if (!swap.IsEmpty)
            {
                swaps.Add(swap);
            }
        }

        return swaps;
    }
}
