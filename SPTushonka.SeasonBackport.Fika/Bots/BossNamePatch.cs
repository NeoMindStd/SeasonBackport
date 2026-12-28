using System.Reflection;
using EFT;
using Fika.Core.Main.Utils;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using SPTushonka.SeasonBackport.Povodyr;

namespace SPTushonka.SeasonBackport.Fika.Bots;

internal class BossNamePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(LocaleUtils), nameof(LocaleUtils.IsBoss));
    }

    [PatchPostfix]
    public static void Postfix(WildSpawnType wildSpawnType, ref string name, ref bool __result)
    {
        if (wildSpawnType == PovodyrRoles.Boss)
        {
            name = "Povodyr";
            __result = true;
        }
    }
}
