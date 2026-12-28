using System.Reflection;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Screens.Characters;

public class SeasonSlotPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(CharacterSelectionScreen),
            nameof(CharacterSelectionScreen.Show),
            [typeof(CharacterSelectionScreen.CharacterSelectionScreenController)]
        );
    }

    [PatchPrefix]
    public static void PatchPrefix(CharacterSelectionScreen __instance)
    {
        SeasonSlot.Fit(__instance);
    }
}
