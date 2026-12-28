using SPTushonka.SeasonBackport.ChangedAssets.Patches;
using SPTushonka.SeasonBackport.Screens.Prefabs;

namespace SPTushonka.SeasonBackport.ChangedAssets;

internal static class ChangedAssetsFeature
{
    public static PrefabBundle Bundle { get; private set; }

    public static void Enable(PrefabBundle bundle)
    {
        Bundle = bundle;
        new GlassDamagePatch().Enable();
        if (!bundle.Exists)
        {
            return;
        }

        new SceneAssetsPatch().Enable();
        new MenuTrackPatch().Enable();
        new RaveStylePatch().Enable();
    }
}
