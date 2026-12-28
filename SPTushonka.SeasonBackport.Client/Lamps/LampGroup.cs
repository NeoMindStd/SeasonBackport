using System;
using System.Collections.Generic;
using EFT.Interactive;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;
using StackLight = RenderStackStructure.Features.CustomLights.BaseLight;
using StackVolumetricLight = RenderStackStructure.VolumetricsStructure.VolumetricLight;

namespace SPTushonka.SeasonBackport.Lamps;

internal sealed class LampGroup
{
    private static readonly Dictionary<IntPtr, LampGroup> Groups = [];

    private readonly LampLights _lamp;
    private readonly Il2CppStructArray<float> _lightsIntensities;
    private readonly Il2CppStructArray<float> _baseLightsIntensities;
    private readonly Il2CppStructArray<Color> _customLightsColors;
    private readonly Light[] _lights;
    private readonly CullingLightObject[] _cullingLights;
    private readonly List<StackVolumetricLight> _directVolumetricLights = [];
    private readonly StackLight[] _areaAndTubeLights;
    private readonly AdvancedLight[] _customLights;
    private readonly List<CullingAdvancedLightObject> _cullingAdvancedLights = [];
    private readonly MaterialEmission[] _materials;
    private readonly MaterialColor[] _legacyMaterials;

    private LampGroup(LampLights lamp)
    {
        _lamp = lamp;
        _lightsIntensities = lamp._lightsIntensities;
        _baseLightsIntensities = lamp._baseLightsIntensities;
        _customLightsColors = lamp._customLightsColors;
        _lights = lamp._lights;
        _areaAndTubeLights = lamp._areaAndTubeLights;
        _customLights = lamp._customLights;
        _materials = lamp._materialsWithEmission;
        _legacyMaterials = lamp._legacyMaterialsWithEmission;
        foreach (var light in lamp._cullingAdvancedLightObjects)
        {
            _cullingAdvancedLights.Add(light);
        }

        _cullingLights = new CullingLightObject[_lights.Length];
        for (var i = 0; i < _lights.Length; i++)
        {
            _cullingLights[i] = _lights[i].GetComponent<CullingLightObject>();
        }

        foreach (var volumetricLight in lamp._volumetricLights)
        {
            var cullingLight = volumetricLight.GetComponent<CullingLightObject>();
            if (cullingLight == null || !cullingLight.enabled)
            {
                _directVolumetricLights.Add(volumetricLight);
            }
        }
    }

    public static void Add(LampLights lamp)
    {
        Groups[lamp.Pointer] = new LampGroup(lamp);
    }

    public static LampGroup Get(LampLights lamp)
    {
        if (!Groups.TryGetValue(lamp.Pointer, out var group))
        {
            group = new LampGroup(lamp);
            Groups[lamp.Pointer] = group;
        }

        return group;
    }

    public static void Clear()
    {
        Groups.Clear();
    }

    public void SetIntensity(float intensity)
    {
        var wasLit = _lamp._lastIntensity > 0f;
        _lamp._lastIntensity = intensity;

        for (var i = 0; i < _lights.Length; i++)
        {
            var cullingLight = _cullingLights[i];
            if (cullingLight == null || !cullingLight.TryApplyLampIntensity(intensity))
            {
                _lights[i].intensity = intensity * _lightsIntensities[i];
            }
        }

        for (var i = 0; i < _areaAndTubeLights.Length; i++)
        {
            _areaAndTubeLights[i].m_Intensity = intensity * _baseLightsIntensities[i];
        }

        foreach (var light in _cullingAdvancedLights)
        {
            light.IntensityMultiplier = intensity;
        }

        if (wasLit != intensity > 0f)
        {
            foreach (var light in _directVolumetricLights)
            {
                light.CheckIntensity();
            }
        }

        for (var i = 0; i < _customLights.Length; i++)
        {
            _customLights[i].Color = _customLightsColors[i] * intensity;
        }

        foreach (var material in _materials)
        {
            material.SetIntensity(intensity);
        }

        foreach (var material in _legacyMaterials)
        {
            material.SetIntensity(intensity);
        }
    }
}
