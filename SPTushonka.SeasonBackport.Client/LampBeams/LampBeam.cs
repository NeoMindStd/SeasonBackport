using EFT.Visual;
using UnityEngine;
using LightBeam = RenderStackStructure.VolumetricsStructure.VolumetricLight;

namespace SPTushonka.SeasonBackport.LampBeams;

/// <summary>
///     Light beam of one flickering lamp
/// </summary>
internal sealed class LampBeam(LightFlicker lamp, LightBeam beam)
{
    private readonly Light _light = lamp._light;
    private bool _isLit = lamp._light.intensity > 0f;

    public bool IsDestroyed
    {
        get { return _light == null || beam == null; }
    }

    public void Update()
    {
        var isLit = _light.intensity > 0f;
        if (isLit == _isLit)
        {
            return;
        }

        _isLit = isLit;
        if (lamp.isActiveAndEnabled && beam.isActiveAndEnabled)
        {
            beam.CheckIntensity();
        }
    }
}
