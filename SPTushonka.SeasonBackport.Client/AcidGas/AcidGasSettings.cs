using Comfort.Common;
using EFT;
using EFT.EffectsParams;
using SPTushonka.SeasonBackport.Json;
using Systems.Effects;

namespace SPTushonka.SeasonBackport.AcidGas;

internal static class AcidGasSettings
{
    private const string FieldName = "EffectsParams";

    public static void Watch()
    {
        ExtraFields.Watch<GlobalConfiguration>(FieldName);
    }

    public static AcidIntoxicationScreenSettings Read()
    {
        return ExtraFields.Read<EffectsParamsConfig>(Singleton<GlobalConfiguration>.Instance, FieldName)?.AcidIntoxication;
    }
}
