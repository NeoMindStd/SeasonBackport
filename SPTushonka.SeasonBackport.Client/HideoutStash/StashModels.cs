using System.Threading.Tasks;
using EFT.Hideout;
using EFT.InventoryLogic;
using SPTushonka.Reflection.Il2Cpp;
using CancellationTokenSource = Il2CppSystem.Threading.CancellationTokenSource;
using ItemList = Il2CppSystem.Collections.Generic.List<EFT.InventoryLogic.Item>;
using SpawnPointLookup = Il2CppSystem.Collections.Generic.IReadOnlyDictionary<string, EFT.Hideout.StashItemModelSpawnPoint>;
using SpawnPoints = Il2CppSystem.Collections.Generic.Dictionary<string, EFT.Hideout.StashItemModelSpawnPoint>;

namespace SPTushonka.SeasonBackport.HideoutStash;

internal static class StashModels
{
    public static async Task<bool> Spawn(HideoutAreaStashController stash, SpawnPoints spawnPoints, CancellationTokenSource cancellation)
    {
        foreach (var container in stash._areaStash.Containers)
        {
            if (!stash.GetSpawnPoint(spawnPoints.Cast<SpawnPointLookup>(), container, out var spawnPoint))
            {
                continue;
            }

            foreach (var item in new ItemList(container.Items))
            {
                if (!stash._itemModelCache.TryGetValue(item, out var model))
                {
                    model = await stash.SpawnNewItem(item, cancellation).AsManaged();
                    if (cancellation.IsCancellationRequested)
                    {
                        return false;
                    }

                    stash._itemModelDict[item] = model;
                }

                stash.PositionGameObject(model, stash.GetItemLocation(item), spawnPoint);
                await stash.EnableAnimator(cancellation, item).AsManaged();
                if (cancellation.IsCancellationRequested)
                {
                    return false;
                }

                stash._itemModelCache.Remove(item);
            }
        }

        return true;
    }

    public static async Task<bool> Spawn(
        CircleOfCultistsAreaStashController stash,
        SpawnPoints spawnPoints,
        CancellationTokenSource cancellation
    )
    {
        foreach (var item in new ItemList(stash._areaStash.GetFirstLevelItems()))
        {
            if (!stash._itemModelCache.TryGetValue(item, out var model))
            {
                model = await stash.SpawnNewItem(item, cancellation).AsManaged();
                if (cancellation.IsCancellationRequested)
                {
                    return false;
                }

                stash._itemModelDict[item] = model;
            }

            stash.GetSpawnPoint(spawnPoints, model, out var spawnPoint);
            if (spawnPoint != null)
            {
                stash.PositionGameObject(model, stash.GetItemLocation(item), spawnPoint);
            }

            stash._itemModelCache.Remove(item);
        }

        return true;
    }
}
