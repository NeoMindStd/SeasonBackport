using System.Collections.Generic;
using UnityEngine;

namespace SPTushonka.SeasonBackport.RainDrops;

/// <summary>
///     Material slots of one renderer that show running rain drops
/// </summary>
internal sealed class WetSurface
{
    private const float DirectionStep = 0.3f;
    private const float DryingFactor = 0.9f;

    private readonly RainCondensator _condensator;
    private readonly Transform _transform;
    private readonly Renderer _renderer;
    private readonly MaterialPropertyBlock _properties;
    private readonly List<int> _slots = [];

    public WetSurface(RainCondensator condensator)
    {
        _condensator = condensator;
        _transform = condensator.transform;
        _renderer = condensator._renderer;
        _properties = condensator._materialPropertyBlock;

        var wetMaterials = condensator._materials;
        var materials = _renderer.sharedMaterials;
        for (var slot = 0; slot < materials.Length && _slots.Count < wetMaterials.Count; slot++)
        {
            if (materials[slot].Pointer == wetMaterials[_slots.Count].Pointer)
            {
                _slots.Add(slot);
            }
        }
    }

    public bool HasSlots
    {
        get { return _slots.Count > 0; }
    }

    public void Update(bool isUnderRain, Vector3 fallingVector)
    {
        var average = _condensator._rainDir;
        var rain = isUnderRain ? fallingVector : average * DryingFactor;
        average = Vector3.Slerp(average, rain, DirectionStep);
        _condensator._rainDir = average;

        Vector4 localRain = -_transform.InverseTransformDirection(rain);
        Vector4 localAverage = -_transform.InverseTransformDirection(average);
        foreach (var slot in _slots)
        {
            _renderer.GetPropertyBlock(_properties, slot);
            _properties.SetVector(RainCondensator._localRain, localRain);
            _properties.SetVector(RainCondensator._localRainAverage, localAverage);
            _renderer.SetPropertyBlock(_properties, slot);
        }
    }
}
