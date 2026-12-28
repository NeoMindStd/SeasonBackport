using System.Collections;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization.Metadata;
using SPTarkov.Common.Extensions;

namespace SPTushonka.SeasonBackport.Server.Changes;

/// <summary>
///     Writes the values of a change file into objects of the server's database. A null takes a field or a list entry out.
/// </summary>
/// <param name="options">JSON options of the server</param>
/// <param name="lists">What a list in a change does to the list it is written into</param>
public sealed class ChangeMerger(JsonSerializerOptions options, ListChange lists)
{
    private static readonly string[] _idNames = ["_id", "id", "Id", "ID", "Name", "BotRole", "TemplateId", "name"];

    /// <summary>
    ///     Write changed fields into an object
    /// </summary>
    /// <param name="known">Object of the server's database</param>
    /// <param name="change">Changed values by the name of their field in the JSON</param>
    public void MergeInto(object known, JsonElement change)
    {
        foreach (var field in change.EnumerateObject())
        {
            SetField(known, field.Name, field.Value);
        }
    }

    /// <summary>
    ///     Write a change into one field of an object
    /// </summary>
    /// <param name="known">Object of the server's database</param>
    /// <param name="name">Name of the field in the JSON</param>
    /// <param name="change">Changed values of the field</param>
    public void SetField(object known, string name, JsonElement change)
    {
        var field = FindField(known, name);
        if (field?.Get is null)
        {
            SetExtraField(known.GetExtensionData(), name, change);
            return;
        }

        var current = field.Get(known);
        var changed = Merge(current, field.PropertyType, change);
        if (field.PropertyType.IsValueType || !ReferenceEquals(current, changed))
        {
            field.Set!(known, changed);
        }
    }

    private object? Merge(object? known, Type type, JsonElement change)
    {
        if (known is null || change.ValueKind is not (JsonValueKind.Object or JsonValueKind.Array))
        {
            return change.Deserialize(type, options);
        }

        var info = options.GetTypeInfo(known.GetType());
        switch (info.Kind)
        {
            case JsonTypeInfoKind.Object:
                MergeInto(known, change);
                return known;
            case JsonTypeInfoKind.Dictionary:
                MergeDictionary((IDictionary)known, info, change);
                return known;
            case JsonTypeInfoKind.Enumerable when change.ValueKind == JsonValueKind.Object:
                return MergeEntries((IEnumerable)known, type, info.ElementType!, change);
            case JsonTypeInfoKind.Enumerable when lists == ListChange.Add:
                return AddMissing((IEnumerable)known, type, info.ElementType!, change);
            case JsonTypeInfoKind.Enumerable when lists == ListChange.Remove:
                return RemoveListed((IEnumerable)known, type, info.ElementType!, change);
            case JsonTypeInfoKind.None when lists == ListChange.Add && change.ValueKind == JsonValueKind.Array:
                return AddMissing(known, type, change);
            case JsonTypeInfoKind.None when lists == ListChange.Remove && change.ValueKind == JsonValueKind.Array:
                return RemoveListed(known, type, change);
            default:
                return change.Deserialize(type, options);
        }
    }

    private void MergeDictionary(IDictionary known, JsonTypeInfo info, JsonElement change)
    {
        var changes = (IDictionary)change.Deserialize(typeof(Dictionary<,>).MakeGenericType(info.KeyType!, typeof(JsonElement)), options)!;
        foreach (DictionaryEntry entry in changes)
        {
            var value = (JsonElement)entry.Value!;
            if (value.ValueKind == JsonValueKind.Null)
            {
                known.Remove(entry.Key);
            }
            else
            {
                known[entry.Key] = Merge(known[entry.Key], info.ElementType!, value);
            }
        }
    }

    private object MergeEntries(IEnumerable known, Type type, Type entryType, JsonElement change)
    {
        Dictionary<string, JsonElement> changes = [];
        foreach (var entry in change.EnumerateObject())
        {
            changes.Add(entry.Name, entry.Value);
        }

        var entries = CreateList(entryType);
        var index = 0;
        foreach (var entry in known)
        {
            if (!changes.Remove(GetId(entry) ?? index.ToString(CultureInfo.InvariantCulture), out var value))
            {
                entries.Add(entry);
            }
            else if (value.ValueKind != JsonValueKind.Null)
            {
                entries.Add(Merge(entry, entryType, value));
            }

            index++;
        }

