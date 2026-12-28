using System.Reflection;
using System.Text.Json;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Screens.Values;

/// <summary>
///     Changes screens of the game to the values in the json files of this folder. Objects and components that are missing are added
/// </summary>
internal static class UiValues
{
    private const string ChildOrder = "children";

    public static void Apply(Transform root, string file)
    {
        using var document = Read(file);
        if (document.RootElement.TryGetProperty(root.name, out var objects))
        {
            Apply(root, objects);
        }
    }

    public static void ApplyToChildren(Transform parent, string file)
    {
        using var document = Read(file);
        foreach (var root in document.RootElement.EnumerateObject())
        {
            var child = parent.Find(root.Name);
            if (child != null)
            {
                Apply(child, root.Value);
            }
        }
    }

    private static JsonDocument Read(string file)
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream($"Screens.Values.{file}.json");
        return JsonDocument.Parse(stream);
    }

    private static void Apply(Transform root, JsonElement objects)
    {
        foreach (var values in objects.EnumerateObject())
        {
            var target = GetOrAdd(root, values.Name);
            foreach (var component in values.Value.EnumerateObject())
            {
                if (component.Name != ChildOrder)
                {
                    ComponentValues.Set(root, target, component.Name, component.Value);
                }
            }
        }

        foreach (var values in objects.EnumerateObject())
        {
            if (values.Value.TryGetProperty(ChildOrder, out var names))
            {
                SortChildren(GetOrAdd(root, values.Name), names);
            }
        }
    }

    private static Transform GetOrAdd(Transform root, string path)
    {
        if (path.Length == 0)
        {
            return root;
        }

        var target = root.Find(path);
        if (target != null)
        {
            return target;
        }

        var end = path.LastIndexOf('/');
        var added = new GameObject(path[(end + 1)..]).AddComponent<RectTransform>();
        added.SetParent(end < 0 ? root : GetOrAdd(root, path[..end]), false);
        added.gameObject.layer = root.gameObject.layer;
        return added;
    }

    private static void SortChildren(Transform parent, JsonElement names)
    {
        var index = 0;
        foreach (var name in names.EnumerateArray())
        {
            parent.Find(name.GetString())?.SetSiblingIndex(index++);
        }
    }
}
