using RenderStackStructure.Core;
using RenderStackStructure.Volumes;
using Systems.Effects;
using UnityEngine;

namespace SPTushonka.SeasonBackport.AcidGas.Screen;

internal sealed class AcidColorVolume
{
    private readonly ColorCorrectionVolumeProperty _colors = new();
    private readonly RenderStackPlayerVolume _volume;
    private RenderStackVolumeSystem _system;

    public AcidColorVolume(Transform parent)
    {
        VolumeParameter[] used =
        [
            _colors._enabled,
            _colors._contrast,
            _colors._saturation,
            _colors._hueShift,
            _colors._temperature,
            _colors._tint,
            _colors._colorFilter,
        ];
        foreach (var parameter in used)
        {
            parameter._override = true;
        }

        var volume = new GameObject("AcidIntoxicationVolume");
        volume.transform.SetParent(parent, false);
        _volume = volume.AddComponent<RenderStackPlayerVolume>();
        _volume._properties = new Il2CppSystem.Collections.Generic.List<RenderStackVolumeProperty>();
        _volume._properties.Add(_colors);
        _volume.Weight = 0f;
    }

    public void Set(AcidIntoxicationScreenValues values, float weight)
    {
        Register();
        _colors._contrast.Value = values.Contrast;
        _colors._saturation.Value = values.Saturation;
        _colors._hueShift.Value = values.HueShift;
        _colors._temperature.Value = values.Temperature;
        _colors._tint.Value = values.Tint;
        _colors._colorFilter.Value = values.ColorFilter;
        _volume.Weight = weight;
        _volume.NotifyValuesChanged();
    }

    public void Remove()
    {
        if (_system != null && !_system._disposed)
        {
            _system.RemovePlayerVolume(_volume);
        }

        _system = null;
    }

    private void Register()
    {
        var system = RenderStackInstance.VolumeSystem;
        if (system == null || _system?.Pointer == system.Pointer)
        {
            return;
        }

        Remove();
        system.AddPlayerVolume(_volume);
        _system = system;
    }
}
