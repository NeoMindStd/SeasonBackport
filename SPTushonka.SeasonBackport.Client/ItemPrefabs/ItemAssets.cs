using System.Collections.Generic;
using EFT.Utilities;
using SPTushonka.SeasonBackport.Screens.Prefabs;
using UnityEngine;

namespace SPTushonka.SeasonBackport.ItemPrefabs;

internal static class ItemAssets
{
    private static readonly HashSet<string> Checked = [];
    private static PrefabBundle _bundle;

    public static void Enable(PrefabBundle bundle)
    {
        _bundle = bundle;
        new RigLayoutPatch().Enable();
        new NoteTemplatePatch().Enable();
        new TapeClipPatch().Enable();
        new LooseCompassPatch().Enable();
    }

    public static AudioClip LoadClip(string name)
    {
        return _bundle.Load<AudioClip>(name);
    }

    // The game reads these prefabs from its own resources through this cache, which a mod can only add to
    public static void AddToCache<T>(string folder, string name)
        where T : Component
    {
        if (string.IsNullOrEmpty(name) || !Checked.Add(folder + name))
        {
            return;
        }

        var prefab = _bundle.Load<GameObject>(name);
        if (prefab != null)
        {
            ResourcesCache._storage[folder + name] = prefab.GetComponent<T>();
        }
    }
}
