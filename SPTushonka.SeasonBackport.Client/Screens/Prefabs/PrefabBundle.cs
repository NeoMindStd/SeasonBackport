using System.IO;
using System.Reflection;
using BepInEx.Logging;
using SPTushonka.Reflection.Il2Cpp;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Screens.Prefabs;

internal sealed class PrefabBundle(string name, ManualLogSource logger, PrefabBundle shared = null)
{
    private AssetBundle _bundle;
    private bool _tried;

    public bool Exists
    {
        get { return File.Exists(FilePath); }
    }

    private string FilePath
    {
        get { return Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "bundles", name); }
    }

    private void Open()
    {
        if (_tried || !Exists)
        {
            return;
        }

        _tried = true;
        // Script fields that point into a closed bundle stay empty
        shared?.Open();
        _bundle = AssetBundle.LoadFromFile(FilePath);
        if (_bundle == null)
        {
            logger.LogError($"could not load the bundle {FilePath}");
        }
    }

    public T Load<T>(string asset)
        where T : Object
    {
        Open();

        return _bundle == null ? null : _bundle.LoadAsset<T>(asset);
    }

    public GameObject Create(string asset, Transform parent)
    {
        var prefab = Load<GameObject>(asset);
        return prefab == null ? null : Object.Instantiate(prefab, parent, false);
    }

    // Destroys the loaded assets too
    public void Close()
    {
        _bundle.Unload(true);
    }

    // The loaded assets stay
    public void Release()
    {
        _bundle.Unload(false);
    }
}
