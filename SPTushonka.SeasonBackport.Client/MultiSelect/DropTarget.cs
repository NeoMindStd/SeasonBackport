using System.Threading.Tasks;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.DragAndDrop;
using SPTushonka.Reflection.Il2Cpp;
using UnityEngine;

namespace SPTushonka.SeasonBackport.MultiSelect;

public sealed class DropTarget
{
    private readonly SlotView _slotView;
    private readonly ItemContext _itemContext;

    public DropTarget(GridView gridView, ItemContext itemContext)
    {
        GridView = gridView;
        _itemContext = IgnoreSelected(itemContext);
    }

    public DropTarget(SlotView slotView, ItemContext itemContext)
    {
        _slotView = slotView;
        _itemContext = IgnoreSelected(itemContext);
    }

    public GridView GridView { get; }

    public Item Item => _itemContext?.Item;

    public Item Receiver =>
        _itemContext != null && _itemContext.Searched && _itemContext.ModificationAvailable && IsReceiver(_itemContext.Item)
            ? _itemContext.Item
            : null;

    public ItemController Controller => GridView == null ? _slotView.ItemController : GridView._itemController;

    public static DropTarget Find(GameObject pointer)
    {
        if (pointer == null)
        {
            return null;
        }

        var itemView = pointer.GetComponentInParent<ItemView>();
        var itemContext = itemView == null ? null : itemView.ItemContext;
        var gridView = pointer.GetComponentInParent<GridView>();
        var slotView = pointer.GetComponentInParent<SlotView>();
        if (gridView != null && (slotView == null || gridView.transform.IsChildOf(slotView.transform)))
        {
            return new DropTarget(gridView, itemContext);
        }

        return slotView == null ? null : new DropTarget(slotView, itemContext);
    }

    public static bool IsReceiver(Item item)
    {
        return item is Magazine or Weapon || item.HasGrids();
    }

    public bool CanAccept(DragItemContext context, out OperationResult operation)
    {
        return GridView == null
            ? _slotView.CanAccept(context, _itemContext, out operation)
            : GridView.CanAccept(context, _itemContext, out operation);
    }

    public Task AcceptAsync(DragItemContext context)
    {
        var task = GridView == null ? _slotView.AcceptItem(context, _itemContext) : GridView.AcceptItem(context, _itemContext);
        return task.AsManaged();
    }

    private static ItemContext IgnoreSelected(ItemContext context)
    {
        return context == null || MultiSelectSelection.Find(context.Item) != null ? null : context;
    }
}
