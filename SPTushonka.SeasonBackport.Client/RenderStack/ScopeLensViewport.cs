using UnityEngine;

namespace RenderStackStructure.ScopeMaskRenderingStructure;

public static class ScopeLensViewport
{
    private const float VIEW_MARGIN = 0.001f;

    /// <summary>
    ///     Gets the part of the screen that a lens covers
    /// </summary>
    /// <param name="renderer">Renderer of the lens</param>
    /// <param name="view">World to camera matrix</param>
    /// <param name="projection">Projection matrix of the camera without jitter</param>
    /// <returns>Rectangle in viewport coordinates, the whole screen when the lens reaches the camera</returns>
    public static Rect Calculate(Renderer renderer, in Matrix4x4 view, in Matrix4x4 projection)
    {
        var bounds = renderer.localBounds;
        var matrix = view * renderer.localToWorldMatrix;
        var center = matrix.MultiplyPoint3x4(bounds.center);
        var extents = GetViewExtents(matrix, bounds.extents);
        var near = -center.z - extents.z;
        if (near <= 0f)
        {
            return new Rect(0f, 0f, 1f, 1f);
        }

        var far = extents.z - center.z;
        var left = center.x - extents.x;
        var bottom = center.y - extents.y;
        var right = center.x + extents.x;
        var top = center.y + extents.y;
        var xMin = Project(left, left >= 0f ? far : near, projection.m00, projection.m02);
        var yMin = Project(bottom, bottom >= 0f ? far : near, projection.m11, projection.m12);
        var xMax = Project(right, right <= 0f ? far : near, projection.m00, projection.m02);
        var yMax = Project(top, top <= 0f ? far : near, projection.m11, projection.m12);
        return new Rect(xMin, yMin, xMax - xMin, yMax - yMin);
    }

    /// <summary>
    ///     Turns a rectangle in viewport coordinates into pixels and cuts it at the edges of the screen
    /// </summary>
    /// <param name="viewport">Rectangle in viewport coordinates</param>
    /// <param name="width">Width of the screen in pixels</param>
    /// <param name="height">Height of the screen in pixels</param>
    /// <returns>Rectangle in pixels</returns>
    public static Rect ToPixels(Rect viewport, int width, int height)
    {
        var xMin = width * Mathf.Clamp01(viewport.x);
        var yMin = height * Mathf.Clamp01(viewport.y);
        var xMax = width * Mathf.Clamp01(viewport.x + viewport.width);
        var yMax = height * Mathf.Clamp01(viewport.y + viewport.height);
        return new Rect(xMin, yMin, xMax - xMin, yMax - yMin);
    }

    private static Vector3 GetViewExtents(in Matrix4x4 matrix, Vector3 extents)
    {
        var width = new Vector3(matrix.m00, matrix.m10, matrix.m20).magnitude;
        var height = new Vector3(matrix.m01, matrix.m11, matrix.m21).magnitude;
        extents.y *= width / Mathf.Max(height, 0.00001f);
        return new Vector3(
            (Mathf.Abs(matrix.m00) * extents.x) + (Mathf.Abs(matrix.m01) * extents.y) + (Mathf.Abs(matrix.m02) * extents.z) + VIEW_MARGIN,
            (Mathf.Abs(matrix.m10) * extents.x) + (Mathf.Abs(matrix.m11) * extents.y) + (Mathf.Abs(matrix.m12) * extents.z) + VIEW_MARGIN,
            (Mathf.Abs(matrix.m20) * extents.x) + (Mathf.Abs(matrix.m21) * extents.y) + (Mathf.Abs(matrix.m22) * extents.z) + VIEW_MARGIN
        );
    }

    private static float Project(float position, float depth, float scale, float offset)
    {
        return (((position * scale / depth) - offset) * 0.5f) + 0.5f;
    }
}
