using SPTushonka.SeasonBackport.TextInput.Patches;

namespace SPTushonka.SeasonBackport.TextInput;

public static class TextInputFeature
{
    public static void Enable()
    {
        new InputUpdatePatch().Enable();
        new InputKeyPatch().Enable();
        new TraderDealKeyPatch().Enable();
        new ArenaTransferDealKeyPatch().Enable();
        new BuildNameFocusPatch().Enable();
        new ItemHandoverFocusPatch().Enable();
        new MoneyHandoverFocusPatch().Enable();
        new OfferPriceFocusPatch().Enable();
    }
}
