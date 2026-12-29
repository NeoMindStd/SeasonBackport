using System.Collections.Generic;
using EFT;
using SPTushonka.SeasonBackport.Bots;
using SPTushonka.SeasonBackport.Json;

namespace SPTushonka.SeasonBackport.Soldiers;

/// <summary>
///     The UNTAR soldiers and the follower of End of the Line
/// </summary>
public static class SoldierRoles
{
    public const WildSpawnType UntarPatrolman = (WildSpawnType)89;
    public const WildSpawnType UntarSecurity = (WildSpawnType)90;
    public const WildSpawnType UntarSniper = (WildSpawnType)91;
    public const WildSpawnType UntarQrf = (WildSpawnType)92;
    public const WildSpawnType EolFollower = (WildSpawnType)93;

    private const string UntarLabel = "ScavRole/Untar";

    private static readonly Dictionary<WildSpawnType, string> Names = new()
    {
        [UntarPatrolman] = "untarPatrolman",
        [UntarSecurity] = "untarSecurity",
        [UntarSniper] = "untarSniper",
        [UntarQrf] = "untarQRF",
        [EolFollower] = "EOLFollower",
    };

    public static bool Contains(WildSpawnType role)
    {
        return Names.ContainsKey(role);
    }

    internal static void AddNames()
    {
        EnumNames.Inject(Names);
    }

    internal static void AddSettings()
    {
        EnumNames.Refresh(Names);

        AddUntar(UntarPatrolman);
        AddUntar(UntarSecurity);
        AddUntar(UntarSniper);
        AddUntar(UntarQrf);
        RoleSettings.Add(
            EolFollower,
            new WildSpawnTypeSettings(true, true, true, WildSpawnTypeExtension.SCAV_ROLE_FOLLOWER),
            BotDifficulty.easy,
            BotDifficulty.hard,
            BotDifficulty.impossible
        );
    }

    private static void AddUntar(WildSpawnType role)
    {
        RoleSettings.Add(role, new WildSpawnTypeSettings(true, true, false, UntarLabel), BotDifficulty.hard, BotDifficulty.impossible);
    }
}
