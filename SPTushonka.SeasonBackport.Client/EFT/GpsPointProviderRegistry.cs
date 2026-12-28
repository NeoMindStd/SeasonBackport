using System.Collections.Generic;

namespace EFT;

public sealed class GpsPointProviderRegistry
{
    private readonly Dictionary<EGpsPointCategory, IGpsPointProvider> _providers = [];

    public GpsPointProviderRegistry(params IGpsPointProvider[] providers)
    {
        foreach (var provider in providers)
        {
            _providers[provider.Category] = provider;
        }
    }

    public IGpsPointProvider Get(EGpsPointCategory category)
    {
        return _providers.GetValueOrDefault(category);
    }
}
