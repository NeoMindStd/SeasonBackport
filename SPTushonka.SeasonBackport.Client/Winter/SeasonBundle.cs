using System.Collections.Generic;
using System.IO;
using System.Reflection;
using SPTushonka.Reflection.Il2Cpp;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SPTushonka.SeasonBackport.Winter;

internal sealed class SeasonBundle
{
    private readonly AssetBundle _bundle;
    private readonly HashSet<string> _assets = [];

    private SeasonBundle(AssetBundle bundle)
    {
        _bundle = bundle;
        foreach (var asset in bundle.GetAllAssetNames())
        {
            _assets.Add(asset);
        }
    }

    public IEnumerable<string> Assets
    {
        get { return _assets; }
    }

    public static SeasonBundle Open(string name)
    {
        var path = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "bundles", name);
        var bundle = File.Exists(path) ? AssetBundle.LoadFromFile(path) : null;
        if (bundle == null)
        {
            WinterFeature.Log.LogError($"{path} is missing or broken, the season does not change");
            return null;
        }

        return new SeasonBundle(bundle);
    }

    public T Load<T>(string asset)
        where T : Object
    {
        asset = asset.ToLowerInvariant();
        return _assets.Contains(asset) ? _bundle.LoadAsset<T>(asset) : null;
    }

    // The scene still draws with the loaded assets
    public void Close()
    {
        _bundle.Unload(false);
    }
}
