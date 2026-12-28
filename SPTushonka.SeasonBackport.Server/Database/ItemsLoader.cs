using SPTarkov.Common.Extensions;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Services.Items;
using SPTarkov.Server.Core.Services.Modding;

namespace SPTushonka.SeasonBackport.Server.Database;

[Injectable(TypePriority = OnLoadOrder.Preload + 1)]
public sealed class ItemsLoader(
    ISptLogger<ItemsLoader> logger,
    TemplateTable templateTable,
    PmcConfig pmcConfig,
    ItemBaseClassService itemBaseClassService,
    ModItemCacheService modItemCacheService,
    ModDatabase database
) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        List<TemplateItem> added = [];
        foreach (var (id, item) in database.Load<Dictionary<MongoId, TemplateItem>>("templates/items.json"))
        {
            if (templateTable.Items.TryGetValue(id, out var known))
            {
                Extend(known.Properties, item.Properties);
                continue;
            }

            templateTable.Items.Add(id, item);
            modItemCacheService.AddModItem(typeof(ItemsLoader).Assembly, id);
            added.Add(item);
        }

        // The cache looks up the parents, so every new item has to be in the table first
        foreach (var item in added)
        {
            itemBaseClassService.AddItemToCache(item.Id);
        }

        var handbook = database.Load<HandbookBase>("templates/handbook.json");
        templateTable.Handbook.Categories.AddRange(handbook.Categories);
        templateTable.Handbook.Items.AddRange(handbook.Items);
        KeepOutOfPmcLoot(added, handbook.Items);

        logger.Info($"{added.Count} items of patch 1.4 added");
        return Task.CompletedTask;
    }

    private static void Extend(TemplateItemProperties known, TemplateItemProperties added)
    {
        known.Prefab = added.Prefab ?? known.Prefab;
        known.ItemSound = added.ItemSound ?? known.ItemSound;
        known.MagAnimationIndex = added.MagAnimationIndex ?? known.MagAnimationIndex;
        known.Slots = Extend(known.Slots, added.Slots);
        known.Chambers = Extend(known.Chambers, added.Chambers);
        known.Cartridges = Extend(known.Cartridges, added.Cartridges);
        ExtraFields.AddMissing(known, added.GetExtensionData());

        foreach (var grid in added.Grids ?? [])
        {
            Extend(known.Grids, grid);
        }

        if (added.ConflictingItems is not null)
        {
            known.ConflictingItems ??= [];
            known.ConflictingItems.UnionWith(added.ConflictingItems);
        }
    }

    private static IEnumerable<Slot>? Extend(IEnumerable<Slot>? known, IEnumerable<Slot>? added)
    {
        if (added is null)
        {
            return known;
        }

        List<Slot> slots = [.. known ?? []];
        foreach (var slot in added)
        {
            var match = slots.Find(candidate => candidate.Name == slot.Name);
            if (match is null)
            {
                slots.Add(slot);
                continue;
            }

            foreach (var filter in match.Properties.Filters)
            {
                foreach (var addedFilter in slot.Properties.Filters)
                {
                    filter.Filter.UnionWith(addedFilter.Filter);
                }
            }
        }

        return slots;
    }

    private static void Extend(IEnumerable<Grid>? known, Grid added)
    {
        foreach (var grid in known ?? [])
        {
            if (grid.Name != added.Name)
            {
                continue;
            }

            foreach (var filter in grid.Properties?.Filters ?? [])
            {
                foreach (var addedFilter in added.Properties?.Filters ?? [])
                {
                    filter.Filter?.UnionWith(addedFilter.Filter ?? []);
                }
            }
        }
    }

    private void KeepOutOfPmcLoot(List<TemplateItem> items, List<HandbookItem> priced)
    {
        HashSet<MongoId> withPrice = [];
        foreach (var entry in priced)
        {
            withPrice.Add(entry.Id);
        }

        foreach (var item in items)
        {
            if (!withPrice.Contains(item.Id) || item.Properties.CanSellOnRagfair != true)
            {
                pmcConfig.GlobalLootBlacklist.Add(item.Id);
            }
        }
    }
}
