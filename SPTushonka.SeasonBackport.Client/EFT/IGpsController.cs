using EFT.InventoryLogic;

namespace EFT;

public interface IGpsController
{
    IGpsPointData SelectedPoint { get; }

    void SelectPoint(IGpsPointData point);

    IGpsPointProvider GetProvider(EGpsPointCategory category);

    bool IsGpsInSpecSlot(Item item);
}
