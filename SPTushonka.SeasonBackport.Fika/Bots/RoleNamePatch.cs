using System.Reflection;
using EFT;
using Fika.Core.Main.Players;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using SPTushonka.SeasonBackport.Povodyr;
using SPTushonka.SeasonBackport.Soldiers;

namespace SPTushonka.SeasonBackport.Fika.Bots;

internal class RoleNamePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ListPlayer), "GetPlayerRole");
    }

    [PatchPostfix]
    public static void Postfix(FikaPlayer player, ref string __result)
    {
        var role = player.Profile.Info.Settings.Role;
        if (PovodyrRoles.Contains(role) || SoldierRoles.Contains(role))
        {
            // The interop enum prints a number for roles added at runtime
            __result = __result.Replace(role.ToString(), EnumHelper<WildSpawnType>.GetName(role));
        }
    }
}
