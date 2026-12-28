using System.Reflection;
using EFT;
using EFT.InventoryLogic;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.WeaponHandling.Patches;

public class FirstLoadedCamoraPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(Player.FirearmController.SpawnOperation),
            nameof(Player.FirearmController.SpawnOperation.Start),
            [typeof(Il2CppSystem.Action)]
        );
    }

    [PatchPrefix]
    public static void PatchPrefix(Player.FirearmController.SpawnOperation __instance)
    {
        var cylinder = __instance.Weapon.GetCurrentMagazine()?.TryCast<SpringDrivenCylinder>();
        if (cylinder == null)
        {
            return;
        }

        var camoras = cylinder.Camoras;
        for (var i = 0; i < camoras.Length; i++)
        {
            var ammo = camoras[i].ContainedItem?.TryCast<Ammo>();
            if (ammo != null && !ammo.IsUsed)
            {
                cylinder.SetCurrentCamoraIndex(i);
                return;
            }
        }

        cylinder.ResetCamoraIndex();
    }
}
