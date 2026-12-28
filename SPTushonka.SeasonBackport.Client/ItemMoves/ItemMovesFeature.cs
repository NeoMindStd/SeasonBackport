namespace SPTushonka.SeasonBackport.ItemMoves;

public static class ItemMovesFeature
{
    public static void Enable()
    {
        new ContainerSearchPatch().Enable();
        new ItemRotationPatch().Enable();
        new AmmoMoveUnbindPatch().Enable();
        new AmmoMergeUnbindPatch().Enable();
        new MergeRollBackPatch().Enable();
        new MergeEventsPatch().Enable();
        new SortingTablePatch().Enable();
        new QuickMoveContextPatch().Enable();
        new QuickMoveErrorPatch().Enable();
        new ActiveEventPatch().Enable();
        EnableReservations();
    }

    private static void EnableReservations()
    {
        new ReserveCellsPatch().Enable();
        new ReleaseCellsPatch().Enable();
        new ReservedCellsRaidEndPatch().Enable();
        new ReservedSpaceBufferPatch().Enable();
        new ReservedPlacePatch().Enable();
        new ReservedReplacementPatch().Enable();
        new ReservedResizePatch().Enable();
        new MoveCheckPatch().Enable();
        new SwapCheckPatch().Enable();
        new SplitCheckPatch().Enable();
    }
}
