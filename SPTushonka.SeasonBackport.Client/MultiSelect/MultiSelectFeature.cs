using BepInEx.Logging;
using SPTushonka.SeasonBackport.MultiSelect.Patches;

namespace SPTushonka.SeasonBackport.MultiSelect;

public static class MultiSelectFeature
{
    public static ManualLogSource Log { get; private set; }

    public static void Enable(ManualLogSource log)
    {
        Log = log;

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
