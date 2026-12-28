using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;

namespace SPTushonka.SeasonBackport.MultiSelect;

public sealed class SelectedItem(GridItemView view)
{
    private readonly bool _searched = view.ItemContext.Searched;

    public Item Item { get; } = view.Item;
    public ItemAddress Address { get; } = view.Item.CurrentAddress;
    public GridView GridView { get; } = (GridView)view.Container;
    public GridItemView View { get; set; } = view;

    public GridItemAddress GridAddress => Address as GridItemAddress;

    public bool IsMoved
    {
        get
        {
            var address = Item.CurrentAddress;
            return address == null || (!address.IsSame(Address) && !address.Equals(Address));
        }
    }

    public ItemContext CreateContext()
    {
        var context = GridView.SourceContext.CreateChild(Item);
        context.Searched = _searched;
        return context;
    }

    public DragItemContext CreateDragContext(DragItemContext leader)
    {
        var address = GridAddress;
        var rotation = address == null ? ItemRotation.Horizontal : address.LocationInGrid.r;
        DragItemContext context = new(CreateContext(), rotation);
        context.SetPosition(leader.CursorPosition, leader.ItemPosition);
        return context;
    }
}
