using Diz.LanguageExtensions;
using EFT.Communications;
using EFT.InventoryLogic;

namespace EFT.UI;

public static class MultiSelectErrors
{
    public static void Show(Error error)
    {
        var text = Describe(error);
        if (!string.IsNullOrEmpty(text))
        {
            NotificationManager.DisplayWarningNotification(text);
        }
    }

    public static string Describe(Error error)
    {
        return error switch
        {
            null => null,
            InventoryError inventoryError => inventoryError.GetLocalizedDescription(),
            _ => error.ToString().Localized(),
        };
    }
}
