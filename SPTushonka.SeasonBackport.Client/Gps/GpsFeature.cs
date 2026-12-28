using EFT;
using EFT.InventoryLogic;
using EFT.UI;
using SPTushonka.SeasonBackport.ItemMenu;

namespace SPTushonka.SeasonBackport.Gps;

internal static class GpsFeature
{
    private const EItemInfoButton ExitsButton = (EItemInfoButton)55;
    private const EItemInfoButton BtrButton = (EItemInfoButton)56;
    private const EItemInfoButton QuestsButton = (EItemInfoButton)57;

    public static void Enable()
    {
        GpsData.Watch();
        ItemMenuEntries.Add(
            EItemInfoButton.ReadNote,
            CreateEntry(ExitsButton, "GpsExits", EGpsPointCategory.Exit),
            CreateEntry(BtrButton, "GpsBtr", EGpsPointCategory.Btr),
            CreateEntry(QuestsButton, "GpsQuests", EGpsPointCategory.Quest)
        );
        new ShowGpsPanelPatch().Enable();
        new HideGpsPanelPatch().Enable();
    }

    private static ItemMenuEntry CreateEntry(EItemInfoButton button, string name, EGpsPointCategory category)
    {
        return new ItemMenuEntry(button, name, $"Gps.{name}")
        {
            IsActive = switcher =>
            {
                var controller = GpsRaid.Controller;
                var item = switcher._item;
                return controller != null
                    && GpsItemClass.IsGps(item)
                    && controller.IsGpsInSpecSlot(item)
                    && controller.GetProvider(category).HasPoints();
            },
            GetError = _ => GpsRaid.Controller.GetProvider(category).CanShowPoints(out var error) ? null : error,
            CreateSubInteractions = (_, uiContext) => new GpsContextInteractions(GpsRaid.Controller.GetProvider(category), uiContext),
        };
    }
}
