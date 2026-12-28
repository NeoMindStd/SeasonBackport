using System.Collections.Generic;
using System.Diagnostics;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.DragAndDrop;

namespace SPTushonka.SeasonBackport.MultiSelect;

public static class ReceiverHighlight
{
    private const double MillisecondsPerFrame = 2;

    private static readonly Queue<GridItemView> _waiting = [];
    private static DragItemContext _leader;

    public static void Add(GridItemView view, DragItemContext leader)
    {
        view.HideAcceptHighlight();
        if (view.ItemContext == null || MultiSelectSelection.Find(view.Item) != null || !DropTarget.IsReceiver(view.Item))
        {
            return;
        }

        _leader = leader;
        _waiting.Enqueue(view);
    }

    // A full stash holds hundreds of receivers, checking them in one frame would freeze the drag
    public static void Update()
    {
        var start = Stopwatch.GetTimestamp();
        while (_waiting.Count > 0 && Stopwatch.GetElapsedTime(start).TotalMilliseconds < MillisecondsPerFrame)
        {
            var view = _waiting.Dequeue();
            if (view == null || view.ItemContext == null)
            {
                continue;
            }

            var target = view.Container switch
            {
                GridView gridView => new DropTarget(gridView, view.ItemContext),
                SlotView slotView => new DropTarget(slotView, view.ItemContext),
                _ => null,
            };
            if (target != null && MultiSelectPlacement.HasReceiver(target, _leader))
            {
                view.ShowAcceptHighlight(_leader);
            }
        }
    }

    public static void Clear()
    {
        _waiting.Clear();
        _leader = null;
    }
}
