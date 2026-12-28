using UnityEngine;

namespace SPTushonka.SeasonBackport.AcidGas.Json;

internal sealed record AcidGradient(GradientMode Mode, AcidColorKey[] ColorKeys, AcidAlphaKey[] AlphaKeys) : IAcidValue<Gradient>
{
    public Gradient Create()
    {
        var colors = new GradientColorKey[ColorKeys.Length];
        for (var i = 0; i < colors.Length; i++)
        {
            colors[i] = new GradientColorKey(ColorKeys[i].Color.Create(), ColorKeys[i].Time);
        }

        var alphas = new GradientAlphaKey[AlphaKeys.Length];
        for (var i = 0; i < alphas.Length; i++)
        {
            alphas[i] = new GradientAlphaKey(AlphaKeys[i].Alpha, AlphaKeys[i].Time);
        }

        return new Gradient
        {
            colorKeys = colors,
            alphaKeys = alphas,
            mode = Mode,
        };
    }
}

internal sealed record AcidColorKey(float Time, AcidColor Color);

internal sealed record AcidAlphaKey(float Time, float Alpha);

internal sealed class AcidGradientConverter : AcidValueConverter<AcidGradient, Gradient>;
