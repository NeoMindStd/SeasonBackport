using System;
using System.Collections.Generic;
using RenderStackStructure.ScopeMaskRenderingStructure;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace SPTushonka.SeasonBackport.Rendering;

/// <summary>
///     Draws the lens of a scope and keeps its outline, which cuts off the reticle at the edge
/// </summary>
internal static class ScopeLens
{
    private const int CoveragePass = 0;
    private const int CameraPass = 1;
    private const int WindowPass = 2;

    private static readonly int LensMask = Shader.PropertyToID("_ScopeLensMask");
    private static readonly int LensRadialFade = Shader.PropertyToID("_LensRadialFade");
    private static readonly int LensBlackPoint = Shader.PropertyToID("_LensBlackPoint");
    private static readonly int LensTransmissionGamma = Shader.PropertyToID("_LensTransmissionGamma");
    private static readonly Dictionary<IntPtr, RenderTexture> Masks = [];

    public static void Record(ScopeOverlayRenderer renderer)
    {
        var buffer = renderer._lensCommandBuffer;
        buffer.SetGlobalTexture(LensMask, new RenderTargetIdentifier(Texture2D.blackTexture));

        var feature = renderer._feature;
        var sight = feature.OpticSight;
        if (sight == null)
        {
            Release(renderer);
            return;
        }

        var lens = sight.Renderer;
        var material = sight.Material;
        if (lens == null || !lens.enabled || material == null)
        {
            return;
        }

        var context = renderer._featureContext;
        var injectionPoint = feature.Profile._lensInjectionPoint;
        var target = context.GetCameraTarget(injectionPoint);
        var size = context.GetOutputSize(injectionPoint);
        if (size.x <= 0 || size.y <= 0)
        {
            return;
        }

        var camera = context.Camera;
        var projection = camera.nonJitteredProjectionMatrix;
        renderer.FillLensPropertyBlock(lens, material);
        var properties = renderer._lensPropertyBlock;
        properties.SetFloat(LensBlackPoint, 0f);
        properties.SetFloat(LensTransmissionGamma, 1f);
        lens.SetPropertyBlock(properties);

        var mask = new RenderTargetIdentifier(GetMask(renderer, size.x, size.y));
        var lensMaterial = renderer._lensMaterial;
        buffer.SetRenderTarget(mask);
        buffer.ClearRenderTarget(false, true, Color.black);
        buffer.SetGlobalMatrix(ScopeOverlayRenderer._lensProjectionId, GL.GetGPUProjectionMatrix(projection, true));
        buffer.DrawRenderer(lens, lensMaterial, 0, CoveragePass);
        if (IsRadialFadeEnabled(renderer, material))
        {
            buffer.DrawRenderer(lens, lensMaterial, 0, WindowPass);
        }

        buffer.SetGlobalTexture(LensMask, mask);
        buffer.SetRenderTarget(target);
        var viewport = ScopeLensViewport.Calculate(lens, camera.worldToCameraMatrix, projection);
        buffer.EnableScissorRect(ScopeLensViewport.ToPixels(viewport, size.x, size.y));
        buffer.DrawRenderer(lens, lensMaterial, 0, CameraPass);
        buffer.DisableScissorRect();
    }

    public static void Release(ScopeOverlayRenderer renderer)
    {
        if (Masks.Remove(renderer.Pointer, out var mask))
        {
            Destroy(mask);
        }
    }

    private static RenderTexture GetMask(ScopeOverlayRenderer renderer, int width, int height)
    {
        if (Masks.TryGetValue(renderer.Pointer, out var mask) && mask != null)
        {
            if (mask.width == width && mask.height == height)
            {
                return mask;
            }

            Destroy(mask);
        }

        mask = new RenderTexture(width, height, 0, RenderTextureFormat.RG16)
        {
            name = "ScopeLensMask",
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp,
        };
        Masks[renderer.Pointer] = mask;
        return mask;
    }

    private static void Destroy(RenderTexture mask)
    {
        if (mask != null)
        {
            mask.Release();
            Object.Destroy(mask);
        }
    }

    private static bool IsRadialFadeEnabled(ScopeOverlayRenderer renderer, Material material)
    {
        if (!renderer._sourcePropertyBlock.HasProperty(LensRadialFade) && !material.HasProperty(LensRadialFade))
        {
            return true;
        }

        return renderer.GetFloat(LensRadialFade, material) > 0.5f;
    }
}
