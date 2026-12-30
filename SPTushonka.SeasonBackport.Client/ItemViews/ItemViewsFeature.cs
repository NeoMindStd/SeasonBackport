using BepInEx.Logging;
using SPTushonka.SeasonBackport.ItemViews.Patches;

namespace SPTushonka.SeasonBackport.ItemViews;

public static class ItemViewsFeature
{
    internal static ManualLogSource Log { get; private set; }

    public static void Enable(ManualLogSource log)
    {
        Log = log;
        new OwnPlaceHighlightPatch().Enable();
        new OwnContainerDropPatch().Enable();
        new RefusedItemReasonPatch().Enable();
        new BrokenGridItemPatch().Enable();
        new BrokenItemViewPatch().Enable();
        new EmptyStackCountPatch().Enable();
        new HidePreviewLightEffectsPatch().Enable();
        new RestorePreviewLightEffectsPatch().Enable();
    }
}
