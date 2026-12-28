using System;
using System.Collections.Generic;
using SPTushonka.SeasonBackport.Screens.Passes;
using SPTushonka.SeasonBackport.Screens.Prefabs;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Seasons;

internal sealed class BattlePassListPanel
{
    private const string Prefix = "|BattlePassListPanel.";

    private readonly RectTransform _itemsRoot;
    private readonly ScrollRect _scrollRect;
    private readonly Dictionary<string, BattlePassListItem> _items = [];
    private bool _shown;

    public BattlePassListPanel(Transform parent)
    {
        var links = PassAssets.List.Create("PassListPanel", parent).GetComponent<PrefabLinks>();
        _itemsRoot = links.Find<RectTransform>(Prefix + "_itemsRoot");
        _scrollRect = links.Find<ScrollRect>(Prefix + "_scrollRect");
        links.Find<DefaultUIButton>(Prefix + "_backButton").OnClick.AddListener(new Action(HandleBackClick));
    }

    public event Action<BattlePassListCardData> OnPlayRequested;

    public event Action OnBackRequested;

    public void Show(List<BattlePassListCardData> cards)
    {
        var opened = !_shown;
        _shown = true;
        foreach (var card in cards)
        {
            GetOrCreateItem(card).Show(card);
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(_itemsRoot);
        if (opened)
        {
            _scrollRect.horizontalNormalizedPosition = 0f;
        }
    }

    public void Close()
    {
        _shown = false;
        foreach (var item in _items.Values)
        {
            item.Close();
        }
    }

    private BattlePassListItem GetOrCreateItem(BattlePassListCardData card)
    {
        if (!_items.TryGetValue(card.Id, out var item))
        {
            item = new BattlePassListItem(card.Id, _itemsRoot, HandleItemClick);
            _items.Add(card.Id, item);
        }

        return item;
    }

    private void HandleItemClick(BattlePassListCardData card)
    {
        OnPlayRequested?.Invoke(card);
    }

    private void HandleBackClick()
    {
        OnBackRequested?.Invoke();
    }
}
