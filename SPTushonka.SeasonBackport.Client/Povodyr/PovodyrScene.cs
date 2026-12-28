using System.Collections.Generic;
using System.Reflection;
using System.Text.Json;
using SPTushonka.SeasonBackport.Povodyr.Hallucinations;

namespace SPTushonka.SeasonBackport.Povodyr;

internal sealed record PovodyrScene(Dictionary<string, HallucinationKind> Hallucinations, SceneStage[] Stages, float[][] HidePoints)
{
    public static PovodyrScene Load()
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Povodyr.scene.json");
        return JsonSerializer.Deserialize<PovodyrScene>(stream, JsonSerializerOptions.Web);
    }
}
