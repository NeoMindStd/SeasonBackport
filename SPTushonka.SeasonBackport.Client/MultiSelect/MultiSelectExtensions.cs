using EFT.InventoryLogic;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace SPTushonka.SeasonBackport.MultiSelect;

internal static class MultiSelectExtensions
{
    extension(Il2CppObjectBase source)
    {
        public bool IsSame(Il2CppObjectBase other)
        {
            return source != null && other != null && source.Pointer == other.Pointer;
        }
    }

    extension(Item item)
    {
        public Item GetParentItem()
        {
            var address = item.CurrentAddress;
            return address == null || address is OwnerItself ? null : address.Container?.ParentItem;
        }

        public bool HasGrids()
        {
            return item is CompoundItem compound && compound.Grids != null && compound.Grids.Length > 0;
        }

        public Vector2Int GetCells(ItemRotation rotation)
        {
            var size = item.CalculateRotatedSize(rotation);
            return new Vector2Int(size.X, size.Y);
        }
    }

    extension(RectTransform transform)
    {
        public Rect GetScreenRect()
        {
            Vector2 scale = transform.lossyScale;
            var rect = transform.rect;
            return new Rect((Vector2)transform.position + (rect.position * scale), rect.size * scale);
        }
    }
}
