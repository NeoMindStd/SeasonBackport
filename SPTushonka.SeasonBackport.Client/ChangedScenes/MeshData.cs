using System.Reflection;
using System.Text.Json;
using UnityEngine;

namespace SPTushonka.SeasonBackport.ChangedScenes;

// Colliders only have vertices and triangles, shadow meshes also have normals
public sealed record MeshData(float[] Vertices, int[] Triangles, float[] Normals, float[] Tangents, float[] Colors, float[] Uv)
{
    public static Mesh Load(string name)
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream($"ChangedScenes.{name}.json");
        return JsonSerializer.Deserialize<MeshData>(stream, JsonSerializerOptions.Web).Create(name);
    }

    public Mesh Create(string name)
    {
        var mesh = new Mesh { name = name, vertices = GetPoints(Vertices) };
        if (Normals != null)
        {
            mesh.normals = GetPoints(Normals);
        }

        if (Tangents != null)
        {
            mesh.tangents = GetTangents();
            mesh.colors = GetColors();
            mesh.uv = GetUv();
        }

        mesh.triangles = Triangles;
        return mesh;
    }

    private static Vector3[] GetPoints(float[] values)
    {
        var points = new Vector3[values.Length / 3];
        for (var i = 0; i < points.Length; i++)
        {
            points[i] = new Vector3(values[i * 3], values[i * 3 + 1], values[i * 3 + 2]);
        }

        return points;
    }

    private Vector4[] GetTangents()
    {
        var tangents = new Vector4[Tangents.Length / 4];
        for (var i = 0; i < tangents.Length; i++)
        {
            tangents[i] = new Vector4(Tangents[i * 4], Tangents[i * 4 + 1], Tangents[i * 4 + 2], Tangents[i * 4 + 3]);
        }

        return tangents;
    }

    private Color[] GetColors()
    {
        var colors = new Color[Colors.Length / 4];
        for (var i = 0; i < colors.Length; i++)
        {
            colors[i] = new Color(Colors[i * 4], Colors[i * 4 + 1], Colors[i * 4 + 2], Colors[i * 4 + 3]);
        }

        return colors;
    }

    private Vector2[] GetUv()
    {
        var uv = new Vector2[Uv.Length / 2];
        for (var i = 0; i < uv.Length; i++)
        {
            uv[i] = new Vector2(Uv[i * 2], Uv[i * 2 + 1]);
        }

        return uv;
    }
}
