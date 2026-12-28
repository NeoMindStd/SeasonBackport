using EFT;

namespace SPTushonka.SeasonBackport.MultiSelect;

public static class MultiSelectTexts
{
    public const string SelectionLimit = "Inventory/MultiSelect/SelectionLimit{0}";
    public const string CannotPlaceReason = "Inventory/MultiSelect/CannotPlaceReason{0}{1}";
    public const string Destroy = "Inventory/MultiSelect/Destroy{0}";
    public const string QuickMoveFail = "Inventory/MultiSelect/QuickMoveFail";
    public const string QuickMoveTo = "Inventory/MultiSelect/QuickMoveTo{0}";
    public const string QuickMoveCountTo = "Inventory/MultiSelect/QuickMove{0}To{1}";
    public const string QuickEquipTo = "Inventory/MultiSelect/QuickEquipTo{0}";
    public const string QuickEquipCountTo = "Inventory/MultiSelect/QuickEquip{0}To{1}";
    public const string NoSpace = "Inventory/QuickMove/NoSpace";
    public const string NoSpaceIn = "No free room for that item in {0}";
    public const string SearchDestination = "Inventory/QuickMove/SearchDestination";
    public const string AlreadyEquipped = "Inventory/Equip/AlreadyEquipped";
    public const string NoFreeSlot = "Inventory/Equip/NoFreeSlot";
    public const string UnloadAmmo = "UnloadAmmo{0}";
    public const string LoadAmmo = "LoadAmmo{0}";
    public const string Discard = "Discard{0}";

    public static string Get(string key)
    {
        return key.Localized();
    }

    public static string Format(string key, params object[] values)
    {
        return string.Format(Get(key), values);
    }

    public static string Highlight(object value)
    {
        return $"<color=#dd831a>{value}</color>";
    }
}
