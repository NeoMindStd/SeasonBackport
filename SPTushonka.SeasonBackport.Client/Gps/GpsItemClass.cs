using EFT.InventoryLogic;

namespace SPTushonka.SeasonBackport.Gps;

internal static class GpsItemClass
{
    private const string GpsTemplate = "6b0c1d4a64f2b83e5e03d3f8";

    public static bool IsGps(Item item)
    {
        return item.TemplateId.ToString() == GpsTemplate;
    }
}