        foreach (var added in changes.Values)
        {
            if (added.ValueKind != JsonValueKind.Null)
            {
                entries.Add(added.Deserialize(entryType, options));
            }
        }

        return ToCollection(entries, type);
    }

    private object AddMissing(IEnumerable known, Type type, Type entryType, JsonElement change)
    {
        var entries = CreateList(entryType);
        HashSet<string> present = [];
        foreach (var entry in known)
        {
            entries.Add(entry);
            present.Add(JsonSerializer.Serialize(entry, entryType, options));
        }

        foreach (var element in change.EnumerateArray())
        {
            var entry = element.Deserialize(entryType, options);
            if (present.Add(JsonSerializer.Serialize(entry, entryType, options)))
            {
                entries.Add(entry);
            }
        }

        return ToCollection(entries, type);
    }

    private object RemoveListed(IEnumerable known, Type type, Type entryType, JsonElement change)
    {
        HashSet<string> removed = [];
        foreach (var element in change.EnumerateArray())
        {
            removed.Add(JsonSerializer.Serialize(element.Deserialize(entryType, options), entryType, options));
        }

        var entries = CreateList(entryType);
        foreach (var entry in known)
        {
            if (!removed.Contains(JsonSerializer.Serialize(entry, entryType, options)))
            {
                entries.Add(entry);
            }
        }

        return ToCollection(entries, type);
    }

    private object? AddMissing(object known, Type type, JsonElement change)
    {
        if (JsonSerializer.SerializeToNode(known, type, options) is not JsonArray entries)
        {
            return change.Deserialize(type, options);
        }

        HashSet<string> present = [];
        foreach (var entry in entries)
        {
            present.Add(entry!.ToJsonString());
        }

        foreach (var added in JsonSerializer.SerializeToNode(change)!.AsArray())
        {
            if (present.Add(added!.ToJsonString()))
            {
                entries.Add(added.DeepClone());
            }
        }

        return entries.Deserialize(type, options);
    }

    private object? RemoveListed(object known, Type type, JsonElement change)
    {
        if (JsonSerializer.SerializeToNode(known, type, options) is not JsonArray entries)
        {
            return known;
        }

        foreach (var removed in JsonSerializer.SerializeToNode(change)!.AsArray())
        {
            entries.RemoveAll(entry => JsonNode.DeepEquals(entry, removed));
        }

        return entries.Deserialize(type, options);
    }

    private static void SetExtraField(Dictionary<string, object> fields, string name, JsonElement change)
    {
        if (change.ValueKind == JsonValueKind.Null)
        {
            fields.Remove(name);
        }
        else
        {
            fields[name] = change;
        }
    }

    private JsonPropertyInfo? FindField(object known, string name)
    {
        foreach (var field in options.GetTypeInfo(known.GetType()).Properties)
        {
            if (field.Name == name && !field.IsExtensionData)
            {
                return field;
            }
        }

        return null;
    }

    private string? GetId(object? entry)
    {
        if (entry is null || options.GetTypeInfo(entry.GetType()).Kind != JsonTypeInfoKind.Object)
        {
            return null;
        }

        foreach (var name in _idNames)
        {
            var id = Convert.ToString(FindField(entry, name)?.Get?.Invoke(entry), CultureInfo.InvariantCulture);
            if (!string.IsNullOrEmpty(id))
            {
                return id;
            }
        }

        return null;
    }

    private static IList CreateList(Type entryType)
    {
        return (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(entryType))!;
    }

    private static object ToCollection(IList entries, Type type)
    {
        if (type.IsInstanceOfType(entries))
        {
            return entries;
        }

        if (!type.IsArray)
        {
            return Activator.CreateInstance(type, entries)!;
        }

        var array = Array.CreateInstance(type.GetElementType()!, entries.Count);
        entries.CopyTo(array, 0);
        return array;
    }
}

/// <summary>
///     What a list in a change does to the list it is written into
/// </summary>
public enum ListChange
{
    /// <summary>Adds the entries the list lacks</summary>
    Add,

    /// <summary>Takes the entries out of the list</summary>
    Remove,

    /// <summary>Takes the place of the list</summary>
    Replace,
}
