using EFT.UI;

namespace SPTushonka.SeasonBackport.Screens.Passes;

internal static class NewStyleSounds
{
    private static DefaultUiButtonNewStyle _hovered;
    private static DefaultUiButtonNewStyle _pressed;

    public static void Update(DefaultUiButtonNewStyle button)
    {
        if (button._press)
        {
            _pressed = button;
        }
        else if (button == _pressed)
        {
            _pressed = null;
            // A pointer that leaves the button also ends the press. A click that closes the screen ends the hover too
            if (button._hover || !button.isActiveAndEnabled)
            {
                Play(GetClick(button));
            }
        }

        if (!button._hover)
        {
            _hovered = button == _hovered ? null : _hovered;
        }
        else if (button != _hovered)
        {
            _hovered = button;
            if (button._enabled && GetClick(button) != EUISoundType.None)
            {
                Play(IsShopButton(button) ? EUISoundType.ShopEntranceLightHover : EUISoundType.ButtonOver);
            }
        }
    }

    private static void Play(EUISoundType sound)
    {
        if (sound != EUISoundType.None)
        {
            PassSounds.Play(sound);
        }
    }

    private static bool IsShopButton(DefaultUiButtonNewStyle button)
    {
        return button.name == "ExternalObtainButton";
    }

    private static EUISoundType GetClick(DefaultUiButtonNewStyle button)
    {
        return button.name switch
        {
            "ExternalObtainButton" => EUISoundType.ShopEnterClick,
            "ExchangeButton" => EUISoundType.SeasonDocumentChooseButtonClick,
            "BuyButton" => EUISoundType.SeasonBuyDocumentsButtonClick,
            "HandoverButton" or "DefaultButtonNewStyle" or "ButtonBack" => EUISoundType.ButtonClick,
            "Button" when IsExchangeMode(button) => EUISoundType.SeasonDocumentChooseButtonClick,
            "Button (1)" when IsExchangeMode(button) => EUISoundType.SeasonTradeContainerButtonClick,
            _ => EUISoundType.None,
        };
    }

    private static bool IsExchangeMode(DefaultUiButtonNewStyle button)
    {
        return button.transform.parent.name == "SelectModePanel";
    }
}
