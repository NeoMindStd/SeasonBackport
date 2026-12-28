using System.Collections.Generic;
using EFT.InputSystem;
using UnityEngine;

namespace SPTushonka.SeasonBackport.TextInput;

/// <summary>
///     Keeps keys that type text away from the key bindings while a text field has the focus
/// </summary>
internal static class TextKeys
{
    private static readonly HashSet<KeyCode> Blocked = [];
    private static bool _isTyping;

    public static void Update()
    {
        _isTyping = FocusedField.IsFreeText();
    }

    // A key that was pressed in the field stays blocked until it is released, also after the field lost the focus
    public static bool IsBlocked(KeyCode key)
    {
        if (!_isTyping && Blocked.Count == 0)
        {
            return false;
        }

        if (!Input.GetKey(key))
        {
            Blocked.Remove(key);
            return false;
        }

        if (_isTyping && IsTextKey(key))
        {
            Blocked.Add(key);
        }

        return Blocked.Contains(key);
    }

    public static EKeyPress Release(EKeyPress press)
    {
        return press is EKeyPress.Down or EKeyPress.Hold ? EKeyPress.Up : EKeyPress.None;
    }

    private static bool IsTextKey(KeyCode key)
    {
        return key
            is KeyCode.Backspace
                or KeyCode.Delete
                or >= KeyCode.Space
                and <= KeyCode.At
                or >= KeyCode.LeftBracket
                and <= KeyCode.Underscore
                or >= KeyCode.A
                and <= KeyCode.Z
                or >= KeyCode.Keypad0
                and <= KeyCode.KeypadPlus
                or KeyCode.KeypadEquals;
    }
}
