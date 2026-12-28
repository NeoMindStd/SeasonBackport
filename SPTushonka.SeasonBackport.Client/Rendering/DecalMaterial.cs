using RenderStackStructure.DecalsStructure;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Rendering;

/// <summary>
///     Values of a decal material in the form the decal buffers take
/// </summary>
internal sealed class DecalMaterial
{
    private static readonly int Color = Shader.PropertyToID("_Color");
    private static readonly int MainTex = Shader.PropertyToID("_MainTex");
    private static readonly int Temperature = Shader.PropertyToID("_Temperature");
    private static readonly int SpecularColor = Shader.PropertyToID("_SpecularColor");
    private static readonly int AlphaMultiplier = Shader.PropertyToID("_AlphaMultiplier");
    private static readonly int NormalPower = Shader.PropertyToID("_NormalPower");
    private static readonly int SpecSmoothness = Shader.PropertyToID("_SpecSmoothness");
    private static readonly int StencilType = Shader.PropertyToID("_StencilType");

    // Fades out where the surface turns away from the decal
    private static readonly Vector4 NormalClip = new(0.8f, 250f, 0f, 0f);

    public DecalRenderState RenderState { get; private init; }

    public Texture2D MainTexture { get; private init; }

    public Texture2D BumpTexture { get; private init; }

    public DecalData.InstanceData Instance { get; private init; }

    public DecalData.MaterialData Parameters { get; private init; }

    public static bool TryRead(Material material, out DecalMaterial data)
    {
        data = null;
        if (material == null)
        {
            return false;
        }

        var type = DecalData.GetShaderType(material.shader);
        if (type != DecalData.ShaderType.Diffuse || !DecalData.TryGetTextures(material, type, out var main, out var bump))
        {
            return false;
        }

        var scale = material.GetTextureScale(MainTex);
        var offset = material.GetTextureOffset(MainTex);
        var color = material.GetColor(Color);
        var alpha = material.GetFloat(AlphaMultiplier);
        data = new DecalMaterial
        {
            RenderState = new DecalRenderState(material.shader, Mathf.RoundToInt(material.GetFloat(StencilType)), 0, 0, 0, false),
            MainTexture = main,
            BumpTexture = bump,
            Instance = new DecalData.InstanceData
            {
                LocalToWorld = Matrix4x4.identity,
                WorldToLocal = Matrix4x4.identity,
                UvStartEnd = new Vector4(0f, 0f, 1f, 1f),
                NormalEdgeClipFade = NormalClip,
                ColorTint = color,
                StaticVisibility = color.a * alpha,
                TintAlpha = 1f,
            },
            Parameters = new DecalData.MaterialData
            {
                MainScaleOffset = new Vector4(scale.x, scale.y, offset.x, offset.y),
                AlphaTexture = new Vector4(alpha, 0f, 0f, -1f),
                Temperature = material.GetVector(Temperature),
                Specular = material.GetColor(SpecularColor),
                Surface = new Vector4(material.GetFloat(NormalPower), material.GetFloat(SpecSmoothness), 0f, 0f),
            },
        };
        return true;
    }
}
