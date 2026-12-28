using System.Collections.Generic;
using RenderStackStructure.AmbientLightStructure;
using RenderStackStructure.Data;
using RenderStackStructure.ImageEffects.CrosshairEffectStructure;
using RenderStackStructure.ImageEffects.DoubleVisionStructure;
using RenderStackStructure.ImpostorsStructure;
using RenderStackStructure.LaserBeamStructure;
using RenderStackStructure.PrecipitationOcclusionStructure;
using RenderStackStructure.ScatteringStructure;
using RenderStackStructure.ScopeMaskRenderingStructure;
using RenderStackStructure.SsrStructure;
using RenderStackStructure.VolumetricsStructure;
using RenderStackStructure.WettingStructure;
using SPTushonka.SeasonBackport.Screens.Prefabs;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Rendering;

/// <summary>
///     Gives the game's render profiles the shaders and values of 1.4
/// </summary>
internal static class RenderProfile
{
    private const string OpticGlass = "CW FX/OpticSight";
    private const string LaserBeam = "Custom/LaserBeam";
    private const string LaserPoint = "Custom/LaserPoint";
    private const float DoubleVisionAmount = 1f;

    private static readonly int LensRadialFade = Shader.PropertyToID("_LensRadialFade");

    // The item bundles of 1.4 switch the soft edge off for these lenses
    private static readonly HashSet<string> SharpGlasses =
    [
        "scope_all_sig_sauer_echo1_thermal_reflex_sight_1_2x_30hz_LOD0_linza_00",
        "scope_all_sig_sauer_echo1_thermal_reflex_sight_1_2x_30hz_LOD0_linza_01",
        "scope_all_torrey_pines_logic_t12_w_30hz_LOD0_linza",
    ];

    private static Shader _opticGlass;

    public static PrefabBundle Shaders { get; set; }

    public static void Apply(Profile profile)
    {
        foreach (var effect in profile._imageEffects)
        {
            SetEffect(effect);
        }

        if (Shaders == null)
        {
            return;
        }

        ImpactDecals.Prepare(profile, Shaders);
        foreach (var feature in profile._features)
        {
            SetShader(feature);
        }
    }

    public static void ChangeGlass(Material glass)
    {
        if (glass == null || glass.shader.name != OpticGlass)
        {
            return;
        }

        if (_opticGlass == null)
        {
            _opticGlass = Load("opticsight");
        }

        glass.shader = _opticGlass;
        if (SharpGlasses.Contains(glass.name))
        {
            glass.SetFloat(LensRadialFade, 0f);
        }
    }

    public static void ChangeLaser(Material laser)
    {
        if (laser == null)
        {
            return;
        }

        switch (laser.shader.name)
        {
            case LaserBeam:
                laser.shader = Load("laserbeam");
                break;
            case LaserPoint:
                laser.shader = Load("laserpoint");
                break;
        }
    }

    private static void SetEffect(ImageEffectProfileBase effect)
    {
        var doubleVision = effect.TryCast<DoubleVisionProfile>();
        if (doubleVision != null)
        {
            doubleVision._amount = DoubleVisionAmount;
            return;
        }

        var crosshair = effect.TryCast<CrosshairEffectProfile>();
        if (crosshair != null && Shaders != null)
        {
            crosshair._shader = Load("crosshair");
        }
    }

    private static void SetShader(FeatureProfileBase feature)
    {
        var fog = feature.TryCast<ScatteringProfile>();
        if (fog != null)
        {
            fog._scatteringShader = Load("scattering");
            return;
        }

        var ambient = feature.TryCast<AmbientLightProfile>();
        if (ambient != null)
        {
            ambient._shader = Load("screenambient");
            return;
        }

        var reflections = feature.TryCast<ScreenSpaceReflectionsProfile>();
        if (reflections != null)
        {
            reflections._shader = Load("reflections");
            return;
        }

        var occlusion = feature.TryCast<PrecipitationOcclusionProfile>();
        if (occlusion != null)
        {
            occlusion._shader = Load("precipitationocclusion");
            occlusion._dimension = EOcclusionDimensions._2048;
            return;
        }

        var wetting = feature.TryCast<WettingProfile>();
        if (wetting != null)
        {
            wetting._shader = Load("wetting");
            return;
        }

        var scope = feature.TryCast<ScopeOverlayProfile>();
        if (scope != null)
        {
            scope._scopeMaskShader = Load("scopemask");
            scope._lensShader = Load("scopelens");
            return;
        }

        var laser = feature.TryCast<LaserBeamProfile>();
        if (laser != null)
        {
            ChangeLaser(laser._beamMaterial);
            ChangeLaser(laser._pointMaterial);
            return;
        }

        var impostors = feature.TryCast<ImpostorsProfile>();
        if (impostors != null)
        {
            impostors._shader = Load("impostor");
            return;
        }

        var volumetrics = feature.TryCast<VolumetricLightingProfile>();
        if (volumetrics != null)
        {
            volumetrics._volumetricLightShader = Load("volumetriclight");
        }
    }

    public static Shader Load(string name)
    {
        return Shaders.Load<Shader>($"shaders/{name}");
    }
}
