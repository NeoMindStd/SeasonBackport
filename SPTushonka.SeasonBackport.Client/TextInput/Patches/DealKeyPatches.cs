using System.Reflection;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace SPTushonka.SeasonBackport.TextInput.Patches;

public class TraderDealKeyPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(TraderDealScreen), nameof(TraderDealScreen.Update));
    }

    [PatchPrefix]
    public static bool PatchPrefix()
    {
        return !Input.GetKeyDown(KeyCode.Space) || !FocusedField.IsFreeText();
    }
}

public class ArenaTransferDealKeyPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ArenaEftTransferServiceView), nameof(ArenaEftTransferServiceView.Update));
    }

    [PatchPrefix]
    public static bool PatchPrefix()
    {
        return !Input.GetKeyDown(KeyCode.Space) || !FocusedField.IsFreeText();
    }
}
