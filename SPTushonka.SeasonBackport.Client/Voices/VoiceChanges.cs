using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.Json;
using EFT;

namespace SPTushonka.SeasonBackport.Voices;

internal static class VoiceChanges
{
    private static readonly Dictionary<string, Dictionary<EPhraseTrigger, PhraseBankChange>> _banksByVoice = Load();

    public static void Apply(BaseSpeaker speaker, string voice)
    {
        if (
            voice == null
            || !InGameBundles._phrasesPaths.TryGetValue(voice, out var path)
            || !_banksByVoice.TryGetValue(Path.GetFileNameWithoutExtension(path), out var changes)
        )
        {
            return;
        }

        foreach (var (trigger, change) in changes)
        {
            if (speaker.PhrasesBanks.TryGetValue(trigger, out var bank))
            {
                change.Apply(bank);
            }
        }
    }

    private static Dictionary<string, Dictionary<EPhraseTrigger, PhraseBankChange>> Load()
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Voices.voices.json");
        return JsonSerializer.Deserialize<Dictionary<string, Dictionary<EPhraseTrigger, PhraseBankChange>>>(
            stream,
            JsonSerializerOptions.Web
        );
    }
}
