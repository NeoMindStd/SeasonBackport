namespace SPTushonka.SeasonBackport.LeftPlayers;

public static class LeftPlayersFeature
{
    public static void Enable()
    {
        new DeletePlayerPatch().Enable();
        new UpdateHostilityStatusPatch().Enable();
    }
}
