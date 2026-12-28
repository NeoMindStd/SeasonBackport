using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SPTushonka.SeasonBackport.TextInput;

/// <summary>
///     Text field that has the focus
/// </summary>
internal static class FocusedField
{
    private static GameObject _selected;
    private static TMP_InputField _field;
    private static InputField _oldField;

    public static bool IsFreeText()
    {
        var system = EventSystem.current;
        var selected = system == null ? null : system.currentSelectedGameObject;
        if (selected == null)
        {
            return false;
        }

        if (selected != _selected)
        {
            _selected = selected;
            _field = selected.GetComponentInParent<TMP_InputField>();
            _oldField = _field == null ? selected.GetComponentInParent<InputField>() : null;
        }

        if (_field != null && _field.isFocused)
        {
            return _field.characterValidation
                is not (
                    TMP_InputField.CharacterValidation.Digit
                    or TMP_InputField.CharacterValidation.Integer
                    or TMP_InputField.CharacterValidation.Decimal
                );
        }

        return _oldField != null
            && _oldField.isFocused
            && _oldField.characterValidation is not (InputField.CharacterValidation.Integer or InputField.CharacterValidation.Decimal);
    }
}
