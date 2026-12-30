using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT.HandBook;
using EFT.InventoryLogic;
using EFT.Trading;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using SPTushonka.SeasonBackport.Screens.Stash;
using Items = Il2CppSystem.Collections.Generic.IEnumerable<EFT.InventoryLogic.Item>;
using ItemSet = Il2CppSystem.Collections.Generic.HashSet<EFT.InventoryLogic.Item>;
using Tabs = Il2CppSystem.Collections.Generic.IEnumerable<Tab>;

namespace EFT.UI;

/// <summary>
///     Handbook category strip for grids without a trader assortment
/// </summary>
public class StashHandbookFilterPanel(IntPtr pointer) : HandbookFilterPanel(pointer)
{
    private ItemSet SelectedItems
    {
        get
        {
            var nodes = _registeredCategoryNodes;
            if (nodes == null || _selectedNodeIndex >= nodes.Count)
            {
                return null;
            }

            var node = nodes[_selectedNodeIndex];
            return node != null && _registeredCategories.TryGetValue(node.Data.Id, out var items) ? items : null;
        }
    }

    private bool HasTabs
    {
        get { return _filterTabs != null && _filterTabs.Length > 0; }
    }

    public override void Awake()
    {
        if (HasTabs || Singleton<Handbook>.Instance == null)
        {
            return;
        }

        this.IgnoreCategories("65bcab6877b93a04772ae2d8", "67a23465e3515dec41059278");
        base.Awake();

        if (HasTabs && _barterCategoryIndex >= 0)
        {
            AddSubcategories(_barterCategoryIndex);
            _barterCategoryIndex = -1;
        }
    }

    public override void Show()
    {
        Awake();
        if (!HasTabs)
        {
            HideGameObject();
            return;
        }

        if (!RememberChoice)
        {
            _selectedNodeIndex = 0;
        }

        base.Show();
    }

    public override void PreInit(Assortment assortment, Items items) { }

    public override void RegisterItem(Item item)
    {
        if (_registeredCategoryNodes == null)
        {
            return;
        }

        var node = Singleton<Handbook>.Instance[item.StringTemplateId];
        if (node == null)
        {
            return;
        }

        for (var parent = node.Parent; parent != null; parent = parent.Parent)
        {
            if (_registeredCategories.TryGetValue(parent.Data.Id, out var items))
            {
                items.Add(item);
            }
        }

        RegisterInFilterTabs(item);
    }

    public override void UnregisterItem(Item item)
    {
        if (_registeredCategoryNodes == null)
        {
            return;
        }

        foreach (var items in _registeredCategories.Values)
        {
            items.Remove(item);
        }

        RegisterInFilterTabs(item);
    }

    public override bool IsFilteredSingleItem(Item item)
    {
        var items = SelectedItems;
        return items == null || items.Contains(item);
    }

    public override Items GetFilteredItems(Items allItems)
    {
        var items = SelectedItems;
        return items == null ? allItems : items.Cast<Items>();
    }

    private void AddSubcategories(int parentIndex)
    {
        var parent = _filterTabs[parentIndex].Cast<HierarchyFilterTab>();
        var children = GetSubcategories(_registeredCategoryNodes[parentIndex]);
        var first = _filterTabs.Length;
        var tabs = new FilterTab[first + children.Count];
        var subTabs = new Tab[children.Count];

        for (var i = 0; i < first; i++)
        {
            tabs[i] = _filterTabs[i];
        }

        for (var i = 0; i < children.Count; i++)
        {
            var node = children[i];
            var tab = CreateTab(node, _hiddenSubGroupsContainer);
            tab.Init(parent);
            tabs[first + i] = tab;
            subTabs[i] = tab;
            _registeredCategoryNodes.Add(node);
            _registeredCategories[node.Data.Id] = new ItemSet();
        }

        _filterTabs = new Il2CppReferenceArray<FilterTab>(tabs);
        _tabs.Close();
        _tabs = new FilterTabGroup(new Il2CppReferenceArray<Tab>(tabs), tabs[0], false);
        parent.Init(new Il2CppReferenceArray<Tab>(subTabs).Cast<Tabs>());

        for (var i = first; i < tabs.Length; i++)
        {
            tabs[i].SetInteractable(false);
            tabs[i].Init(new HandbookFilterTabController(this, i).Cast<ITabController>());
        }
    }

    private List<HandbookNode> GetSubcategories(HandbookNode parent)
    {
        List<HandbookNode> result = [];
        if (parent.Children == null)
        {
            return result;
        }

        foreach (var child in parent.Children)
        {
            if (child.Data.Type == ENodeType.Category && !IGNORING_CATEGORIES.Contains(child.Data.Id))
            {
                result.Add(child);
            }
        }

        result.Sort(
            (left, right) => string.Compare(left.Data.Name.Localized(), right.Data.Name.Localized(), StringComparison.CurrentCulture)
        );
        return result;
    }
}
