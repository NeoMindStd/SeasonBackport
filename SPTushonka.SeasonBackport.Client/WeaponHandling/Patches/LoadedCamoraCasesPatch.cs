using System.Reflection;
using EFT;
using EFT.InventoryLogic;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.WeaponHandling.Patches;

public class LoadedCamoraCasesPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(Player.FirearmController.SpawnOperation),
            nameof(Player.FirearmController.SpawnOperation.Start),
            [typeof(Il2CppSystem.Action)]
        );
    }

    // The game only looks at as many chambers as there are rounds, so rounds after an empty chamber keep an old case
    [PatchPostfix]
    public static void PatchPostfix(Player.FirearmController.SpawnOperation __instance)
    {
        var weapon = __instance.Weapon;
        var cylinder = weapon.GetCurrentMagazine()?.TryCast<CylinderMagazine>();
        if (cylinder == null)
        {
            return;
        }

        var camoras = cylinder.Camoras;
        for (var i = cylinder.Count; i < camoras.Length; i++)
        {
            if (camoras[i].ContainedItem != null)
            {
                weapon.ShellsInChambers[i] = null;
                __instance.Firearms.RemoveShellInWeapon(i);
            }
        }
    }
}
