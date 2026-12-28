using Comfort.Common;
using Diz.DependencyManager;
using Diz.Resources;
using EFT;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Bundles;

internal sealed class RetainedBundle(string key)
{
    // The game reports an unknown bundle as loaded
    private readonly bool _isKnown = Singleton<IEasyAssets>.Instance.System.Nodes.ContainsKey(key);
    private readonly DependencyGraph<IEasyBundle>.Token _token = Singleton<IEasyAssets>.Instance.Retain(key, null, null);

    public bool IsLoaded
    {
        get { return _isKnown && Singleton<IEasyAssets>.Instance.IsAssetLoaded(key); }
    }

    public T Get<T>(string name)
        where T : Object
    {
        return Singleton<IEasyAssets>.Instance.GetAsset<T>(key, name);
    }

    public void Release()
    {
        _token.Release();
    }
}
