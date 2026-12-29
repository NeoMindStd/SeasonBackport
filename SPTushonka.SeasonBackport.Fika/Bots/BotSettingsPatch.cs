using System;
using System.Reflection;
using EFT;
using Fika.Core;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using SPTushonka.SeasonBackport.Povodyr;
using SPTushonka.SeasonBackport.Soldiers;

namespace SPTushonka.SeasonBackport.Fika.Bots;

// Fika loads the settings of the roles that the interop enum knows, which leaves out roles added at runtime
internal class BotSettingsPatch : ModulePatch
{
    private static readonly WildSpawnType[] Roles =
    [
        PovodyrRoles.Boss,
        PovodyrRoles.Follower,
        PovodyrRoles.Phantom,
        SoldierRoles.UntarPatrolman,
        SoldierRoles.UntarSecurity,
        SoldierRoles.UntarSniper,
        SoldierRoles.UntarQrf,
        SoldierRoles.EolFollower,
    ];

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BotInternalSettingsController), nameof(BotInternalSettingsController.LoadInternal));
    }

    [PatchPostfix]
    public static void Postfix(bool __result)
    {
        if (!__result || FikaPlugin.Instance.BotDifficulties == null)
        {
            return;
        }

        foreach (var role in Roles)
        {
            AddSettings(role);
        }
    }

    private static void AddSettings(WildSpawnType role)
    {
        var name = EnumHelper<WildSpawnType>.GetName(role);
        if (!FikaPlugin.Instance.BotDifficulties.TryGetValue(name.ToLowerInvariant(), out var difficulties))
        {
            CoopSupport.Log.LogError($"The server sent no settings for {name}");
            return;
        }

        foreach (var difficulty in Enum.GetValues<BotDifficulty>())
        {
            var used = BotInternalSettingsController.CheckOnExclude(difficulty, role);
            if (
                difficulties.TryGetValue(used.ToString().ToLowerInvariant(), out var settings)
                && !BotInternalSettingsController.AllSettingsPve.ContainsKey(difficulty, role)
            )
            {
                BotInternalSettingsController.AllSettingsPve.Add(difficulty, role, settings);
            }
        }
    }
}
