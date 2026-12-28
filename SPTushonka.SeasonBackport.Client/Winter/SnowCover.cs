using RenderStackStructure.Data;
using RenderStackStructure.RainfallDropsStructure;
using RenderStackStructure.SnowStructure;
using RenderStackStructure.WettingStructure;

namespace SPTushonka.SeasonBackport.Winter;

internal sealed class SnowCover
{
    private readonly Profile _profile;
    private readonly Il2CppSystem.Collections.Generic.List<FeatureProfileBase> _original;

    public SnowCover(Profile profile, SeasonBundle bundle)
    {
        _profile = profile;
        _original = profile._features;

        var snow = bundle.Load<SnowProfile>("snow");
        var features = new Il2CppSystem.Collections.Generic.List<FeatureProfileBase>();
        foreach (var feature in _original)
        {
            if (feature.TryCast<WettingProfile>() != null)
            {
                features.Add(snow);
            }
            else if (feature.TryCast<RainfallDropsProfile>() == null)
            {
                features.Add(feature);
            }
        }

        profile._features = features;
    }

    public void Restore()
    {
        _profile._features = _original;
    }
}
