namespace SPTushonka.SeasonBackport.QuickSlots;

public static class QuickSlotsFeature
{
    public static void Enable()
    {
        new QuickSlotAmmoRotationPatch().Enable();
        new QuickSlotCountPatch().Enable();
        new QuickSlotCancelledDragPatch().Enable();
        new QuickSlotSelectorKeysPatch().Enable();
        new SecondSelectorPatch().Enable();
    }
}
