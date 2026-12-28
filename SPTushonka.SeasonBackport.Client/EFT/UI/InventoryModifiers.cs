using UnityEngine;

namespace EFT.UI;

public static class InventoryModifiers
{
    public static bool Ctrl => Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);

    public static bool Alt => Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt);

    public static bool Shift => Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

    public static bool CtrlDownOrUp => IsDownOrUp(KeyCode.LeftControl) || IsDownOrUp(KeyCode.RightControl);

    public static bool AltDownOrUp => IsDownOrUp(KeyCode.LeftAlt) || IsDownOrUp(KeyCode.RightAlt);

    private static bool IsDownOrUp(KeyCode key)
    {
        return Input.GetKeyDown(key) || Input.GetKeyUp(key);
    }
}
