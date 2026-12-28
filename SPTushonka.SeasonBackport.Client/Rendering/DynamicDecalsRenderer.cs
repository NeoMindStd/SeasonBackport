using System;
using RenderStackStructure.Core;
using RenderStackStructure.DecalsStructure;
using UnityEngine;
using UnityEngine.Rendering;

namespace SPTushonka.SeasonBackport.Rendering;

/// <summary>
///     Draws the dynamic decals for one camera
/// </summary>
internal sealed class DynamicDecalsRenderer : IDisposable
{
    private const float MinPixelSize = 3f;

    private readonly DecalsRenderer _renderer;
    private readonly DynamicDecals _decals;
    private readonly InjectionPoint _point;
    private readonly CommandBuffer _buffer = new() { name = "Dynamic Decals" };
    private int _recordedVersion = -1;

    public DynamicDecalsRenderer(DecalsRenderer renderer, DynamicDecals decals, InjectionPoint point)
    {
        _renderer = renderer;
        _decals = decals;
        _point = point;
        renderer._featureContext.AddCommandBuffer(point, _buffer);
    }

    public void Render()
    {
        if (_recordedVersion == _decals.CommandVersion)
        {
            return;
        }

        var context = _renderer._featureContext;
        var target = context.GetCameraTarget(_point);
        var descriptor = context.GetActiveTargetDescriptor(_point);
        _buffer.Clear();
        if (_decals.Batches.Count > 0)
        {
            var normals = DecalsRenderer.NormalsId;
            _buffer.GetTemporaryRT(normals, DecalsRenderer.CreateNormalsDescriptor(descriptor));
            _buffer.Blit(new RenderTargetIdentifier(BuiltinRenderTextureType.GBuffer2), new RenderTargetIdentifier(normals));
            var targets = _renderer._mrt;
            targets[3] = target;
            _buffer.SetRenderTarget(targets, target);
            var size = context.GetOutputSize(_point);
            _buffer.SetGlobalVector(DecalsRenderer.ScreenCullingId, new Vector4(size.x, size.y, MinPixelSize, 0f));
            foreach (var batch in _decals.Batches)
            {
                batch.Render(_buffer);
            }

            _buffer.ReleaseTemporaryRT(normals);
        }

        _recordedVersion = _decals.CommandVersion;
    }

    public void Invalidate()
    {
        _buffer.Clear();
        _recordedVersion = -1;
    }

    public void Dispose()
    {
        _renderer._featureContext.RemoveCommandBuffer(_point, _buffer);
        _buffer.Dispose();
    }
}
