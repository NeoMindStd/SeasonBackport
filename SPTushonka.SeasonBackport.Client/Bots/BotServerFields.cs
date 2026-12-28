using EFT;
using SPTushonka.SeasonBackport.Json;

namespace SPTushonka.SeasonBackport.Bots;

internal static class BotServerFields
{
    private const string ArtilleryField = "NoReactionToArtillery";
    private const string LightField = "LIGHT_ALWAYS_ON_CHANCE";
    private const string HeightField = "MAX_Y_DELTA_TO_CHOOSE_GOAL";

    public static void Watch()
    {
        ExtraFields.Watch<BotLocationModifier>(ArtilleryField);
        ExtraFields.Watch<BotGlobalLookData>(LightField);
        ExtraFields.Watch<BotGlobalsMindSettings>(HeightField);
    }

    extension(BotOwner bot)
    {
        public bool IgnoresArtillery
        {
            get { return ExtraFields.Read<bool>(bot.BotsController.BotLocationModifier, ArtilleryField); }
        }

        public float LightAlwaysOnChance
        {
            get { return ExtraFields.Read<float>(bot.Settings.FileSettings.Look, LightField); }
        }

        public float? MaxGoalHeight
        {
            get { return ExtraFields.Read<float?>(bot.Settings.FileSettings.Mind, HeightField); }
        }
    }
}
