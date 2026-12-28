namespace SPTushonka.SeasonBackport.Povodyr.Brain;

internal static class LayerResult
{
    public static AICoreActionEnd Continue { get; } = new(null, false);

    public static AICoreActionEnd End(string reason)
    {
        return new AICoreActionEnd(reason, true);
    }

    public static AICoreActionResult<BotLogicDecision, CoreActionResultParams> Do(BotLogicDecision action, string reason)
    {
        return new AICoreActionResult<BotLogicDecision, CoreActionResultParams>(action, reason, null);
    }
}
