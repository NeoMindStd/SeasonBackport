using EFT.CameraControl;
using RenderStackStructure.ImageEffects.DoubleVisionStructure;
using Systems.Effects;
using UnityEngine;

namespace SPTushonka.SeasonBackport.AcidGas.Screen;

internal sealed class AcidImageEffects
{
    private AcidIntoxicationScreenValues _values;
    private float _weight;
    private float _gameDoubleVision;
    private float _gameRadialBlur;
    private bool _isApplied;

    public void Set(AcidIntoxicationScreenValues values, float weight)
    {
        _values = values;
        _weight = weight;
    }

    // The game smooths the blur from its last amount
    public void Restore(EmptyEffectController controller)
    {
        if (_isApplied)
        {
            controller._doubleVision.Amount = _gameDoubleVision;
            controller._radialBlur.Amount = _gameRadialBlur;
        }
    }

    public void Apply(EmptyEffectController controller)
    {
        if (_weight <= 0f && !_isApplied)
        {
            return;
        }

        var doubleVision = controller._doubleVision;
        var radialBlur = controller._radialBlur;
        var hasDoubleVision = IsUsed(controller, doubleVision);
        var hasRadialBlur = controller._radialBlurAccumulator.Enabled;

        _isApplied = _weight > 0f;
        _gameDoubleVision = doubleVision.Amount;
        _gameRadialBlur = radialBlur.Amount;
        doubleVision.Amount = Mathf.Lerp(_gameDoubleVision, _values.DoubleVision, _weight);
        doubleVision.IsEnabled = _isApplied || hasDoubleVision;
        radialBlur.Amount = Mathf.Lerp(_gameRadialBlur, _values.RadialBlur, _weight);
        radialBlur.IsEnabled = _isApplied || hasRadialBlur;
    }

    private static bool IsUsed(EmptyEffectController controller, DoubleVision effect)
    {
        foreach (var accumulator in controller._effectAccumulators)
        {
            if (accumulator.Enabled && accumulator.Effect?.Pointer == effect.Pointer)
            {
                return true;
            }
        }

        return false;
    }
}
