using RenderStackStructure.Core;
using RenderStackStructure.DetailsStructure;
using SPTushonka.SeasonBackport.Screens.Prefabs;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Grass;

/// <summary>
///     Waves in the grass that run as fast as the wind blows. The shader of 1.3.5 lets them run at one speed
/// </summary>
internal static class GrassWaves
{
    private const string FoliageShader = "GPUInstancer/FoliageRs";
    private const string WaveShader = "shaders/grass";
    private const string FarMesh = "lod1";
    private const string FarShader = "shaders/fargrass";

    private static readonly int Phase = Shader.PropertyToID("_GrassWavePhase");

    private static Shader _shader;
    private static Shader _farShader;
    private static DetailWindSettings _settings;
    private static float _phase;

    public static PrefabBundle Bundle { get; set; }

    public static Shader GetShader(Shader shader, string mesh)
    {
        if (shader.name != FoliageShader)
        {
            return shader;
        }

        if (_shader == null)
        {
            _shader = Bundle.Load<Shader>(WaveShader);
            _farShader = Bundle.Load<Shader>(FarShader);
        }

        var changed = mesh == FarMesh ? _farShader : _shader;
        return changed == null ? shader : changed;
    }

    public static void Update(Vector2 wind)
    {
        if (_settings == null)
        {
            _settings = RenderStackInstance.GetFeature<IDetails>()?.TryCast<Details>()?.Profile.Wind;
        }

        if (_settings != null && _settings._enabled)
        {
            _phase += _settings._waveSpeed * Time.deltaTime * Mathf.Clamp01(wind.magnitude);
        }

        Shader.SetGlobalFloat(Phase, _phase);
    }

    public static void Stop()
    {
        _settings = null;
        _phase = 0f;
        Shader.SetGlobalFloat(Phase, 0f);
    }
}
