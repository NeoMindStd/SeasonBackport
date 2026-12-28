using System.Text.Json.Serialization;

namespace EFT.AmmoEffectsSystem;

[JsonConverter(typeof(AmmoEffectPropertyConverter))]
public abstract class AmmoEffectProperty
{
    public string Key = string.Empty;

    public abstract AmmoEffectPropertyType Type { get; }
}

public sealed class IntAmmoEffectProperty : AmmoEffectProperty
{
    public int Value;

    public override AmmoEffectPropertyType Type => AmmoEffectPropertyType.Int;
}

public sealed class FloatAmmoEffectProperty : AmmoEffectProperty
{
    public float Value;

    public override AmmoEffectPropertyType Type => AmmoEffectPropertyType.Float;
}

public sealed class StringAmmoEffectProperty : AmmoEffectProperty
{
    public string Value = string.Empty;

    public override AmmoEffectPropertyType Type => AmmoEffectPropertyType.String;
}

public sealed class BoolAmmoEffectProperty : AmmoEffectProperty
{
    public bool Value;

    public override AmmoEffectPropertyType Type => AmmoEffectPropertyType.Bool;
}

public sealed class CurveAmmoEffectProperty : AmmoEffectProperty
{
    public AmmoEffectCurve Value = new();

    public override AmmoEffectPropertyType Type => AmmoEffectPropertyType.AnimationCurve;
}
