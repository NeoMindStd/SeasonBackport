using System;
using EFT.InventoryLogic;
using EFT.SeasonBP;
using EFT.UI.Seasons;

namespace SPTushonka.SeasonBackport.Screens.Passes;

internal static class UnlockedDocuments
{
    // The game keeps one delegate for the rewards and the exchange and one for each document in the exchange window
    public static void Init()
    {
        Il2CppSystem.Func<BattlePassItem, int> count = new Func<BattlePassItem, int>(Count);
        BattlePassController.__c.__9__34_0 = count;
        BattlePassExchangeDocumentView.__c.__9__29_2 = count;
    }

    private static int Count(BattlePassItem document)
    {
        return document.PinLockState == EItemPinLockState.Locked ? 0 : document.StackObjectsCount;
    }
}
