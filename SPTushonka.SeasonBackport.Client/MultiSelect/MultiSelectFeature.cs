using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using SPTushonka.SeasonBackport.MultiSelect.Patches;

namespace SPTushonka.SeasonBackport.MultiSelect;

public static class MultiSelectFeature
{
    internal const string UiFixesId = "com.tyfon.uifixes";

    public static ManualLogSource Log { get; private set; }

    public static void Enable(ManualLogSource log)
    {
        Log = log;

        // UI Fixes maintains its own selection and drag state, including in raids.
        // Only one controller should handle modifier clicks and group moves.
        if (IL2CPPChainloader.Instance.Plugins.ContainsKey(UiFixesId))
        {
            log.LogInfo("UI Fixes is loaded, leaving multi-select and group moves to it.");
            return;
        }

        new ViewRegisteredPatch().Enable();
        new ViewKilledPatch().Enable();
        new UpdatePatch().Enable();
        new PointerDownPatch().Enable();
        new CanDragPatch().Enable();
        new ModifierClickPatch().Enable();
        new CommandPatch().Enable();
        new EquipItemPatch().Enable();
        new DragPanelPatch().Enable();
        new BeginDragPatch().Enable();
        new EndDragPatch().Enable();
        new EscapeDragPatch().Enable();
        new CancelDragPatch().Enable();
        new DropPatch().Enable();
        new DropOnItemPatch().Enable();
        new DropAtPlacePatch().Enable();
        new DropSoundPatch().Enable();
        new RotateItemPatch().Enable();
        new RotateByInputPatch().Enable();
        new GridHighlightPatch().Enable();
        new HideGridHighlightPatch().Enable();
        new FitGridPatch().Enable();
        new SlotHighlightPatch().Enable();
        new ItemAcceptPatch().Enable();
        new SlotAcceptPatch().Enable();
        new ContextMenuPatch().Enable();
        new ContextButtonPatch().Enable();
        new LoadMagazinePatch().Enable();
        new DiscardPatch().Enable();
        new BlockedAcceptPatch().Enable();
        new ShowTooltipPatch().Enable();
        new HideTooltipPatch().Enable();
    }
}
