using System.Reflection;
using EFT.InputSystem;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.MagazineCharge.Patches;

internal class MagazineSelectorKeysPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(AmmoSelector), nameof(AmmoSelector.TranslateCommand));
    }

    [PatchPrefix]
    public static void Prefix(ref ECommand command)
    {
        if (command == ECommand.ScrollNext)
        {
            command = ECommand.NextMagazine;
        }
        else if (command == ECommand.ScrollPrevious)
        {
            command = ECommand.PreviousMagazine;
        }
        else if (QuickUseSelectorUtil.SlotByConfirmCommandDictionary.ContainsKey(command))
        {
            command = ECommand.ReloadWeapon;
        }
    }
}
