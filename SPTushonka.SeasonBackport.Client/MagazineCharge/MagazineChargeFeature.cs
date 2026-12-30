using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using EFT;
using Il2CppInterop.Runtime.Injection;
using SPTushonka.Reflection.Patching;
using SPTushonka.SeasonBackport.MagazineCharge.Patches;

namespace SPTushonka.SeasonBackport.MagazineCharge;

public static class MagazineChargeFeature
{
    internal static ManualLogSource Log { get; private set; }

    public static void Enable(BasePlugin plugin)
    {
        Log = plugin.Log;
        if (!MagazineAnimations.Enable())
        {
            return;
        }

        ClassInjector.RegisterTypeInIl2Cpp<MagazineHandsController>();
        ClassInjector.RegisterTypeInIl2Cpp<MagazineChargeHandsController>();
        ClassInjector.RegisterTypeInIl2Cpp<MagazineChargeHandsController.MagazineChargeOperation>();
        ClassInjector.RegisterTypeInIl2Cpp<MagazineChargeHandsController.SpawnOperation>();
        ClassInjector.RegisterTypeInIl2Cpp<MagazineChargeHandsController.ChargeOperation>();
        ClassInjector.RegisterTypeInIl2Cpp<MagazineChargeHandsController.RemoveMagazineOperation>();
        var patches = new PatchManager(plugin);
        patches.AddPatches([
            new AmmoIsBindablePatch(),
            new AmmoQuickSlotPatch(),
            new MagazineSelectorPatch(),
            new MagazineSelectorKeysPatch(),
            new KeepChargeRunningPatch(),
            new AmmoSlotHighlightPatch(),
            new MagazineHandsInputPatch(),
            new EmptyHandsPosePatch(),
            new LoadByDropPatch(),
            new UnloadInHandsPatch(),
            new MagazineBusyPatch(),
            new QuickDrawPatch(),
            new UtilityLayerPatch(),
            new LoadSoundPatch(),
            new UnloadSoundPatch(),
            new ClickToCancelPatch(),
            new ItemsLockPatch(),
            new LoadWaitPatch(),
            new UnloadWaitPatch(),
        ]);
        patches.EnablePatches();
    }
}
