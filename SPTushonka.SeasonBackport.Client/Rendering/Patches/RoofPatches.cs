using System.Reflection;
using HarmonyLib;
using RenderStackStructure.PrecipitationOcclusionStructure;
using RenderStackStructure.WettingStructure;
using SPTushonka.Reflection.Patching;
using UnityEngine;
using UnityEngine.Rendering;

namespace SPTushonka.SeasonBackport.Rendering.Patches;

public class RoofEdgesPatch : ModulePatch
{
    private const float EdgeSoftness = 0.03f;
    private const float EdgeRounding = 2f;

    private static readonly int Shift = Shader.PropertyToID("_Shift");
    private static readonly int RoundSource = Shader.PropertyToID("_PrecipitationRoundSource");
    private static readonly int RoundAmount = Shader.PropertyToID("_PrecipitationRound");
    private static readonly int RoundTarget = Shader.PropertyToID("_PrecipitationRoundTarget");

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(PrecipitationOcclusion), nameof(PrecipitationOcclusion.Render));
    }

    [PatchPrefix]
    public static bool PatchPrefix(PrecipitationOcclusion __instance)
    {
        var mesh = __instance._mesh;
        var bounds = __instance._bounds;
        var center = bounds.center;
        var extents = bounds.extents;
        var size = Mathf.Max(extents.x, extents.z) * 2f;
        var height = extents.y * 2f;
        if (mesh == null || size <= 0f || height <= 0f)
        {
            return true;
        }

        __instance._mapStart = new Vector3(
            center.x - (size * 0.5f),
            center.y - extents.y + __instance.Profile._yBias,
            center.z - (size * 0.5f)
        );
        __instance._mapScale = new Vector3(1f / size, 1f / height, 1f / size);

        var target = __instance._target;
        var material = __instance._material;
        var pixels = target.width / size;
        var buffer = __instance._commandBuffer;
        buffer.Clear();
        buffer.SetRenderTarget(new RenderTargetIdentifier(target));
        buffer.ClearRenderTarget(false, true, Color.clear);
        buffer.SetViewProjectionMatrices(__instance.CreateView(), __instance.CreateProjection());
        material.enableInstancing = true;
        DrawShifted(buffer, mesh, material, target.width, (pixels * EdgeSoftness) + 1f);
        Round(buffer, target, material, pixels * EdgeRounding);
        Graphics.ExecuteCommandBuffer(buffer);

        __instance._Enable_k__BackingField = false;
        __instance._boundsChanged = false;
        __instance.MapChangedField?.Invoke(bounds);
        return false;
    }

    private static void DrawShifted(CommandBuffer buffer, Mesh mesh, Material material, int dimension, float distance)
    {
        var count = Mathf.CeilToInt(distance * 2f) + 1;
        var texel = 2f / dimension;
        var step = count > 1 ? distance * 2f / (count - 1) : 0f;
        var properties = new MaterialPropertyBlock();
        properties.SetVector(Shift, new Vector4(count, step * texel, -distance * texel, 0f));
        var pass = material.FindPass("Height");
        buffer.DrawMeshInstancedProcedural(mesh, 0, material, pass, count * count, properties);
    }

    private static void Round(CommandBuffer buffer, RenderTexture target, Material material, float radius)
    {
        if (radius < 1f)
        {
            return;
        }

        var pass = material.FindPass("Round");
        var source = new RenderTargetIdentifier(target);
        var copy = new RenderTargetIdentifier(RoundTarget);
        buffer.GetTemporaryRT(RoundTarget, target.descriptor, FilterMode.Point);
        buffer.SetGlobalTexture(RoundSource, source);
        buffer.SetGlobalVector(RoundAmount, new Vector4(radius, 0f));
        buffer.Blit(target, copy, material, pass);
        buffer.SetGlobalTexture(RoundSource, copy);
        buffer.SetGlobalVector(RoundAmount, new Vector4(radius, 1f));
        buffer.Blit(copy, source, material, pass);
        buffer.ReleaseTemporaryRT(RoundTarget);
    }
}

public class WetGroundPatch : ModulePatch
{
    private const float OcclusionSoftness = 0.35f;

    private static readonly int SurfaceWetSoftness = Shader.PropertyToID("_SurfaceWetSoftness");

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(WettingRenderer), nameof(WettingRenderer.UpdateMaterial));
    }

    [PatchPostfix]
    public static void PatchPostfix()
    {
        Shader.SetGlobalFloat(SurfaceWetSoftness, OcclusionSoftness);
    }
}
